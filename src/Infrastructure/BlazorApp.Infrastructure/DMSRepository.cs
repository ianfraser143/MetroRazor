#nullable enable
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Models.v2.DMS;
using BlazorApp.Domain.Models.v2;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Text.RegularExpressions;

namespace BlazorApp.Infrastructure
{
    /// <summary>
    /// MongoDB-backed implementation of <see cref="IDMSRepository"/> providing full Department Management System (DMS)
    /// catalog queries, search/filtering, incident intake, activity hierarchy management, resource assignment,
    /// status audit tracking, and threaded comments.
    /// </summary>
    public class DMSRepository : IDMSRepository
    {
        private readonly IApplicationDbContext _context;
        private readonly IMongoClient _client;
        private readonly ILogger<DMSRepository> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="DMSRepository"/> class.
        /// </summary>
        /// <param name="context">The v2 MongoDB application database context.</param>
        public DMSRepository(
            IApplicationDbContext context,
            [Microsoft.Extensions.DependencyInjection.FromKeyedServices("DMS")] IMongoClient client,
            ILogger<DMSRepository> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _client = client ?? throw new ArgumentNullException(nameof(client));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<IncidentWizardResultDto> CreateIncidentWizardAsync(
            CreateIncidentWizardRequest request,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.PrimaryBuildingId))
                throw new ArgumentException("PrimaryBuildingId is required.", nameof(request));
            if (!ObjectId.TryParse(request.ReportedByAccountId, out _))
                throw new ArgumentException("ReportedByAccountId must be a valid appAccounts ObjectId.", nameof(request));
            if (request.DetailGroups is null || request.DetailGroups.Count == 0)
                throw new ArgumentException("At least one activity detail group is required.", nameof(request));

            foreach (var group in request.DetailGroups)
            {
                if (group.NfirsIds.Count > 3)
                    throw new ArgumentException("An activity can contain at most three NFIRS classifications.", nameof(request));
                if (string.IsNullOrWhiteSpace(group.AreaStatus))
                    throw new ArgumentException("Area status is required for every activity detail group.", nameof(request));
            }

            using var session = await _client.StartSessionAsync(cancellationToken: cancellationToken);
            session.StartTransaction();
            try
            {
                var now = DateTime.UtcNow;
                var incident = !string.IsNullOrWhiteSpace(request.ExistingIncidentId)
                    ? await _context.Incidents.Find(session, x => x.Id == request.ExistingIncidentId).FirstOrDefaultAsync(cancellationToken)
                    : null;

                if (incident is null)
                {
                    var buildingIncidents = await _context.Incidents
                        .Find(session, x => x.BuildingIds != null && x.BuildingIds.Contains(request.PrimaryBuildingId))
                        .ToListAsync(cancellationToken);
                    incident = buildingIncidents.FirstOrDefault(IsOpenIncident);
                }

                var createdNewIncident = incident is null;

                if (incident is null)
                {
                    var incidentId = ObjectId.TryParse(request.ProposedIncidentId, out var proposedId)
                        ? proposedId.ToString()
                        : ObjectId.GenerateNewId().ToString();
                    incident = new Incidents
                    {
                        Id = incidentId,
                        Status = string.IsNullOrWhiteSpace(request.Status) ? "active" : request.Status,
                        StatusFlag = "open",
                        DetectedAt = now,
                        ReportedBy = request.ReportedByAccountId,
                        BuildingIds = [request.PrimaryBuildingId],
                        CreatedAt = now,
                        UpdatedAt = now
                    };
                    await _context.Incidents.InsertOneAsync(session, incident, cancellationToken: cancellationToken);
                }

                var activities = new List<Activites>();
                foreach (var group in request.DetailGroups)
                {
                    var areaStatus = await GetOrCreateAreaStatusAsync(session, group.AreaStatus, now, cancellationToken);
                    var activity = new Activites
                    {
                        Id = ObjectId.GenerateNewId().ToString(),
                        parentId = incident.Id,
                        NFIRSIds = group.NfirsIds.Distinct(StringComparer.OrdinalIgnoreCase).ToArray(),
                        reportedBy = string.IsNullOrWhiteSpace(request.ReportedByAccountId) ? incident.ReportedBy : request.ReportedByAccountId,
                        status = string.IsNullOrWhiteSpace(request.Status) ? incident.Status : request.Status,
                        statusFlag = "open",
                        floorId = group.FloorId,
                        roomId = group.RoomId,
                        areaStatusId = areaStatus.Id,
                        detectedAt = now,
                        CreatedAt = now,
                        UpdatedAt = now
                    };
                    await _context.Activites.InsertOneAsync(session, activity, cancellationToken: cancellationToken);
                    await _context.StatusTracker.InsertOneAsync(session, new StatusTracker
                    {
                        Id = ObjectId.GenerateNewId().ToString(),
                        ResourceId = activity.Id,
                        AreaStatusIds = [areaStatus.Id!],
                        CreatedAt = now,
                        UpdatedAt = now
                    }, cancellationToken: cancellationToken);

                    if (!string.IsNullOrWhiteSpace(group.Comment))
                    {
                        await _context.Comments.InsertOneAsync(session, new Comments
                        {
                            Id = ObjectId.GenerateNewId().ToString(),
                            ResourceId = activity.Id,
                            UserId = request.ReportedByAccountId,
                            Content = [new CommentContent
                            {
                                Type = "paragraph",
                                Content = [new CommentText { Type = "text", Text = group.Comment }]
                            }],
                            CreatedAt = now,
                            UpdatedAt = now
                        }, cancellationToken: cancellationToken);
                    }

                    activities.Add(activity);
                }

                await session.CommitTransactionAsync(cancellationToken);
                return new IncidentWizardResultDto
                {
                    Incident = incident,
                    Activities = activities,
                    CreatedNewIncident = createdNewIncident
                };
            }

            catch
            {
                await session.AbortTransactionAsync(cancellationToken);
                throw;
            }
        }

        public async Task<IncidentChangeToken> GetIncidentChangeTokenAsync(
            IncidentSearchFilter filter,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(filter);
            var incidentFilter = await BuildIncidentFilterAsync(filter, cancellationToken);
            var latest = await _context.Incidents.Find(incidentFilter)
                .Sort(Builders<Incidents>.Sort.Descending(x => x.Id))
                .Project(x => x.Id)
                .FirstOrDefaultAsync(cancellationToken);
            return new IncidentChangeToken(latest);
        }

        private async Task<FilterDefinition<Incidents>> BuildIncidentFilterAsync(
            IncidentSearchFilter filter,
            CancellationToken cancellationToken)
        {
            var filters = new List<FilterDefinition<Incidents>>();
            var incidentFilters = Builders<Incidents>.Filter;

            if (!string.IsNullOrWhiteSpace(filter.Status))
                filters.Add(incidentFilters.Eq(x => x.Status, filter.Status.Trim()));
            if (!string.IsNullOrWhiteSpace(filter.IncidentNumber))
                filters.Add(incidentFilters.Eq(x => x.Id, filter.IncidentNumber.Trim()));
            if (!string.IsNullOrWhiteSpace(filter.AssignedUser))
                filters.Add(incidentFilters.Eq(x => x.ReportedBy, filter.AssignedUser.Trim()));
            if (filter.FromDate.HasValue)
                filters.Add(incidentFilters.Gte(x => x.DetectedAt, filter.FromDate.Value));
            if (filter.ToDate.HasValue)
                filters.Add(incidentFilters.Lte(x => x.DetectedAt, filter.ToDate.Value));
            if (filter.IsOpen.HasValue)
            {
                var closedStatuses = new[] { "completed", "cancelled", "closed", "resolved", "archived" };
                filters.Add(filter.IsOpen.Value
                    ? incidentFilters.Nin(x => x.Status, closedStatuses)
                    : incidentFilters.In(x => x.Status, closedStatuses));
            }

            var relatedIncidentIds = await GetRelatedIncidentIdsAsync(filter, cancellationToken);
            if (relatedIncidentIds is not null)
                filters.Add(incidentFilters.In(x => x.Id, relatedIncidentIds));

            if (!string.IsNullOrWhiteSpace(filter.Keyword))
            {
                var keyword = new BsonRegularExpression(Regex.Escape(filter.Keyword.Trim()), "i");
                filters.Add(incidentFilters.Or(
                    incidentFilters.Regex(x => x.Id, keyword),
                    incidentFilters.Regex(x => x.Status, keyword),
                    incidentFilters.Regex(x => x.StatusFlag, keyword)));
            }

            if (!string.IsNullOrWhiteSpace(filter.GridIncidentFilter))
                filters.Add(incidentFilters.Regex(x => x.Id, new BsonRegularExpression(Regex.Escape(filter.GridIncidentFilter.Trim()), "i")));
            if (!string.IsNullOrWhiteSpace(filter.GridStatusFilter))
                filters.Add(incidentFilters.Regex(x => x.Status, new BsonRegularExpression(Regex.Escape(filter.GridStatusFilter.Trim()), "i")));
            if (filter.GridDetectedAtFilter.HasValue)
            {
                var day = filter.GridDetectedAtFilter.Value.Date;
                filters.Add(incidentFilters.Gte(x => x.DetectedAt, day));
                filters.Add(incidentFilters.Lt(x => x.DetectedAt, day.AddDays(1)));
            }

            return filters.Count == 0 ? incidentFilters.Empty : incidentFilters.And(filters);
        }

        private async Task<IReadOnlyCollection<string>?> GetRelatedIncidentIdsAsync(
            IncidentSearchFilter filter,
            CancellationToken cancellationToken)
        {
            var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var hasRelatedFilter = false;
            var hasRelatedMatches = false;
            void ApplyRelatedMatches(IEnumerable<string?> matches)
            {
                var normalized = matches.Where(x => !string.IsNullOrWhiteSpace(x))!;
                if (!hasRelatedMatches)
                {
                    ids.UnionWith(normalized!);
                    hasRelatedMatches = true;
                }
                else
                {
                    ids.IntersectWith(normalized!);
                }
            }

            if (!string.IsNullOrWhiteSpace(filter.BuildingId))
            {
                hasRelatedFilter = true;
                var buildingId = filter.BuildingId.Trim();
                var matches = await _context.Incidents.Find(Builders<Incidents>.Filter.AnyIn(x => x.BuildingIds, [buildingId]))
                    .Project(x => x.Id)
                    .ToListAsync(cancellationToken);
                ApplyRelatedMatches(matches);
            }

            if (!string.IsNullOrWhiteSpace(filter.FloorId))
            {
                hasRelatedFilter = true;
                var floors = await _context.Floors.Find(x => x.Id == filter.FloorId.Trim()).Project(x => x.BuildingId).ToListAsync(cancellationToken);
                var matches = await _context.Incidents.Find(Builders<Incidents>.Filter.AnyIn(x => x.BuildingIds, floors.Where(x => x != null)!))
                    .Project(x => x.Id).ToListAsync(cancellationToken);
                ApplyRelatedMatches(matches);
            }

            if (!string.IsNullOrWhiteSpace(filter.RoomId))
            {
                hasRelatedFilter = true;
                var room = await _context.Rooms.Find(x => x.Id == filter.RoomId.Trim()).FirstOrDefaultAsync(cancellationToken);
                if (room?.FloorId is null) return [];
                var floor = await _context.Floors.Find(x => x.Id == room.FloorId).FirstOrDefaultAsync(cancellationToken);
                if (floor?.BuildingId is null) return [];
                var matches = await _context.Incidents.Find(x => x.BuildingIds != null && x.BuildingIds.Contains(floor.BuildingId))
                    .Project(x => x.Id).ToListAsync(cancellationToken);
                ApplyRelatedMatches(matches);
            }

            if (!string.IsNullOrWhiteSpace(filter.Location))
            {
                hasRelatedFilter = true;
                var location = new BsonRegularExpression(Regex.Escape(filter.Location.Trim()), "i");
                var buildingIds = await _context.Buildings.Find(Builders<Buildings>.Filter.Or(
                        Builders<Buildings>.Filter.Regex(x => x.Address, location),
                        Builders<Buildings>.Filter.Regex(x => x.City, location),
                        Builders<Buildings>.Filter.Regex(x => x.Street, location),
                        Builders<Buildings>.Filter.Regex(x => x.Zip, location)))
                    .Project(x => x.Id).ToListAsync(cancellationToken);
                var matches = await _context.Incidents.Find(Builders<Incidents>.Filter.AnyIn(x => x.BuildingIds, buildingIds.Where(x => x != null)!))
                    .Project(x => x.Id).ToListAsync(cancellationToken);
                ApplyRelatedMatches(matches);
            }

            if (!string.IsNullOrWhiteSpace(filter.NfirsCode))
            {
                hasRelatedFilter = true;
                var activities = await _context.Activites.Find(x => x.NFIRSIds != null && x.NFIRSIds.Contains(filter.NfirsCode.Trim()))
                    .Project(x => x.parentId).ToListAsync(cancellationToken);
                ApplyRelatedMatches(activities);
            }

            if (!string.IsNullOrWhiteSpace(filter.ResourceId))
            {
                hasRelatedFilter = true;
                var resources = await _context.ResourceTracker.Find(x => x.Id == filter.ResourceId.Trim() || x.AllocationId == filter.ResourceId.Trim())
                    .Project(x => x.AllocationId).ToListAsync(cancellationToken);
                ApplyRelatedMatches(resources);
            }

            if (!string.IsNullOrWhiteSpace(filter.StatusHistory))
            {
                hasRelatedFilter = true;
                var statuses = await _context.RecordStatus.Find(x => x.Label == filter.StatusHistory.Trim()).Project(x => x.Id).ToListAsync(cancellationToken);
                var trackers = await _context.StatusTracker.Find(Builders<StatusTracker>.Filter.AnyIn(x => x.RecordStatusIds, statuses.Where(x => x != null)!))
                    .Project(x => x.ResourceId).ToListAsync(cancellationToken);
                ApplyRelatedMatches(trackers);
            }

            return hasRelatedFilter ? ids : null;
        }

        private async Task<List<IncidentCatalogItemDto>> LoadIncidentCatalogItemsAsync(
            IReadOnlyList<Incidents> incidents,
            CancellationToken cancellationToken,
            bool resolveReporterUsernames = false)
        {
            if (incidents.Count == 0) return [];

            var incidentIds = incidents.Select(x => x.Id).Where(x => !string.IsNullOrWhiteSpace(x)).ToList()!;
            var activities = await _context.Activites.Find(x => x.parentId != null && incidentIds.Contains(x.parentId)).ToListAsync(cancellationToken);
            var reporterUsernames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var activityCallerDetails = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (resolveReporterUsernames)
            {
                var reporterIds = incidents.Select(incident => incident.ReportedBy)
                    .Concat(activities.Select(activity => activity.reportedBy))
                    .Where(IsValidObjectId)
                    .Select(id => id!)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                if (reporterIds.Count > 0)
                {
                    var accounts = await _context.AppAccounts
                        .Find(account => account.Id != null && reporterIds.Contains(account.Id))
                        .Project(account => new { account.Id, account.username })
                        .ToListAsync(cancellationToken);

                    foreach (var account in accounts)
                    {
                        if (!string.IsNullOrWhiteSpace(account.Id) && !string.IsNullOrWhiteSpace(account.username))
                            reporterUsernames[account.Id] = account.username;
                    }
                }

                var callerDetailIds = activities.Select(activity => activity.caller_details)
                    .Where(IsValidObjectId)
                    .Select(id => id!)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                if (callerDetailIds.Count > 0)
                {
                    var callerDetails = await _context.CallerDetails
                        .Find(details => details.Id != null && callerDetailIds.Contains(details.Id))
                        .Project(details => new { details.Id, details.source, details.report })
                        .ToListAsync(cancellationToken);

                    var callerDetailsById = callerDetails
                        .Where(details => !string.IsNullOrWhiteSpace(details.Id))
                        .ToDictionary(
                            details => details.Id!,
                            details => $"{(string.IsNullOrWhiteSpace(details.source) ? "-" : details.source)} -- {(string.IsNullOrWhiteSpace(details.report) ? "-" : details.report)}",
                            StringComparer.OrdinalIgnoreCase);

                    foreach (var activity in activities)
                    {
                        if (!string.IsNullOrWhiteSpace(activity.Id) &&
                            !string.IsNullOrWhiteSpace(activity.caller_details) &&
                            callerDetailsById.TryGetValue(activity.caller_details, out var callerDetailsText))
                            activityCallerDetails[activity.Id] = callerDetailsText;
                    }
                }
            }

            var activityIds = activities.Select(x => x.Id).Where(x => !string.IsNullOrWhiteSpace(x)).ToList()!;
            var buildingIds = incidents.SelectMany(x => x.BuildingIds ?? [])
                .Where(IsValidObjectId)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
            var buildings = await _context.Buildings.Find(x => x.Id != null && buildingIds.Contains(x.Id)).ToListAsync(cancellationToken);
            var tenants = await _context.Tenants.Find(x => x.BuildingId != null && buildingIds.Contains(x.BuildingId)).ToListAsync(cancellationToken);
            var floors = await _context.Floors.Find(x => x.BuildingId != null && buildingIds.Contains(x.BuildingId)).ToListAsync(cancellationToken);
            var floorIds = floors.Select(x => x.Id).Where(x => !string.IsNullOrWhiteSpace(x)).ToList()!;
            var rooms = await _context.Rooms.Find(x => x.FloorId != null && floorIds.Contains(x.FloorId)).ToListAsync(cancellationToken);
            var resources = await _context.ResourceTracker.Find(x =>
                (x.AllocationId != null && incidentIds.Contains(x.AllocationId)) ||
                (x.AllocationId != null && activityIds.Contains(x.AllocationId))).ToListAsync(cancellationToken);
            var targetIds = incidentIds.Concat(activityIds).ToList();
            var comments = await _context.Comments.Find(x => x.ResourceId != null && targetIds.Contains(x.ResourceId)).ToListAsync(cancellationToken);
            var nfirsCandidatesByIncident = incidents
                .Where(incident => !string.IsNullOrWhiteSpace(incident.Id))
                .Select(incident => new IncidentNfirsCandidates(
                    incident.Id!,
                    activities
                        .Where(candidate => candidate.parentId == incident.Id)
                        .OrderBy(candidate => candidate.CreatedAt ?? DateTime.MaxValue)
                        .ThenBy(candidate => candidate.Id)
                        .SelectMany(candidate => candidate.NFIRSIds ?? [])
                        .Where(IsValidObjectId)
                        .ToList()))
                .Where(selection => selection.NfirsIds.Count > 0)
                .ToList();
            var nfirsIds = nfirsCandidatesByIncident
                .SelectMany(selection => selection.NfirsIds)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
            var nfirsObjectIds = nfirsIds
                .Select(id => ObjectId.TryParse(id, out var objectId) ? objectId : (ObjectId?)null)
                .Where(id => id.HasValue)
                .Select(id => id!.Value)
                .ToList();
            var nfirs = nfirsObjectIds.Count == 0
                ? []
                : await _context.NFIRS.Find(new BsonDocument(
                    "series.types._id",
                    new BsonDocument("$in", new BsonArray(nfirsObjectIds.Select(id => new BsonObjectId(id))))))
                    .ToListAsync(cancellationToken);
            var nfirsSeriesByTypeId = nfirs
                .SelectMany(record => record.series ?? [], (record, series) => new { record, series })
                .SelectMany(item => item.series.types ?? [], (item, type) => new
                {
                    TypeId = type.Id,
                    Code = type.code,
                    Name = type.type
                })
                .Where(item => IsValidObjectId(item.TypeId))
                .GroupBy(item => item.TypeId!, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(group => group.Key, group => (group.First().Code, group.First().Name), StringComparer.OrdinalIgnoreCase);
            var selectedNfirsByIncidentId = nfirsCandidatesByIncident
                .ToDictionary(
                    selection => selection.IncidentId,
                    selection => selection.NfirsIds.FirstOrDefault(nfirsSeriesByTypeId.ContainsKey),
                    StringComparer.OrdinalIgnoreCase);
            var trackers = await _context.StatusTracker.Find(x => x.ResourceId != null && targetIds.Contains(x.ResourceId)).ToListAsync(cancellationToken);
            var statusIds = trackers.SelectMany(x => x.RecordStatusIds ?? []).Distinct().ToList();
            var statuses = statusIds.Count == 0
                ? []
                : await _context.RecordStatus.Find(x => x.Id != null && statusIds.Contains(x.Id)).ToListAsync(cancellationToken);

            return incidents.Select(incident => BuildIncidentCatalogItem(
                incident, activities, buildings, tenants, floors, rooms, resources, comments, nfirs, trackers, statuses,
                incident.Id is not null && selectedNfirsByIncidentId.TryGetValue(incident.Id, out var selectedNfirsId)
                    ? selectedNfirsId
                    : null,
                nfirsSeriesByTypeId,
                reporterUsernames,
                activityCallerDetails)).ToList();
        }

        private static bool IsValidObjectId(string? value) =>
            !string.IsNullOrWhiteSpace(value) && ObjectId.TryParse(value, out _);

        private sealed record IncidentNfirsCandidates(string IncidentId, IReadOnlyList<string> NfirsIds);

        private async Task<AreaStatus> GetOrCreateAreaStatusAsync(
            IClientSessionHandle session,
            string label,
            DateTime now,
            CancellationToken cancellationToken)
        {
            var areaStatus = await _context.AreaStatus
                .Find(session, x => x.Label == label)
                .FirstOrDefaultAsync(cancellationToken);
            if (areaStatus is not null)
                return areaStatus;

            areaStatus = new AreaStatus
            {
                Id = ObjectId.GenerateNewId().ToString(),
                Label = label,
                Category = "Activity",
                IsTerminal = string.Equals(label, "Closed", StringComparison.OrdinalIgnoreCase),
                IsActive = true,
                CreatedAt = now,
                UpdatedAt = now
            };
            await _context.AreaStatus.InsertOneAsync(session, areaStatus, cancellationToken: cancellationToken);
            return areaStatus;
        }

        private static bool IsOpenIncident(Incidents incident) =>
            !string.Equals(incident.Status, "completed", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(incident.Status, "cancelled", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(incident.Status, "closed", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(incident.Status, "resolved", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(incident.Status, "archived", StringComparison.OrdinalIgnoreCase);

        /// <inheritdoc />
        public async Task<PagedResult<IncidentCatalogItemDto>> GetIncidentCatalogAsync(
            IncidentSearchFilter filter,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(filter);
            var page = Math.Max(1, filter.Page);
            var pageSize = Math.Clamp(filter.PageSize, 25, 100);
            var incidentFilter = await BuildIncidentFilterAsync(filter, cancellationToken);
            var sort = (filter.SortBy?.ToLowerInvariant(), filter.SortDescending) switch
            {
                ("incident.id", true) or ("incident", true) => Builders<Incidents>.Sort.Descending(x => x.Id),
                ("incident.id", false) or ("incident", false) => Builders<Incidents>.Sort.Ascending(x => x.Id),
                ("status", true) => Builders<Incidents>.Sort.Descending(x => x.Status).Descending(x => x.Id),
                ("status", false) => Builders<Incidents>.Sort.Ascending(x => x.Status).Ascending(x => x.Id),
                ("detectedat", false) => Builders<Incidents>.Sort.Ascending(x => x.DetectedAt).Ascending(x => x.Id),
                _ => Builders<Incidents>.Sort.Descending(x => x.DetectedAt).Descending(x => x.Id)
            };

            var countTask = _context.Incidents.CountDocumentsAsync(incidentFilter, cancellationToken: cancellationToken);
            var incidentTask = _context.Incidents.Find(incidentFilter)
                .Sort(sort)
                .Skip((page - 1) * pageSize)
                .Limit(pageSize)
                .ToListAsync(cancellationToken);
            await Task.WhenAll(countTask, incidentTask);

            var incidents = await incidentTask;
            var catalog = await LoadIncidentCatalogItemsAsync(incidents, cancellationToken);
            _logger.LogDebug("Loaded incident page {Page} with {ItemCount} records of {TotalCount} matches", page, catalog.Count, countTask.Result);

            return new PagedResult<IncidentCatalogItemDto>
            {
                TotalCount = countTask.Result,
                Page = page,
                PageSize = pageSize,
                Items = catalog
            };
        }

        public async Task<IncidentIntakeResultDto> CreateIncidentWorkflowAsync(
            CreateIncidentIntakeRequest request,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.PrimaryBuildingId))
                throw new ArgumentException("PrimaryBuildingId is required for incident intake.", nameof(request));

            using var session = await _client.StartSessionAsync(cancellationToken: cancellationToken);
            session.StartTransaction();
            try
            {
                var now = DateTime.UtcNow;
                var incident = new Incidents
                {
                    Id = ObjectId.GenerateNewId().ToString(),
                    Status = string.IsNullOrWhiteSpace(request.Status) ? "New" : request.Status,
                    StatusFlag = "open",
                    DetectedAt = now,
                    ReportedBy = request.ReportedByAccountId,
                    BuildingIds = [request.PrimaryBuildingId],
                    CreatedAt = now,
                    UpdatedAt = now
                };
                await _context.Incidents.InsertOneAsync(session, incident, cancellationToken: cancellationToken);

                var activity = new Activites
                {
                    Id = ObjectId.GenerateNewId().ToString(),
                    parentId = incident.Id,
                    NFIRSIds = request.NfirsIds.ToArray(),
                    reportedBy = request.ReportedByAccountId,
                    status = incident.Status,
                    statusFlag = "open",
                    detectedAt = now,
                    CreatedAt = now,
                    UpdatedAt = now
                };
                await _context.Activites.InsertOneAsync(session, activity, cancellationToken: cancellationToken);
                await _context.StatusTracker.InsertOneAsync(session, new StatusTracker
                {
                    Id = ObjectId.GenerateNewId().ToString(),
                    ResourceId = incident.Id,
                    RecordStatusIds = [incident.Status!],
                    CreatedAt = now,
                    UpdatedAt = now
                }, cancellationToken: cancellationToken);

                if (!string.IsNullOrWhiteSpace(request.InitialComment))
                {
                    await _context.Comments.InsertOneAsync(session, new Comments
                    {
                        Id = ObjectId.GenerateNewId().ToString(),
                        ResourceId = incident.Id,
                        UserId = request.ReportedByAccountId,
                        Content = [new CommentContent { Type = "paragraph", Content = [new CommentText { Type = "text", Text = request.InitialComment }] }],
                        CreatedAt = now,
                        UpdatedAt = now
                    }, cancellationToken: cancellationToken);
                }

                foreach (var resourceId in request.ResourceIds.Distinct(StringComparer.OrdinalIgnoreCase))
                {
                    await _context.ResourceTracker.UpdateOneAsync(session, x => x.Id == resourceId,
                        Builders<ResourceTracker>.Update.Set(x => x.AllocationId, incident.Id).Set(x => x.Status, "Allocated").Set(x => x.UpdatedAt, now), cancellationToken: cancellationToken);
                }

                await session.CommitTransactionAsync(cancellationToken);
                return new IncidentIntakeResultDto { Incident = incident, Activity = activity, CreatedNewIncident = true };
            }
            catch
            {
                await session.AbortTransactionAsync(cancellationToken);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<IncidentCatalogItemDto?> GetIncidentByIdAsync(string incidentId, CancellationToken cancellationToken = default)
        {
            var incident = await _context.Incidents.Find(i => i.Id == incidentId).FirstOrDefaultAsync(cancellationToken);
            if (incident is null) return null;
            return (await LoadIncidentCatalogItemsAsync([incident], cancellationToken, resolveReporterUsernames: true)).Single();
        }

        /// <inheritdoc />
        public async Task<PagedResult<BuildingCatalogItemDto>> GetBuildingCatalogAsync(
            BuildingSearchFilter filter,
            CancellationToken cancellationToken = default)
        {
            var buildings = await _context.GetBuildingsRecordsAsync(cancellationToken);
            var floors = await _context.Floors.Find(Builders<Floors>.Filter.Empty).ToListAsync(cancellationToken);
            var rooms = await _context.Rooms.Find(Builders<Rooms>.Filter.Empty).ToListAsync(cancellationToken);
            var incidents = await _context.Incidents.Find(Builders<Incidents>.Filter.Empty).ToListAsync(cancellationToken);
            var activities = await _context.Activites.Find(Builders<Activites>.Filter.Empty).ToListAsync(cancellationToken);
            var resources = await _context.ResourceTracker.Find(Builders<ResourceTracker>.Filter.Empty).ToListAsync(cancellationToken);

            var catalog = buildings.Select(b =>
            {
                var bFloors = floors.Where(f => f.BuildingId == b.Id).ToList();
                var floorIds = bFloors.Select(f => f.Id).Where(id => id != null).ToHashSet();
                var bRooms = rooms.Where(r => r.FloorId != null && floorIds.Contains(r.FloorId)).ToList();
                var bIncidents = incidents.Where(i => i.BuildingIds != null && b.Id != null && i.BuildingIds.Contains(b.Id)).ToList();
                var incidentIds = bIncidents.Select(i => i.Id).Where(id => id != null).ToHashSet();
                var bActivities = activities.Where(a => a.parentId != null && incidentIds.Contains(a.parentId)).ToList();

                return new BuildingCatalogItemDto
                {
                    Building = b,
                    Floors = bFloors,
                    Rooms = bRooms,
                    ActiveIncidents = bIncidents.Where(i => !string.Equals(i.Status, "completed", StringComparison.OrdinalIgnoreCase)).ToList(),
                    Activities = bActivities,
                    AssignedResources = resources
                };
            });

            if (filter.IsActive.HasValue)
            {
                catalog = catalog.Where(c => c.Building.IsActive == filter.IsActive.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter.Location))
            {
                catalog = catalog.Where(c =>
                    (c.Building.Address?.Contains(filter.Location, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (c.Building.City?.Contains(filter.Location, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (c.Building.Zip?.Contains(filter.Location, StringComparison.OrdinalIgnoreCase) ?? false));
            }

            if (!string.IsNullOrWhiteSpace(filter.IncidentId))
            {
                catalog = catalog.Where(c => c.ActiveIncidents.Any(i => i.Id == filter.IncidentId));
            }

            if (!string.IsNullOrWhiteSpace(filter.Keyword))
            {
                var kw = filter.Keyword.Trim();
                catalog = catalog.Where(c =>
                    (c.Building.Address?.Contains(kw, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (c.Building.Address?.Contains(kw, StringComparison.OrdinalIgnoreCase) ?? false));
            }

            var list = catalog.ToList();
            var page = Math.Max(1, filter.Page);
            var pageSize = Math.Max(1, filter.PageSize);

            return new PagedResult<BuildingCatalogItemDto>
            {
                TotalCount = list.Count,
                Page = page,
                PageSize = pageSize,
                Items = list.Skip((page - 1) * pageSize).Take(pageSize).ToList()
            };
        }

        /// <inheritdoc />
        public async Task<PagedResult<ResourceCatalogItemDto>> GetResourceCatalogAsync(
            ResourceSearchFilter filter,
            CancellationToken cancellationToken = default)
        {
            var resources = await _context.ResourceTracker.Find(Builders<ResourceTracker>.Filter.Empty).ToListAsync(cancellationToken);
            var agencyResources = await _context.AgenciesResources.Find(Builders<AgenciesResources>.Filter.Empty).ToListAsync(cancellationToken);
            var agencies = await _context.Agencies.Find(Builders<Agencies>.Filter.Empty).ToListAsync(cancellationToken);
            var trackers = await _context.StatusTracker.Find(Builders<StatusTracker>.Filter.Empty).ToListAsync(cancellationToken);

            var catalog = resources.Select(r => new ResourceCatalogItemDto
            {
                Resource = r,
                AgencyResource = agencyResources.FirstOrDefault(ar => ar.Id == r.Id),
                Agency = agencies.FirstOrDefault(),
                StatusTrackers = trackers
            });

            if (!string.IsNullOrWhiteSpace(filter.Keyword))
            {
                var kw = filter.Keyword.Trim();
                catalog = catalog.Where(c => c.Resource.Id?.Contains(kw, StringComparison.OrdinalIgnoreCase) ?? false);
            }

            var list = catalog.ToList();
            var page = Math.Max(1, filter.Page);
            var pageSize = Math.Max(1, filter.PageSize);

            return new PagedResult<ResourceCatalogItemDto>
            {
                TotalCount = list.Count,
                Page = page,
                PageSize = pageSize,
                Items = list.Skip((page - 1) * pageSize).Take(pageSize).ToList()
            };
        }

        /// <inheritdoc />
        public async Task<IncidentIntakeResultDto> SubmitIncidentIntakeAsync(
            CreateIncidentIntakeRequest request,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.PrimaryBuildingId))
            {
                throw new ArgumentException("PrimaryBuildingId is required for incident intake.", nameof(request));
            }

            var now = DateTime.UtcNow;

            // Check if the building already has an active incident with non-completed activities
            var buildingIncidents = await _context.Incidents
                .Find(i => i.BuildingIds != null && i.BuildingIds.Contains(request.PrimaryBuildingId))
                .ToListAsync(cancellationToken);

            var activeIncident = buildingIncidents.FirstOrDefault(i =>
                !string.Equals(i.Status, "completed", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(i.Status, "cancelled", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(i.Status, "archived", StringComparison.OrdinalIgnoreCase));

            bool createdNewIncident = false;
            if (activeIncident is null)
            {
                activeIncident = new Incidents
                {
                    Id = ObjectId.GenerateNewId().ToString(),
                    Status = request.Status,
                    StatusFlag = "active",
                    DetectedAt = now,
                    ReportedBy = request.ReportedByAccountId,
                    BuildingIds = new List<string> { request.PrimaryBuildingId }
                };

                await _context.Incidents.InsertOneAsync(activeIncident, cancellationToken: cancellationToken);
                createdNewIncident = true;
            }

            // Create parent or child activity copying initial incident details as defaults
            var activity = new Activites
            {
                Id = ObjectId.GenerateNewId().ToString(),
                parentId = activeIncident.Id,
                NFIRSIds = request.NfirsIds.Count > 0 ? request.NfirsIds.ToArray() : Array.Empty<string>(),
                reportedBy = string.IsNullOrWhiteSpace(request.ReportedByAccountId)
                    ? activeIncident.ReportedBy
                    : request.ReportedByAccountId,
                status = string.IsNullOrWhiteSpace(request.Status) ? activeIncident.Status : request.Status
            };

            await _context.Activites.InsertOneAsync(activity, cancellationToken: cancellationToken);

            return new IncidentIntakeResultDto
            {
                Incident = activeIncident,
                Activity = activity,
                CreatedNewIncident = createdNewIncident
            };
        }

        /// <inheritdoc />
        public async Task<Activites> CreateActivityAsync(CreateActivityRequest request, CancellationToken cancellationToken = default)
        {
            var parentIncident = await _context.Incidents
                .Find(i => i.Id == request.IncidentId)
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new KeyNotFoundException($"Incident '{request.IncidentId}' not found.");

            var activity = new Activites
            {
                Id = ObjectId.GenerateNewId().ToString(),
                parentId = request.ParentActivityId ?? parentIncident.Id,
                NFIRSIds = request.NfirsIds?.ToArray() ?? Array.Empty<string>(),
                reportedBy = string.IsNullOrWhiteSpace(request.ReportedByAccountId)
                    ? parentIncident.ReportedBy
                    : request.ReportedByAccountId,
                status = string.IsNullOrWhiteSpace(request.Status) ? parentIncident.Status : request.Status
            };

            await _context.Activites.InsertOneAsync(activity, cancellationToken: cancellationToken);
            return activity;
        }

        /// <inheritdoc />
        public async Task<bool> AssignResourceAsync(ResourceAssignmentRequest request, CancellationToken cancellationToken = default)
        {
            var resource = await _context.ResourceTracker
                .Find(r => r.Id == request.ResourceId)
                .FirstOrDefaultAsync(cancellationToken);

            return resource is not null;
        }

        /// <inheritdoc />
        public async Task<bool> UnassignResourceAsync(ResourceAssignmentRequest request, CancellationToken cancellationToken = default)
        {
            var resource = await _context.ResourceTracker
                .Find(r => r.Id == request.ResourceId)
                .FirstOrDefaultAsync(cancellationToken);

            return resource is not null;
        }

        /// <inheritdoc />
        public async Task<RecordStatus> UpdateStatusAsync(UpdateStatusRequest request, CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;

            var incidentUpdate = Builders<Incidents>.Update
                .Set(i => i.Status, request.NewStatus)
                .Set(i => i.StatusFlag, request.NewStatus);
            await _context.Incidents.UpdateOneAsync(i => i.Id == request.TargetId, incidentUpdate, cancellationToken: cancellationToken);

            var activityUpdate = Builders<Activites>.Update
                .Set(a => a.status, request.NewStatus);
            await _context.Activites.UpdateOneAsync(a => a.Id == request.TargetId, activityUpdate, cancellationToken: cancellationToken);

            var statusEntry = new RecordStatus
            {
                Id = ObjectId.GenerateNewId().ToString(),
                Label = request.NewStatus,
                IsActive = !string.Equals(request.NewStatus, "archived", StringComparison.OrdinalIgnoreCase),
                CreatedAt = now,
                UpdatedAt = now
            };

            await _context.RecordStatus.InsertOneAsync(statusEntry, cancellationToken: cancellationToken);
            return statusEntry;
        }

        /// <inheritdoc />
        public async Task<List<RecordStatus>> GetAllStatusesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.RecordStatus.Find(Builders<RecordStatus>.Filter.Empty).ToListAsync(cancellationToken);
        }

        /// <inheritdoc />
        public async Task<Comments> CreateCommentAsync(CreateCommentRequest request, CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;
            var comment = new Comments
            {
                Id = ObjectId.GenerateNewId().ToString(),
                CreatedAt = now,
                UpdatedAt = now
            };

            await _context.Comments.InsertOneAsync(comment, cancellationToken: cancellationToken);
            return comment;
        }

        /// <inheritdoc />
        public async Task<Comments?> UpdateCommentAsync(UpdateCommentRequest request, CancellationToken cancellationToken = default)
        {
            var update = Builders<Comments>.Update.Set(c => c.UpdatedAt, DateTime.UtcNow);
            await _context.Comments.UpdateOneAsync(c => c.Id == request.CommentId, update, cancellationToken: cancellationToken);
            return await _context.Comments.Find(c => c.Id == request.CommentId).FirstOrDefaultAsync(cancellationToken);
        }

        /// <inheritdoc />
        public async Task<bool> DeleteCommentAsync(string commentId, CancellationToken cancellationToken = default)
        {
            var result = await _context.Comments.DeleteOneAsync(c => c.Id == commentId, cancellationToken);
            return result.DeletedCount > 0;
        }

        /// <inheritdoc />
        public async Task<List<Comments>> GetCommentsByTargetAsync(string targetId, CancellationToken cancellationToken = default)
        {
            return await _context.Comments.Find(c => c.ResourceId == targetId).ToListAsync(cancellationToken);
        }

        public async Task<PagedResult<Incidents>> GetPagedIncidentsAsync(IncidentSearchFilter filter, CancellationToken cancellationToken = default)
        {
            var result = await GetIncidentCatalogAsync(filter, cancellationToken);
            return new PagedResult<Incidents>
            {
                Items = result.Items.Select(x => x.Incident).ToList(),
                TotalCount = result.TotalCount,
                Page = result.Page,
                PageSize = result.PageSize
            };
        }

        public async Task<List<Incidents>> SearchIncidentsAsync(IncidentSearchFilter filter, CancellationToken cancellationToken = default)
        {
            filter.Page = 1;
            filter.PageSize = int.MaxValue;
            var result = await GetPagedIncidentsAsync(filter, cancellationToken);
            return result.Items;
        }

        public async Task<Incidents> CreateIncidentAsync(Incidents incident, CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;
            incident.Id ??= ObjectId.GenerateNewId().ToString();
            incident.CreatedAt ??= now;
            incident.UpdatedAt = now;
            incident.Status ??= "New";
            incident.StatusFlag ??= "open";
            await _context.Incidents.InsertOneAsync(incident, cancellationToken: cancellationToken);
            return incident;
        }

        public async Task UpdateIncidentAsync(Incidents incident, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(incident.Id)) throw new ArgumentException("Incident id is required.", nameof(incident));
            incident.UpdatedAt = DateTime.UtcNow;
            var result = await _context.Incidents.ReplaceOneAsync(i => i.Id == incident.Id, incident, cancellationToken: cancellationToken);
            if (result.MatchedCount == 0) throw new KeyNotFoundException($"Incident '{incident.Id}' was not found.");
        }

        public async Task CloseIncidentAsync(string incidentId, string userId, CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;
            var update = Builders<Incidents>.Update
                .Set(x => x.Status, "Closed")
                .Set(x => x.StatusFlag, "closed")
                .Set(x => x.ResolvedAt, now)
                .Set(x => x.UpdatedAt, now);
            var result = await _context.Incidents.UpdateOneAsync(x => x.Id == incidentId, update, cancellationToken: cancellationToken);
            if (result.MatchedCount == 0) throw new KeyNotFoundException($"Incident '{incidentId}' was not found.");
            await _context.Activites.UpdateManyAsync(x => x.parentId == incidentId,
                Builders<Activites>.Update.Set(x => x.status, "Closed").Set(x => x.resolvedAt, now), cancellationToken: cancellationToken);
            await CreateStatusHistoryAsync(new StatusTracker { Id = ObjectId.GenerateNewId().ToString(), RecordStatusIds = ["Closed"], CreatedAt = now, UpdatedAt = now }, cancellationToken);
        }

        public async Task ReopenIncidentAsync(string incidentId, string userId, CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;
            var result = await _context.Incidents.UpdateOneAsync(x => x.Id == incidentId,
                Builders<Incidents>.Update.Set(x => x.Status, "Open").Set(x => x.StatusFlag, "open").Set(x => x.ResolvedAt, null).Set(x => x.UpdatedAt, now), cancellationToken: cancellationToken);
            if (result.MatchedCount == 0) throw new KeyNotFoundException($"Incident '{incidentId}' was not found.");
            await CreateActivityAsync(new CreateActivityRequest { IncidentId = incidentId, ReportedByAccountId = userId, Status = "Open" }, cancellationToken);
            await CreateStatusHistoryAsync(new StatusTracker { Id = ObjectId.GenerateNewId().ToString(), RecordStatusIds = ["Open"], CreatedAt = now, UpdatedAt = now }, cancellationToken);
        }

        public Task<List<Activites>> GetActivitiesAsync(string incidentId, CancellationToken cancellationToken = default) =>
            _context.Activites.Find(x => x.parentId == incidentId).ToListAsync(cancellationToken);

        public async Task UpdateActivityAsync(Activites activity, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(activity.Id)) throw new ArgumentException("Activity id is required.", nameof(activity));
            activity.UpdatedAt = DateTime.UtcNow;
            await _context.Activites.ReplaceOneAsync(x => x.Id == activity.Id, activity, cancellationToken: cancellationToken);
        }

        public Task<List<RecordStatus>> GetStatusesAsync(CancellationToken cancellationToken = default) => GetAllStatusesAsync(cancellationToken);

        public async Task<RecordStatus> CreateStatusAsync(RecordStatus status, CancellationToken cancellationToken = default)
        {
            status.Id ??= ObjectId.GenerateNewId().ToString();
            status.CreatedAt ??= DateTime.UtcNow;
            status.UpdatedAt = DateTime.UtcNow;
            await _context.RecordStatus.InsertOneAsync(status, cancellationToken: cancellationToken);
            return status;
        }

        public async Task UpdateStatusAsync(RecordStatus status, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(status.Id)) throw new ArgumentException("Status id is required.", nameof(status));
            status.UpdatedAt = DateTime.UtcNow;
            await _context.RecordStatus.ReplaceOneAsync(x => x.Id == status.Id, status, cancellationToken: cancellationToken);
        }

        public Task<List<StatusTracker>> GetStatusHistoryAsync(string incidentId, CancellationToken cancellationToken = default) =>
            _context.StatusTracker.Find(x => x.ResourceId == incidentId || (x.AreaStatusIds != null && x.AreaStatusIds.Contains(incidentId))).ToListAsync(cancellationToken);

        public Task CreateStatusHistoryAsync(StatusTracker statusHistory, CancellationToken cancellationToken = default) =>
            _context.StatusTracker.InsertOneAsync(statusHistory, cancellationToken: cancellationToken);

        public async Task<List<AgenciesResources>> GetAvailableResourcesAsync(string? search = null, CancellationToken cancellationToken = default)
        {
            var resources = await _context.AgenciesResources.Find(Builders<AgenciesResources>.Filter.Empty).ToListAsync(cancellationToken);
            if (string.IsNullOrWhiteSpace(search)) return resources;
            return resources.Where(x => x.Id?.Contains(search, StringComparison.OrdinalIgnoreCase) == true ||
                x.FieldResources?.Any(r => r.ResourceId?.Contains(search, StringComparison.OrdinalIgnoreCase) == true || r.Type?.Contains(search, StringComparison.OrdinalIgnoreCase) == true) == true ||
                x.InventoryItems?.Any(i => i.Name?.Contains(search, StringComparison.OrdinalIgnoreCase) == true) == true).ToList();
        }

        public async Task<IReadOnlyList<LiveSceneBuildingOptionDto>> GetLiveSceneBuildingsAsync(
            string? search = null,
            CancellationToken cancellationToken = default)
        {
            var filter = Builders<Buildings>.Filter.Eq(x => x.IsActive, true);
            if (!string.IsNullOrWhiteSpace(search))
            {
                var pattern = new BsonRegularExpression(Regex.Escape(search.Trim()), "i");
                filter &= Builders<Buildings>.Filter.Or(
                    Builders<Buildings>.Filter.Regex(x => x.Id, pattern),
                    Builders<Buildings>.Filter.Regex(x => x.Address, pattern),
                    Builders<Buildings>.Filter.Regex(x => x.City, pattern),
                    Builders<Buildings>.Filter.Regex(x => x.Street, pattern));
            }

            var buildings = await _context.Buildings.Find(filter)
                .SortBy(x => x.Address)
                .Limit(100)
                .ToListAsync(cancellationToken);
            return buildings.Select(x => new LiveSceneBuildingOptionDto
            {
                Id = x.Id ?? string.Empty,
                DisplayName = string.Join(", ", new[] { x.Address, x.City, x.State }.Where(value => !string.IsNullOrWhiteSpace(value))),
                Address = x.Address
            }).ToList();
        }

        public async Task<LiveSceneSummaryDto> GetLiveSceneSummaryAsync(
            LiveSceneFilterDto filter,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(filter);
            if (string.IsNullOrWhiteSpace(filter.BuildingId) && string.IsNullOrWhiteSpace(filter.IncidentId))
                return new LiveSceneSummaryDto { LastUpdatedUtc = DateTime.UtcNow };

            var buildingId = filter.BuildingId;
            Incidents? selectedIncident = null;
            List<Incidents> incidents;

            if (!string.IsNullOrWhiteSpace(filter.IncidentId))
            {
                selectedIncident = await _context.Incidents.Find(x => x.Id == filter.IncidentId)
                    .FirstOrDefaultAsync(cancellationToken)
                    ?? throw new KeyNotFoundException("The selected incident was not found.");

                var incidentBuildingId = selectedIncident.BuildingIds?.FirstOrDefault();
                if (string.IsNullOrWhiteSpace(buildingId))
                    buildingId = incidentBuildingId;
                if (!string.IsNullOrWhiteSpace(buildingId) &&
                    (selectedIncident.BuildingIds?.Contains(buildingId, StringComparer.OrdinalIgnoreCase) != true))
                    throw new InvalidOperationException("The selected incident does not belong to the selected building.");

                incidents = [selectedIncident];
            }
            else
            {
                var closedStatuses = new[] { "closed", "resolved", "completed", "cancelled", "archived" };
                incidents = await _context.Incidents.Find(
                    Builders<Incidents>.Filter.AnyIn(x => x.BuildingIds, [buildingId!]) &
                    Builders<Incidents>.Filter.Nin(x => x.Status, closedStatuses))
                    .Project<Incidents>(Builders<Incidents>.Projection.Exclude(x => x.ReportedBy))
                    .ToListAsync(cancellationToken);
            }

            if (string.IsNullOrWhiteSpace(buildingId))
                return new LiveSceneSummaryDto { RelevantIncidents = incidents, SelectedIncident = selectedIncident, LastUpdatedUtc = DateTime.UtcNow };

            var building = await _context.Buildings.Find(x => x.Id == buildingId).FirstOrDefaultAsync(cancellationToken);
            if (building is null)
                throw new KeyNotFoundException("The selected building was not found.");

            var buildingTypeIds = building.BuildingTypeIds
                .Where(id => MongoDB.Bson.ObjectId.TryParse(id, out _))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
            var buildingTypes = buildingTypeIds.Count == 0
                ? []
                : await _context.BuildingTypes.Find(Builders<BuildingTypes>.Filter.In(x => x.Id, buildingTypeIds)).ToListAsync(cancellationToken);
            var buildingTypesById = buildingTypes
                .Where(x => !string.IsNullOrWhiteSpace(x.Id))
                .ToDictionary(x => x.Id!, StringComparer.OrdinalIgnoreCase);

            var floorFilter = Builders<Floors>.Filter.Eq(x => x.BuildingId, buildingId);
            if (!string.IsNullOrWhiteSpace(filter.FloorId))
                floorFilter &= Builders<Floors>.Filter.Eq(x => x.Id, filter.FloorId);
            var floors = await _context.Floors.Find(floorFilter).SortBy(x => x.FloorNumber).ToListAsync(cancellationToken);
            if (!string.IsNullOrWhiteSpace(filter.FloorId) && floors.Count == 0)
                throw new InvalidOperationException("The selected floor does not belong to the selected building.");

            var floorIds = floors.Where(x => !string.IsNullOrWhiteSpace(x.Id)).Select(x => x.Id!).ToList();
            var roomFilter = Builders<Rooms>.Filter.Eq(x => x.BuildingId, buildingId);
            if (floorIds.Count > 0)
                roomFilter &= Builders<Rooms>.Filter.In(x => x.FloorId, floorIds);
            if (!string.IsNullOrWhiteSpace(filter.RoomId))
                roomFilter &= Builders<Rooms>.Filter.Eq(x => x.Id, filter.RoomId);
            var rooms = await _context.Rooms.Find(roomFilter).ToListAsync(cancellationToken);
            if (!string.IsNullOrWhiteSpace(filter.RoomId) && rooms.Count == 0)
                throw new InvalidOperationException("The selected room does not belong to the selected floor and building.");

            var incidentIds = incidents.Where(x => !string.IsNullOrWhiteSpace(x.Id)).Select(x => x.Id!).ToList();
            var activityFilter = incidentIds.Count == 0
                ? Builders<Activites>.Filter.Empty & Builders<Activites>.Filter.Eq(x => x.Id, "__none__")
                : Builders<Activites>.Filter.In(x => x.parentId, incidentIds);
            if (!string.IsNullOrWhiteSpace(filter.FloorId))
                activityFilter &= Builders<Activites>.Filter.Eq(x => x.floorId, filter.FloorId);
            if (!string.IsNullOrWhiteSpace(filter.RoomId))
                activityFilter &= Builders<Activites>.Filter.Eq(x => x.roomId, filter.RoomId);

            var activities = await _context.Activites.Find(activityFilter)
                .SortByDescending(x => x.UpdatedAt)
                .Limit(Math.Clamp(filter.PageSize, 1, 500))
                .ToListAsync(cancellationToken);

            var activityIds = activities.Where(x => !string.IsNullOrWhiteSpace(x.Id)).Select(x => x.Id!).ToList();
            var comments = activityIds.Count == 0
                ? []
                : await _context.Comments.Find(Builders<Comments>.Filter.In(x => x.ResourceId, activityIds))
                    .Project(x => x.ResourceId)
                    .ToListAsync(cancellationToken);
            var commentCounts = comments.Where(x => !string.IsNullOrWhiteSpace(x))
                .GroupBy(x => x!, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(x => x.Key, x => x.Count(), StringComparer.OrdinalIgnoreCase);

            var tenantFilter = Builders<Tenants>.Filter.Eq(x => x.BuildingId, buildingId);
            if (!string.IsNullOrWhiteSpace(filter.FloorId))
                tenantFilter &= Builders<Tenants>.Filter.Eq(x => x.FloorId, filter.FloorId);
            if (!string.IsNullOrWhiteSpace(filter.RoomId))
                tenantFilter &= Builders<Tenants>.Filter.Eq(x => x.RoomId, filter.RoomId);
            var tenants = await _context.Tenants.Find(tenantFilter).ToListAsync(cancellationToken);
            var floorById = floors.Where(x => !string.IsNullOrWhiteSpace(x.Id))
                .ToDictionary(x => x.Id!, StringComparer.OrdinalIgnoreCase);
            var roomById = rooms.Where(x => !string.IsNullOrWhiteSpace(x.Id))
                .ToDictionary(x => x.Id!, StringComparer.OrdinalIgnoreCase);
            var tenantByRoom = tenants.Where(x => !string.IsNullOrWhiteSpace(x.RoomId))
                .GroupBy(x => x.RoomId!, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(x => x.Key, x => x.First(), StringComparer.OrdinalIgnoreCase);

            var trackerResourceIds = activityIds.Concat(incidentIds).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            var trackers = trackerResourceIds.Count == 0
                ? []
                : await _context.StatusTracker.Find(Builders<StatusTracker>.Filter.In(x => x.ResourceId, trackerResourceIds)).ToListAsync(cancellationToken);
            var areaStatusIds = trackers.SelectMany(x => x.AreaStatusIds ?? []).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            var areaStatuses = areaStatusIds.Count == 0
                ? []
                : await _context.AreaStatus.Find(Builders<AreaStatus>.Filter.In(x => x.Id, areaStatusIds)).ToListAsync(cancellationToken);
            var areaById = areaStatuses.Where(x => !string.IsNullOrWhiteSpace(x.Id))
                .ToDictionary(x => x.Id!, StringComparer.OrdinalIgnoreCase);
            var trackerByResource = trackers.Where(x => !string.IsNullOrWhiteSpace(x.ResourceId))
                .GroupBy(x => x.ResourceId!, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(x => x.Key, x => x.First(), StringComparer.OrdinalIgnoreCase);

            var nfirs = await _context.NFIRS.Find(Builders<NFIRS>.Filter.Empty).ToListAsync(cancellationToken);
            var nfirsByType = nfirs.SelectMany(x => x.series ?? [])
                .SelectMany(series => (series.types ?? []).Select(type => new
                {
                    Id = type.Id,
                    Code = type.code,
                    Description = type.typeDetails?.description ?? type.type,
                    Series = series.seriesName
                }))
                .Where(x => !string.IsNullOrWhiteSpace(x.Id))
                .ToDictionary(x => x.Id!, x => x, StringComparer.OrdinalIgnoreCase);

            var activityDtos = activities.Select(activity =>
            {
                var nfirsDetails = (activity.NFIRSIds ?? [])
                    .Where(nfirsByType.ContainsKey)
                    .Select(id => nfirsByType[id])
                    .ToList();
                var areaStatus = trackerByResource.TryGetValue(activity.Id ?? string.Empty, out var tracker)
                    ? (tracker.AreaStatusIds ?? []).FirstOrDefault(id => areaById.ContainsKey(id))
                    : null;
                var areaLabel = areaStatus is not null && areaById.TryGetValue(areaStatus, out var area) ? area.Label : null;
                var description = string.Join(", ", nfirsDetails.Select(x => x.Description).Where(x => !string.IsNullOrWhiteSpace(x)));
                var activityType = ResolveLiveSceneActivityType(string.Join(" ", nfirsDetails.Select(x => $"{x.Series} {x.Description}")));
                return new LiveSceneActivityDto
                {
                    Id = activity.Id ?? string.Empty,
                    IncidentId = activity.parentId,
                    BuildingId = buildingId,
                    FloorId = activity.floorId,
                    RoomId = activity.roomId,
                    ActivityType = activityType,
                    NfirsCodes = nfirsDetails.Select(x => x.Code).Where(x => !string.IsNullOrWhiteSpace(x)).Cast<string>().ToList(),
                    NfirsDescription = string.IsNullOrWhiteSpace(description) ? null : description,
                    AlarmLevel = activity.alarm_level,
                    Status = activity.status,
                    Description = string.IsNullOrWhiteSpace(description) ? activity.dispatch_id : description,
                    CreatedAt = activity.CreatedAt ?? activity.detectedAt,
                    UpdatedAt = activity.UpdatedAt,
                    TenantName = activity.roomId is not null && tenantByRoom.TryGetValue(activity.roomId, out var tenant) ? tenant.Name : null,
                    CommentCount = activity.Id is not null && commentCounts.TryGetValue(activity.Id, out var count) ? count : 0,
                    AreaStatus = areaLabel,
                    Severity = ResolveSeverity(activity.alarm_level, areaLabel)
                };
            }).ToList();

            var activeActivitiesByRoom = activityDtos
                .Where(x => !string.IsNullOrWhiteSpace(x.RoomId) && !IsTerminalLiveSceneStatus(x.Status))
                .GroupBy(x => x.RoomId!, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(x => x.Key, x => x.ToList(), StringComparer.OrdinalIgnoreCase);
            var activeActivitiesByFloor = activityDtos
                .Where(x => !string.IsNullOrWhiteSpace(x.FloorId) && !IsTerminalLiveSceneStatus(x.Status))
                .GroupBy(x => x.FloorId!, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(x => x.Key, x => x.ToList(), StringComparer.OrdinalIgnoreCase);
            var roomDtos = rooms.Select(room =>
            {
                activeActivitiesByRoom.TryGetValue(room.Id ?? string.Empty, out var roomActivities);
                roomActivities ??= [];
                var dominant = roomActivities.OrderByDescending(x => SeverityRank(x.Severity)).ThenByDescending(x => x.UpdatedAt).FirstOrDefault();
                tenantByRoom.TryGetValue(room.Id ?? string.Empty, out var tenant);
                return new LiveSceneRoomDto
                {
                    Id = room.Id ?? string.Empty,
                    BuildingId = room.BuildingId,
                    FloorId = room.FloorId,
                    Name = room.Name,
                    Description = room.Description,
                    TenantName = tenant?.Name,
                    ActiveActivityCount = roomActivities.Count,
                    DominantActivityType = dominant?.ActivityType,
                    Status = dominant?.Status,
                    AreaStatus = dominant?.AreaStatus,
                    AreaSeverity = dominant?.Severity
                };
            }).ToList();

            var tenantDtos = tenants.Select(tenant => new LiveSceneTenantDto
            {
                Id = tenant.Id ?? string.Empty,
                Name = tenant.Name,
                BuildingId = tenant.BuildingId,
                FloorId = tenant.FloorId,
                RoomId = tenant.RoomId,
                FloorNumber = tenant.FloorNumber,
                SuiteNumber = tenant.SuiteNumber,
                Employees = tenant.Employees,
                Phone = tenant.Phone,
                Contact = tenant.Contact,
                ResolvedFloor = tenant.FloorId is not null && floorById.TryGetValue(tenant.FloorId, out var tenantFloor)
                    ? tenantFloor.FloorNumber.ToString()
                    : null,
                ResolvedRoom = tenant.RoomId is not null && roomById.TryGetValue(tenant.RoomId, out var tenantRoom)
                    ? tenantRoom.Name
                    : null
            }).ToList();

            return new LiveSceneSummaryDto
            {
                SelectedBuilding = new LiveSceneBuildingDto
                {
                    Id = building.Id ?? string.Empty,
                    Address = building.Address,
                    City = building.City,
                    Street = building.Street,
                    State = building.State,
                    Zip = building.Zip,
                    Height = building.Height,
                    Owner = building.Owner,
                    Phone = building.Phone,
                    Description = building.Description,
                    SquareFeet = building.SquareFeet,
                    BuildingTypes = building.BuildingTypeIds
                        .Where(buildingTypesById.ContainsKey)
                        .Select(id => buildingTypesById[id].Name)
                        .Where(name => !string.IsNullOrWhiteSpace(name))
                        .Cast<string>()
                        .ToList()
                },
                SelectedIncident = selectedIncident,
                RelevantIncidents = incidents,
                Tenants = tenantDtos,
                Floors = floors.Select(floor => new LiveSceneFloorDto
                {
                    Id = floor.Id ?? string.Empty,
                    BuildingId = floor.BuildingId,
                    FloorNumber = floor.FloorNumber,
                    Name = floor.Name,
                    FloorPlanPath = $"/images/{floor.FloorNumber}_Fl.xml",
                    Status = floor.Id is not null && activeActivitiesByFloor.TryGetValue(floor.Id, out var floorActivities)
                        ? floorActivities.OrderByDescending(x => SeverityRank(x.Severity)).ThenByDescending(x => x.UpdatedAt).FirstOrDefault()?.Status
                        : null
                }).ToList(),
                Rooms = roomDtos,
                Activities = activityDtos,
                CommentCounts = commentCounts,
                IncidentStatuses = incidents.Select(incident => new LiveSceneStatusDto
                {
                    ResourceId = incident.Id,
                    Status = incident.Status,
                    UpdatedAt = incident.UpdatedAt
                }).ToList(),
                AreaStatuses = trackers.SelectMany(tracker => tracker.AreaStatusIds ?? [])
                    .Where(areaById.ContainsKey)
                    .Select(id => new LiveSceneStatusDto { ResourceId = id, AreaStatus = areaById[id].Label, UpdatedAt = areaById[id].UpdatedAt })
                    .ToList(),
                TotalActivityCount = activityDtos.Count,
                LastUpdatedUtc = DateTime.UtcNow
            };
        }

        private static string ResolveLiveSceneActivityType(string text)
        {
            if (text.Contains("fire", StringComparison.OrdinalIgnoreCase)) return "Fire";
            if (text.Contains("medical", StringComparison.OrdinalIgnoreCase) || text.Contains("ems", StringComparison.OrdinalIgnoreCase)) return "Medical";
            if (text.Contains("police", StringComparison.OrdinalIgnoreCase) || text.Contains("law", StringComparison.OrdinalIgnoreCase)) return "Police";
            if (text.Contains("hazard", StringComparison.OrdinalIgnoreCase) || text.Contains("material", StringComparison.OrdinalIgnoreCase)) return "Hazardous Material";
            return "Other";
        }

        private static string ResolveSeverity(int? alarmLevel, string? areaStatus) =>
            !string.IsNullOrWhiteSpace(areaStatus) ? areaStatus! : alarmLevel switch { 1 => "High", 2 => "Moderate", 3 => "Low", _ => "Normal" };

        private static bool IsTerminalLiveSceneStatus(string? status) =>
            string.Equals(status, "closed", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(status, "resolved", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(status, "completed", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(status, "cancelled", StringComparison.OrdinalIgnoreCase);

        private static int SeverityRank(string? severity) => severity?.ToLowerInvariant() switch
        {
            "critical" => 5,
            "high" => 4,
            "moderate" => 3,
            "low" => 2,
            _ => 1
        };

        public async Task ReleaseResourceAsync(string resourceId, CancellationToken cancellationToken = default)
        {
            await _context.ResourceTracker.UpdateManyAsync(x => x.Id == resourceId || x.AllocationId == resourceId,
                Builders<ResourceTracker>.Update.Set(x => x.Status, "Available").Set(x => x.AllocationId, null).Set(x => x.UpdatedAt, DateTime.UtcNow), cancellationToken: cancellationToken);
        }

        public async Task<List<AppAccounts>> SearchUsersAsync(string? search = null, CancellationToken cancellationToken = default)
        {
            var users = await _context.AppAccounts.Find(Builders<AppAccounts>.Filter.Empty).ToListAsync(cancellationToken);
            if (string.IsNullOrWhiteSpace(search)) return users;
            return users.Where(x => $"{x.firstName} {x.lastName}".Contains(search, StringComparison.OrdinalIgnoreCase) ||
                x.username?.Contains(search, StringComparison.OrdinalIgnoreCase) == true || x.email?.Contains(search, StringComparison.OrdinalIgnoreCase) == true).ToList();
        }

        public async Task AssignUserAsync(string incidentId, string userId, string role, CancellationToken cancellationToken = default)
        {
            var result = await _context.Incidents.UpdateOneAsync(x => x.Id == incidentId,
                Builders<Incidents>.Update.Set(x => x.ReportedBy, userId).Set(x => x.UpdatedAt, DateTime.UtcNow), cancellationToken: cancellationToken);
            if (result.MatchedCount == 0) throw new KeyNotFoundException($"Incident '{incidentId}' was not found.");
        }

        public async Task<List<NFIRS>> SearchNFIRSAsync(string? search = null, CancellationToken cancellationToken = default)
        {
            var records = await _context.NFIRS.Find(Builders<NFIRS>.Filter.Empty).ToListAsync(cancellationToken);
            if (string.IsNullOrWhiteSpace(search)) return records;
            return records.Where(x => x.Id?.Contains(search, StringComparison.OrdinalIgnoreCase) == true || x.system?.Contains(search, StringComparison.OrdinalIgnoreCase) == true || x.field?.Contains(search, StringComparison.OrdinalIgnoreCase) == true).ToList();
        }

        public async Task AssignNFIRSAsync(string incidentId, IReadOnlyCollection<string> nfirsIds, CancellationToken cancellationToken = default)
        {
            var activities = await GetActivitiesAsync(incidentId, cancellationToken);
            var activity = activities.FirstOrDefault();
            if (activity is null) return;
            activity.NFIRSIds = nfirsIds.ToArray();
            await UpdateActivityAsync(activity, cancellationToken);
        }

        private static IncidentCatalogItemDto BuildIncidentCatalogItem(
            Incidents incident,
            List<Activites> activities,
            List<Buildings> buildings,
            List<Tenants> tenants,
            List<Floors> floors,
            List<Rooms> rooms,
            List<ResourceTracker> resources,
            List<Comments> comments,
            List<NFIRS> nfirs,
            List<StatusTracker> trackers,
            List<RecordStatus> statuses,
            string? selectedNfirsId,
            IReadOnlyDictionary<string, (string? Code, string? Name)> nfirsSeriesByTypeId,
            IReadOnlyDictionary<string, string> reporterUsernames,
            IReadOnlyDictionary<string, string> activityCallerDetails)
        {
            var incBuildingIds = incident.BuildingIds?.ToHashSet() ?? new HashSet<string>();
            var incBuildings = buildings.Where(b => b.Id != null && incBuildingIds.Contains(b.Id)).ToList();
            var selectedBuildingId = incident.BuildingIds?.FirstOrDefault();
            var incTenants = tenants
                .Where(tenant => tenant.BuildingId != null && string.Equals(tenant.BuildingId, selectedBuildingId, StringComparison.OrdinalIgnoreCase))
                .ToList();
            var incFloors = floors.Where(f => f.BuildingId != null && incBuildingIds.Contains(f.BuildingId)).ToList();
            var incFloorIds = incFloors.Select(f => f.Id).Where(id => id != null).ToHashSet();
            var incRooms = rooms.Where(r => r.FloorId != null && incFloorIds.Contains(r.FloorId)).ToList();
            var incActivities = activities.Where(a => a.parentId == incident.Id).ToList();
            var targetIds = incActivities.Select(a => a.Id).Append(incident.Id).Where(id => id != null).ToHashSet();
            var nfirsIds = incActivities.SelectMany(a => a.NFIRSIds ?? []).ToHashSet();
            var statusIds = trackers
                .Where(tracker => tracker.ResourceId != null && targetIds.Contains(tracker.ResourceId))
                .SelectMany(tracker => tracker.RecordStatusIds ?? [])
                .ToHashSet();
            nfirsSeriesByTypeId.TryGetValue(selectedNfirsId ?? string.Empty, out var nfirsSeries);

            return new IncidentCatalogItemDto
            {
                Incident = incident,
                ReportedByUsername = incident.ReportedBy is not null && reporterUsernames.TryGetValue(incident.ReportedBy, out var reportedByUsername)
                    ? reportedByUsername
                    : null,
                ActivityReporterUsernames = incActivities
                    .Where(activity => !string.IsNullOrWhiteSpace(activity.Id) &&
                        !string.IsNullOrWhiteSpace(activity.reportedBy) &&
                        reporterUsernames.ContainsKey(activity.reportedBy))
                    .ToDictionary(activity => activity.Id!, activity => reporterUsernames[activity.reportedBy!], StringComparer.OrdinalIgnoreCase),
                ActivityLocations = incActivities
                    .Where(activity => !string.IsNullOrWhiteSpace(activity.Id))
                    .ToDictionary(
                        activity => activity.Id!,
                        activity => ResolveActivityLocation(incident, activity, incBuildings, incFloors, incRooms),
                        StringComparer.OrdinalIgnoreCase),
                ActivityCallerDetails = incActivities
                    .Where(activity => !string.IsNullOrWhiteSpace(activity.Id) &&
                        activityCallerDetails.ContainsKey(activity.Id))
                    .ToDictionary(activity => activity.Id!, activity => activityCallerDetails[activity.Id!], StringComparer.OrdinalIgnoreCase),
                ActivityNfirsDescriptions = incActivities
                    .Where(activity => !string.IsNullOrWhiteSpace(activity.Id))
                    .Select(activity => new
                    {
                        activity.Id,
                        Description = string.Join(", ", (activity.NFIRSIds ?? [])
                            .Where(nfirsSeriesByTypeId.ContainsKey)
                            .Select(nfirsId => nfirsSeriesByTypeId[nfirsId])
                            .Select(nfirsType => string.Join(" ", new[] { nfirsType.Code, nfirsType.Name }
                                .Where(value => !string.IsNullOrWhiteSpace(value)))))
                    })
                    .Where(activity => !string.IsNullOrWhiteSpace(activity.Description))
                    .ToDictionary(activity => activity.Id!, activity => activity.Description, StringComparer.OrdinalIgnoreCase),
                Buildings = incBuildings,
                Tenants = incTenants,
                Floors = incFloors,
                Rooms = incRooms,
                Activities = incActivities,
                AssignedResources = resources.Where(r => r.AllocationId != null && targetIds.Contains(r.AllocationId)).ToList(),
                Comments = comments.Where(c => c.ResourceId != null && targetIds.Contains(c.ResourceId)).ToList(),
                NfirsRecords = nfirs.Where(n =>
                    n.series?.Any(series => series.types?.Any(type => type.Id != null &&
                        string.Equals(type.Id, selectedNfirsId, StringComparison.OrdinalIgnoreCase)) == true) == true).ToList(),
                NfirsSeriesCode = nfirsSeries.Code,
                NfirsSeriesName = nfirsSeries.Name,
                StatusHistory = statuses.Where(status => status.Id != null && statusIds.Contains(status.Id)).ToList()
            };
        }

        private static ActivityLocationDisplayDto ResolveActivityLocation(
            Incidents incident,
            Activites activity,
            IReadOnlyList<Buildings> buildings,
            IReadOnlyList<Floors> floors,
            IReadOnlyList<Rooms> rooms)
        {
            var buildingId = incident.BuildingIds?.FirstOrDefault();
            var building = buildings.FirstOrDefault(item =>
                string.Equals(item.Id, buildingId, StringComparison.OrdinalIgnoreCase));
            var floor = floors.FirstOrDefault(item =>
                string.Equals(item.Id, activity.floorId, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(item.BuildingId, building?.Id, StringComparison.OrdinalIgnoreCase));
            var room = rooms.FirstOrDefault(item =>
                string.Equals(item.Id, activity.roomId, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(item.FloorId, floor?.Id, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(item.BuildingId, building?.Id, StringComparison.OrdinalIgnoreCase));

            return new ActivityLocationDisplayDto
            {
                ActivityId = activity.Id ?? string.Empty,
                BuildingId = building?.Id,
                BuildingAddress = building?.Address,
                FloorId = floor?.Id,
                FloorNumber = floor?.FloorNumber,
                RoomId = room?.Id,
                RoomName = room?.Name
            };
        }
    }
}


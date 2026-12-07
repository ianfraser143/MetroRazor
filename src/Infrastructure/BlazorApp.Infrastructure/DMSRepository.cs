#nullable enable
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Models.v2.DMS;
using BlazorApp.Domain.Models.v2;
using MongoDB.Bson;
using MongoDB.Driver;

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

        /// <summary>
        /// Initializes a new instance of the <see cref="DMSRepository"/> class.
        /// </summary>
        /// <param name="context">The v2 MongoDB application database context.</param>
        public DMSRepository(IApplicationDbContext context, [Microsoft.Extensions.DependencyInjection.FromKeyedServices("DMS")] IMongoClient client)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _client = client ?? throw new ArgumentNullException(nameof(client));
        }

        /// <inheritdoc />
        public async Task<PagedResult<IncidentCatalogItemDto>> GetIncidentCatalogAsync(
            IncidentSearchFilter filter,
            CancellationToken cancellationToken = default)
        {
            var incidents = await _context.Incidents.Find(Builders<Incidents>.Filter.Empty).ToListAsync(cancellationToken);
            var activities = await _context.Activites.Find(Builders<Activites>.Filter.Empty).ToListAsync(cancellationToken);
            var buildings = await _context.GetBuildingsRecordsAsync(cancellationToken);
            var floors = await _context.Floors.Find(Builders<Floors>.Filter.Empty).ToListAsync(cancellationToken);
            var rooms = await _context.Rooms.Find(Builders<Rooms>.Filter.Empty).ToListAsync(cancellationToken);
            var resources = await _context.ResourceTracker.Find(Builders<ResourceTracker>.Filter.Empty).ToListAsync(cancellationToken);
            var comments = await _context.Comments.Find(Builders<Comments>.Filter.Empty).ToListAsync(cancellationToken);
            var nfirs = await _context.NFIRS.Find(Builders<NFIRS>.Filter.Empty).ToListAsync(cancellationToken);
            var statuses = await _context.RecordStatus.Find(Builders<RecordStatus>.Filter.Empty).ToListAsync(cancellationToken);

            var catalog = incidents.Select(inc => BuildIncidentCatalogItem(
                inc, activities, buildings, floors, rooms, resources, comments, nfirs, statuses));

            // Apply search & filtering
            if (!string.IsNullOrWhiteSpace(filter.Status))
            {
                catalog = catalog.Where(c => string.Equals(c.Incident.Status, filter.Status, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(filter.IncidentNumber))
            {
                catalog = catalog.Where(c => c.Incident.Id?.Contains(filter.IncidentNumber, StringComparison.OrdinalIgnoreCase) == true);
            }

            if (filter.IsOpen.HasValue)
            {
                catalog = catalog.Where(c => (string.Equals(c.Incident.StatusFlag, "open", StringComparison.OrdinalIgnoreCase) ||
                    !string.Equals(c.Incident.Status, "Closed", StringComparison.OrdinalIgnoreCase)) == filter.IsOpen.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter.StatusHistory))
            {
                catalog = catalog.Where(c => c.StatusHistory.Any(s =>
                    string.Equals(s.Label, filter.StatusHistory, StringComparison.OrdinalIgnoreCase)));
            }

            if (!string.IsNullOrWhiteSpace(filter.BuildingId))
            {
                catalog = catalog.Where(c => c.Buildings.Any(b => b.Id == filter.BuildingId));
            }

            if (!string.IsNullOrWhiteSpace(filter.FloorId))
            {
                catalog = catalog.Where(c => c.Floors.Any(f => f.Id == filter.FloorId));
            }

            if (!string.IsNullOrWhiteSpace(filter.RoomId))
            {
                catalog = catalog.Where(c => c.Rooms.Any(r => r.Id == filter.RoomId));
            }

            if (!string.IsNullOrWhiteSpace(filter.Location))
            {
                catalog = catalog.Where(c => c.Buildings.Any(b =>
                    (b.Address?.Contains(filter.Location, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (b.City?.Contains(filter.Location, StringComparison.OrdinalIgnoreCase) ?? false)));
            }

            if (!string.IsNullOrWhiteSpace(filter.NfirsCode))
            {
                catalog = catalog.Where(c => c.NfirsRecords.Any(n => n.Id == filter.NfirsCode));
            }

            if (!string.IsNullOrWhiteSpace(filter.ResourceId))
            {
                catalog = catalog.Where(c => c.AssignedResources.Any(r => r.Id == filter.ResourceId));
            }

            if (filter.FromDate.HasValue)
            {
                catalog = catalog.Where(c => c.Incident.DetectedAt >= filter.FromDate.Value);
            }

            if (filter.ToDate.HasValue)
            {
                catalog = catalog.Where(c => c.Incident.DetectedAt <= filter.ToDate.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter.Keyword))
            {
                var kw = filter.Keyword.Trim();
                catalog = catalog.Where(c =>
                    (c.Incident.Id?.Contains(kw, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (c.Incident.Status?.Contains(kw, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (c.Incident.StatusFlag?.Contains(kw, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    c.Buildings.Any(b => b.Address?.Contains(kw, StringComparison.OrdinalIgnoreCase) ?? false));
            }

            // Sorting
            catalog = (filter.SortBy?.ToLowerInvariant(), filter.SortDescending) switch
            {
                ("status", true) => catalog.OrderByDescending(c => c.Incident.Status),
                ("status", false) => catalog.OrderBy(c => c.Incident.Status),
                ("detectedat", false) => catalog.OrderBy(c => c.Incident.DetectedAt),
                _ => catalog.OrderByDescending(c => c.Incident.DetectedAt)
            };

            var list = catalog.ToList();
            var page = Math.Max(1, filter.Page);
            var pageSize = Math.Max(1, filter.PageSize);

            return new PagedResult<IncidentCatalogItemDto>
            {
                TotalCount = list.Count,
                Page = page,
                PageSize = pageSize,
                Items = list.Skip((page - 1) * pageSize).Take(pageSize).ToList()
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
            if (incident is null)
            {
                return null;
            }

            var activities = await _context.Activites.Find(a => a.parentId == incidentId).ToListAsync(cancellationToken);
            var buildings = await _context.GetBuildingsRecordsAsync(cancellationToken);
            var floors = await _context.Floors.Find(Builders<Floors>.Filter.Empty).ToListAsync(cancellationToken);
            var rooms = await _context.Rooms.Find(Builders<Rooms>.Filter.Empty).ToListAsync(cancellationToken);
            var resources = await _context.ResourceTracker.Find(Builders<ResourceTracker>.Filter.Empty).ToListAsync(cancellationToken);
            var comments = await _context.Comments.Find(Builders<Comments>.Filter.Empty).ToListAsync(cancellationToken);
            var nfirs = await _context.NFIRS.Find(Builders<NFIRS>.Filter.Empty).ToListAsync(cancellationToken);
            var statuses = await _context.RecordStatus.Find(Builders<RecordStatus>.Filter.Empty).ToListAsync(cancellationToken);

            return BuildIncidentCatalogItem(incident, activities, buildings, floors, rooms, resources, comments, nfirs, statuses);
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
            List<Floors> floors,
            List<Rooms> rooms,
            List<ResourceTracker> resources,
            List<Comments> comments,
            List<NFIRS> nfirs,
            List<RecordStatus> statuses)
        {
            var incBuildingIds = incident.BuildingIds?.ToHashSet() ?? new HashSet<string>();
            var incBuildings = buildings.Where(b => b.Id != null && incBuildingIds.Contains(b.Id)).ToList();
            var incFloors = floors.Where(f => f.BuildingId != null && incBuildingIds.Contains(f.BuildingId)).ToList();
            var incFloorIds = incFloors.Select(f => f.Id).Where(id => id != null).ToHashSet();
            var incRooms = rooms.Where(r => r.FloorId != null && incFloorIds.Contains(r.FloorId)).ToList();
            var incActivities = activities.Where(a => a.parentId == incident.Id).ToList();

            return new IncidentCatalogItemDto
            {
                Incident = incident,
                Buildings = incBuildings,
                Floors = incFloors,
                Rooms = incRooms,
                Activities = incActivities,
                AssignedResources = resources,
                Comments = comments,
                NfirsRecords = nfirs,
                StatusHistory = statuses
            };
        }
    }
}


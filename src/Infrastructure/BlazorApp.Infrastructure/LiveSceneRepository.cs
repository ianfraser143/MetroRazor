#nullable enable
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Models.v2.DMS;
using BlazorApp.Domain.Models.v2;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Text.RegularExpressions;

namespace BlazorApp.Infrastructure;

public sealed class LiveSceneRepository : ILiveSceneRepository
{
    private readonly IApplicationDbContext _context;

    public LiveSceneRepository(IApplicationDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<IReadOnlyList<LiveSceneBuildingOptionDto>> GetBuildingsAsync(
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

        return buildings.Select(building => new LiveSceneBuildingOptionDto
        {
            Id = building.Id ?? string.Empty,
            DisplayName = string.Join(", ", new[] { building.Address, building.City, building.State }
                .Where(value => !string.IsNullOrWhiteSpace(value))),
            Address = building.Address
        }).ToList();
    }

    public async Task<LiveSceneSummaryDto> GetSummaryAsync(
        LiveSceneFilterDto filter,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(filter);
        if (string.IsNullOrWhiteSpace(filter.BuildingId) && string.IsNullOrWhiteSpace(filter.IncidentId))
            return new LiveSceneSummaryDto { LastUpdatedUtc = DateTime.UtcNow };

        var incidentContext = await GetIncidentContextAsync(filter, cancellationToken);
        if (string.IsNullOrWhiteSpace(incidentContext.BuildingId))
        {
            return new LiveSceneSummaryDto
            {
                RelevantIncidents = incidentContext.Incidents,
                SelectedIncident = incidentContext.SelectedIncident,
                LastUpdatedUtc = DateTime.UtcNow
            };
        }

        var buildingId = incidentContext.BuildingId;
        var building = await _context.Buildings.Find(x => x.Id == buildingId).FirstOrDefaultAsync(cancellationToken)
            ?? throw new KeyNotFoundException("The selected building was not found.");
        var buildingTypes = await GetBuildingTypesAsync(building, cancellationToken);
        var floors = await GetFloorsAsync(buildingId, null, cancellationToken);
        if (!string.IsNullOrWhiteSpace(filter.FloorId) && floors.All(x => !string.Equals(x.Id, filter.FloorId, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("The selected floor does not belong to the selected building.");
        var rooms = await GetRoomsAsync(buildingId, floors, filter, cancellationToken);
        var activities = await GetActivitiesAsync(incidentContext.Incidents, filter, cancellationToken);
        var activityIds = GetIds(activities.Select(x => x.Id));
        var commentCounts = await GetCommentCountsAsync(activityIds, cancellationToken);
        var tenants = await GetTenantsAsync(buildingId, filter, cancellationToken);
        var tenantByRoom = tenants
            .Where(x => !string.IsNullOrWhiteSpace(x.RoomId))
            .GroupBy(x => x.RoomId!, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(x => x.Key, x => x.First(), StringComparer.OrdinalIgnoreCase);
        var floorById = floors
            .Where(x => !string.IsNullOrWhiteSpace(x.Id))
            .ToDictionary(x => x.Id!, StringComparer.OrdinalIgnoreCase);
        var roomById = rooms
            .Where(x => !string.IsNullOrWhiteSpace(x.Id))
            .ToDictionary(x => x.Id!, StringComparer.OrdinalIgnoreCase);
        var statusContext = await GetStatusContextAsync(
            GetIds(activities.Select(x => x.Id).Concat(incidentContext.Incidents.Select(x => x.Id))),
            cancellationToken);
        var nfirsByType = await GetNfirsByTypeAsync(activities, cancellationToken);

        var activityDtos = activities.Select(activity => MapActivity(
            activity,
            buildingId,
            nfirsByType,
            statusContext,
            commentCounts,
            tenantByRoom)).ToList();
        var activeActivitiesByRoom = GroupActiveActivities(activityDtos, x => x.RoomId);
        var activeActivitiesByFloor = GroupActiveActivities(activityDtos, x => x.FloorId);
        var roomDtos = rooms.Select(room => MapRoom(room, activeActivitiesByRoom, tenantByRoom)).ToList();
        var tenantDtos = tenants.Select(tenant => MapTenant(tenant, floorById, roomById)).ToList();

        return new LiveSceneSummaryDto
        {
            SelectedBuilding = MapBuilding(building, buildingTypes),
            SelectedIncident = incidentContext.SelectedIncident,
            RelevantIncidents = incidentContext.Incidents,
            Tenants = tenantDtos,
            Floors = floors.Select(floor => MapFloor(floor, activeActivitiesByFloor)).ToList(),
            Rooms = roomDtos,
            Activities = activityDtos,
            CommentCounts = commentCounts,
            IncidentStatuses = incidentContext.Incidents.Select(incident => new LiveSceneStatusDto
            {
                ResourceId = incident.Id,
                Status = incident.Status,
                UpdatedAt = incident.UpdatedAt
            }).ToList(),
            AreaStatuses = statusContext.Trackers
                .SelectMany(tracker => tracker.AreaStatusIds ?? [])
                .Where(statusContext.AreaById.ContainsKey)
                .Select(id => new LiveSceneStatusDto
                {
                    ResourceId = id,
                    AreaStatus = statusContext.AreaById[id].Label,
                    UpdatedAt = statusContext.AreaById[id].UpdatedAt
                }).ToList(),
            TotalActivityCount = activityDtos.Count,
            LastUpdatedUtc = DateTime.UtcNow
        };
    }

    private async Task<IncidentContext> GetIncidentContextAsync(
        LiveSceneFilterDto filter,
        CancellationToken cancellationToken)
    {
        Incidents? selectedIncident = null;
        List<Incidents> incidents;
        var buildingId = filter.BuildingId;

        if (!string.IsNullOrWhiteSpace(filter.IncidentId))
        {
            selectedIncident = await _context.Incidents.Find(x => x.Id == filter.IncidentId)
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new KeyNotFoundException("The selected incident was not found.");

            var incidentBuildingId = selectedIncident.BuildingIds?.FirstOrDefault();
            if (string.IsNullOrWhiteSpace(buildingId))
                buildingId = incidentBuildingId;
            if (!string.IsNullOrWhiteSpace(buildingId) &&
                selectedIncident.BuildingIds?.Contains(buildingId, StringComparer.OrdinalIgnoreCase) != true)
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

        return new IncidentContext(buildingId, selectedIncident, incidents);
    }

    private async Task<Dictionary<string, BuildingTypes>> GetBuildingTypesAsync(
        Buildings building,
        CancellationToken cancellationToken)
    {
        var buildingTypeIds = (building.BuildingTypeIds ?? [])
            .Where(id => ObjectId.TryParse(id, out _))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        if (buildingTypeIds.Count == 0)
            return new Dictionary<string, BuildingTypes>(StringComparer.OrdinalIgnoreCase);

        var buildingTypes = await _context.BuildingTypes
            .Find(Builders<BuildingTypes>.Filter.In(x => x.Id, buildingTypeIds))
            .ToListAsync(cancellationToken);
        return buildingTypes
            .Where(x => !string.IsNullOrWhiteSpace(x.Id))
            .ToDictionary(x => x.Id!, StringComparer.OrdinalIgnoreCase);
    }

    private async Task<List<Floors>> GetFloorsAsync(
        string buildingId,
        string? floorId,
        CancellationToken cancellationToken)
    {
        var filter = Builders<Floors>.Filter.Eq(x => x.BuildingId, buildingId);
        if (!string.IsNullOrWhiteSpace(floorId))
            filter &= Builders<Floors>.Filter.Eq(x => x.Id, floorId);

        var floors = await _context.Floors.Find(filter)
            .SortBy(x => x.FloorNumber)
            .ToListAsync(cancellationToken);
        if (!string.IsNullOrWhiteSpace(floorId) && floors.Count == 0)
            throw new InvalidOperationException("The selected floor does not belong to the selected building.");

        return floors;
    }

    private async Task<List<Rooms>> GetRoomsAsync(
        string buildingId,
        IReadOnlyCollection<Floors> floors,
        LiveSceneFilterDto filter,
        CancellationToken cancellationToken)
    {
        var floorIds = GetIds(floors.Select(x => x.Id));
        var roomFilter = Builders<Rooms>.Filter.Eq(x => x.BuildingId, buildingId);
        if (floorIds.Count > 0)
            roomFilter &= Builders<Rooms>.Filter.In(x => x.FloorId, floorIds);
        var rooms = await _context.Rooms.Find(roomFilter).ToListAsync(cancellationToken);
        if (!string.IsNullOrWhiteSpace(filter.RoomId))
        {
            var selectedRoom = rooms.FirstOrDefault(x => string.Equals(x.Id, filter.RoomId, StringComparison.OrdinalIgnoreCase));
            if (selectedRoom is null || !string.IsNullOrWhiteSpace(filter.FloorId) && !string.Equals(selectedRoom.FloorId, filter.FloorId, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("The selected room does not belong to the selected floor and building.");
        }

        return rooms;
    }

    private async Task<List<Activites>> GetActivitiesAsync(
        IReadOnlyCollection<Incidents> incidents,
        LiveSceneFilterDto filter,
        CancellationToken cancellationToken)
    {
        var incidentIds = GetIds(incidents.Select(x => x.Id));
        var activityFilter = incidentIds.Count == 0
            ? Builders<Activites>.Filter.Eq(x => x.Id, "__none__")
            : Builders<Activites>.Filter.In(x => x.parentId, incidentIds);
        if (!string.IsNullOrWhiteSpace(filter.FloorId))
            activityFilter &= Builders<Activites>.Filter.Eq(x => x.floorId, filter.FloorId);
        if (!string.IsNullOrWhiteSpace(filter.RoomId))
            activityFilter &= Builders<Activites>.Filter.Eq(x => x.roomId, filter.RoomId);

        return await _context.Activites.Find(activityFilter)
            .SortByDescending(x => x.UpdatedAt)
            .Limit(Math.Clamp(filter.PageSize, 1, 500))
            .ToListAsync(cancellationToken);
    }

    private async Task<IReadOnlyDictionary<string, int>> GetCommentCountsAsync(
        IReadOnlyCollection<string> activityIds,
        CancellationToken cancellationToken)
    {
        if (activityIds.Count == 0)
            return new Dictionary<string, int>();

        var resourceIds = await _context.Comments
            .Find(Builders<Comments>.Filter.In(x => x.ResourceId, activityIds))
            .Project(x => x.ResourceId)
            .ToListAsync(cancellationToken);
        return resourceIds
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .GroupBy(x => x!, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(x => x.Key, x => x.Count(), StringComparer.OrdinalIgnoreCase);
    }

    private async Task<StatusContext> GetStatusContextAsync(
        IReadOnlyCollection<string> resourceIds,
        CancellationToken cancellationToken)
    {
        var trackers = resourceIds.Count == 0
            ? []
            : await _context.StatusTracker
                .Find(Builders<StatusTracker>.Filter.In(x => x.ResourceId, resourceIds))
                .ToListAsync(cancellationToken);
        var areaStatusIds = trackers
            .SelectMany(x => x.AreaStatusIds ?? [])
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        var areaStatuses = areaStatusIds.Count == 0
            ? []
            : await _context.AreaStatus
                .Find(Builders<AreaStatus>.Filter.In(x => x.Id, areaStatusIds))
                .ToListAsync(cancellationToken);
        var areaById = areaStatuses
            .Where(x => !string.IsNullOrWhiteSpace(x.Id))
            .ToDictionary(x => x.Id!, StringComparer.OrdinalIgnoreCase);
        var trackerByResource = trackers
            .Where(x => !string.IsNullOrWhiteSpace(x.ResourceId))
            .GroupBy(x => x.ResourceId!, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(x => x.Key, x => x.First(), StringComparer.OrdinalIgnoreCase);
        return new StatusContext(trackers, areaById, trackerByResource);
    }

    private async Task<IReadOnlyDictionary<string, NfirsType>> GetNfirsByTypeAsync(
        IReadOnlyCollection<Activites> activities,
        CancellationToken cancellationToken)
    {
        var nfirsTypeIds = activities
            .SelectMany(activity => activity.NFIRSIds ?? [])
            .Where(id => ObjectId.TryParse(id, out _))
            .Select(ObjectId.Parse)
            .Distinct()
            .ToList();
        if (nfirsTypeIds.Count == 0)
            return new Dictionary<string, NfirsType>(StringComparer.OrdinalIgnoreCase);

        var nfirs = await _context.NFIRS
            .Find(Builders<NFIRS>.Filter.AnyIn("series.types._id", nfirsTypeIds))
            .ToListAsync(cancellationToken);
        return nfirs.SelectMany(record => record.series ?? [])
            .SelectMany(series => (series.types ?? []).Select(type => new NfirsType(
                type.Id,
                type.code,
                type.typeDetails?.description ?? type.type,
                series.seriesName)))
            .Where(x => !string.IsNullOrWhiteSpace(x.Id))
            .ToDictionary(x => x.Id!, StringComparer.OrdinalIgnoreCase);
    }

    private static LiveSceneActivityDto MapActivity(
        Activites activity,
        string buildingId,
        IReadOnlyDictionary<string, NfirsType> nfirsByType,
        StatusContext statusContext,
        IReadOnlyDictionary<string, int> commentCounts,
        IReadOnlyDictionary<string, Tenants> tenantByRoom)
    {
        var nfirsDetails = (activity.NFIRSIds ?? [])
            .Where(nfirsByType.ContainsKey)
            .Select(id => nfirsByType[id])
            .ToList();
        var areaStatusId = statusContext.TrackerByResource.TryGetValue(activity.Id ?? string.Empty, out var tracker)
            ? (tracker.AreaStatusIds ?? []).FirstOrDefault(statusContext.AreaById.ContainsKey)
            : null;
        var areaLabel = areaStatusId is not null && statusContext.AreaById.TryGetValue(areaStatusId, out var area)
            ? area.Label
            : null;
        var description = string.Join(", ", nfirsDetails
            .Select(x => x.Description)
            .Where(x => !string.IsNullOrWhiteSpace(x)));
        var activityType = ResolveActivityType(string.Join(" ", nfirsDetails.Select(x => $"{x.Series} {x.Description}")));

        return new LiveSceneActivityDto
        {
            Id = activity.Id ?? string.Empty,
            IncidentId = activity.parentId,
            BuildingId = buildingId,
            FloorId = activity.floorId,
            RoomId = activity.roomId,
            ActivityType = activityType,
            NfirsIds = (activity.NFIRSIds ?? []).Where(id => !string.IsNullOrWhiteSpace(id)).ToList(),
            NfirsCodes = nfirsDetails.Select(x => x.Code).Where(x => !string.IsNullOrWhiteSpace(x)).Cast<string>().ToList(),
            NfirsDescription = string.IsNullOrWhiteSpace(description) ? null : description,
            AlarmLevel = activity.alarm_level,
            Status = activity.status,
            Description = string.IsNullOrWhiteSpace(description) ? activity.dispatch_id : description,
            CreatedAt = activity.CreatedAt ?? activity.detectedAt,
            UpdatedAt = activity.UpdatedAt,
            TenantName = activity.roomId is not null && tenantByRoom.TryGetValue(activity.roomId, out var tenant)
                ? tenant.Name
                : null,
            CommentCount = activity.Id is not null && commentCounts.TryGetValue(activity.Id, out var count) ? count : 0,
            AreaStatus = areaLabel,
            Severity = ResolveSeverity(activity.alarm_level, areaLabel)
        };
    }

    private static Dictionary<string, List<LiveSceneActivityDto>> GroupActiveActivities(
        IEnumerable<LiveSceneActivityDto> activities,
        Func<LiveSceneActivityDto, string?> locationSelector) => activities
        .Where(activity => !string.IsNullOrWhiteSpace(locationSelector(activity)) && !IsTerminalStatus(activity.Status))
        .GroupBy(activity => locationSelector(activity)!, StringComparer.OrdinalIgnoreCase)
        .ToDictionary(group => group.Key, group => group.ToList(), StringComparer.OrdinalIgnoreCase);

    private static LiveSceneRoomDto MapRoom(
        Rooms room,
        IReadOnlyDictionary<string, List<LiveSceneActivityDto>> activeActivitiesByRoom,
        IReadOnlyDictionary<string, Tenants> tenantByRoom)
    {
        activeActivitiesByRoom.TryGetValue(room.Id ?? string.Empty, out var activities);
        activities ??= [];
        var dominantActivity = activities
            .OrderByDescending(x => SeverityRank(x.Severity))
            .ThenByDescending(x => x.UpdatedAt)
            .FirstOrDefault();
        tenantByRoom.TryGetValue(room.Id ?? string.Empty, out var tenant);

        return new LiveSceneRoomDto
        {
            Id = room.Id ?? string.Empty,
            BuildingId = room.BuildingId,
            FloorId = room.FloorId,
            Name = room.Name,
            Description = room.Description,
            TenantName = tenant?.Name,
            ActiveActivityCount = activities.Count,
            DominantActivityType = dominantActivity?.ActivityType,
            Status = dominantActivity?.Status,
            AreaStatus = dominantActivity?.AreaStatus,
            AreaSeverity = dominantActivity?.Severity
        };
    }

    private static LiveSceneTenantDto MapTenant(
        Tenants tenant,
        IReadOnlyDictionary<string, Floors> floorById,
        IReadOnlyDictionary<string, Rooms> roomById) => new()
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
        ResolvedFloor = tenant.FloorId is not null && floorById.TryGetValue(tenant.FloorId, out var floor)
            ? floor.FloorNumber.ToString()
            : null,
        ResolvedRoom = tenant.RoomId is not null && roomById.TryGetValue(tenant.RoomId, out var room)
            ? room.Name
            : null
    };

    private static LiveSceneFloorDto MapFloor(
        Floors floor,
        IReadOnlyDictionary<string, List<LiveSceneActivityDto>> activeActivitiesByFloor)
    {
        activeActivitiesByFloor.TryGetValue(floor.Id ?? string.Empty, out var activities);
        var dominantActivity = activities?
            .OrderByDescending(x => SeverityRank(x.Severity))
            .ThenByDescending(x => x.UpdatedAt)
            .FirstOrDefault();
        return new LiveSceneFloorDto
        {
            Id = floor.Id ?? string.Empty,
            BuildingId = floor.BuildingId,
            FloorNumber = floor.FloorNumber,
            Name = floor.Name,
            FloorPlanPath = $"/images/{floor.FloorNumber}_Fl.xml",
            Status = dominantActivity?.Status
        };
    }

    private static LiveSceneBuildingDto MapBuilding(
        Buildings building,
        IReadOnlyDictionary<string, BuildingTypes> buildingTypesById) => new()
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
        BuildingTypes = (building.BuildingTypeIds ?? [])
            .Where(buildingTypesById.ContainsKey)
            .Select(id => buildingTypesById[id].Name)
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .Cast<string>()
            .ToList()
    };

    private async Task<List<Tenants>> GetTenantsAsync(
        string buildingId,
        LiveSceneFilterDto filter,
        CancellationToken cancellationToken)
    {
        var tenantFilter = Builders<Tenants>.Filter.Eq(x => x.BuildingId, buildingId);
        if (!string.IsNullOrWhiteSpace(filter.FloorId))
            tenantFilter &= Builders<Tenants>.Filter.Eq(x => x.FloorId, filter.FloorId);
        if (!string.IsNullOrWhiteSpace(filter.RoomId))
            tenantFilter &= Builders<Tenants>.Filter.Eq(x => x.RoomId, filter.RoomId);
        return await _context.Tenants.Find(tenantFilter).ToListAsync(cancellationToken);
    }

    private static List<string> GetIds(IEnumerable<string?> ids) => ids
        .Where(id => !string.IsNullOrWhiteSpace(id))
        .Select(id => id!)
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .ToList();

    private static string ResolveActivityType(string text)
    {
        if (text.Contains("fire", StringComparison.OrdinalIgnoreCase)) return "Fire";
        if (text.Contains("medical", StringComparison.OrdinalIgnoreCase) || text.Contains("ems", StringComparison.OrdinalIgnoreCase)) return "Medical";
        if (text.Contains("police", StringComparison.OrdinalIgnoreCase) || text.Contains("law", StringComparison.OrdinalIgnoreCase)) return "Police";
        if (text.Contains("hazard", StringComparison.OrdinalIgnoreCase) || text.Contains("material", StringComparison.OrdinalIgnoreCase)) return "Hazardous Material";
        return "Other";
    }

    private static string ResolveSeverity(int? alarmLevel, string? areaStatus) =>
        !string.IsNullOrWhiteSpace(areaStatus) ? areaStatus : alarmLevel switch { 1 => "High", 2 => "Moderate", 3 => "Low", _ => "Normal" };

    private static bool IsTerminalStatus(string? status) =>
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

    private sealed record IncidentContext(string? BuildingId, Incidents? SelectedIncident, List<Incidents> Incidents);

    private sealed record NfirsType(string? Id, string? Code, string? Description, string? Series);

    private sealed record StatusContext(
        List<StatusTracker> Trackers,
        Dictionary<string, AreaStatus> AreaById,
        Dictionary<string, StatusTracker> TrackerByResource);
}

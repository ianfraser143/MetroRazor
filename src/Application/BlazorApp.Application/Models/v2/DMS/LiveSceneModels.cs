#nullable enable
using BlazorApp.Domain.Models.v2;

namespace BlazorApp.Application.Models.v2.DMS;

public sealed class LiveSceneFilterDto
{
    public string? BuildingId { get; init; }
    public string? FloorId { get; init; }
    public string? RoomId { get; init; }
    public string? IncidentId { get; init; }
    public IReadOnlyCollection<string> ActivityTypes { get; init; } = [];
    public IReadOnlyCollection<string> NfirsCodes { get; init; } = [];
    public IReadOnlyCollection<string> Statuses { get; init; } = [];
    public int? AlarmLevel { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 200;
}

public sealed class LiveSceneBuildingOptionDto
{
    public string Id { get; init; } = string.Empty;
    public string DisplayName { get; init; } = string.Empty;
    public string? Address { get; init; }
}

public sealed class LiveSceneBuildingDto
{
    public string Id { get; init; } = string.Empty;
    public string? Address { get; init; }
    public string? City { get; init; }
    public string? Street { get; init; }
    public string? State { get; init; }
    public string? Zip { get; init; }
    public string? Height { get; init; }
    public string? Owner { get; init; }
    public string? Phone { get; init; }
    public string? Description { get; init; }
    public string? SquareFeet { get; init; }
    public IReadOnlyList<string> BuildingTypes { get; init; } = [];
}

public sealed class LiveSceneSummaryDto
{
    public LiveSceneBuildingDto? SelectedBuilding { get; init; }
    public Incidents? SelectedIncident { get; init; }
    public IReadOnlyList<Incidents> RelevantIncidents { get; init; } = [];
    public IReadOnlyList<LiveSceneFloorDto> Floors { get; init; } = [];
    public IReadOnlyList<LiveSceneRoomDto> Rooms { get; init; } = [];
    public IReadOnlyList<LiveSceneTenantDto> Tenants { get; init; } = [];
    public IReadOnlyList<LiveSceneActivityDto> Activities { get; init; } = [];
    public IReadOnlyDictionary<string, int> CommentCounts { get; init; } = new Dictionary<string, int>();
    public IReadOnlyList<LiveSceneStatusDto> IncidentStatuses { get; init; } = [];
    public IReadOnlyList<LiveSceneStatusDto> AreaStatuses { get; init; } = [];
    public int TotalActivityCount { get; init; }
    public DateTime LastUpdatedUtc { get; init; }
}

public sealed class LiveSceneFloorDto
{
    public string Id { get; init; } = string.Empty;
    public string? BuildingId { get; init; }
    public int FloorNumber { get; init; }
    public string? Name { get; init; }
    public string FloorPlanPath { get; init; } = string.Empty;
    public string? Status { get; init; }
}

public sealed class LiveSceneRoomDto
{
    public string Id { get; init; } = string.Empty;
    public string? BuildingId { get; init; }
    public string? FloorId { get; init; }
    public string? Name { get; init; }
    public string? Description { get; init; }
    public string SvgElementId => Name ?? string.Empty;
    public string? TenantName { get; init; }
    public string? AreaStatus { get; init; }
    public string? AreaSeverity { get; init; }
    public int ActiveActivityCount { get; init; }
    public string? DominantActivityType { get; init; }
    public string? Status { get; init; }
}

public sealed class LiveSceneTenantDto
{
    public string Id { get; init; } = string.Empty;
    public string? Name { get; init; }
    public string? BuildingId { get; init; }
    public string? FloorId { get; init; }
    public string? RoomId { get; init; }
    public int? FloorNumber { get; init; }
    public string? SuiteNumber { get; init; }
    public int? Employees { get; init; }
    public string? Phone { get; init; }
    public string? Contact { get; init; }
    public string? ResolvedFloor { get; init; }
    public string? ResolvedRoom { get; init; }
}

public sealed class LiveSceneActivityDto
{
    public string Id { get; init; } = string.Empty;
    public string? IncidentId { get; init; }
    public string? BuildingId { get; init; }
    public string? FloorId { get; init; }
    public string? RoomId { get; init; }
    public string ActivityType { get; init; } = "Other";
    public IReadOnlyList<string> NfirsIds { get; init; } = [];
    public IReadOnlyList<string> NfirsCodes { get; init; } = [];
    public string? NfirsDescription { get; init; }
    public int? AlarmLevel { get; init; }
    public string? Status { get; init; }
    public string? Description { get; init; }
    public DateTime? CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
    public string? TenantName { get; init; }
    public int CommentCount { get; init; }
    public string? AreaStatus { get; init; }
    public string? Severity { get; init; }
}

public sealed class LiveSceneStatusDto
{
    public string? ResourceId { get; init; }
    public string? Status { get; init; }
    public string? Severity { get; init; }
    public string? AreaStatus { get; init; }
    public DateTime? UpdatedAt { get; init; }
}

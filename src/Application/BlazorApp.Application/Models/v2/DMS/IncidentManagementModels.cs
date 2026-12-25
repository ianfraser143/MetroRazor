#nullable enable
using BlazorApp.Domain.Models.v2;

namespace BlazorApp.Application.Models.v2.DMS;

public sealed class IncidentSearchViewModel
{
    public string? IncidentNumber { get; set; }
    public string? Status { get; set; }
    public string? Building { get; set; }
    public string? Floor { get; set; }
    public string? Room { get; set; }
    public string? Agency { get; set; }
    public string? NfirsCode { get; set; }
    public string? AssignedUser { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public bool? IsOpen { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 25;
    public string SortBy { get; set; } = "detectedAt";
    public bool SortDescending { get; set; } = true;
    public string? GridIncidentFilter { get; set; }
    public string? GridStatusFilter { get; set; }
    public DateTime? GridDetectedAtFilter { get; set; }

    public IncidentSearchFilter ToFilter() => new()
    {
        IncidentNumber = IncidentNumber,
        Keyword = IncidentNumber,
        Status = Status,
        Location = Building,
        BuildingId = Building,
        FloorId = Floor,
        RoomId = Room,
        AgencyId = Agency,
        NfirsCode = NfirsCode,
        ResourceId = AssignedUser,
        AssignedUser = AssignedUser,
        IsOpen = IsOpen,
        FromDate = FromDate,
        ToDate = ToDate?.Date.AddDays(1).AddTicks(-1),
        Page = Page,
        PageSize = PageSize,
        SortBy = SortBy,
        SortDescending = SortDescending,
        GridIncidentFilter = GridIncidentFilter,
        GridStatusFilter = GridStatusFilter,
        GridDetectedAtFilter = GridDetectedAtFilter
    };
}

public sealed class IncidentWizardViewModel
{
    public Incidents Incident { get; set; } = new();
    public string? IncidentType { get; set; }
    public string? Description { get; set; }
    public string? Priority { get; set; }
    public string? Severity { get; set; }
    public string? Agency { get; set; }
    public string? CallerInformation { get; set; }
    public string? ContactInformation { get; set; }
    public string? BuildingId { get; set; }
    public string? FloorId { get; set; }
    public string? RoomId { get; set; }
    public List<string> NfirsIds { get; set; } = new();
    public string? InitialComments { get; set; }
    public string? CommentCategory { get; set; }
    public string? CommentVisibility { get; set; } = "Internal";
    public List<string> ResourceIds { get; set; } = new();
    public List<string> UserIds { get; set; } = new();
    public string? UserRole { get; set; }
    public string? SubmittedBy { get; set; }
}

public sealed class IncidentDetailsViewModel
{
    public IncidentCatalogItemDto Catalog { get; init; } = new();
    public List<StatusTracker> StatusHistory { get; init; } = new();
    public List<Comments> Comments { get; init; } = new();
    public bool IsLoading { get; set; }
}

public sealed class ResourceAssignmentViewModel
{
    public string IncidentId { get; set; } = string.Empty;
    public string ResourceId { get; set; } = string.Empty;
    public string AssignmentStatus { get; set; } = "active";
}

public sealed class IncidentWizardResult
{
    public Incidents Incident { get; init; } = new();
    public Activites Activity { get; init; } = new();
}

public static class IncidentStatuses
{
    public static readonly string[] All = ["New", "Open", "Assigned", "In Progress", "Waiting", "Escalated", "Resolved", "Closed", "Archived"];
}

#nullable enable
using BlazorApp.Domain.Models.v2;

namespace BlazorApp.Application.Models.v2.DMS
{
    /// <summary>
    /// Represents a paginated result set for catalog and search queries.
    /// </summary>
    /// <typeparam name="T">The type of items in the page.</typeparam>
    public class PagedResult<T>
    {
        /// <summary>Gets or sets the items in the current page.</summary>
        public List<T> Items { get; set; } = new();

        /// <summary>Gets or sets the total number of matching items across all pages.</summary>
        public long TotalCount { get; set; }

        /// <summary>Gets or sets the 1-based current page number.</summary>
        public int Page { get; set; } = 1;

        /// <summary>Gets or sets the number of items per page.</summary>
        public int PageSize { get; set; } = 25;

        /// <summary>Gets the total number of pages.</summary>
        public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)TotalCount / PageSize) : 0;
    }

    public sealed record IncidentChangeToken(string? LatestId);

    public sealed class ActivityLocationDisplayDto
    {
        public string ActivityId { get; init; } = string.Empty;
        public string? BuildingId { get; init; }
        public string? BuildingAddress { get; init; }
        public string? FloorId { get; init; }
        public int? FloorNumber { get; init; }
        public string? RoomId { get; init; }
        public string? RoomName { get; init; }
    }

    /// <summary>
    /// Filter, sorting, and pagination parameters for searching the Incident Catalog.
    /// </summary>
    public class IncidentSearchFilter
    {
        public string? IncidentNumber { get; set; }
        public string? AssignedUser { get; set; }
        public bool? IsOpen { get; set; }
        /// <summary>Gets or sets the active status filter (e.g., "active", "pending", "completed", "cancelled", "archived").</summary>
        public string? Status { get; set; }

        public string? GridIncidentFilter { get; set; }
        public string? GridStatusFilter { get; set; }
        public DateTime? GridDetectedAtFilter { get; set; }

        /// <summary>Gets or sets a status history filter to match incidents that have ever held this status.</summary>
        public string? StatusHistory { get; set; }

        /// <summary>Gets or sets a location keyword (address, city, or area).</summary>
        public string? Location { get; set; }

        /// <summary>Gets or sets the building identifier.</summary>
        public string? BuildingId { get; set; }

        /// <summary>Gets or sets the floor identifier.</summary>
        public string? FloorId { get; set; }

        /// <summary>Gets or sets the room identifier.</summary>
        public string? RoomId { get; set; }

        /// <summary>Gets or sets the NFIRS code or identifier.</summary>
        public string? NfirsCode { get; set; }

        /// <summary>Gets or sets the assigned resource identifier.</summary>
        public string? ResourceId { get; set; }

        /// <summary>Gets or sets the agency identifier.</summary>
        public string? AgencyId { get; set; }

        /// <summary>Gets or sets the inclusive start date for incident detection/creation.</summary>
        public DateTime? FromDate { get; set; }

        /// <summary>Gets or sets the inclusive end date for incident detection/creation.</summary>
        public DateTime? ToDate { get; set; }

        /// <summary>Gets or sets a free-text keyword matched across incident fields, comments, and activities.</summary>
        public string? Keyword { get; set; }

        /// <summary>Gets or sets the sort field (e.g., "detectedAt", "status").</summary>
        public string? SortBy { get; set; } = "detectedAt";

        /// <summary>Gets or sets whether sorting is descending.</summary>
        public bool SortDescending { get; set; } = true;

        /// <summary>Gets or sets the 1-based page number.</summary>
        public int Page { get; set; } = 1;

        /// <summary>Gets or sets the page size.</summary>
        public int PageSize { get; set; } = 20;
    }

    /// <summary>
    /// Filter, sorting, and pagination parameters for searching the Building Catalog.
    /// </summary>
    public class BuildingSearchFilter
    {
        /// <summary>Gets or sets whether to filter by active status.</summary>
        public bool? IsActive { get; set; }

        /// <summary>Gets or sets a location keyword (address, city, state).</summary>
        public string? Location { get; set; }

        /// <summary>Gets or sets an assigned incident identifier.</summary>
        public string? IncidentId { get; set; }

        /// <summary>Gets or sets an assigned resource identifier.</summary>
        public string? ResourceId { get; set; }

        /// <summary>Gets or sets a free-text keyword.</summary>
        public string? Keyword { get; set; }

        /// <summary>Gets or sets the 1-based page number.</summary>
        public int Page { get; set; } = 1;

        /// <summary>Gets or sets the page size.</summary>
        public int PageSize { get; set; } = 20;
    }

    /// <summary>
    /// Filter, sorting, and pagination parameters for searching the Resource Tracker Catalog.
    /// </summary>
    public class ResourceSearchFilter
    {
        /// <summary>Gets or sets the resource status filter.</summary>
        public string? Status { get; set; }

        /// <summary>Gets or sets the owning agency identifier.</summary>
        public string? AgencyId { get; set; }

        /// <summary>Gets or sets the assigned incident or activity identifier.</summary>
        public string? AssignmentId { get; set; }

        /// <summary>Gets or sets a location keyword.</summary>
        public string? Location { get; set; }

        /// <summary>Gets or sets a free-text keyword.</summary>
        public string? Keyword { get; set; }

        /// <summary>Gets or sets the 1-based page number.</summary>
        public int Page { get; set; } = 1;

        /// <summary>Gets or sets the page size.</summary>
        public int PageSize { get; set; } = 20;
    }

    /// <summary>
    /// Complete Incident Catalog projection including related building, floor, room, resources, comments, NFIRS, activities, and status history.
    /// </summary>
    public class IncidentCatalogItemDto
    {
        /// <summary>Gets or sets the core incident record.</summary>
        public Incidents Incident { get; set; } = new();

        /// <summary>Gets or sets the username associated with the incident's reported-by account.</summary>
        public string? ReportedByUsername { get; set; }

        /// <summary>Gets or sets usernames keyed by activity ID for activities with a matching reported-by account.</summary>
        public Dictionary<string, string> ActivityReporterUsernames { get; set; } = new();

        /// <summary>Gets or sets activity-specific building, floor, and room display data.</summary>
        public Dictionary<string, ActivityLocationDisplayDto> ActivityLocations { get; set; } = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>Gets or sets caller details keyed by activity ID for activities with matching caller details.</summary>
        public Dictionary<string, string> ActivityCallerDetails { get; set; } = new();

        /// <summary>Gets or sets NFIRS code and type text keyed by activity ID.</summary>
        public Dictionary<string, string> ActivityNfirsDescriptions { get; set; } = new();

        /// <summary>Gets or sets the primary and associated buildings.</summary>
        public List<Buildings> Buildings { get; set; } = new();

        /// <summary>Gets or sets the associated floors.</summary>
        public List<Floors> Floors { get; set; } = new();

        /// <summary>Gets or sets the associated rooms.</summary>
        public List<Rooms> Rooms { get; set; } = new();

        /// <summary>Gets or sets the child/linked activities for this incident.</summary>
        public List<Activites> Activities { get; set; } = new();

        /// <summary>Gets or sets the assigned resource tracker records.</summary>
        public List<ResourceTracker> AssignedResources { get; set; } = new();

        /// <summary>Gets or sets the threaded comments associated with this incident.</summary>
        public List<Comments> Comments { get; set; } = new();

        /// <summary>Gets or sets the associated NFIRS classifications.</summary>
        public List<NFIRS> NfirsRecords { get; set; } = new();

        /// <summary>Gets or sets tenants associated with the incident's selected buildings.</summary>
        public List<Tenants> Tenants { get; set; } = new();

        /// <summary>Gets or sets the series code resolved from the oldest qualifying activity's NFIRS type.</summary>
        public string? NfirsSeriesCode { get; set; }

        /// <summary>Gets or sets the series name resolved from the oldest qualifying activity's NFIRS type.</summary>
        public string? NfirsSeriesName { get; set; }

        /// <summary>Gets or sets the status history entries from RecordStatus/StatusTracker.</summary>
        public List<RecordStatus> StatusHistory { get; set; } = new();
    }

    /// <summary>
    /// Complete Building Catalog projection including floor/room hierarchy, active incidents, activities, and assigned resources.
    /// </summary>
    public class BuildingCatalogItemDto
    {
        /// <summary>Gets or sets the core building record.</summary>
        public Buildings Building { get; set; } = new();

        /// <summary>Gets or sets the floors belonging to this building.</summary>
        public List<Floors> Floors { get; set; } = new();

        /// <summary>Gets or sets the rooms belonging to this building's floors.</summary>
        public List<Rooms> Rooms { get; set; } = new();

        /// <summary>Gets or sets active incidents associated with this building.</summary>
        public List<Incidents> ActiveIncidents { get; set; } = new();

        /// <summary>Gets or sets activities associated with this building.</summary>
        public List<Activites> Activities { get; set; } = new();

        /// <summary>Gets or sets resources currently assigned to this building's incidents/activities.</summary>
        public List<ResourceTracker> AssignedResources { get; set; } = new();
    }

    /// <summary>
    /// Complete Resource Tracker Catalog projection including agency ownership, availability, and incident assignments.
    /// </summary>
    public class ResourceCatalogItemDto
    {
        /// <summary>Gets or sets the core resource tracker record.</summary>
        public ResourceTracker Resource { get; set; } = new();

        /// <summary>Gets or sets the agency resource definition if available.</summary>
        public AgenciesResources? AgencyResource { get; set; }

        /// <summary>Gets or sets the owning agency.</summary>
        public Agencies? Agency { get; set; }

        /// <summary>Gets or sets the status tracker entries for this resource.</summary>
        public List<StatusTracker> StatusTrackers { get; set; } = new();

        /// <summary>Gets or sets incidents this resource is assigned to.</summary>
        public List<Incidents> AssignedIncidents { get; set; } = new();
    }

    /// <summary>
    /// Request model for AppAccounts users creating and submitting an incident intake.
    /// </summary>
    public class CreateIncidentIntakeRequest
    {
        /// <summary>Gets or sets the AppAccounts user identifier submitting the incident.</summary>
        public string ReportedByAccountId { get; set; } = string.Empty;

        /// <summary>Gets or sets the single primary building identifier for intake.</summary>
        public string PrimaryBuildingId { get; set; } = string.Empty;

        /// <summary>Gets or sets optional floor identifiers.</summary>
        public List<string> FloorIds { get; set; } = new();

        /// <summary>Gets or sets optional room identifiers.</summary>
        public List<string> RoomIds { get; set; } = new();

        /// <summary>Gets or sets optional NFIRS identifiers.</summary>
        public List<string> NfirsIds { get; set; } = new();

        /// <summary>Gets or sets optional resource identifiers to assign at intake.</summary>
        public List<string> ResourceIds { get; set; } = new();

        /// <summary>Gets or sets the initial status (defaults to "active").</summary>
        public string Status { get; set; } = "active";

        /// <summary>Gets or sets an optional initial comment.</summary>
        public string? InitialComment { get; set; }
    }

    /// <summary>
    /// Result of an incident intake operation indicating whether a new incident or child activity was created.
    /// </summary>
    public class IncidentIntakeResultDto
    {
        /// <summary>Gets or sets the parent incident (newly created or existing active incident).</summary>
        public Incidents Incident { get; set; } = new();

        /// <summary>Gets or sets the newly created activity (parent or child).</summary>
        public Activites Activity { get; set; } = new();

        /// <summary>Gets or sets whether a new incident was created (false if linked to an existing active incident).</summary>
        public bool CreatedNewIncident { get; set; }
    }

    /// <summary>
    /// Request model for creating a parent or child activity.
    /// </summary>
    public class CreateActivityRequest
    {
        /// <summary>Gets or sets the parent incident identifier.</summary>
        public string IncidentId { get; set; } = string.Empty;

        /// <summary>Gets or sets an optional parent activity identifier for nested child activities.</summary>
        public string? ParentActivityId { get; set; }

        /// <summary>Gets or sets the AppAccounts user identifier creating the activity.</summary>
        public string ReportedByAccountId { get; set; } = string.Empty;

        /// <summary>Gets or sets the status (defaults to "active").</summary>
        public string Status { get; set; } = "active";

        /// <summary>Gets or sets optional NFIRS identifiers (defaults from parent incident if omitted).</summary>
        public List<string>? NfirsIds { get; set; }
    }

    public sealed class CreateIncidentWizardRequest
    {
        public string? ExistingIncidentId { get; set; }
        public string? ProposedIncidentId { get; set; }
        public string ReportedByAccountId { get; set; } = string.Empty;
        public string PrimaryBuildingId { get; set; } = string.Empty;
        public string Status { get; set; } = "active";
        public List<IncidentWizardDetailGroupRequest> DetailGroups { get; set; } = new();
    }

    public sealed class IncidentWizardDetailGroupRequest
    {
        public List<string> NfirsIds { get; set; } = new();
        public string? FloorId { get; set; }
        public string? RoomId { get; set; }
        public string? Comment { get; set; }
        public string AreaStatus { get; set; } = "Open";
    }

    public sealed class IncidentWizardResultDto
    {
        public Incidents Incident { get; set; } = new();
        public List<Activites> Activities { get; set; } = new();
        public bool CreatedNewIncident { get; set; }
    }

    /// <summary>
    /// Request model for assigning or unassigning a resource to an incident or activity.
    /// </summary>
    public class ResourceAssignmentRequest
    {
        /// <summary>Gets or sets the resource tracker identifier.</summary>
        public string ResourceId { get; set; } = string.Empty;

        /// <summary>Gets or sets the target incident or activity identifier.</summary>
        public string TargetId { get; set; } = string.Empty;

        /// <summary>Gets or sets the assignment status (e.g., "active", "pending", "completed").</summary>
        public string AssignmentStatus { get; set; } = "active";
    }

    /// <summary>
    /// Request model for updating status with automatic audit trail recording.
    /// </summary>
    public class UpdateStatusRequest
    {
        /// <summary>Gets or sets the target entity identifier (incident, activity, or resource).</summary>
        public string TargetId { get; set; } = string.Empty;

        /// <summary>Gets or sets the new status (active, pending, completed, cancelled, archived, or custom).</summary>
        public string NewStatus { get; set; } = string.Empty;

        /// <summary>Gets or sets the user identifier performing the status change.</summary>
        public string ChangedByUserId { get; set; } = string.Empty;

        /// <summary>Gets or sets an optional note explaining the status change.</summary>
        public string? Notes { get; set; }
    }

    /// <summary>
    /// Request model for creating a threaded comment on an incident or activity.
    /// </summary>
    public class CreateCommentRequest
    {
        /// <summary>Gets or sets the target incident or activity identifier.</summary>
        public string TargetId { get; set; } = string.Empty;

        /// <summary>Gets or sets an optional parent comment identifier for threading.</summary>
        public string? ParentCommentId { get; set; }

        /// <summary>Gets or sets the author user identifier.</summary>
        public string AuthorId { get; set; } = string.Empty;

        /// <summary>Gets or sets the comment body text.</summary>
        public string Body { get; set; } = string.Empty;
    }

    /// <summary>
    /// Request model for updating an existing comment.
    /// </summary>
    public class UpdateCommentRequest
    {
        /// <summary>Gets or sets the comment identifier.</summary>
        public string CommentId { get; set; } = string.Empty;

        /// <summary>Gets or sets the updated comment body text.</summary>
        public string Body { get; set; } = string.Empty;
    }
}


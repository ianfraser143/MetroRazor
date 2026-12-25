#nullable enable
using BlazorApp.Application.Models.v2.DMS;
using BlazorApp.Domain.Models.v2;

namespace BlazorApp.Application.Common.v2.Interfaces
{
    /// <summary>
    /// Defines the Department Management System (DMS) repository contract covering Incident Catalog,
    /// Building Catalog, Resource Tracker Catalog, Search &amp; Filtering, Activity Management,
    /// Resource Assignment, Status Tracking, and Threaded Comments.
    /// </summary>
    public interface IDMSRepository
    {
        // 1. Incident Catalog & 4. Search
        /// <summary>Retrieves a paginated, filtered, and sorted list of incidents with complete related details.</summary>
        Task<PagedResult<IncidentCatalogItemDto>> GetIncidentCatalogAsync(IncidentSearchFilter filter, CancellationToken cancellationToken = default);
        Task<IncidentChangeToken> GetIncidentChangeTokenAsync(IncidentSearchFilter filter, CancellationToken cancellationToken = default);

        /// <summary>Retrieves a single incident with complete details by its identifier.</summary>
        Task<IncidentCatalogItemDto?> GetIncidentByIdAsync(string incidentId, CancellationToken cancellationToken = default);

        // 2. Building Catalog & 4. Search
        /// <summary>Retrieves a paginated and filtered list of buildings with floor/room hierarchies, active incidents, activities, and resources.</summary>
        Task<PagedResult<BuildingCatalogItemDto>> GetBuildingCatalogAsync(BuildingSearchFilter filter, CancellationToken cancellationToken = default);

        // 3. Resource Tracker Catalog & 4. Search
        /// <summary>Retrieves a paginated and filtered list of resources with agency ownership, status, and assignments.</summary>
        Task<PagedResult<ResourceCatalogItemDto>> GetResourceCatalogAsync(ResourceSearchFilter filter, CancellationToken cancellationToken = default);

        // 5. Activity Management
        /// <summary>
        /// Submits an incident intake from an AppAccounts user. Creates a new incident if the primary building
        /// has no active activities, or creates a child activity linked to the existing active incident.
        /// </summary>
        Task<IncidentIntakeResultDto> SubmitIncidentIntakeAsync(CreateIncidentIntakeRequest request, CancellationToken cancellationToken = default);
        Task<IncidentIntakeResultDto> CreateIncidentWorkflowAsync(CreateIncidentIntakeRequest request, CancellationToken cancellationToken = default);
        Task<IncidentWizardResultDto> CreateIncidentWizardAsync(CreateIncidentWizardRequest request, CancellationToken cancellationToken = default);

        /// <summary>Creates a parent or child activity, copying default values from the parent incident.</summary>
        Task<Activites> CreateActivityAsync(CreateActivityRequest request, CancellationToken cancellationToken = default);

        // 6. Resource Assignment
        /// <summary>Assigns a resource to an incident or activity and updates assignment tracking.</summary>
        Task<bool> AssignResourceAsync(ResourceAssignmentRequest request, CancellationToken cancellationToken = default);

        /// <summary>Unassigns a resource from an incident or activity.</summary>
        Task<bool> UnassignResourceAsync(ResourceAssignmentRequest request, CancellationToken cancellationToken = default);

        // 7. Status Tracking
        /// <summary>Updates the status of an incident, activity, or resource and records an audit trail entry.</summary>
        Task<RecordStatus> UpdateStatusAsync(UpdateStatusRequest request, CancellationToken cancellationToken = default);

        /// <summary>Retrieves all administrative status definitions.</summary>
        Task<List<RecordStatus>> GetAllStatusesAsync(CancellationToken cancellationToken = default);

        // 8. Incident Comments
        /// <summary>Creates a threaded comment on an incident or activity.</summary>
        Task<Comments> CreateCommentAsync(CreateCommentRequest request, CancellationToken cancellationToken = default);

        /// <summary>Updates an existing comment's body and timestamp.</summary>
        Task<Comments?> UpdateCommentAsync(UpdateCommentRequest request, CancellationToken cancellationToken = default);

        /// <summary>Deletes a comment by its identifier.</summary>
        Task<bool> DeleteCommentAsync(string commentId, CancellationToken cancellationToken = default);

        /// <summary>Retrieves all comments for a given incident or activity.</summary>
        Task<List<Comments>> GetCommentsByTargetAsync(string targetId, CancellationToken cancellationToken = default);

        Task<PagedResult<Incidents>> GetPagedIncidentsAsync(IncidentSearchFilter filter, CancellationToken cancellationToken = default);
        Task<List<Incidents>> SearchIncidentsAsync(IncidentSearchFilter filter, CancellationToken cancellationToken = default);
        Task<Incidents> CreateIncidentAsync(Incidents incident, CancellationToken cancellationToken = default);
        Task UpdateIncidentAsync(Incidents incident, CancellationToken cancellationToken = default);
        Task CloseIncidentAsync(string incidentId, string userId, CancellationToken cancellationToken = default);
        Task ReopenIncidentAsync(string incidentId, string userId, CancellationToken cancellationToken = default);

        Task<List<Activites>> GetActivitiesAsync(string incidentId, CancellationToken cancellationToken = default);
        Task UpdateActivityAsync(Activites activity, CancellationToken cancellationToken = default);
        Task<List<RecordStatus>> GetStatusesAsync(CancellationToken cancellationToken = default);
        Task<RecordStatus> CreateStatusAsync(RecordStatus status, CancellationToken cancellationToken = default);
        Task UpdateStatusAsync(RecordStatus status, CancellationToken cancellationToken = default);
        Task<List<StatusTracker>> GetStatusHistoryAsync(string incidentId, CancellationToken cancellationToken = default);
        Task CreateStatusHistoryAsync(StatusTracker statusHistory, CancellationToken cancellationToken = default);
        Task<List<AgenciesResources>> GetAvailableResourcesAsync(string? search = null, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<LiveSceneBuildingOptionDto>> GetLiveSceneBuildingsAsync(string? search = null, CancellationToken cancellationToken = default);
        Task<LiveSceneSummaryDto> GetLiveSceneSummaryAsync(LiveSceneFilterDto filter, CancellationToken cancellationToken = default);
        Task ReleaseResourceAsync(string resourceId, CancellationToken cancellationToken = default);
        Task<List<AppAccounts>> SearchUsersAsync(string? search = null, CancellationToken cancellationToken = default);
        Task AssignUserAsync(string incidentId, string userId, string role, CancellationToken cancellationToken = default);
        Task<List<NFIRS>> SearchNFIRSAsync(string? search = null, CancellationToken cancellationToken = default);
        Task AssignNFIRSAsync(string incidentId, IReadOnlyCollection<string> nfirsIds, CancellationToken cancellationToken = default);
    }
}


#nullable enable
using Asp.Versioning;
using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces.Services;
using BlazorApp.Application.Models.v2.DMS;
using BlazorApp.Application.Queries.v2;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;

namespace BlazorApp.Api.Controllers.v2
{
    /// <summary>
    /// Department Management System (DMS) API v2 controller exposing Incident Catalog, Building Catalog,
    /// Resource Tracker Catalog, Incident Intake, Activity Management, Resource Assignment, Status Tracking,
    /// and Threaded Comments endpoints.
    /// </summary>
    [ApiController]
    [ApiVersion("2.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class DMSController : ControllerBase
    {
        private readonly ILiteBus _bus;
        private readonly ILiveSceneService _liveSceneService;

        /// <summary>Initializes a new instance of <see cref="DMSController"/>.</summary>
        public DMSController(ILiteBus bus, ILiveSceneService liveSceneService)
        {
            _bus = bus;
            _liveSceneService = liveSceneService;
        }

        [HttpGet("live-scene/buildings")]
        public async Task<ActionResult<IReadOnlyList<LiveSceneBuildingOptionDto>>> GetLiveSceneBuildings([FromQuery] string? search = null, CancellationToken cancellationToken = default)
        {
            return Ok(await _liveSceneService.GetBuildingsAsync(search, cancellationToken));
        }

        [HttpPost("live-scene/summary")]
        public async Task<ActionResult<LiveSceneSummaryDto>> GetLiveSceneSummary([FromBody] LiveSceneFilterDto filter, CancellationToken cancellationToken = default)
        {
            return Ok(await _liveSceneService.GetSummaryAsync(filter, cancellationToken));
        }

        /// <summary>Searches and retrieves a paginated Incident Catalog.</summary>
        [HttpGet("incidents")]
        public async Task<ActionResult<PagedResult<IncidentCatalogItemDto>>> GetIncidentCatalog([FromQuery] IncidentSearchFilter filter)
        {
            var result = await _bus.QueryAsync(new GetIncidentCatalogQuery(filter));
            return Ok(result);
        }

        [HttpPost("incidents/wizard")]
        public async Task<ActionResult<IncidentWizardResultDto>> CreateIncidentWizard([FromBody] CreateIncidentWizardRequest request)
        {
            if (!ObjectId.TryParse(request.ReportedByAccountId, out _))
                return BadRequest("ReportedByAccountId must be a valid appAccounts ObjectId.");

            var result = await _bus.QueryAsync(new CreateIncidentWizardCommand(request));
            return Ok(result);
        }

        /// <summary>Retrieves complete details for a single incident by ID.</summary>
        [HttpGet("incidents/{id}")]
        public async Task<ActionResult<IncidentCatalogItemDto>> GetIncidentById(string id)
        {
            var result = await _bus.QueryAsync(new GetIncidentCatalogByIdQuery(id));
            return result is null ? NotFound() : Ok(result);
        }

        /// <summary>Searches and retrieves a paginated Building Catalog.</summary>
        [HttpGet("buildings")]
        public async Task<ActionResult<PagedResult<BuildingCatalogItemDto>>> GetBuildingCatalog([FromQuery] BuildingSearchFilter filter)
        {
            var result = await _bus.QueryAsync(new GetBuildingCatalogQuery(filter));
            return Ok(result);
        }

        /// <summary>Searches and retrieves a paginated Resource Tracker Catalog.</summary>
        [HttpGet("resources")]
        public async Task<ActionResult<PagedResult<ResourceCatalogItemDto>>> GetResourceCatalog([FromQuery] ResourceSearchFilter filter)
        {
            var result = await _bus.QueryAsync(new GetResourceCatalogQuery(filter));
            return Ok(result);
        }

        /// <summary>Submits a new incident intake (creates a new incident or links a child activity to an active building incident).</summary>
        [HttpPost("incidents/intake")]
        public async Task<ActionResult<IncidentIntakeResultDto>> SubmitIncidentIntake([FromBody] CreateIncidentIntakeRequest request)
        {
            var result = await _bus.QueryAsync(new SubmitIncidentIntakeCommand(request));
            return Ok(result);
        }

        /// <summary>Creates a parent or child activity linked to an incident.</summary>
        [HttpPost("activities")]
        public async Task<ActionResult<Activites>> CreateActivity([FromBody] CreateActivityRequest request)
        {
            var result = await _bus.QueryAsync(new CreateDmsActivityCommand(request));
            return Ok(result);
        }

        /// <summary>Assigns a resource to an incident or activity.</summary>
        [HttpPost("resources/assign")]
        public async Task<ActionResult<bool>> AssignResource([FromBody] ResourceAssignmentRequest request)
        {
            var result = await _bus.QueryAsync(new AssignDmsResourceCommand(request));
            return Ok(result);
        }

        /// <summary>Unassigns a resource from an incident or activity.</summary>
        [HttpPost("resources/unassign")]
        public async Task<ActionResult<bool>> UnassignResource([FromBody] ResourceAssignmentRequest request)
        {
            var result = await _bus.QueryAsync(new UnassignDmsResourceCommand(request));
            return Ok(result);
        }

        /// <summary>Updates status and records an audit trail entry.</summary>
        [HttpPost("statuses")]
        public async Task<ActionResult<RecordStatus>> UpdateStatus([FromBody] UpdateStatusRequest request)
        {
            var result = await _bus.QueryAsync(new UpdateDmsStatusCommand(request));
            return Ok(result);
        }

        /// <summary>Retrieves all administrative status definitions.</summary>
        [HttpGet("statuses")]
        public async Task<ActionResult<List<RecordStatus>>> GetAllStatuses()
        {
            var result = await _bus.QueryAsync(new GetDmsStatusesQuery());
            return Ok(result);
        }

        /// <summary>Retrieves all comments for a given incident or activity.</summary>
        [HttpGet("comments/{targetId}")]
        public async Task<ActionResult<List<Comments>>> GetComments(string targetId)
        {
            var result = await _bus.QueryAsync(new GetDmsCommentsByTargetQuery(targetId));
            return Ok(result);
        }

        /// <summary>Creates a threaded comment on an incident or activity.</summary>
        [HttpPost("comments")]
        public async Task<ActionResult<Comments>> CreateComment([FromBody] CreateCommentRequest request)
        {
            var result = await _bus.QueryAsync(new CreateDmsCommentCommand(request));
            return Ok(result);
        }

        /// <summary>Updates an existing comment.</summary>
        [HttpPut("comments")]
        public async Task<ActionResult<Comments>> UpdateComment([FromBody] UpdateCommentRequest request)
        {
            var result = await _bus.QueryAsync(new UpdateDmsCommentCommand(request));
            return result is null ? NotFound() : Ok(result);
        }

        /// <summary>Deletes a comment by its identifier.</summary>
        [HttpDelete("comments/{commentId}")]
        public async Task<ActionResult<bool>> DeleteComment(string commentId)
        {
            var result = await _bus.QueryAsync(new DeleteDmsCommentCommand(commentId));
            return result ? Ok(true) : NotFound();
        }
    }
}


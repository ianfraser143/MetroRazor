#nullable enable
using BlazorApp.Application.Models.v2.DMS;
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    /// <summary>Command to submit an incident intake from an AppAccounts user.</summary>
    public record SubmitIncidentIntakeCommand(CreateIncidentIntakeRequest Request) : IQuery<IncidentIntakeResultDto>;

    /// <summary>Command to create a parent or child activity linked to an incident.</summary>
    public record CreateDmsActivityCommand(CreateActivityRequest Request) : IQuery<Activites>;

    public record CreateIncidentWizardCommand(CreateIncidentWizardRequest Request) : IQuery<IncidentWizardResultDto>;

    /// <summary>Command to assign a resource to an incident or activity.</summary>
    public record AssignDmsResourceCommand(ResourceAssignmentRequest Request) : IQuery<bool>;

    /// <summary>Command to unassign a resource from an incident or activity.</summary>
    public record UnassignDmsResourceCommand(ResourceAssignmentRequest Request) : IQuery<bool>;

    /// <summary>Command to update status with automatic audit trail recording.</summary>
    public record UpdateDmsStatusCommand(UpdateStatusRequest Request) : IQuery<RecordStatus>;

    /// <summary>Command to create a threaded comment on an incident or activity.</summary>
    public record CreateDmsCommentCommand(CreateCommentRequest Request) : IQuery<Comments>;

    /// <summary>Command to update an existing comment.</summary>
    public record UpdateDmsCommentCommand(UpdateCommentRequest Request) : IQuery<Comments?>;

    /// <summary>Command to delete a comment by its identifier.</summary>
    public record DeleteDmsCommentCommand(string CommentId) : IQuery<bool>;
}

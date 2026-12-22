#nullable enable
using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Models.v2.DMS;
using BlazorApp.Application.Queries.v2;
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Handlers.v2
{
    /// <summary>Handles <see cref="GetIncidentCatalogQuery"/>.</summary>
    public class GetIncidentCatalogQueryHandler : IQueryHandler<GetIncidentCatalogQuery, PagedResult<IncidentCatalogItemDto>>
    {
        private readonly IDMSRepository _repository;
        public GetIncidentCatalogQueryHandler(IDMSRepository repository) => _repository = repository;
        public Task<PagedResult<IncidentCatalogItemDto>> HandleAsync(GetIncidentCatalogQuery query) =>
            _repository.GetIncidentCatalogAsync(query.Filter);
    }

    public class CreateIncidentWizardCommandHandler : IQueryHandler<CreateIncidentWizardCommand, IncidentWizardResultDto>
    {
        private readonly IDMSRepository _repository;
        public CreateIncidentWizardCommandHandler(IDMSRepository repository) => _repository = repository;
        public Task<IncidentWizardResultDto> HandleAsync(CreateIncidentWizardCommand command) =>
            _repository.CreateIncidentWizardAsync(command.Request);
    }

    /// <summary>Handles <see cref="GetIncidentCatalogByIdQuery"/>.</summary>
    public class GetIncidentCatalogByIdQueryHandler : IQueryHandler<GetIncidentCatalogByIdQuery, IncidentCatalogItemDto?>
    {
        private readonly IDMSRepository _repository;
        public GetIncidentCatalogByIdQueryHandler(IDMSRepository repository) => _repository = repository;
        public Task<IncidentCatalogItemDto?> HandleAsync(GetIncidentCatalogByIdQuery query) =>
            _repository.GetIncidentByIdAsync(query.IncidentId);
    }

    /// <summary>Handles <see cref="GetBuildingCatalogQuery"/>.</summary>
    public class GetBuildingCatalogQueryHandler : IQueryHandler<GetBuildingCatalogQuery, PagedResult<BuildingCatalogItemDto>>
    {
        private readonly IDMSRepository _repository;
        public GetBuildingCatalogQueryHandler(IDMSRepository repository) => _repository = repository;
        public Task<PagedResult<BuildingCatalogItemDto>> HandleAsync(GetBuildingCatalogQuery query) =>
            _repository.GetBuildingCatalogAsync(query.Filter);
    }

    /// <summary>Handles <see cref="GetResourceCatalogQuery"/>.</summary>
    public class GetResourceCatalogQueryHandler : IQueryHandler<GetResourceCatalogQuery, PagedResult<ResourceCatalogItemDto>>
    {
        private readonly IDMSRepository _repository;
        public GetResourceCatalogQueryHandler(IDMSRepository repository) => _repository = repository;
        public Task<PagedResult<ResourceCatalogItemDto>> HandleAsync(GetResourceCatalogQuery query) =>
            _repository.GetResourceCatalogAsync(query.Filter);
    }

    /// <summary>Handles <see cref="GetDmsStatusesQuery"/>.</summary>
    public class GetDmsStatusesQueryHandler : IQueryHandler<GetDmsStatusesQuery, List<RecordStatus>>
    {
        private readonly IDMSRepository _repository;
        public GetDmsStatusesQueryHandler(IDMSRepository repository) => _repository = repository;
        public Task<List<RecordStatus>> HandleAsync(GetDmsStatusesQuery query) =>
            _repository.GetAllStatusesAsync();
    }

    /// <summary>Handles <see cref="GetDmsCommentsByTargetQuery"/>.</summary>
    public class GetDmsCommentsByTargetQueryHandler : IQueryHandler<GetDmsCommentsByTargetQuery, List<Comments>>
    {
        private readonly IDMSRepository _repository;
        public GetDmsCommentsByTargetQueryHandler(IDMSRepository repository) => _repository = repository;
        public Task<List<Comments>> HandleAsync(GetDmsCommentsByTargetQuery query) =>
            _repository.GetCommentsByTargetAsync(query.TargetId);
    }

    /// <summary>Handles <see cref="SubmitIncidentIntakeCommand"/>.</summary>
    public class SubmitIncidentIntakeCommandHandler : IQueryHandler<SubmitIncidentIntakeCommand, IncidentIntakeResultDto>
    {
        private readonly IDMSRepository _repository;
        public SubmitIncidentIntakeCommandHandler(IDMSRepository repository) => _repository = repository;
        public Task<IncidentIntakeResultDto> HandleAsync(SubmitIncidentIntakeCommand command) =>
            _repository.SubmitIncidentIntakeAsync(command.Request);
    }

    /// <summary>Handles <see cref="CreateDmsActivityCommand"/>.</summary>
    public class CreateDmsActivityCommandHandler : IQueryHandler<CreateDmsActivityCommand, Activites>
    {
        private readonly IDMSRepository _repository;
        public CreateDmsActivityCommandHandler(IDMSRepository repository) => _repository = repository;
        public Task<Activites> HandleAsync(CreateDmsActivityCommand command) =>
            _repository.CreateActivityAsync(command.Request);
    }

    /// <summary>Handles <see cref="AssignDmsResourceCommand"/>.</summary>
    public class AssignDmsResourceCommandHandler : IQueryHandler<AssignDmsResourceCommand, bool>
    {
        private readonly IDMSRepository _repository;
        public AssignDmsResourceCommandHandler(IDMSRepository repository) => _repository = repository;
        public Task<bool> HandleAsync(AssignDmsResourceCommand command) =>
            _repository.AssignResourceAsync(command.Request);
    }

    /// <summary>Handles <see cref="UnassignDmsResourceCommand"/>.</summary>
    public class UnassignDmsResourceCommandHandler : IQueryHandler<UnassignDmsResourceCommand, bool>
    {
        private readonly IDMSRepository _repository;
        public UnassignDmsResourceCommandHandler(IDMSRepository repository) => _repository = repository;
        public Task<bool> HandleAsync(UnassignDmsResourceCommand command) =>
            _repository.UnassignResourceAsync(command.Request);
    }

    /// <summary>Handles <see cref="UpdateDmsStatusCommand"/>.</summary>
    public class UpdateDmsStatusCommandHandler : IQueryHandler<UpdateDmsStatusCommand, RecordStatus>
    {
        private readonly IDMSRepository _repository;
        public UpdateDmsStatusCommandHandler(IDMSRepository repository) => _repository = repository;
        public Task<RecordStatus> HandleAsync(UpdateDmsStatusCommand command) =>
            _repository.UpdateStatusAsync(command.Request);
    }

    /// <summary>Handles <see cref="CreateDmsCommentCommand"/>.</summary>
    public class CreateDmsCommentCommandHandler : IQueryHandler<CreateDmsCommentCommand, Comments>
    {
        private readonly IDMSRepository _repository;
        public CreateDmsCommentCommandHandler(IDMSRepository repository) => _repository = repository;
        public Task<Comments> HandleAsync(CreateDmsCommentCommand command) =>
            _repository.CreateCommentAsync(command.Request);
    }

    /// <summary>Handles <see cref="UpdateDmsCommentCommand"/>.</summary>
    public class UpdateDmsCommentCommandHandler : IQueryHandler<UpdateDmsCommentCommand, Comments?>
    {
        private readonly IDMSRepository _repository;
        public UpdateDmsCommentCommandHandler(IDMSRepository repository) => _repository = repository;
        public Task<Comments?> HandleAsync(UpdateDmsCommentCommand command) =>
            _repository.UpdateCommentAsync(command.Request);
    }

    /// <summary>Handles <see cref="DeleteDmsCommentCommand"/>.</summary>
    public class DeleteDmsCommentCommandHandler : IQueryHandler<DeleteDmsCommentCommand, bool>
    {
        private readonly IDMSRepository _repository;
        public DeleteDmsCommentCommandHandler(IDMSRepository repository) => _repository = repository;
        public Task<bool> HandleAsync(DeleteDmsCommentCommand command) =>
            _repository.DeleteCommentAsync(command.CommentId);
    }
}


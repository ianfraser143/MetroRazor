using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Models.v2.DMS;

namespace BlazorApp.Application.Services.v2;

public sealed class IncidentManagementService
{
    private readonly IDMSRepository _repository;

    public IncidentManagementService(IDMSRepository repository) => _repository = repository;

    public Task<PagedResult<IncidentCatalogItemDto>> SearchAsync(IncidentSearchViewModel search, CancellationToken cancellationToken = default) =>
        _repository.GetIncidentCatalogAsync(search.ToFilter(), cancellationToken);

    public async Task<IncidentDetailsViewModel?> GetDetailsAsync(string incidentId, CancellationToken cancellationToken = default)
    {
        var catalog = await _repository.GetIncidentByIdAsync(incidentId, cancellationToken);
        if (catalog is null) return null;


        var xx = new IncidentDetailsViewModel
        {
            Catalog = catalog,
            StatusHistory = await _repository.GetStatusHistoryAsync(incidentId, cancellationToken),
            Comments = await _repository.GetCommentsByTargetAsync(incidentId, cancellationToken)
        };

        return new IncidentDetailsViewModel
        {
            Catalog = catalog,
            StatusHistory = await _repository.GetStatusHistoryAsync(incidentId, cancellationToken),
            Comments = await _repository.GetCommentsByTargetAsync(incidentId, cancellationToken)
        };
    }

    public async Task<IncidentWizardResult> CreateAsync(IncidentWizardViewModel model, CancellationToken cancellationToken = default)
    {
        var request = new CreateIncidentIntakeRequest
        {
            ReportedByAccountId = model.SubmittedBy ?? string.Empty,
            PrimaryBuildingId = model.BuildingId ?? string.Empty,
            FloorIds = model.FloorId is null ? [] : [model.FloorId],
            RoomIds = model.RoomId is null ? [] : [model.RoomId],
            NfirsIds = model.NfirsIds,
            ResourceIds = model.ResourceIds,
            Status = string.IsNullOrWhiteSpace(model.Incident.Status) ? "New" : model.Incident.Status,
            InitialComment = model.InitialComments
        };
        var result = await _repository.CreateIncidentWorkflowAsync(request, cancellationToken);
        return new IncidentWizardResult { Incident = result.Incident, Activity = result.Activity };
    }

    public Task CloseAsync(string incidentId, string userId, CancellationToken cancellationToken = default) =>
        _repository.CloseIncidentAsync(incidentId, userId, cancellationToken);

    public Task ReopenAsync(string incidentId, string userId, CancellationToken cancellationToken = default) =>
        _repository.ReopenIncidentAsync(incidentId, userId, cancellationToken);
}

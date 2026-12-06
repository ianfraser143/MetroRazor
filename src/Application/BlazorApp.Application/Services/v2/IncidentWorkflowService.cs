using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Models.v2.DMS;

namespace BlazorApp.Application.Services.v2;

public sealed class IncidentWorkflowService
{
    private readonly IDMSRepository _repository;
    public IncidentWorkflowService(IDMSRepository repository) => _repository = repository;

    public Task<IncidentIntakeResultDto> OpenAsync(CreateIncidentIntakeRequest request, CancellationToken cancellationToken = default) =>
        _repository.CreateIncidentWorkflowAsync(request, cancellationToken);

    public Task CloseAsync(string incidentId, string userId, CancellationToken cancellationToken = default) =>
        _repository.CloseIncidentAsync(incidentId, userId, cancellationToken);

    public Task ReopenAsync(string incidentId, string userId, CancellationToken cancellationToken = default) =>
        _repository.ReopenIncidentAsync(incidentId, userId, cancellationToken);
}

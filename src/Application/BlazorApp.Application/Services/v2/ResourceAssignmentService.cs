using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Models.v2.DMS;
using BlazorApp.Domain.Models.v2;

namespace BlazorApp.Application.Services.v2;

public sealed class ResourceAssignmentService
{
    private readonly IDMSRepository _repository;
    public ResourceAssignmentService(IDMSRepository repository) => _repository = repository;

    public Task<List<AgenciesResources>> SearchAvailableAsync(string? search = null, CancellationToken cancellationToken = default) =>
        _repository.GetAvailableResourcesAsync(search, cancellationToken);

    public Task<bool> AssignAsync(string incidentId, string resourceId, CancellationToken cancellationToken = default) =>
        _repository.AssignResourceAsync(new ResourceAssignmentRequest { TargetId = incidentId, ResourceId = resourceId }, cancellationToken);

    public Task ReleaseAsync(string resourceId, CancellationToken cancellationToken = default) =>
        _repository.ReleaseResourceAsync(resourceId, cancellationToken);
}

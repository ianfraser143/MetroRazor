using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Models.v2.DMS;
using BlazorApp.Domain.Models.v2;

namespace BlazorApp.Application.Services.v2;

public sealed class StatusTrackingService
{
    private readonly IDMSRepository _repository;
    public StatusTrackingService(IDMSRepository repository) => _repository = repository;

    public Task<List<RecordStatus>> GetStatusesAsync(CancellationToken cancellationToken = default) => _repository.GetStatusesAsync(cancellationToken);
    public Task<List<StatusTracker>> GetHistoryAsync(string incidentId, CancellationToken cancellationToken = default) => _repository.GetStatusHistoryAsync(incidentId, cancellationToken);
    public Task<RecordStatus> CreateAsync(RecordStatus status, CancellationToken cancellationToken = default) => _repository.CreateStatusAsync(status, cancellationToken);
    public Task UpdateAsync(RecordStatus status, CancellationToken cancellationToken = default) => _repository.UpdateStatusAsync(status, cancellationToken);
    public Task<RecordStatus> TransitionAsync(string targetId, string status, string userId, string? notes = null, CancellationToken cancellationToken = default) =>
        _repository.UpdateStatusAsync(new UpdateStatusRequest { TargetId = targetId, NewStatus = status, ChangedByUserId = userId, Notes = notes }, cancellationToken);
}

#nullable enable
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Common.v2.Interfaces.Services;
using BlazorApp.Application.Models.v2.DMS;

namespace BlazorApp.Application.Services.v2;

public sealed class LiveSceneService : ILiveSceneService
{
    private readonly IDMSRepository _repository;

    public LiveSceneService(IDMSRepository repository) => _repository = repository;

    public Task<IReadOnlyList<LiveSceneBuildingOptionDto>> GetBuildingsAsync(
        string? search = null,
        CancellationToken cancellationToken = default) =>
        _repository.GetLiveSceneBuildingsAsync(search, cancellationToken);

    public Task<LiveSceneSummaryDto> GetSummaryAsync(
        LiveSceneFilterDto filter,
        CancellationToken cancellationToken = default) =>
        _repository.GetLiveSceneSummaryAsync(filter, cancellationToken);
}

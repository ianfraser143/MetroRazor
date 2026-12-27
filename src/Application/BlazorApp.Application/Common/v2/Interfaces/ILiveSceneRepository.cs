#nullable enable
using BlazorApp.Application.Models.v2.DMS;

namespace BlazorApp.Application.Common.v2.Interfaces;

public interface ILiveSceneRepository
{
    Task<IReadOnlyList<LiveSceneBuildingOptionDto>> GetBuildingsAsync(
        string? search = null,
        CancellationToken cancellationToken = default);

    Task<LiveSceneSummaryDto> GetSummaryAsync(
        LiveSceneFilterDto filter,
        CancellationToken cancellationToken = default);
}

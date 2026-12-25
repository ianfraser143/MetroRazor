#nullable enable
using BlazorApp.Application.Models.v2.DMS;

namespace BlazorApp.Application.Common.v2.Interfaces.Services;

public interface ILiveSceneService
{
    Task<IReadOnlyList<LiveSceneBuildingOptionDto>> GetBuildingsAsync(string? search = null, CancellationToken cancellationToken = default);
    Task<LiveSceneSummaryDto> GetSummaryAsync(LiveSceneFilterDto filter, CancellationToken cancellationToken = default);
}

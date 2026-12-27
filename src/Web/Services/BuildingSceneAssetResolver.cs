using System.Collections.Concurrent;
using MongoDB.Bson;

namespace BlazorApp.Web.Services;

public sealed record BuildingSceneAssets(string? SitePlanUrl, string? BuildingSvgUrl);

public sealed class BuildingSceneAssetResolver
{
    private static readonly string[] ImageExtensions = [".xml", ".svg", ".png", ".jpg", ".jpeg", ".webp"];
    private readonly string _imagesRoot;
    private readonly ConcurrentDictionary<string, BuildingSceneAssets> _cache = new(StringComparer.OrdinalIgnoreCase);

    public BuildingSceneAssetResolver(IWebHostEnvironment environment)
    {
        _imagesRoot = Path.GetFullPath(Path.Combine(environment.WebRootPath, "images"));
    }

    public BuildingSceneAssets Resolve(string buildingId)
    {
        if (!ObjectId.TryParse(buildingId, out var objectId))
            throw new ArgumentException("A valid building identifier is required.", nameof(buildingId));

        var normalizedId = objectId.ToString();
        return _cache.GetOrAdd(normalizedId, ResolveFiles);
    }

    private BuildingSceneAssets ResolveFiles(string buildingId)
    {
        var sitePlan = FindAsset($"{buildingId}-site_plan");
        var buildingSvg = FindAsset(buildingId);
        return new BuildingSceneAssets(sitePlan, buildingSvg);
    }

    private string? FindAsset(string name)
    {
        foreach (var folder in new[] { _imagesRoot, Path.Combine(_imagesRoot, "svg") })
        {
            foreach (var extension in ImageExtensions)
            {
                var fullPath = Path.GetFullPath(Path.Combine(folder, name + extension));
                if (!fullPath.StartsWith(_imagesRoot + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                    continue;
                if (File.Exists(fullPath))
                    return "/images/" + Path.GetRelativePath(_imagesRoot, fullPath).Replace(Path.DirectorySeparatorChar, '/');
            }
        }

        return null;
    }
}

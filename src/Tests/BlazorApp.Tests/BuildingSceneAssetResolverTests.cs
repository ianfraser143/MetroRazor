using BlazorApp.Web.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.FileProviders;
using MongoDB.Bson;
using Xunit;

namespace BlazorApp.Tests;

public sealed class BuildingSceneAssetResolverTests
{
    [Fact]
    public void ResolvesAssetsByObjectIdAndReturnsNullForMissingFiles()
    {
        var temporaryRoot = Path.Combine(Path.GetTempPath(), $"scene-assets-{Guid.NewGuid():N}");
        var images = Path.Combine(temporaryRoot, "images");
        var svgFolder = Path.Combine(images, "svg");
        Directory.CreateDirectory(svgFolder);
        try
        {
            var buildingId = ObjectId.GenerateNewId().ToString();
            File.WriteAllText(Path.Combine(svgFolder, $"{buildingId}-site_plan.svg"), "<svg />");
            File.WriteAllText(Path.Combine(svgFolder, $"{buildingId}.svg"), "<svg />");

            var resolver = new BuildingSceneAssetResolver(new TestWebHostEnvironment { WebRootPath = temporaryRoot });
            var assets = resolver.Resolve(buildingId);
            var missingAssets = resolver.Resolve(ObjectId.GenerateNewId().ToString());

            Assert.Equal($"/images/svg/{buildingId}-site_plan.svg", assets.SitePlanUrl);
            Assert.Equal($"/images/svg/{buildingId}.svg", assets.BuildingSvgUrl);
            Assert.Null(missingAssets.SitePlanUrl);
            Assert.Null(missingAssets.BuildingSvgUrl);
        }
        finally
        {
            Directory.Delete(temporaryRoot, recursive: true);
        }
    }

    private sealed class TestWebHostEnvironment : IWebHostEnvironment
    {
        public string ApplicationName { get; set; } = nameof(BuildingSceneAssetResolverTests);
        public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
        public string WebRootPath { get; set; } = string.Empty;
        public string EnvironmentName { get; set; } = "Development";
        public string ContentRootPath { get; set; } = string.Empty;
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }
}

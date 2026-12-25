using BlazorApp.Web.Services;
using Xunit;

namespace BlazorApp.Tests;

public sealed class LiveSceneColorServiceTests
{
    private readonly LiveSceneColorService _service = new();

    [Theory]
    [InlineData("Fire", "#c62828")]
    [InlineData("Medical", "#1565c0")]
    [InlineData("Police", "#d4a900")]
    [InlineData("Hazardous Material", "#ef6c00")]
    [InlineData("Other", "#616161")]
    public void ActivityColorsRemainStable(string activityType, string expected)
    {
        Assert.Equal(expected, _service.ActivityColor(activityType));
    }

    [Theory]
    [InlineData("Active", "#2e7d32")]
    [InlineData("Pending", "#b28704")]
    [InlineData("Resolved", "#757575")]
    [InlineData("Closed", "#212121")]
    public void StatusColorsRemainDistinct(string status, string expected)
    {
        Assert.Equal(expected, _service.StatusColor(status));
    }
}

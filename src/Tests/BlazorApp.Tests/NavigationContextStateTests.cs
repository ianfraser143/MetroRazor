using BlazorApp.Web.State;
using Xunit;

namespace BlazorApp.Tests;

public sealed class NavigationContextStateTests
{
    [Fact]
    public void ChangingBuildingClearsDependentContextButKeepsNewBuilding()
    {
        var state = new NavigationContextState();
        state.SetNavigationContext(new NavigationContextSnapshot
        {
            IncidentId = "507f1f77bcf86cd799439011",
            BuildingId = "507f1f77bcf86cd799439012",
            FloorId = "507f1f77bcf86cd799439013",
            RoomId = "507f1f77bcf86cd799439014",
            ActivityId = "507f1f77bcf86cd799439015",
            TenantId = "507f1f77bcf86cd799439016"
        });

        state.SetBuildingContext("507f1f77bcf86cd799439017");

        Assert.Equal("507f1f77bcf86cd799439017", state.BuildingId);
        Assert.Null(state.IncidentId);
        Assert.Null(state.FloorId);
        Assert.Null(state.RoomId);
        Assert.Null(state.ActivityId);
        Assert.Null(state.TenantId);
    }

    [Fact]
    public void ChangingFloorClearsRoomActivityAndTenant()
    {
        var state = new NavigationContextState();
        state.SetNavigationContext(new NavigationContextSnapshot
        {
            IncidentId = "507f1f77bcf86cd799439011",
            BuildingId = "507f1f77bcf86cd799439012",
            FloorId = "507f1f77bcf86cd799439013",
            RoomId = "507f1f77bcf86cd799439014",
            ActivityId = "507f1f77bcf86cd799439015",
            TenantId = "507f1f77bcf86cd799439016"
        });

        state.SetFloorContext("507f1f77bcf86cd799439017");

        Assert.Equal("507f1f77bcf86cd799439017", state.FloorId);
        Assert.Equal("507f1f77bcf86cd799439011", state.IncidentId);
        Assert.Null(state.RoomId);
        Assert.Null(state.ActivityId);
        Assert.Null(state.TenantId);
    }

    [Fact]
    public void IncidentOnlyAndActivityOnlyContextsRemainSupported()
    {
        var state = new NavigationContextState();
        state.SetNavigationContext(new NavigationContextSnapshot
        {
            IncidentId = "507f1f77bcf86cd799439011",
            ActivityId = "507f1f77bcf86cd799439012"
        });

        Assert.Equal("507f1f77bcf86cd799439011", state.IncidentId);
        Assert.Equal("507f1f77bcf86cd799439012", state.ActivityId);
        Assert.Null(state.BuildingId);
    }

    [Fact]
    public void StateChangeNotificationIsRaisedOnlyWhenStateChanges()
    {
        var state = new NavigationContextState();
        var changes = 0;
        state.OnChange += (_, _) => changes++;

        state.SetIncidentContext("507f1f77bcf86cd799439011");
        state.SetIncidentContext("507f1f77bcf86cd799439011");
        state.ClearNavigationContext();
        state.ClearNavigationContext();

        Assert.Equal(2, changes);
    }

    [Fact]
    public void NfirsSelectionIsPreservedWithoutAnActivityAndClearedWhenFloorChanges()
    {
        var state = new NavigationContextState();
        state.SetNavigationContext(new NavigationContextSnapshot
        {
            IncidentId = "507f1f77bcf86cd799439011",
            BuildingId = "507f1f77bcf86cd799439012",
            FloorId = "507f1f77bcf86cd799439013",
            NfirsId = "507f1f77bcf86cd799439015"
        });

        Assert.Equal("507f1f77bcf86cd799439015", state.NfirsId);
        state.SetFloorContext("507f1f77bcf86cd799439014");

        Assert.Null(state.NfirsId);
        Assert.Equal("507f1f77bcf86cd799439011", state.IncidentId);
    }
}

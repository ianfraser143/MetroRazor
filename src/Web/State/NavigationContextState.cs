using System;

namespace BlazorApp.Web.State;

public sealed record NavigationContextSnapshot
{
    public string? IncidentId { get; init; }
    public string? BuildingId { get; init; }
    public string? FloorId { get; init; }
    public string? RoomId { get; init; }
    public string? ActivityId { get; init; }
    public string? TenantId { get; init; }
    public int Version { get; init; } = NavigationContextState.CurrentVersion;
}

public sealed class NavigationContextState
{
    public const int CurrentVersion = 1;

    private NavigationContextSnapshot _context = new();

    public event EventHandler? OnChange;

    public string? IncidentId => _context.IncidentId;
    public string? BuildingId => _context.BuildingId;
    public string? FloorId => _context.FloorId;
    public string? RoomId => _context.RoomId;
    public string? ActivityId => _context.ActivityId;
    public string? TenantId => _context.TenantId;
    public bool HasContext => _context.IncidentId is not null ||
                              _context.BuildingId is not null ||
                              _context.FloorId is not null ||
                              _context.RoomId is not null ||
                              _context.ActivityId is not null ||
                              _context.TenantId is not null;

    public NavigationContextSnapshot GetNavigationContext() => _context;

    public void SetNavigationContext(NavigationContextSnapshot context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var normalized = Normalize(context);
        if (normalized == _context)
            return;

        _context = normalized;
        OnChange?.Invoke(this, EventArgs.Empty);
    }

    public void SetIncidentContext(string? incidentId)
    {
        var next = _context with
        {
            IncidentId = NormalizeId(incidentId),
            ActivityId = string.Equals(_context.IncidentId, NormalizeId(incidentId), StringComparison.OrdinalIgnoreCase)
                ? _context.ActivityId
                : null
        };
        SetNavigationContext(next);
    }

    public void SetBuildingContext(string? buildingId)
    {
        var normalized = NormalizeId(buildingId);
        SetNavigationContext(_context with
        {
            BuildingId = normalized,
            IncidentId = string.Equals(_context.BuildingId, normalized, StringComparison.OrdinalIgnoreCase) ? _context.IncidentId : null,
            FloorId = string.Equals(_context.BuildingId, normalized, StringComparison.OrdinalIgnoreCase) ? _context.FloorId : null,
            RoomId = string.Equals(_context.BuildingId, normalized, StringComparison.OrdinalIgnoreCase) ? _context.RoomId : null,
            ActivityId = string.Equals(_context.BuildingId, normalized, StringComparison.OrdinalIgnoreCase) ? _context.ActivityId : null,
            TenantId = string.Equals(_context.BuildingId, normalized, StringComparison.OrdinalIgnoreCase) ? _context.TenantId : null
        });
    }

    public void SetFloorContext(string? floorId)
    {
        var normalized = NormalizeId(floorId);
        SetNavigationContext(_context with
        {
            FloorId = normalized,
            RoomId = string.Equals(_context.FloorId, normalized, StringComparison.OrdinalIgnoreCase) ? _context.RoomId : null,
            ActivityId = string.Equals(_context.FloorId, normalized, StringComparison.OrdinalIgnoreCase) ? _context.ActivityId : null,
            TenantId = string.Equals(_context.FloorId, normalized, StringComparison.OrdinalIgnoreCase) ? _context.TenantId : null
        });
    }

    public void SetRoomContext(string? roomId)
    {
        var normalized = NormalizeId(roomId);
        SetNavigationContext(_context with
        {
            RoomId = normalized,
            TenantId = string.Equals(_context.RoomId, normalized, StringComparison.OrdinalIgnoreCase) ? _context.TenantId : null,
            ActivityId = string.Equals(_context.RoomId, normalized, StringComparison.OrdinalIgnoreCase) ? _context.ActivityId : null
        });
    }

    public void SetActivityContext(string? activityId)
    {
        SetNavigationContext(_context with { ActivityId = NormalizeId(activityId) });
    }

    public void SetTenantContext(string? tenantId)
    {
        SetNavigationContext(_context with { TenantId = NormalizeId(tenantId) });
    }

    public void ClearNavigationContext() => SetNavigationContext(new NavigationContextSnapshot());

    public void ClearIncidentContext() => SetNavigationContext(_context with { IncidentId = null, ActivityId = null });
    public void ClearBuildingContext() => SetNavigationContext(new NavigationContextSnapshot());
    public void ClearFloorContext() => SetNavigationContext(_context with { FloorId = null, RoomId = null, ActivityId = null, TenantId = null });
    public void ClearRoomContext() => SetNavigationContext(_context with { RoomId = null, ActivityId = null, TenantId = null });

    private static NavigationContextSnapshot Normalize(NavigationContextSnapshot context)
    {
        var incidentId = NormalizeId(context.IncidentId);
        var buildingId = NormalizeId(context.BuildingId);
        var floorId = NormalizeId(context.FloorId);
        var roomId = NormalizeId(context.RoomId);
        var activityId = NormalizeId(context.ActivityId);
        var tenantId = NormalizeId(context.TenantId);

        if (incidentId is null)
            activityId = null;
        if (buildingId is null)
            tenantId = null;
        if (roomId is null)
            tenantId = null;

        return new NavigationContextSnapshot
        {
            IncidentId = incidentId,
            BuildingId = buildingId,
            FloorId = floorId,
            RoomId = roomId,
            ActivityId = activityId,
            TenantId = tenantId,
            Version = CurrentVersion
        };
    }

    private static string? NormalizeId(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}

using BlazorApp.Web.State;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.JSInterop;
using MongoDB.Bson;
using System.Security.Claims;
using System.Text.Json;

namespace BlazorApp.Web.Services;

public sealed class NavigationContextService
{
    public const string StorageKey = "MetroRazor.NavigationContext";

    private readonly ProtectedSessionStorage _storage;
    private readonly NavigationContextState _state;
    private readonly AuthenticationStateProvider _authenticationStateProvider;
    private readonly NavigationManager _navigation;
    private readonly ILogger<NavigationContextService> _logger;
    private readonly SemaphoreSlim _restoreLock = new(1, 1);
    private bool _restored;

    public NavigationContextService(
        ProtectedSessionStorage storage,
        NavigationContextState state,
        AuthenticationStateProvider authenticationStateProvider,
        NavigationManager navigation,
        ILogger<NavigationContextService> logger)
    {
        _storage = storage;
        _state = state;
        _authenticationStateProvider = authenticationStateProvider;
        _navigation = navigation;
        _logger = logger;
    }

    public NavigationContextSnapshot GetNavigationContext() => _state.GetNavigationContext();

    public async Task<bool> RestoreAsync(CancellationToken cancellationToken = default)
    {
        await _restoreLock.WaitAsync(cancellationToken);
        try
        {
            if (_restored)
                return true;

            var userKey = await GetUserKeyAsync();
            if (userKey is null)
            {
                _restored = true;
                return false;
            }

            try
            {
                var result = await _storage.GetAsync<StoredNavigationContext>(StorageKey);
                if (!result.Success || result.Value is null)
                {
                    _restored = true;
                    return false;
                }

                var stored = result.Value;
                if (stored.Version != NavigationContextState.CurrentVersion ||
                    !string.Equals(stored.UserKey, userKey, StringComparison.Ordinal))
                {
                    await ClearStorageAsync();
                    _restored = true;
                    return false;
                }

                ValidateContextIdentifiers(stored.Context);

                if (!_state.HasContext)
                    _state.SetNavigationContext(stored.Context);

                _restored = true;
                return true;
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(ex, "Navigation context storage was invalid and has been cleared.");
                await ClearStorageAsync();
                _restored = true;
                return false;
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Navigation context storage contained invalid identifiers and has been cleared.");
                await ClearStorageAsync();
                _restored = true;
                return false;
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogDebug(ex, "Navigation context storage is not available yet.");
                return false;
            }
            catch (JSException ex)
            {
                _logger.LogDebug(ex, "Navigation context storage is not available yet.");
                return false;
            }
        }
        finally
        {
            _restoreLock.Release();
        }
    }

    public async Task SaveAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var userKey = await GetUserKeyAsync();
        if (userKey is null)
        {
            await ClearStorageAsync();
            return;
        }

        try
        {
            await _storage.SetAsync(StorageKey, new StoredNavigationContext
            {
                Version = NavigationContextState.CurrentVersion,
                UserKey = userKey,
                Context = _state.GetNavigationContext()
            });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogDebug(ex, "Navigation context could not be persisted before browser interactivity was available.");
        }
        catch (JSException ex)
        {
            _logger.LogDebug(ex, "Navigation context could not be persisted by browser storage.");
        }
    }

    public async Task ClearAsync()
    {
        _state.ClearNavigationContext();
        await ClearStorageAsync();
        _restored = true;
    }

    public Task NavigateToIncidentAsync(string incidentId, CancellationToken cancellationToken = default) =>
        NavigateAsync(new NavigationContextSnapshot { IncidentId = ValidateId(incidentId, nameof(incidentId)) }, "/incident-management/incidents", cancellationToken);

    public Task NavigateToIncidentDetailsAsync(string incidentId, CancellationToken cancellationToken = default) =>
        NavigateToIncidentAsync(incidentId, cancellationToken);

    public Task NavigateToLiveSceneAsync(
        string? incidentId = null,
        string? buildingId = null,
        string? floorId = null,
        string? roomId = null,
        CancellationToken cancellationToken = default) =>
        NavigateAsync(new NavigationContextSnapshot
        {
            IncidentId = ValidateOptionalId(incidentId, nameof(incidentId)),
            BuildingId = ValidateOptionalId(buildingId, nameof(buildingId)),
            FloorId = ValidateOptionalId(floorId, nameof(floorId)),
            RoomId = ValidateOptionalId(roomId, nameof(roomId))
        }, "/incident-management/live-scene", cancellationToken);

    public Task NavigateToSceneExplorerAsync(
        string? buildingId = null,
        string? floorId = null,
        string? roomId = null,
        string? tenantId = null,
        string? incidentId = null,
        string? activityId = null,
        string? nfirsId = null,
        CancellationToken cancellationToken = default) =>
        NavigateAsync(new NavigationContextSnapshot
        {
            BuildingId = ValidateOptionalId(buildingId, nameof(buildingId)),
            FloorId = ValidateOptionalId(floorId, nameof(floorId)),
            RoomId = ValidateOptionalId(roomId, nameof(roomId)),
            TenantId = ValidateOptionalId(tenantId, nameof(tenantId)),
            IncidentId = ValidateOptionalId(incidentId, nameof(incidentId)),
            ActivityId = ValidateOptionalId(activityId, nameof(activityId)),
            NfirsId = ValidateOptionalId(nfirsId, nameof(nfirsId))
        }, "/incident-management/scene-explorer", cancellationToken);

    public Task NavigateToIncidentNfirsAsync(
        string incidentId,
        string? buildingId,
        string nfirsId,
        CancellationToken cancellationToken = default) =>
        NavigateAsync(new NavigationContextSnapshot
        {
            IncidentId = ValidateId(incidentId, nameof(incidentId)),
            BuildingId = ValidateOptionalId(buildingId, nameof(buildingId)),
            NfirsId = ValidateId(nfirsId, nameof(nfirsId))
        }, "/incident-management/incidents", cancellationToken);

    public Task NavigateToBuildingAsync(string buildingId, CancellationToken cancellationToken = default) =>
        NavigateAsync(new NavigationContextSnapshot { BuildingId = ValidateId(buildingId, nameof(buildingId)) }, "/dms/buildings", cancellationToken);

    public Task NavigateToFloorAsync(string buildingId, string floorId, CancellationToken cancellationToken = default) =>
        NavigateAsync(new NavigationContextSnapshot
        {
            BuildingId = ValidateId(buildingId, nameof(buildingId)),
            FloorId = ValidateId(floorId, nameof(floorId))
        }, "/dms/floors", cancellationToken);

    public Task NavigateToRoomAsync(string buildingId, string floorId, string roomId, CancellationToken cancellationToken = default) =>
        NavigateAsync(new NavigationContextSnapshot
        {
            BuildingId = ValidateId(buildingId, nameof(buildingId)),
            FloorId = ValidateId(floorId, nameof(floorId)),
            RoomId = ValidateId(roomId, nameof(roomId))
        }, "/dms/rooms", cancellationToken);

    public Task NavigateToActivityAsync(string incidentId, string activityId, CancellationToken cancellationToken = default) =>
        NavigateAsync(new NavigationContextSnapshot
        {
            IncidentId = ValidateId(incidentId, nameof(incidentId)),
            ActivityId = ValidateId(activityId, nameof(activityId))
        }, "/dms/activites", cancellationToken);

    public async Task SetNavigationContextAsync(NavigationContextSnapshot context, CancellationToken cancellationToken = default)
    {
        ValidateContextIdentifiers(context);
        _state.SetNavigationContext(context);
        await SaveAsync(cancellationToken);
    }

    private async Task NavigateAsync(NavigationContextSnapshot context, string target, CancellationToken cancellationToken)
    {
        await SetNavigationContextAsync(context, cancellationToken);
        _navigation.NavigateTo(target);
    }

    private async Task<string?> GetUserKeyAsync()
    {
        var authenticationState = await _authenticationStateProvider.GetAuthenticationStateAsync();
        var principal = authenticationState.User;
        if (principal.Identity?.IsAuthenticated != true)
            return null;

        return principal.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? principal.FindFirstValue(ClaimTypes.Name)
            ?? principal.Identity.Name;
    }

    private async Task ClearStorageAsync()
    {
        try
        {
            await _storage.DeleteAsync(StorageKey);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogDebug(ex, "Navigation context storage could not be cleared before browser interactivity was available.");
        }
        catch (JSException ex)
        {
            _logger.LogDebug(ex, "Navigation context storage could not be cleared by browser storage.");
        }
    }

    private static string ValidateId(string value, string parameterName)
    {
        var normalized = ValidateOptionalId(value, parameterName);
        return normalized ?? throw new ArgumentException("An identifier is required.", parameterName);
    }

    private static string? ValidateOptionalId(string? value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        var normalized = value.Trim();
        if (!ObjectId.TryParse(normalized, out _))
            throw new ArgumentException($"The {parameterName} value is not a valid identifier.", parameterName);

        return normalized;
    }

    private static void ValidateContextIdentifiers(NavigationContextSnapshot context)
    {
        ValidateOptionalId(context.IncidentId, nameof(context.IncidentId));
        ValidateOptionalId(context.BuildingId, nameof(context.BuildingId));
        ValidateOptionalId(context.FloorId, nameof(context.FloorId));
        ValidateOptionalId(context.RoomId, nameof(context.RoomId));
        ValidateOptionalId(context.ActivityId, nameof(context.ActivityId));
        ValidateOptionalId(context.TenantId, nameof(context.TenantId));
        ValidateOptionalId(context.NfirsId, nameof(context.NfirsId));
    }

    private sealed record StoredNavigationContext
    {
        public int Version { get; init; }
        public string UserKey { get; init; } = string.Empty;
        public NavigationContextSnapshot Context { get; init; } = new();
    }
}

using BlazorApp.Application.Common.RealTime;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.SignalR.Client;

namespace BlazorApp.Web.Services;

public sealed class RealTimeDataSyncService : IAsyncDisposable
{
    private readonly NavigationManager _navigationManager;
    private readonly ILogger<RealTimeDataSyncService> _logger;
    private readonly DataSyncConnectionKey _connectionKey;
    private readonly object _sync = new();
    private readonly Dictionary<Guid, Subscription> _subscriptions = [];
    private readonly CancellationTokenSource _disposeCancellation = new();
    private HubConnection? _connection;
    private Task? _connectionTask;
    private Task? _timerTask;
    private bool _enabled = true;
    private bool _started;

    public RealTimeDataSyncService(
        NavigationManager navigationManager,
        ILogger<RealTimeDataSyncService> logger,
        DataSyncConnectionKey connectionKey)
    {
        _navigationManager = navigationManager;
        _logger = logger;
        _connectionKey = connectionKey;
    }

    public async Task StartAsync(CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            if (_started)
                return;

            _started = true;
        }

        _connection = new HubConnectionBuilder()
            .WithUrl(_navigationManager.ToAbsoluteUri("/hubs/data-sync"), options =>
                options.AccessTokenProvider = () => Task.FromResult<string?>(_connectionKey.Value))
            .WithAutomaticReconnect()
            .Build();
        _connection.On<DataChangeNotification>("DataChanged", notification => DispatchChangeAsync(notification));
        _connection.Reconnecting += error =>
        {
            _logger.LogWarning(error, "Real-time data synchronization is reconnecting.");
            return Task.CompletedTask;
        };
        _connection.Reconnected += connectionId =>
        {
            _logger.LogInformation("Real-time data synchronization reconnected with connection {ConnectionId}.", connectionId);
            return Task.CompletedTask;
        };
        _connection.Closed += error =>
        {
            if (error is not null)
                _logger.LogWarning(error, "Real-time data synchronization connection closed.");
            return Task.CompletedTask;
        };

        _connectionTask = MaintainConnectionAsync(_connection, _disposeCancellation.Token);

        _timerTask = RefreshLoopAsync(_disposeCancellation.Token);
        await Task.CompletedTask;
    }

    private async Task MaintainConnectionAsync(HubConnection connection, CancellationToken cancellationToken)
    {
        var retryDelay = TimeSpan.FromSeconds(2);
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                if (connection.State == HubConnectionState.Disconnected)
                {
                    await connection.StartAsync(cancellationToken);
                    retryDelay = TimeSpan.FromSeconds(2);
                    _logger.LogInformation("Real-time data synchronization connected.");
                }

                await Task.Delay(TimeSpan.FromSeconds(5), cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Real-time data synchronization connection attempt failed. Retrying in {Delay}.", retryDelay);
                try
                {
                    await Task.Delay(retryDelay, cancellationToken);
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    break;
                }
                retryDelay = TimeSpan.FromSeconds(Math.Min(retryDelay.TotalSeconds * 2, 30));
            }
        }
    }

    public IDisposable Subscribe(
        IEnumerable<string> collections,
        Func<DataChangeNotification, Task> onChanged,
        Func<Task> onPeriodicRefresh)
    {
        ArgumentNullException.ThrowIfNull(onChanged);
        ArgumentNullException.ThrowIfNull(onPeriodicRefresh);

        var subscription = new Subscription(
            collections.ToHashSet(StringComparer.OrdinalIgnoreCase),
            onChanged,
            onPeriodicRefresh);
        lock (_sync)
        {
            _subscriptions[subscription.Id] = subscription;
        }

        return new SubscriptionHandle(this, subscription.Id);
    }

    public bool IsEnabled
    {
        get { lock (_sync) return _enabled; }
    }

    public Task SetEnabledAsync(bool enabled)
    {
        lock (_sync)
        {
            _enabled = enabled;
        }
        return Task.CompletedTask;
    }

    private async Task DispatchChangeAsync(DataChangeNotification notification)
    {
        Subscription[] subscriptions;
        lock (_sync)
        {
            if (!_enabled)
                return;
            subscriptions = _subscriptions.Values
                .Where(subscription => subscription.Collections.Count == 0 || subscription.Collections.Contains(notification.Collection))
                .ToArray();
        }

        foreach (var subscription in subscriptions)
        {
            try
            {
                await subscription.OnChanged(notification);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Real-time data synchronization callback failed for {Collection}.", notification.Collection);
            }
        }
    }

    private async Task RefreshLoopAsync(CancellationToken cancellationToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(10));
        try
        {
            while (await timer.WaitForNextTickAsync(cancellationToken))
            {
                Subscription[] subscriptions;
                lock (_sync)
                {
                    if (!_enabled)
                        continue;
                    subscriptions = _subscriptions.Values.ToArray();
                }

                foreach (var subscription in subscriptions)
                {
                    try
                    {
                        await subscription.OnPeriodicRefresh();
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Periodic data synchronization callback failed.");
                    }
                }
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
        }
    }

    private void Unsubscribe(Guid id)
    {
        lock (_sync)
        {
            _subscriptions.Remove(id);
        }
    }

    public async ValueTask DisposeAsync()
    {
        _disposeCancellation.Cancel();
        if (_timerTask is not null)
        {
            try { await _timerTask; }
            catch (OperationCanceledException) { }
        }

        if (_connectionTask is not null)
        {
            try { await _connectionTask; }
            catch (OperationCanceledException) { }
        }

        if (_connection is not null)
        {
            await _connection.DisposeAsync();
        }

        _disposeCancellation.Dispose();
    }

    private sealed record Subscription(
        HashSet<string> Collections,
        Func<DataChangeNotification, Task> OnChanged,
        Func<Task> OnPeriodicRefresh)
    {
        public Guid Id { get; } = Guid.NewGuid();
    }

    private sealed class SubscriptionHandle(RealTimeDataSyncService owner, Guid id) : IDisposable
    {
        public void Dispose() => owner.Unsubscribe(id);
    }
}

using BlazorApp.Application.Common.RealTime;
using Microsoft.AspNetCore.SignalR;

namespace BlazorApp.Web;

public sealed class SignalRDataChangeNotificationPublisher : IDataChangeNotificationPublisher
{
    private readonly IHubContext<DataSyncHub> _hubContext;
    private readonly ILogger<SignalRDataChangeNotificationPublisher> _logger;

    public SignalRDataChangeNotificationPublisher(
        IHubContext<DataSyncHub> hubContext,
        ILogger<SignalRDataChangeNotificationPublisher> logger)
    {
        _hubContext = hubContext;
        _logger = logger;
    }

    public async Task PublishAsync(DataChangeNotification notification, CancellationToken cancellationToken = default)
    {
        try
        {
            await _hubContext.Clients.All.SendAsync("DataChanged", notification, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogWarning(ex, "Unable to broadcast MongoDB change for {Database}.{Collection}.", notification.Database, notification.Collection);
        }
    }
}

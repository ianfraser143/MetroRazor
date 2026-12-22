namespace BlazorApp.Application.Common.RealTime;

public interface IDataChangeNotificationPublisher
{
    Task PublishAsync(DataChangeNotification notification, CancellationToken cancellationToken = default);
}

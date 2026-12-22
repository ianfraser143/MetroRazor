using BlazorApp.Application.Common.RealTime;
using BlazorApp.Infrastructure;

namespace BlazorApp.Web.Services;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddRealTimeDataSynchronization(this IServiceCollection services)
    {
        services.AddSignalR();
        services.AddScoped<RealTimeDataSyncService>();
        services.AddSingleton<IDataChangeNotificationPublisher, SignalRDataChangeNotificationPublisher>();
        services.AddHostedService<MongoChangeStreamMonitor>();
        return services;
    }
}

using BlazorApp.Application.Common.RealTime;
using BlazorApp.Infrastructure;
using Microsoft.AspNetCore.Authorization;

namespace BlazorApp.Web.Services;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddRealTimeDataSynchronization(this IServiceCollection services)
    {
        services.AddSignalR();
        services.AddSingleton<DataSyncConnectionKey>();
        services.AddSingleton<IAuthorizationHandler, DataSyncClientAuthorizationHandler>();
        services.AddAuthorization(options => options.AddPolicy("DataSyncClient", policy =>
            policy.AddRequirements(new DataSyncClientRequirement())));
        services.AddScoped<RealTimeDataSyncService>();
        services.AddScoped<LiveSceneColorService>();
        services.AddSingleton<IDataChangeNotificationPublisher, SignalRDataChangeNotificationPublisher>();
        services.AddHostedService<MongoChangeStreamMonitor>();
        return services;
    }
}

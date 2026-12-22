using BlazorApp.Application.Common.RealTime;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;

namespace BlazorApp.Infrastructure;

public sealed class MongoChangeStreamMonitor : BackgroundService
{
    private readonly IMongoDatabase _database;
    private readonly IMongoDatabase _dmsDatabase;
    private readonly IDataChangeNotificationPublisher _publisher;
    private readonly ILogger<MongoChangeStreamMonitor> _logger;

    public MongoChangeStreamMonitor(
        IMongoDatabase database,
        [Microsoft.Extensions.DependencyInjection.FromKeyedServices("DMS")] IMongoDatabase dmsDatabase,
        IDataChangeNotificationPublisher publisher,
        ILogger<MongoChangeStreamMonitor> logger)
    {
        _database = database;
        _dmsDatabase = dmsDatabase;
        _publisher = publisher;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var monitors = new[]
        {
            MonitorDatabaseAsync(_database, stoppingToken),
            MonitorDatabaseAsync(_dmsDatabase, stoppingToken)
        };

        await Task.WhenAll(monitors);
    }

    private async Task MonitorDatabaseAsync(IMongoDatabase database, CancellationToken cancellationToken)
    {
        var retryDelay = TimeSpan.FromSeconds(1);

        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                using var cursor = await database.WatchAsync(
                    options: new ChangeStreamOptions
                    {
                        FullDocument = ChangeStreamFullDocumentOption.UpdateLookup,
                        MaxAwaitTime = TimeSpan.FromSeconds(1)
                    },
                    cancellationToken: cancellationToken);

                retryDelay = TimeSpan.FromSeconds(1);
                _logger.LogInformation("MongoDB change stream connected for database {Database}.", database.DatabaseNamespace.DatabaseName);

                while (await cursor.MoveNextAsync(cancellationToken))
                {
                    foreach (var change in cursor.Current)
                    {
                        var documentId = change.DocumentKey is not null && change.DocumentKey.TryGetValue("_id", out var id)
                            ? id.ToString()
                            : null;

                        await _publisher.PublishAsync(
                            new DataChangeNotification(
                                database.DatabaseNamespace.DatabaseName,
                                change.CollectionNamespace.CollectionName,
                                change.OperationType.ToString(),
                                documentId,
                                DateTime.UtcNow),
                            cancellationToken);
                    }
                }
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "MongoDB change stream interrupted for database {Database}. Retrying in {Delay}.", database.DatabaseNamespace.DatabaseName, retryDelay);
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
}

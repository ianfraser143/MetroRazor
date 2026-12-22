namespace BlazorApp.Application.Common.RealTime;

public sealed record DataChangeNotification(
    string Database,
    string Collection,
    string OperationType,
    string? DocumentId,
    DateTime TimestampUtc);

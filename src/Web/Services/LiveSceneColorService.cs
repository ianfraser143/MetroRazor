namespace BlazorApp.Web.Services;

public sealed class LiveSceneColorService
{
    public string ActivityColor(string? activityType) => activityType?.ToLowerInvariant() switch
    {
        "fire" => "#c62828",
        "medical" => "#1565c0",
        "police" => "#d4a900",
        "hazardous material" => "#ef6c00",
        _ => "#616161"
    };

    public string StatusColor(string? status) => status?.ToLowerInvariant() switch
    {
        "active" or "in progress" or "open" => "#2e7d32",
        "pending" or "waiting" => "#b28704",
        "resolved" => "#757575",
        "closed" or "archived" => "#212121",
        _ => "#546e7a"
    };

    public string StatusTextColor(string? status) => "#ffffff";

    public string StatusStyle(string? status) => $"background-color:{StatusColor(status)};color:{StatusTextColor(status)}";

    public string StatusVariables(string? status) => $"--live-scene-status-background:{StatusColor(status)};--live-scene-status-text:{StatusTextColor(status)}";

    public string ActivityIcon(string? activityType) => activityType?.ToLowerInvariant() switch
    {
        "fire" => "local_fire_department",
        "medical" => "medical_services",
        "police" => "local_police",
        "hazardous material" => "warning",
        _ => "info"
    };
}

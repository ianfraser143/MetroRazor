namespace BlazorApp.Web.Components.Shared;

public static class IncidentDisplayFormatter
{
    public static string MaskId(string? id) =>
        string.IsNullOrWhiteSpace(id) || id.Length <= 8
            ? id ?? "-"
            : $"{id[..8]}...";
}

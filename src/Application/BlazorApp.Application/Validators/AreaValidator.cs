namespace BlazorApp.Application.Validators;

public sealed class AreaValidator
{
    public IReadOnlyList<string> Validate(string? buildingId, string? floorId, string? roomId) =>
        string.IsNullOrWhiteSpace(buildingId)
            ? ["A building is required before selecting a floor or room."]
            : Array.Empty<string>();
}

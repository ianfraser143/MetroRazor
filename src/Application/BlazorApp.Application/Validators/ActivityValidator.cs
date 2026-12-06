using BlazorApp.Domain.Models.v2;

namespace BlazorApp.Application.Validators;

public sealed class ActivityValidator
{
    public IReadOnlyList<string> Validate(Activites activity) =>
        string.IsNullOrWhiteSpace(activity.parentId)
            ? ["An incident is required for the activity."]
            : Array.Empty<string>();
}

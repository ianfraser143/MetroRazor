using BlazorApp.Domain.Models.v2;

namespace BlazorApp.Application.Validators;

public sealed class StatusValidator
{
    public IReadOnlyList<string> Validate(RecordStatus status)
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(status.Label)) errors.Add("A status label is required.");
        if (status.SortOrder < 0) errors.Add("Sort order cannot be negative.");
        return errors;
    }
}

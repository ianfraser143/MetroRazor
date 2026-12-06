using BlazorApp.Application.Models.v2.DMS;

namespace BlazorApp.Application.Validators;

public sealed class IncidentValidator
{
    public IReadOnlyList<string> Validate(IncidentWizardViewModel model)
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(model.Incident.Status)) errors.Add("An initial status is required.");
        if (model.Incident.DetectedAt is null) errors.Add("A reported date is required.");
        if (string.IsNullOrWhiteSpace(model.BuildingId)) errors.Add("A building is required.");
        return errors;
    }
}

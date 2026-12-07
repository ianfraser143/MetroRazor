using BlazorApp.Application.Models.v2.DMS;
using Microsoft.AspNetCore.Components;

namespace BlazorApp.Web.Components.Pages.IncidentManagement
{
    public partial class IncidentManagement
    {
        private IncidentSearchViewModel _search = new();
        private IReadOnlyList<IncidentCatalogItemDto> _items = [];
        private long _totalCount;
        private bool _loading;
        private bool _showWizard;
        private string? _error;

        protected override Task OnInitializedAsync() => LoadIncidentsAsync();

        private async Task LoadIncidentsAsync()
        {
            _loading = true; _error = null;
            try { var result = await IncidentService.SearchAsync(_search); _items = result.Items; _totalCount = result.TotalCount; }
            catch (Exception ex) { _error = $"Unable to load incidents: {ex.Message}"; }
            finally { _loading = false; }
        }

        private async Task ChangePageAsync(int page)
        { _search.Page = page; await LoadIncidentsAsync(); }

        private void OpenWizard() => _showWizard = true;
        private void CloseWizard() => _showWizard = false;
        private async Task IncidentCreatedAsync(IncidentWizardResult result)
        { _showWizard = false; _error = $"Incident {result.Incident.Id} created."; await LoadIncidentsAsync(); }
        private void OpenDetails(IncidentCatalogItemDto item) => Navigation.NavigateTo($"/incident-management/incidents/{item.Incident.Id}");
        [Inject] private NavigationManager Navigation { get; set; } = default!;
    }
}
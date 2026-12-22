using BlazorApp.Application.Common.RealTime;
using BlazorApp.Application.Models.v2.DMS;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace BlazorApp.Web.Components.Pages.IncidentManagement
{
    public partial class IncidentManagement : IAsyncDisposable
    {
        private IncidentSearchViewModel _search = new();
        private IReadOnlyList<IncidentCatalogItemDto> _items = [];
        private long _totalCount;
        private bool _loading;
        private bool _showWizard;
        private string? _wizardIncidentId;
        private int _wizardInitialStep = 1;
        private string? _error;
        private bool _hasSearched;
        private bool _autoRefreshEnabled = true;
        private CancellationTokenSource? _componentCancellation;
        private readonly SemaphoreSlim _refreshGate = new(1, 1);
        private IDisposable? _dataSubscription;
        private DateTimeOffset? _lastRefreshLocalTime;
        private DateTimeOffset? _lastPushRefreshUtc;
        private string? _refreshStatus;

        protected override async Task OnInitializedAsync()
        {
            _componentCancellation = new CancellationTokenSource();
            try
            {
                await DataSync.StartAsync(_componentCancellation.Token);
                _dataSubscription = DataSync.Subscribe(
                    ["Incidents"],
                    OnDataChangedAsync,
                    OnPeriodicRefreshAsync);

                await ReloadIncidentsAsync(_componentCancellation.Token);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _refreshStatus = "Live sync unavailable";
                await ReloadIncidentsAsync(_componentCancellation.Token);
            }
        }

        private Task LoadIncidentsAsync() => ReloadIncidentsAsync(_componentCancellation?.Token ?? CancellationToken.None);

        private async Task ReloadIncidentsAsync(CancellationToken cancellationToken)
        {
            await _refreshGate.WaitAsync(cancellationToken);
            _loading = true; _error = null;
            try
            {
                var result = await IncidentService.SearchAsync(_search, cancellationToken);
                await InvokeAsync(() =>
                {
                    _items = result.Items;
                    _totalCount = result.TotalCount;
                    _hasSearched = true;
                    _lastRefreshLocalTime = DateTimeOffset.UtcNow.ToLocalTime();
                    _refreshStatus = null;
                });
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
            }
            catch (Exception ex)
            {
                await InvokeAsync(() =>
                {
                    _error = $"Unable to load incidents: {ex.Message}";
                    _refreshStatus = "Refresh failed";
                });
            }
            finally
            {
                await InvokeAsync(() => _loading = false);
                _refreshGate.Release();
            }
        }

        private async Task OnDataChangedAsync(DataChangeNotification notification)
        {
            if (!string.Equals(notification.Collection, "Incidents", StringComparison.OrdinalIgnoreCase))
                return;

            var changedAtUtc = notification.TimestampUtc == default
                ? DateTime.UtcNow
                : notification.TimestampUtc;

            await InvokeAsync(() =>
            {
                _lastRefreshLocalTime = changedAtUtc.ToLocalTime();
                _refreshStatus = $"Incident {notification.OperationType.ToLowerInvariant()} detected";
            });

            if (!_autoRefreshEnabled || _showWizard)
                return;

            var now = DateTimeOffset.UtcNow;
            if (_lastPushRefreshUtc.HasValue && now - _lastPushRefreshUtc.Value < TimeSpan.FromMilliseconds(500))
                return;

            _lastPushRefreshUtc = now;
            await ReloadIncidentsAsync(_componentCancellation?.Token ?? CancellationToken.None);
        }

        private Task OnPeriodicRefreshAsync() =>
            _autoRefreshEnabled && !_showWizard
                ? ReloadIncidentsAsync(_componentCancellation?.Token ?? CancellationToken.None)
                : Task.CompletedTask;

        private async Task ChangePageAsync(int page)
        {
            _search.Page = page;
            await ReloadIncidentsAsync(_componentCancellation?.Token ?? CancellationToken.None);
        }

        private async Task ToggleAutoRefreshAsync(bool enabled)
        {
            _autoRefreshEnabled = enabled;
            await DataSync.SetEnabledAsync(enabled);
            if (enabled && !_showWizard)
                await ReloadIncidentsAsync(_componentCancellation?.Token ?? CancellationToken.None);
        }

        public async ValueTask DisposeAsync()
        {
            _componentCancellation?.Cancel();
            _dataSubscription?.Dispose();
            _componentCancellation?.Dispose();
        }

        private void OpenWizard()
        {
            _wizardIncidentId = null;
            _wizardInitialStep = 1;
            _showWizard = true;
        }

        private void OpenAddActivityWizard(IncidentCatalogItemDto item)
        {
            _wizardIncidentId = item.Incident.Id;
            _wizardInitialStep = 2;
            _showWizard = true;
        }

        private void CloseWizard() => _showWizard = false;
        private async Task IncidentCreatedAsync(IncidentWizardResult result)
        {
            _showWizard = false;
            _error = null;
            Snackbar.Add($"Activity {result.Activity.Id} saved for incident {result.Incident.Id}.", Severity.Success);
            await LoadIncidentsAsync();
        }
        private Task OpenDetailsAsync(IncidentCatalogItemDto item)
        {
            if (string.IsNullOrWhiteSpace(item.Incident.Id))
                return Task.CompletedTask;

            Navigation.NavigateTo($"/incident-management/incidents/{Uri.EscapeDataString(item.Incident.Id)}");
            return Task.CompletedTask;
        }
        [Inject] private NavigationManager Navigation { get; set; } = default!;
    }
}
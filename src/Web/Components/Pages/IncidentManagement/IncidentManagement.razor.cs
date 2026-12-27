using BlazorApp.Application.Common.RealTime;
using BlazorApp.Application.Models.v2.DMS;
using BlazorApp.Web.Components.Shared;
using BlazorApp.Web.Services;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace BlazorApp.Web.Components.Pages.IncidentManagement
{
    public partial class IncidentManagement : IAsyncDisposable
    {
        private static readonly string[] IncidentCatalogCollections =
        [
            "Incidents",
            "activites",
            "buildings",
            "floors",
            "rooms",
            "resourceTracker",
            "comments",
            "nfirs",
            "tenants",
            "statusTracker",
            "recordStatus"
        ];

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
        private IDisposable? _dataSubscription;
        private DateTimeOffset? _lastRefreshLocalTime;
        private string? _refreshStatus;
        private bool _pendingDataRefresh;
        private IncidentGrid? _incidentGrid;

        protected override async Task OnInitializedAsync()
        {
            _componentCancellation = new CancellationTokenSource();
            _hasSearched = true;
            try
            {
                await DataSync.StartAsync(_componentCancellation.Token);
                _dataSubscription = DataSync.Subscribe(
                    IncidentCatalogCollections,
                    OnDataChangedAsync,
                    OnPeriodicRefreshAsync);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _refreshStatus = "Live sync unavailable";
            }
        }

        private Task LoadIncidentsAsync() => ReloadIncidentsAsync(_componentCancellation?.Token ?? CancellationToken.None);

        private async Task ReloadIncidentsAsync(CancellationToken cancellationToken)
        {
            if (_incidentGrid is null)
                return;

            await InvokeAsync(() => _incidentGrid.ReloadServerData());
        }

        private async Task<GridData<IncidentCatalogItemDto>> LoadGridDataAsync(GridState<IncidentCatalogItemDto> state, CancellationToken cancellationToken)
        {
            _loading = true;
            _error = null;
            try
            {
                _search.Page = state.Page + 1;
                _search.PageSize = state.PageSize;
                var sort = state.SortDefinitions.FirstOrDefault();
                _search.SortBy = sort?.SortBy?.ToLowerInvariant() switch
                {
                    "incident.id" => "incident",
                    "incident.status" => "status",
                    "incident.detectedat" => "detectedAt",
                    _ => "detectedAt"
                };
                _search.SortDescending = sort?.Descending ?? true;
                _search.GridIncidentFilter = null;
                _search.GridStatusFilter = null;
                _search.GridDetectedAtFilter = null;

                foreach (var filter in state.FilterDefinitions)
                {
                    var propertyName = filter.Column?.PropertyName;
                    var value = filter.Value?.ToString();
                    if (string.IsNullOrWhiteSpace(value))
                        continue;

                    switch (propertyName)
                    {
                        case "Incident.Id":
                            _search.GridIncidentFilter = value;
                            break;
                        case "Incident.Status":
                            _search.GridStatusFilter = value;
                            break;
                        case "Incident.DetectedAt":
                            if (DateTime.TryParse(value, out var detectedAt))
                                _search.GridDetectedAtFilter = detectedAt;
                            break;
                    }
                }

                var result = await IncidentService.SearchAsync(_search, cancellationToken);
                _items = result.Items;
                _totalCount = result.TotalCount;
                _lastRefreshLocalTime = DateTimeOffset.UtcNow.ToLocalTime();
                _refreshStatus = null;
                return new GridData<IncidentCatalogItemDto>
                {
                    Items = result.Items,
                    TotalItems = (int)Math.Min(result.TotalCount, int.MaxValue)
                };
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                return new GridData<IncidentCatalogItemDto> { Items = [], TotalItems = 0 };
            }
            catch (Exception ex)
            {
                _error = $"Unable to load incidents: {ex.Message}";
                _refreshStatus = "Refresh failed";
                return new GridData<IncidentCatalogItemDto> { Items = [], TotalItems = 0 };
            }
            finally
            {
                _loading = false;
            }
        }

        private async Task OnDataChangedAsync(DataChangeNotification notification)
        {
            var changedAtUtc = notification.TimestampUtc == default
                ? DateTime.UtcNow
                : notification.TimestampUtc;
            var shouldRefresh = false;

            await InvokeAsync(() =>
            {
                _pendingDataRefresh = true;
                _lastRefreshLocalTime = changedAtUtc.ToLocalTime();
                _refreshStatus = $"{notification.Collection} {notification.OperationType.ToLowerInvariant()} detected";
                shouldRefresh = _autoRefreshEnabled && !_showWizard;
                if (shouldRefresh)
                    _pendingDataRefresh = false;
                StateHasChanged();
            });

            if (!shouldRefresh)
                return;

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
            {
                _pendingDataRefresh = false;
                await ReloadIncidentsAsync(_componentCancellation?.Token ?? CancellationToken.None);
            }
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

        private async Task CloseWizard()
        {
            _showWizard = false;
            if (_autoRefreshEnabled && _pendingDataRefresh)
            {
                _pendingDataRefresh = false;
                await LoadIncidentsAsync();
            }
        }

        private async Task IncidentCreatedAsync(IncidentWizardResult result)
        {
            _showWizard = false;
            _pendingDataRefresh = false;
            _error = null;
            Snackbar.Add($"Activity {IncidentDisplayFormatter.MaskId(result.Activity.Id)} saved for incident {IncidentDisplayFormatter.MaskId(result.Incident.Id)}.", Severity.Success);
            await LoadIncidentsAsync();
        }
        private Task OpenDetailsAsync(IncidentCatalogItemDto item)
        {
            if (string.IsNullOrWhiteSpace(item.Incident.Id))
                return Task.CompletedTask;

            return NavigationContext.NavigateToIncidentDetailsAsync(item.Incident.Id);
        }

        private Task OpenLiveSceneOverviewAsync()
        {
            return NavigationContext.NavigateToLiveSceneAsync();
        }

        private Task OpenSceneExplorerAsync()
        {
            return NavigationContext.NavigateToSceneExplorerAsync();
        }

        private Task OpenLiveSceneAsync(IncidentCatalogItemDto item)
        {
            var incidentId = item.Incident.Id;
            var buildingId = item.Buildings.FirstOrDefault()?.Id ?? item.Incident.BuildingIds?.FirstOrDefault();
            if (string.IsNullOrWhiteSpace(incidentId))
                return Task.CompletedTask;

            return NavigationContext.NavigateToLiveSceneAsync(incidentId, buildingId);
        }
        [Inject] private NavigationContextService NavigationContext { get; set; } = default!;
    }
}
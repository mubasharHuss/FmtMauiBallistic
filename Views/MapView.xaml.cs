using System.Globalization;
using FalconMegaSolutions.BaseStandard.Entities;
using FalconMegaSolutions.BaseStandard.Entity;
using FalconMegaSolutions.BaseStandard.Enums;
using FalconMegaSolutions.BaseStandard.Interfaces.Mobile;
using FmtMauiBallistic.Services;
using System.Text.Json.Serialization;

namespace FmtMauiBallistic.Views;

public partial class MapView : ContentPage
{
    private const int ReportAllVessels = 1;       // all vessels
    private const int ReportSingleVessel = 2;     // single vessel, last N positions
    private const int ReportSingleDateWise = 3;   // single vessel, date range
    private const int DefaultNumberOfPositions = 5;

    public AssetBase _asset;
    private List<AssetBase> assetList = new();
    private DateTime positionsStartFromDate;
    private DateTime positionsEndToDate;

    private int numberOfPosition = DefaultNumberOfPositions;
    private int reportType = ReportSingleVessel;

    public MapView(AssetBase asset)
    {
        InitializeComponent();
        hybridWebView.SetInvokeJavaScriptTarget(this);
        _asset = asset;
    }

    // -------------------- Page lifecycle --------------------

    // -------------------- Helpers --------------------

    private int pendingMapLoads;

    public Task SetMapLoadingAsync(bool loading) => RunOnUiAsync(() =>
    {
        pendingMapLoads = Math.Max(0, pendingMapLoads + (loading ? 1 : -1));
        activityIndicator.IsVisible = pendingMapLoads > 0;
    });

    private static Task RunOnUiAsync(Action action) => MainThread.InvokeOnMainThreadAsync(action);

    private static Task ShowAlertAsync(string title, string message) =>
        MainThread.InvokeOnMainThreadAsync(() => Shell.Current.DisplayAlertAsync(title, message, "OK"));

    // -------------------- Called from JavaScript --------------------

    // reportType 1: all vessels
    public async Task<SyncReturn> GetAllAssetsPositionListAsync()
    {
        var toReturn = new SyncReturn { positionsType = reportType };
        try
        {
            await SetMapLoadingAsync(true);

            using (IAssetTrackingController gw = new AssetTrackingService())
            {
                var positions = await gw.GetAllAssetPosition();
                if (positions != null && positions.Any())
                {
                    toReturn.assetPositionMessages = positions;
                }
            }
        }
        catch (Exception ex)
        {
            await ShowAlertAsync("Error", ex.Message);
        }
        finally
        {
            await SetMapLoadingAsync(false);
        }
        return toReturn;
    }

    // reportType 2: single vessel, last N positions
    public async Task<SyncReturn> GetAssetPositionsListAsync()
    {
        var toReturn = new SyncReturn { positionsType = reportType };
        try
        {
            await SetMapLoadingAsync(true);

            if (_asset.AssetGuid != Guid.Empty)
            {
                using (IAssetTrackingController gw = new AssetTrackingService())
                {
                    var positions = await gw.GetAssetPositions(_asset.AssetGuid, numberOfPosition);
                    if (positions != null)
                    {
                        toReturn.vesselPositions = positions;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            await ShowAlertAsync("Error", ex.Message);
        }
        finally
        {
            await SetMapLoadingAsync(false);
        }
        return toReturn;
    }

    // reportType 3: single vessel, date range (drawn as type 2 so the route line is shown)
    public async Task<SyncReturn> GetAssetPositionsListDateWiseAsync()
    {
        var toReturn = new SyncReturn { positionsType = ReportSingleVessel };
        try
        {
            await SetMapLoadingAsync(true);

            if (_asset.AssetGuid != Guid.Empty)
            {
                using (IAssetTrackingController gw = new AssetTrackingService())
                {
                    var positions = await gw.GetAssetPositionByDateInterval(
                        _asset.AssetGuid,
                        positionsStartFromDate.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture),
                        positionsEndToDate.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture));

                    if (positions != null && positions.Any())
                    {
                        toReturn.vesselPositions = positions;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            await ShowAlertAsync("Error", ex.Message);
        }
        finally
        {
            await SetMapLoadingAsync(false);
        }
        return toReturn;
    }

    public async Task<MarkerWeatherDetails> getMarkerDetails(int returnMessageIndex, bool shouldShowRouteStatistics)
    {
        await SetMapLoadingAsync(true);
        var toReturn = new MarkerWeatherDetails();
        try
        {
            using (IAssetTrackingController gw = new AssetTrackingService())
            {
                toReturn = await gw.GetMarkerWeatherDetailsByReturnMessageIndex(returnMessageIndex, shouldShowRouteStatistics);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"getMarkerDetails failed: {ex}");
        }
        finally
        {
            await SetMapLoadingAsync(false);
        }
        return toReturn;
    }

    public async Task<object?> GetAllLayers()
    {
        try
        {
            if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
            {
                await ShowAlertAsync("Error", "Please check your internet connection and try again!");
                return null;
            }

            using (IMapLayersManagementController gw = new MapLayerManagementService())
            {
                var result = await gw.GetUserAllowedLayers();
                return new
                {
                    mapTrackingLayers = result.MapTrackingLayers,
                    nauticalChartAssets = result.NauticalChartAssets,
                };
            }
        }
        catch (Exception ex)
        {
            await ShowAlertAsync("Error", ex.Message);
        }
        return null;
    }

    private static object SavedFilter()
    {
        var prefs = Preferences.Default;
        var today = DateTime.UtcNow.Date;
        return new
        {
            byDate = prefs.Get("isPositionFilter", 1) == 0,
            count = prefs.Get("numberOfPositions", DefaultNumberOfPositions),
            from = prefs.Get("fromDate", today.AddDays(-7)).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            to = prefs.Get("toDate", today).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
        };
    }

    public Task<bool> SetPositionFilterAsync(string id, bool byDate, int count, string start, string end)
    {
        if (!Guid.TryParse(id, out var guid) || guid == Guid.Empty || guid != _asset.AssetGuid)
            return Task.FromResult(false);

        var prefs = Preferences.Default;
        if (byDate)
        {
            var today = DateTime.UtcNow.Date;
            if (!DateTime.TryParseExact(start, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var first)
                || !DateTime.TryParseExact(end, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var last)
                || first < today.AddYears(-2) || first >= last || last > today)
                return Task.FromResult(false);

            positionsStartFromDate = first;
            positionsEndToDate = last;
            prefs.Set("fromDate", first);
            prefs.Set("toDate", last);
        }
        else
        {
            if (count is not (5 or 10 or 15 or 20 or 25 or 30)) return Task.FromResult(false);
            numberOfPosition = count;
            prefs.Set("numberOfPositions", count);
        }

        reportType = byDate ? ReportSingleDateWise : ReportSingleVessel;
        prefs.Set("isPositionFilter", byDate ? 0 : 1);
        return Task.FromResult(true);
    }

    private async Task LoadAllAssetsAsync()
    {
        try
        {
            if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
            {
                await ShowAlertAsync("Error", "Please check your internet connection and try again!");
                return;
            }

            using (IAssetGateway gw = new AssetService())
            {
                var assets = await gw.GetAssetsHavingAssociatedServiceAsync(
                    (short)FmtAssetsListTypeAssociatedWithServiceMobApp.AisAndTrackingService);

                if (assets != null && assets.Count > 0)
                {

                    assetList = assets;
                }
            }
        }
        catch (Exception ex)
        {
            await ShowAlertAsync("Error", ex.Message);
        }
    }

    public async Task<object> GetFleetAsync()
    {
        if (assetList.Count == 0)
            await LoadAllAssetsAsync();
        return new
        {
            id = _asset.AssetGuid,
            name = _asset.AssetName,
            filter = SavedFilter(),
            assets = assetList.Select(a => new { id = a.AssetGuid, name = a.AssetName, mobile = a.MobileID }).ToArray()
        };
    }

    public async Task<string> GetMapActivationAsync()
    {
        var id = _asset.AssetGuid;
        if (id == Guid.Empty) return "Unknown";
        try
        {
            using var service = new AssetService();
            var terminal = await service.FetchTerminalAsync(id);
            if (terminal?.FmtActivationCode == (short)FmtActivationStatus.Active) return "Active";
            if (terminal?.FmtActivationCode == (short)FmtActivationStatus.NotActive) return "Inactive";
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
        }
        return "Unknown";
    }

    public Task<bool> SelectFleetAsset(string id) => Task.FromResult(TrySelectAsset(id));

    private bool TrySelectAsset(string id)
    {
        if (!Guid.TryParse(id, out var guid)) return false;
        var asset = guid == Guid.Empty ? new AssetBase() :
            assetList.FirstOrDefault(a => a.AssetGuid == guid) ?? (_asset.AssetGuid == guid ? _asset : null);
        if (asset == null) return false;

        _asset = asset;
        numberOfPosition = DefaultNumberOfPositions;
        positionsStartFromDate = positionsEndToDate = default;
        reportType = guid == Guid.Empty ? ReportAllVessels : ReportSingleVessel;

        return true;
    }

    private async void RefreshMap_Clicked(object sender, EventArgs e)
    {
        try
        {
            await hybridWebView.EvaluateJavaScriptAsync("window.refreshFleet?.(); true;");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            await ShowAlertAsync("Fleet map", "Unable to refresh the map. Please reopen it.");
        }
    }

    public async Task<string> GetMapSsasActionAsync(string id)
    {
        if (!Guid.TryParse(id, out var guid) || guid == Guid.Empty || guid != _asset.AssetGuid)
            return "unavailable";
        try
        {
            using var service = new AssetService();
            var terminal = await service.FetchTerminalAsync(guid);
            if (terminal == null || terminal.AssetGuid != guid || guid != _asset.AssetGuid)
                return "unavailable";
            return SsasView.MapAction(terminal) + (TerminalCapabilities.CanPollPower(terminal) ? "|power" : "");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            return "unavailable";
        }
    }

    public Task OpenMapPollAsync(string id, string action) =>
        MainThread.InvokeOnMainThreadAsync(async () =>
        {
            if (!Guid.TryParse(id, out var guid) || guid == Guid.Empty || guid != _asset.AssetGuid)
                return;

            var asset = new Models.AssetModel { AssetGuid = guid, AssetName = _asset.AssetName };
            if (action == "power")
            {
                using var service = new AssetService();
                var terminal = await service.FetchTerminalAsync(guid);
                if (guid != _asset.AssetGuid || terminal == null || terminal.AssetGuid != guid ||
                    !TerminalCapabilities.CanPollPower(terminal)) return;
                asset.MobileID = terminal.MobileID;
            }
            Page? page = action switch
            {
                "position" => new PollCurrentPositionView(asset),
                "power" => new PollPowerStatusView(asset),
                // SsasView refreshes terminal state and confirms the current action before sending.
                "reset" or "test" => new SsasView(asset),
                _ => null
            };
            if (page != null)
                await Shell.Current.Navigation.PushAsync(page);
        });

    // -------------------- JSON context / DTOs --------------------

    [JsonSourceGenerationOptions(WriteIndented = true)]
    [JsonSerializable(typeof(SyncReturn))]
    internal partial class HybridSampleJSContext : JsonSerializerContext
    {
        // Preserves JSON serialization info for trimmed builds.
    }

    public class SyncReturn
    {
        // Keep original tracking fields (including speed) for the web map.
        public List<AssetPositionMessage>? vesselPositions { get; set; }
        public List<AssetPositionMessageWithProximity> assetPositionMessages { get; set; } = new();
        public int positionsType { get; set; }
    }
}

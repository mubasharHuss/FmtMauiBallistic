using CommunityToolkit.Maui.Extensions;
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
    private bool isPollEnabledInBottomSheet = true;
    private DateTime positionsStartFromDate;
    private DateTime positionsEndToDate;

    private int numberOfPosition = DefaultNumberOfPositions;
    private int reportType = ReportSingleVessel;
    public PositionsFilterPopUpView? lastFilterPopUp = null;
    private List<AssetPositionMessageWithProximity> PositionsList { get; set; } = new();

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

    private static AssetPositionMessageWithProximity ToProximity(dynamic message) => new()
    {
        MessageUTC = message.MessageUTC,
        AssetName = message.AssetName,
        Latitude = message.Latitude,
        Longitude = message.Longitude,
        CourseOverGround = message.CourseOverGround,
        PositionMessageType = message.PositionMessageType,
        PositionMessageTypeName = message.PositionMessageTypeName,
        NetworkType = message.NetworkType,
        NetworkTypeDisplayName = message.NetworkTypeDisplayName,
        ReturnMessageIndex = message.ReturnMessageIndex
    };

    private async Task CallGetPositionsListAsync()
    {
        await hybridWebView.InvokeJavaScriptAsync(
            "getPositionsList",
            HybridSampleJSContext.Default.ComputationResult,
            [(double)reportType],
            [HybridSampleJSContext.Default.Double]);
    }

    // -------------------- Called from JavaScript --------------------

    // reportType 1: all vessels
    public async Task<SyncReturn> GetAllAssetsPositionListAsync()
    {
        var toReturn = new SyncReturn { positionsType = reportType };
        try
        {
            await SetMapLoadingAsync(true);
            await RunOnUiAsync(() =>
            {
                locationHistoryList_BottomSheet.ItemsSource = null;
            });

            using (IAssetTrackingController gw = new AssetTrackingService())
            {
                var positions = await gw.GetAllAssetPosition();
                if (positions != null && positions.Any())
                {
                    toReturn.assetPositionMessages = positions;
                    await RunOnUiAsync(() => locationHistoryList_BottomSheet.ItemsSource = positions);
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
        PositionsList.Clear();
        try
        {
            await SetMapLoadingAsync(true);
            await RunOnUiAsync(() =>
            {
                pollControls.IsVisible = true;
            });

            if (_asset.AssetGuid != Guid.Empty)
            {
                using (IAssetTrackingController gw = new AssetTrackingService())
                {
                    var positions = await gw.GetAssetPositions(_asset.AssetGuid, numberOfPosition);
                    if (positions != null)
                    {
                        toReturn.vesselPositions = positions;
                        foreach (var message in positions)
                            PositionsList.Add(ToProximity(message));
                    }
                }
            }

            await RunOnUiAsync(() => locationHistoryList_BottomSheet.ItemsSource = PositionsList);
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
        PositionsList.Clear();
        try
        {
            await SetMapLoadingAsync(true);
            await RunOnUiAsync(() =>
            {
                pollControls.IsVisible = true;
                locationHistoryList_BottomSheet.ItemsSource = null;
            });

            if (_asset.AssetGuid != Guid.Empty)
            {
                using (IAssetTrackingController gw = new AssetTrackingService())
                {
                    var positions = await gw.GetAssetPositionByDateInterval(
                        _asset.AssetGuid,
                        positionsStartFromDate.ToString("dd-MMM-yyyy"),
                        positionsEndToDate.ToString("dd-MMM-yyyy"));

                    if (positions != null && positions.Any())
                    {
                        toReturn.vesselPositions = positions;
                        foreach (var message in positions)
                            PositionsList.Add(ToProximity(message));

                        await RunOnUiAsync(() => locationHistoryList_BottomSheet.ItemsSource = PositionsList);
                    }
                    else
                    {
                        await ShowAlertAsync("Info", "No Record Found.");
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

    public async Task PositionFilterClickedAsync()
    {
        await MainThread.InvokeOnMainThreadAsync(async () =>
        {
            await this.ShowPopupAsync(new PositionsFilterPopUpView(this));
        });
    }

    public async Task PositionHistoryClickedAsync()
    {
        await RunOnUiAsync(InitializeBottomSheet);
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

    // -------------------- Called from the filter popup --------------------

    public async Task getPositionOnSearchCriteria(int positions)
    {
        if (positions == 0) return;

        numberOfPosition = positions;
        reportType = ReportSingleVessel;
        try { await CallGetPositionsListAsync(); }
        catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"getPositionOnSearchCriteria: {ex.Message}"); }
    }

    public async void loadPositionsByDateInterval(DateTime? startDate, DateTime? endDate)
    {
        // TODO: validate that startDate <= endDate
        positionsStartFromDate = startDate ?? DateTime.UtcNow;
        positionsEndToDate = endDate ?? DateTime.UtcNow;
        reportType = ReportSingleDateWise;
        try { await CallGetPositionsListAsync(); }
        catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"loadPositionsByDateInterval: {ex.Message}"); }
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

    public async Task<bool> SelectFleetAsset(string id)
    {
        if (!Guid.TryParse(id, out var guid)) return false;
        var asset = guid == Guid.Empty ? new AssetBase() :
            assetList.FirstOrDefault(a => a.AssetGuid == guid) ?? (_asset.AssetGuid == guid ? _asset : null);
        if (asset == null) return false;

        _asset = asset;
        numberOfPosition = DefaultNumberOfPositions;
        positionsStartFromDate = positionsEndToDate = default;
        lastFilterPopUp = null;
        reportType = guid == Guid.Empty ? ReportAllVessels : ReportSingleVessel;
        await RunOnUiAsync(() => pollControls.IsVisible = guid != Guid.Empty);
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

    public Task MapHomeAsync() => MainThread.InvokeOnMainThreadAsync(() =>
        Shell.Current.Navigation.PushAsync(new HomeView(new ViewModel.HomeViewModel())));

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
            return SsasView.MapAction(terminal);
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

    // -------------------- Bottom sheet --------------------

    public void InitializeBottomSheet()
    {
        if (!mapviewBottomSheet.IsOpen)
        {
            mapviewBottomSheet.IsOpen = true;
            mapviewBottomSheet.IsCancelable = true;
        }
    }

    private void CloseBottomSheet()
    {
        if (mapviewBottomSheet.IsOpen)
            mapviewBottomSheet.IsOpen = false;
    }

    private async void GotoHomeView_Tapped(object sender, EventArgs e)
    {
        CloseBottomSheet();
        await Shell.Current.Navigation.PushAsync(new HomeView(new ViewModel.HomeViewModel()));
    }

    private async Task ConfirmAndNavigateAsync(string question, Func<Page> pageFactory)
    {
        if (!isPollEnabledInBottomSheet)
        {
            await Shell.Current.DisplayAlertAsync("Warning", "Selected Terminal is not Activated.", "OK");
            return;
        }

        bool confirmed = await Shell.Current.DisplayAlertAsync("Please confirm!", question, "Yes", "No");
        if (!confirmed) return;

        CloseBottomSheet();
        await Shell.Current.Navigation.PushAsync(pageFactory());
    }

    private Task PollPowerView_Tapped_Impl() =>
        ConfirmAndNavigateAsync("Do you want to Poll Power Status.",
            () => new PollPowerStatusView(new Models.AssetModel { AssetGuid = _asset.AssetGuid }));

    private Task PollPositionView_Tapped_Impl() =>
        ConfirmAndNavigateAsync("Do you want to Poll Position.",
            () => new PollCurrentPositionView(new Models.AssetModel { AssetGuid = _asset.AssetGuid }));

    private Task ResetSsasView_Tapped_Impl() =>
        ConfirmAndNavigateAsync("Do you want to Reset SSAS.",
            () => new SsasView(new Models.AssetModel { AssetGuid = _asset.AssetGuid }));

    private async void PollPowerView_Tapped(object sender, EventArgs e) => await PollPowerView_Tapped_Impl();
    private async void PollPositionView_Tapped(object sender, EventArgs e) => await PollPositionView_Tapped_Impl();
    private async void ResetSsasView_Tapped(object sender, EventArgs e) => await ResetSsasView_Tapped_Impl();

    // -------------------- JSON context / DTOs --------------------

    public class ComputationResult
    {
        public double result { get; set; }
        public string? operationName { get; set; }
    }

    [JsonSourceGenerationOptions(WriteIndented = true)]
    [JsonSerializable(typeof(ComputationResult))]
    [JsonSerializable(typeof(double))]
    [JsonSerializable(typeof(string))]
    [JsonSerializable(typeof(int))]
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

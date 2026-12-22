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

    protected override void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
        if (_asset.AssetGuid != Guid.Empty)
        {
            assetSearchResults.SelectedItem = _asset;
        }
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        assetSearchResults_Frame.IsVisible = false;
        activityIndicator.IsVisible = false;

        // Load the fleet only once, not on every appearance
        if (assetList.Count == 0)
            await LoadAllAssetsAsync();
    }

    // -------------------- Helpers --------------------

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

    /// <summary>Tells the map which asset is selected (needed for the nautical-chart unlock rule).</summary>
    private async Task SyncSelectedAssetToMapAsync()
    {
        try
        {
            await hybridWebView.InvokeJavaScriptAsync(
                "setSelectedAsset",
                HybridSampleJSContext.Default.ComputationResult,
                [_asset.AssetGuid.ToString()],
                [HybridSampleJSContext.Default.String]);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"setSelectedAsset failed: {ex.Message}");
        }
    }

    // -------------------- Called from JavaScript --------------------

    // reportType 1: all vessels
    public async Task<SyncReturn> GetAllAssetsPositionListAsync()
    {
        var toReturn = new SyncReturn { positionsType = reportType };
        try
        {
            await RunOnUiAsync(() =>
            {
                activityIndicator.IsVisible = true;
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
            await RunOnUiAsync(() => activityIndicator.IsVisible = false);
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
            await RunOnUiAsync(() =>
            {
                activityIndicator.IsVisible = true;
                pollControls.IsVisible = true;
            });

            if (_asset.AssetGuid != Guid.Empty)
            {
                using (IAssetTrackingController gw = new AssetTrackingService())
                {
                    var positions = await gw.GetAssetPositions(_asset.AssetGuid, numberOfPosition);
                    if (positions != null)
                    {
                        foreach (var message in positions)
                            PositionsList.Add(ToProximity(message));
                    }
                }
            }

            toReturn.assetPositionMessages = PositionsList;
            await RunOnUiAsync(() => locationHistoryList_BottomSheet.ItemsSource = PositionsList);
        }
        catch (Exception ex)
        {
            await ShowAlertAsync("Error", ex.Message);
        }
        finally
        {
            await RunOnUiAsync(() => activityIndicator.IsVisible = false);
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
            await RunOnUiAsync(() =>
            {
                activityIndicator.IsVisible = true;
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
                        foreach (var message in positions)
                            PositionsList.Add(ToProximity(message));

                        toReturn.assetPositionMessages = PositionsList;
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
            await RunOnUiAsync(() => activityIndicator.IsVisible = false);
        }
        return toReturn;
    }

    public async Task<MarkerWeatherDetails> getMarkerDetails(int returnMessageIndex, bool shouldShowRouteStatistics)
    {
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

    // -------------------- Search bar --------------------

    private void assetSearchBar_Focused(object sender, FocusEventArgs e)
    {
        assetSearchResults_Frame.IsVisible = true;
        assetSearchResults.ItemsSource = assetList;
    }

    private void onChangeTextInSearchBar(object sender, TextChangedEventArgs e)
    {
        var searchBar = (SearchBar)sender;
        if (string.IsNullOrWhiteSpace(searchBar.Text))
        {
            assetSearchResults_Frame.IsVisible = false;
            return;
        }

        assetSearchResults_Frame.IsVisible = true;
        GetSearchResult(searchBar.Text.Trim());
    }

    private void GetSearchResult(string searchText)
    {
        try
        {
            var input = searchText.Trim().ToLowerInvariant();
            if (input.Length == 0 || assetList == null) return;

            var matches = assetList
                .Where(a => !string.IsNullOrEmpty(a.AssetName) &&
                            (a.AssetName.ToLowerInvariant().Contains(input) ||
                             (a.MobileID ?? string.Empty).ToLowerInvariant().Contains(input)))
                .ToList();

            if (matches.Count > 0 && matches[0].AssetName != "All")
                matches.Insert(0, new AssetBase { AssetName = "All" });

            assetSearchResults.ItemsSource = matches;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"GetSearchResult: {ex.Message}");
        }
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
                    assets.Insert(0, new AssetBase { AssetName = "All" });
                    assetList = assets;
                }
            }
        }
        catch (Exception ex)
        {
            await ShowAlertAsync("Error", ex.Message);
        }
    }

    private async void assetSearchResults_SelectedItem(object sender, SelectionChangedEventArgs e)
    {
        try
        {
            var selectedItem = e.CurrentSelection.FirstOrDefault() as AssetBase;
            if (selectedItem == null)
                return;

            activityIndicator.IsVisible = true;

            _asset = selectedItem;
            assetSearchBar.Text = _asset.AssetName;
            assetSearchResults_Frame.IsVisible = false;
            PositionsList.Clear();

            numberOfPosition = DefaultNumberOfPositions;
            positionsStartFromDate = default;
            positionsEndToDate = default;
            lastFilterPopUp = null;
            
            bool isAll = _asset.AssetName == "All";
            reportType = isAll ? ReportAllVessels : ReportSingleVessel;
            pollControls.IsVisible = !isAll;

            await Task.Delay(300);
            await SyncSelectedAssetToMapAsync();   // unlock nautical chart for this asset
            await CallGetPositionsListAsync();

            ((CollectionView)sender).SelectedItem = null;
            if (assetSearchBar.IsSoftInputShowing())
                await assetSearchBar.HideSoftInputAsync(CancellationToken.None);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");
        }
        finally
        {
            activityIndicator.IsVisible = false;
        }
    }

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
        public List<AssetPositionMessageWithProximity>? assetPositionMessages { get; set; } = new();
        public int positionsType { get; set; }
    }
}
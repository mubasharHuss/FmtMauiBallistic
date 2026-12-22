using FalconMegaSolutions.BaseStandard.Entities;
using FalconMegaSolutions.BaseStandard.Enums;
using FmtMauiBallistic.ViewModel;

namespace FmtMauiBallistic.Views;

public partial class NauticalChartView : ContentPage
{
    private NauticalChartsViewModel _vm;

    public NauticalChartView(NauticalChartsViewModel vm)
	{
		InitializeComponent();
		BindingContext = _vm = vm;
        
        this.Loaded += NauticalChartView_Loaded;
        this.Unloaded += NauticalChartView_Unloaded;
    }    
    private void searchBar_TextChanged(object sender, TextChangedEventArgs e)
    {
        _vm?.GetAssetSearchResult(e.NewTextValue);
    }

    private async void NauticalChartView_Unloaded(object? sender, EventArgs e)
    {
        await _vm.UnloadAssetsAsync();
    }

    private async void NauticalChartView_Loaded(object? sender, EventArgs e)
    {
        try
        {
            await _vm.GetUserAssetsListByNauticalChartsServiceStatus();
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK", FlowDirection.LeftToRight);
        }
    }

    private async void OnItemTappedAssetChanged(object sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem != null)
        {
            var asset = e.SelectedItem as AssetBase;

            if (asset != null && asset.AssetGuid != Guid.Empty)
            {
                await _vm.onSelectionChanged(asset.AssetGuid);
                //listView_ServiceAssets.SelectedItem = null;
            }
        }
    }

    private void Btn_EnabledServiceClicked(object sender, EventArgs e)
    {
        _vm.serviceStatusForAssetList = (short)FmtServiceStatus.Enabled;
        _vm.GetUserAssetsListByNauticalChartsServiceStatus().GetAwaiter();

        btn_ExpiredService.BackgroundColor = Colors.Transparent;
        btn_DisabledService.BackgroundColor = Colors.Transparent;

        btn_ExpiredService.TextColor = Application.Current.RequestedTheme == AppTheme.Dark ? (Color)Application.Current.Resources["TextDarkModeColor"]
                : (Color)Application.Current.Resources["TextLightModeColor"];

        btn_DisabledService.TextColor = Application.Current.RequestedTheme == AppTheme.Dark ? (Color)Application.Current.Resources["TextDarkModeColor"]
                : (Color)Application.Current.Resources["TextLightModeColor"];

        btn_EnableService.BackgroundColor = Application.Current.RequestedTheme == AppTheme.Dark ? (Color)Application.Current.Resources["ButtonDarkModeColor"]
                : (Color)Application.Current.Resources["ButtonLightModeColor"];

        btn_EnableService.TextColor = Color.FromArgb("#f5f5f5");
    }

    private void Btn_ExpiredServiceClicked(object sender, EventArgs e)
    {
        _vm.serviceStatusForAssetList = (short)FmtServiceStatus.Expired;
        _vm.GetUserAssetsListByNauticalChartsServiceStatus().GetAwaiter();

        btn_EnableService.BackgroundColor = Colors.Transparent;
        btn_DisabledService.BackgroundColor = Colors.Transparent;

        btn_EnableService.TextColor = Application.Current.RequestedTheme == AppTheme.Dark ? (Color)Application.Current.Resources["TextDarkModeColor"]
                : (Color)Application.Current.Resources["TextLightModeColor"];

        btn_DisabledService.TextColor = Application.Current.RequestedTheme == AppTheme.Dark ? (Color)Application.Current.Resources["TextDarkModeColor"]
                : (Color)Application.Current.Resources["TextLightModeColor"];

        btn_ExpiredService.BackgroundColor = Application.Current.RequestedTheme == AppTheme.Dark ? (Color)Application.Current.Resources["ButtonDarkModeColor"]
                : (Color)Application.Current.Resources["ButtonLightModeColor"];

        btn_ExpiredService.TextColor = Color.FromArgb("#f5f5f5");
    }

    private void Btn_DisabledServiceClicked(object sender, EventArgs e)
    {
        _vm.serviceStatusForAssetList = (short)FmtServiceStatus.Disabled;
        _vm.GetUserAssetsListByNauticalChartsServiceStatus().GetAwaiter();

        btn_EnableService.BackgroundColor = Colors.Transparent;
        btn_ExpiredService.BackgroundColor = Colors.Transparent;

        btn_EnableService.TextColor = Application.Current.RequestedTheme == AppTheme.Dark ? (Color)Application.Current.Resources["TextDarkModeColor"]
                : (Color)Application.Current.Resources["TextLightModeColor"];

        btn_ExpiredService.TextColor = Application.Current.RequestedTheme == AppTheme.Dark ? (Color)Application.Current.Resources["TextDarkModeColor"]
                : (Color)Application.Current.Resources["TextLightModeColor"];

        btn_DisabledService.BackgroundColor = Application.Current.RequestedTheme == AppTheme.Dark ? (Color)Application.Current.Resources["ButtonDarkModeColor"]
                : (Color)Application.Current.Resources["ButtonLightModeColor"];

        btn_DisabledService.TextColor = Color.FromArgb("#f5f5f5");
    }   
}
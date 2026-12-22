using FalconMegaSolutions.BaseStandard.Entities;
using FalconMegaSolutions.BaseStandard.Entity;
using FalconMegaSolutions.BaseStandard.Enums;
using FmtMauiBallistic.ViewModel;

namespace FmtMauiBallistic.Views;

public partial class AisView : ContentPage
{
    AisServiceViewModel _vm;
    public AisView(AisServiceViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
        _vm = vm;
	}
    //protected override void OnAppearing()
    //{
    //    base.OnAppearing();

    //    if (App.LoggedInUser.LoggedInUserRoles.Where(r => r == FmtUserRole.FMTSupport || r == FmtUserRole.FMTSuperUser || r == FmtUserRole.Distributor
    //                 || r == FmtUserRole.DistributorTechnical || r == FmtUserRole.DistributorAssistant || r == FmtUserRole.Reseller).Any())
    //    {
    //        addServiceBtn.IsVisible = true;
    //        listView_ServiceAssets.HeightRequest = 500;
    //    }
    //    else
    //    {
    //        addServiceBtn.IsVisible = false;
    //        listView_ServiceAssets.HeightRequest = 550;
    //    }
    //}
    //private void searchBar_TextChanged(object sender, TextChangedEventArgs e)
    //{
    //    _vm?.GetAssetSearchResult(e.NewTextValue);
    //}

    //private void AisView_Unloaded(object? sender, EventArgs e)
    //{
    //    _vm.UnloadAssetsAsync().GetAwaiter();
    //}

    //private void AisView_Loaded(object? sender, EventArgs e)
    //{
    //    try
    //    {
    //        _vm.GetUserAssetsListAisServiceStatus().GetAwaiter();
    //    }
    //    catch (Exception ex)
    //    {
    //        Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK", FlowDirection.LeftToRight);
    //    }
    //}

    //private async void OnItemTappedAssetChanged(object sender, SelectedItemChangedEventArgs e)
    //{
    //    if (e.SelectedItem != null)
    //    {
    //        var asset = e.SelectedItem as AssetBase;

    //        if (asset != null && asset.AssetGuid != Guid.Empty)
    //        {
    //            await _vm.onSelectionChanged(asset.AssetGuid);
    //            listView_ServiceAssets.SelectedItem = null;
    //        }
    //    }
    //}

    //private void Btn_EnabledServiceClicked(object sender, EventArgs e)
    //{
    //    btn_EnableService.IsEnabled = false;
    //    btn_ExpiredService.IsEnabled = true;
    //    btn_DisabledService.IsEnabled = true;
    //    _vm.serviceStatusForAssetList = (short)FmtServiceStatus.Enabled;
    //    _vm.GetUserAssetsListAisServiceStatus().GetAwaiter();
    //}

    //private void Btn_ExpiredServiceClicked(object sender, EventArgs e)
    //{
    //    btn_EnableService.IsEnabled = true;
    //    btn_ExpiredService.IsEnabled = false;
    //    btn_DisabledService.IsEnabled = true;
    //    _vm.serviceStatusForAssetList = (short)FmtServiceStatus.Expired;
    //    _vm.GetUserAssetsListAisServiceStatus().GetAwaiter();
    //}

    //private void Btn_DisabledServiceClicked(object sender, EventArgs e)
    //{
    //    btn_EnableService.IsEnabled = true;
    //    btn_ExpiredService.IsEnabled = true;
    //    btn_DisabledService.IsEnabled = false;
    //    _vm.serviceStatusForAssetList = (short)FmtServiceStatus.Disabled;
    //    _vm.GetUserAssetsListAisServiceStatus().GetAwaiter();
    //}
}
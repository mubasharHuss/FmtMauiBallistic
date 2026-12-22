using FalconMegaSolutions.BaseStandard.Entities;
using FalconMegaSolutions.BaseStandard.Enums;
using FmtMauiBallistic.ViewModel;

namespace FmtMauiBallistic.Views;

public partial class NauticalChartsBillingProfileServiceView : ContentPage 
{
	NauticalChartsBillingProfileServiceViewModel _vm;
    public List<string> switchIdsForNotificationIndexes = new List<string>();
    string updatedRecipientStr = "";

    public NauticalChartsBillingProfileServiceView (NauticalChartsBillingProfileServiceViewModel vm)
	{
		InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        //await Task.Yield();
        await _vm.InitializeAsync();
        unitsCostNote.IsVisible = false;
        await setUiAccordingToServiceDetail();
        await setRecipientList();    
    }

    private async Task setUiAccordingToServiceDetail()
	{
        await Task.Yield();
        labelAddDuration.Text = "Increase Duration (months)";
        unitsCostNote.Text = "Note: " + string.Format("{0:0.##}", _vm.ServiceDetail.NumberOfMonthsForService * _vm.ServiceDetail.ServiceUnitCharges * _vm.ServiceDetail.ActiveTrackingAssetListCount) + " Fmt Airtime Units would be deducted from current balance for " + _vm.ServiceDetail.ActiveTrackingAssetListCount + " assets for " + _vm.ServiceDetail.NumberOfMonthsForService + " months.";
        if(_vm.IsNotAdded || _vm.IsDisabled)
        {
            labelAddDuration.Text = "Add Duration (months)";
        }

        selectDemoAssetVerticalStackLayout.IsVisible = false;

        if (_vm.ServiceDetail.ActiveTrackingAssetListCount > 0)
        {
            
            actionVerticalStackLayout.IsVisible = true;
            actionControlHorizontalStackLayout.IsVisible = true;
        }

        if (!_vm.ShouldShowNoAssetMessage)
            unitsCostNote.IsVisible = true;
        else
            unitsCostNote.IsVisible = false;
    }

    private async Task setRecipientList()
    {
        await Task.Yield();
        
        if(_vm.recipientList.Count > 0)
        {
            foreach (var i in _vm.recipientList)
            {
                switchIdsForNotificationIndexes.Add(i.NotificationSettingIndex.ToString());
            }

            rexipientsCollectionView.IsVisible = true;
            labelNoRecipients.IsVisible = false;
        }
        else
        {
            rexipientsCollectionView.IsVisible = false;
            labelNoRecipients.IsVisible = true;
        }
    }

    private void Switch_Toggled(object sender, ToggledEventArgs e)
    {
        if (sender is Switch sw)
        {
            string id = sw.AutomationId;
            if (e.Value == false)
                switchIdsForNotificationIndexes.Remove(id);
            else
                switchIdsForNotificationIndexes.Add(id);
        }
    }

    private async void btnEnableOrUpdateService_Clicked(object sender, EventArgs e)
    {
        var index = _vm.SelectedNoOfMonths;
        updatedRecipientStr = "";
        foreach (var i in switchIdsForNotificationIndexes)
        {
            if (i != null)
            {
                if (string.IsNullOrEmpty(updatedRecipientStr))
                    updatedRecipientStr += i.ToString();                

                else
                    updatedRecipientStr += ";" + i.ToString();
            }
            
        }

        if (_vm.ServiceDetail != null)
            _vm.ServiceDetail.RecipientIndexesStr = updatedRecipientStr;

        if (_vm.IsNotAdded)
            await _vm.getNauticalChartsServiceActionConfirmationFromUser(updatedRecipientStr, FmtServiceStatus.Enabled);
        else 
            await _vm.getNauticalChartsServiceActionConfirmationFromUser(updatedRecipientStr, FmtServiceStatus.Updated);
    }

    private void noOfMonthsList_SelectedIndexChanged(object sender, EventArgs e)
    {
        if(_vm != null)
        {
            if (!string.IsNullOrEmpty(_vm.SelectedNoOfMonths))
            {
                try
                {
                    int selectedMonths = int.Parse(_vm.SelectedNoOfMonths);
                    _vm.ServiceDetail.NumberOfMonthsForService = selectedMonths;
                    unitsCostNote.Text = "Note: " + string.Format("{0:0.##}", _vm.ServiceDetail.NumberOfMonthsForService * _vm.ServiceDetail.ServiceUnitCharges * _vm.ServiceDetail.ActiveTrackingAssetListCount) + " Fmt Airtime Units would be deducted from current balance for " + _vm.ServiceDetail.ActiveTrackingAssetListCount + " assets for " + _vm.ServiceDetail.NumberOfMonthsForService + " months."; ;
                    unitsCostNote.FontAttributes = FontAttributes.Bold;
                    unitsCostNote.IsVisible = true;

                }
                catch(Exception ex)
                {
                    Console.WriteLine(ex);
                }
            }
        }
    }

    private async void btnConfirmDemo_Clicked(object sender, EventArgs e)
    {
        await _vm.getNauticalChartsServiceActionConfirmationFromUser(updatedRecipientStr, FmtServiceStatus.Demo);
    }

    private void btnCancelDemoEnable_Clicked(object sender, EventArgs e)
    {
        selectDemoAssetVerticalStackLayout.IsVisible = false;
        actionControlHorizontalStackLayout.IsVisible = true;
        actionVerticalStackLayout.IsVisible = true;

        unitsCostNote.Text = "Note: " + string.Format("{0:0.##}", _vm.ServiceDetail.NumberOfMonthsForService * _vm.ServiceDetail.ServiceUnitCharges * _vm.ServiceDetail.ActiveTrackingAssetListCount) + " Fmt Airtime Units would be deducted from current balance for " + _vm.ServiceDetail.ActiveTrackingAssetListCount + " assets for " + _vm.ServiceDetail.NumberOfMonthsForService + " months."; ;
        unitsCostNote.FontAttributes = FontAttributes.Bold;
        unitsCostNote.IsVisible = true;
    }

    private void btnEnableDemo_Clicked(object sender, EventArgs e)
    {
        actionControlHorizontalStackLayout.IsVisible = false;
        selectDemoAssetVerticalStackLayout.IsVisible = true;
        actionVerticalStackLayout.IsVisible = false;

        unitsCostNote.Text = "Note: This will enable a one-time 14 days Demo.";
        unitsCostNote.FontAttributes = FontAttributes.Bold;
        unitsCostNote.IsVisible = true;
    }

    private void Picker_SelectedIndexChanged(object sender, EventArgs e)
    {
        updatedRecipientStr = "";
        foreach (var i in switchIdsForNotificationIndexes)
        {
            if (string.IsNullOrEmpty(updatedRecipientStr))
                updatedRecipientStr += i;
            else
                updatedRecipientStr += ";" + i;
        }
        var selectedAsset = (AssetBase)demoAssetPicker.SelectedItem;
        _vm.demoAssetIndex = selectedAsset.AssetID;
    }

    private async void btnDisableService_Clicked(object sender, EventArgs e)
    {
        await _vm.getNauticalChartsServiceActionConfirmationFromUser(updatedRecipientStr, FmtServiceStatus.Disabled);
    }
}
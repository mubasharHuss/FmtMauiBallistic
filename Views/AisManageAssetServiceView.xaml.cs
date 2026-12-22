using FmtMauiBallistic.ViewModel;
using FmtMauiBallistic.Data;
namespace FmtMauiBallistic.Views;

public partial class AisManageAssetServiceView : ContentPage
{
    AisManageAssetServiceViewModel _vm;
    public AisManageAssetServiceView(AisManageAssetServiceViewModel vm)
	{
		InitializeComponent();
        BindingContext = vm;
        _vm = vm;    
    }

    protected async override void OnAppearing()
    {
        base.OnAppearing();

        await _vm.InitializeAsync();
        activityIndicator.IsVisible = false;
        setUi();
    }

    private void setUi()
    {
        unitsCostNote.Text = "Note: " + string.Format("{0:0.##}", _vm.ServiceDetail.NumberOfMonthsForService * _vm.ServiceDetail.UnitsChargePerMonth) + " Fmt Airtime Units would be deducted from current balance.";
        unitsCostNote.FontAttributes = FontAttributes.Bold;
        unitsCostNote.IsVisible = true;

        if(_vm.ServiceDetail.AssetNotificationRecipientDetail.AssetNotificationRecipients.Count == 0)
        {
            labelNoRecipients.IsVisible = true;
            tableRecipients.IsVisible = false;
        }
        else
        {
            labelNoRecipients.IsVisible = false;
            tableRecipients.IsVisible = true;
        }
    }   
    private void noOfMonthsList_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_vm != null)
        {
            if (!string.IsNullOrEmpty(_vm.SelectedNoOfMonths))
            {
                try
                {
                    int selectedMonths = int.Parse(_vm.SelectedNoOfMonths);
                    _vm.ServiceDetail.NumberOfMonthsForService = selectedMonths;
                    unitsCostNote.Text = "Note: " + string.Format("{0:0.##}", selectedMonths * _vm.ServiceDetail.UnitsChargePerMonth) + " Fmt Airtime Units would be deducted from current balance.";
                    unitsCostNote.FontAttributes = FontAttributes.Bold;
                    unitsCostNote.IsVisible = true;

                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex);
                }
            }
        }
    }

    private void btnEnableOrUpdateService_Clicked(object sender, EventArgs e)
    {

    }

    private void btnEnableDemo_Clicked(object sender, EventArgs e)
    {
        unitsCostNote.Text = "Note: This is a one time Demo of '7' days only!";
    }

    private void btnDisableService_Clicked(object sender, EventArgs e)
    {

    }
}
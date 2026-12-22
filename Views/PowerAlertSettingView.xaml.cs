using FmtMauiBallistic.ViewModel;

namespace FmtMauiBallistic.Views;

public partial class PowerAlertSettingView : ContentPage
{
	PowerAlertSettingViewModel _vm;

    public PowerAlertSettingView(PowerAlertSettingViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
		_vm = vm;
        setUI();
    }

    private void setUI()
    {
        if (_vm.Setting.RepeatPowerFailureAlerts)
        {
            lowPowerAlertDuraitonHorizontalStackLayout.IsVisible = true;
            labelAlertDuration.IsVisible = true;
        }
        else
        {
            lowPowerAlertDuraitonHorizontalStackLayout.IsVisible = false;
            labelAlertDuration.IsVisible = false;
        }
    }

    private void toggleRepeatAlert_Toggled(object sender, ToggledEventArgs e)
    {
        _vm.Setting.RepeatPowerFailureAlerts = toggleRepeatAlert.IsToggled;

        if (toggleRepeatAlert.IsToggled)
        {
            lowPowerAlertDuraitonHorizontalStackLayout.IsVisible = true;
            labelAlertDuration.IsVisible = true;
            toggleRepeatAlert.ThumbColor = Color.Parse("White");
        }
        else
        {
            lowPowerAlertDuraitonHorizontalStackLayout.IsVisible = false;
            labelAlertDuration.IsVisible = false;
            toggleRepeatAlert.ThumbColor = Color.Parse("Gray");
        }
    }

    private void toggleEnableAlert_Toggled(object sender, ToggledEventArgs e)
    {
        _vm.Setting.EnablePowerAlerts = toggleEnableAlert.IsToggled;

        if (toggleEnableAlert.IsToggled)
            toggleEnableAlert.ThumbColor = Color.Parse("White");
        
        else
            toggleEnableAlert.ThumbColor = Color.Parse("Gray");
    }

    private void btnUpdateSetting_Clicked(object sender, EventArgs e)
    {
        _vm.UpdatePowerAlertSettingAsync().GetAwaiter();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        if (BindingContext is PowerAlertSettingViewModel vm)
            vm.CancelOperations();
    }

}
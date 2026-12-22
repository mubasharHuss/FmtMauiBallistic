using FalconMegaSolutions.BaseStandard.Entities;
using FmtMauiBallistic.ViewModel;
using System.Threading.Tasks;

namespace FmtMauiBallistic.Views;

public partial class AddNewFmtNotificationView : ContentPage
{
    AddNewFmtNotificationViewModel _vm;
    public AddNewFmtNotificationView(AddNewFmtNotificationViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
        if (_vm.NotificationSettingsModel != null)
        {
            switch (_vm.NotificationSettingsModel.NotificationSendingMethod)
            {
                case "Email":
                    pickerNotificationsRerportForEmail.SelectedIndex = _vm.NotificationSettingsModel.ReportFormatIndex - 1;
                    break;
                case "SMS":
                    pickerNotificationsRerportforSms.SelectedIndex = _vm.NotificationSettingsModel.ReportFormatIndex - 1;
                    break;
                case "WhatsApp":
                    pickerNotificationsRerportforWhatsApp.SelectedIndex = _vm.NotificationSettingsModel.ReportFormatIndex - 1;
                    break;
                default:
                    break;
            }
        }

    }

    private void OnSelectedReportSendingMethodIndexChanged(object sender, EventArgs e)
    {
        var picker = (Picker)sender;
        int selectedIndex = picker.SelectedIndex;

        if (selectedIndex != -1)
        {
            _vm.setupViewAccordingToSendingReportType(picker.Items[selectedIndex]);
        }
    }

    private void OnSelectedReportFormateChanged(object sender, EventArgs e)
    {
        var picker = (Picker)sender;
        var selecteditem = (FalconMegaSolutions.BaseStandard.Entities.NotificationReportFormatEntity)picker.SelectedItem;

        if (selecteditem != null)
        {
            _vm.setupViewAccordingToSendingReportFormate(selecteditem.NotificationFormatDispalyName, selecteditem.NotificationFormatIndex);
            
        }
    }

    private async void phoneCountryCode_Unfocused(object sender, FocusEventArgs e)
    {
        await _vm.checkCountryCodeAvailability();
    }

    private async void phoneNumber_Unfocused(object sender, FocusEventArgs e)
    {
        if (!string.IsNullOrEmpty(phoneNumber.Text))
        {
            if (string.IsNullOrWhiteSpace(phoneNumber.Text))
                await Shell.Current.DisplayAlertAsync("Invalid Input", $"No white-space allowed in Phone Number.", "OK", FlowDirection.LeftToRight);
            else
                await _vm.checkNumberValidity();
        }
        else if(_vm.IsCountryCodeValid)
            await Shell.Current.DisplayAlertAsync("Input required", $"Phone Number input required.", "OK", FlowDirection.LeftToRight);
    }

    private void BackGround_Tapped(object sender, TappedEventArgs e)
    {
        if (phoneCountryCode.IsFocused)
            phoneCountryCode.Unfocus();

        if (phoneNumber.IsFocused)
            phoneNumber.Unfocus();
    }

    private void phoneCountryCode_TextChanged(object sender, TextChangedEventArgs e)
    {
        _vm.IsCountryCodeValid = true;
    }

    private async void btnCancel_Clicked(object sender, EventArgs e)
    {
        bool answer = await DisplayAlertAsync("Please Confirm!", "Are you sure you want to cancel the changes?", "Yes", "No");
        if (answer)
            await Navigation.PopAsync();
    }
}
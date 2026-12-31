using FmtMauiBallistic.ViewModel;

namespace FmtMauiBallistic.Views;

public partial class SettingsView : ContentPage
{
    SettingsViewModel _vm;
    int selectedNumberOfDays = 0;
    public SettingsView(SettingsViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;

        var autoDelDays = Preferences.Get(FmtAppContants.AutoDeleteDays, string.Empty);
        //var data = Preferences.Get(FmtAppContants.LastNotificationsDeletedOn, string.Empty);

        if (autoDelDays != "")
        {
            int parseAutoDeleteNotificationDays = 10;
            Int32.TryParse(autoDelDays, out parseAutoDeleteNotificationDays);
            pickerAutoDeletNotifications.SelectedIndex = parseAutoDeleteNotificationDays != -1 ? parseAutoDeleteNotificationDays - 1 : 0;
        }
    }

    private void OpenNotificationSettings(object sender, EventArgs args) => AppInfo.Current.ShowSettingsUI();

    private void updateNumberOfDaysToDeleteNotifications(object sender, EventArgs e)
    {
        Preferences.Remove(Services.BackgroundFetchService.CleanupKey);
        Preferences.Remove(FmtAppContants.LastNotificationsDeletedOn);
        Preferences.Set(FmtAppContants.AutoDeleteDays, $"{selectedNumberOfDays}");
        Preferences.Set(FmtAppContants.LastNotificationsDeletedOn, $"{DateTime.Now.AddDays(selectedNumberOfDays)}");
    }

    private void onChangedNotificationsIndex(object sender, EventArgs e)
    {
        var picker = (Picker)sender;
        var pickerSelectedIndex = picker.SelectedIndex;
        if (pickerSelectedIndex != -1)
        {
            int.TryParse(picker.Items[pickerSelectedIndex], out int days);
            selectedNumberOfDays = days;
        }
    }
}
using FalconMegaSolutions.BaseStandard.Entities;

namespace FmtMauiBallistic.Views.Controls;

public partial class TabBar : Grid
{
    public TabBar() => InitializeComponent();

    private async void btnHome_Pressed(object sender, TappedEventArgs e) =>
        await ControlNavigation.OpenAsync(() => new HomeView(new ViewModel.HomeViewModel()));

    private async void btnMap_Pressed(object sender, TappedEventArgs e) =>
        await ControlNavigation.OpenAsync(() => new MapView(new AssetBase()));

    private async void btnSettings_Pressed(object sender, TappedEventArgs e) =>
        await ControlNavigation.OpenAsync(() => new SettingsView(new ViewModel.SettingsViewModel()));

    private async void btnUser_Pressed(object sender, TappedEventArgs e) =>
        await ControlNavigation.OpenAsync(() => new AccountDetailsView(new ViewModel.AccountDetailsViewModel()));
}

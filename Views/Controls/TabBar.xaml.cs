using FalconMegaSolutions.BaseStandard.Entities;

namespace FmtMauiBallistic.Views.Controls;

public partial class TabBar : Grid
{
    public TabBar()
    {
        InitializeComponent();
        Loaded += OnBarLoaded;
    }

    private void OnBarLoaded(object? sender, EventArgs e)
    {
        // Each page owns its bar, including when restored by back navigation.
        Element? host = Parent;
        while (host is not null and not Page)
            host = host.Parent;

        switch (host)
        {
            case MapView:
                Highlight(mapTab, mapIndicator, mapIcon, mapCaption);
                break;
            case SettingsView:
                Highlight(settingsTab, settingsIndicator, settingsIcon, settingsCaption);
                break;
            case AccountDetailsView:
                Highlight(accountTab, accountIndicator, accountIcon, accountCaption);
                break;
            case HomeView or AisView or PollCurrentPositionView or PollPowerStatusView:
                Highlight(homeTab, homeIndicator, homeIcon, homeCaption);
                break;
        }
    }

    private static void Highlight(Grid tab, BoxView indicator, Label icon, Label caption)
    {
        indicator.IsVisible = true;
        icon.TextColor = Colors.White;
        caption.FontAttributes = FontAttributes.Bold;
        SemanticProperties.SetDescription(tab, $"{caption.Text}, selected");
    }

    private async void btnHome_Pressed(object sender, TappedEventArgs e) =>
        await ControlNavigation.OpenAsync(() => new HomeView(new ViewModel.HomeViewModel()));

    private async void btnMap_Pressed(object sender, TappedEventArgs e) =>
        await ControlNavigation.OpenAsync(() => new MapView(new AssetBase()));

    private async void btnSettings_Pressed(object sender, TappedEventArgs e) =>
        await ControlNavigation.OpenAsync(() => new SettingsView(new ViewModel.SettingsViewModel()));

    private async void btnUser_Pressed(object sender, TappedEventArgs e) =>
        await ControlNavigation.OpenAsync(() => new AccountDetailsView(new ViewModel.AccountDetailsViewModel()));
}

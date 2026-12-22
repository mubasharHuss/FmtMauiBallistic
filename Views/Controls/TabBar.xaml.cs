using FalconMegaSolutions.BaseStandard.Entities;
using FmtMauiBallistic.Models;
namespace FmtMauiBallistic.Views.Controls;

public partial class TabBar : Grid
{
    public TabBar()
    {
        InitializeComponent();
        //homeTab.Background = Color.FromRgba("#fd0e0e");
    }
    private void btnHome_Pressed(object sender, TappedEventArgs e)
    {
        string title = Shell.Current.CurrentPage.Title;
        if (title != "Home")
        {
            Shell.Current.Navigation.PushAsync(new HomeView(new ViewModel.HomeViewModel()));
            //homeTab.Background = Color.FromRgba("#fd0e0e");
        }
    }
    private void btnMap_Pressed(object sender, TappedEventArgs e)
    {
        string title = Shell.Current.CurrentPage.Title;
        if (title != "MapView")
        {
            Shell.Current.Navigation.PushAsync(new MapView(new AssetBase()));
            //mapTab.Background = Color.FromRgba("#fd0e0e");
        }
    }

    private void btnSettings_Pressed(object sender, TappedEventArgs e)
    {
        string title = Shell.Current.CurrentPage.Title;
        if (title != "Settings")
        {
            Shell.Current.Navigation.PushAsync(new SettingsView(new ViewModel.SettingsViewModel()));
            //settingTab.Background = Color.FromRgba("#fd0e0e");
        }
    }

    private void btnUser_Pressed(object sender, TappedEventArgs e)
    {
        string title = Shell.Current.CurrentPage.Title;
        if (title != "Account Details")
        {
            Shell.Current.Navigation.PushAsync(new AccountDetailsView(new ViewModel.AccountDetailsViewModel()));
            //settingTab.Background = Color.FromRgba("#fd0e0e");
        }
    }
}
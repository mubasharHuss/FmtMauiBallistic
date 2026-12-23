using FmtMauiBallistic.Models;
using FmtMauiBallistic.Views.Controls;
using FmtMauiBallistic.Services;

namespace FmtMauiBallistic.Views;

public partial class LoadingView : ContentPage
{
    public LoadingView()
    {
        InitializeComponent();
    }

    protected async override void OnNavigatedTo(NavigatedToEventArgs args)
    {
        LoggedInUser? user = null;
        try
        {
            Preferences.Remove(nameof(App.LoggedInUser));
            using var db = new Data.DatabaseContext();
            await db.RemoveLegacyPasswordsAsync();
            user = await SessionStore.ReadAsync(SessionStore.Snapshot);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Startup session unavailable: {ex.GetType().Name}");
        }

        App.LoggedInUser = user;
        if (user == null)
        {
            SessionStore.Clear();
#if ANDROID
            Platforms.Android.AndroidServiceManager.StopMyService();
#endif
            await Shell.Current.GoToAsync($"//{nameof(LoginView)}");
        }
        else
        {
            AppShell.Current.FlyoutHeader = new FlyoutHeaderControlView();
#if ANDROID
            Platforms.Android.AndroidServiceManager.StartMyService();
#elif IOS
            _ = AppDelegate.SyncNotificationsAsync("restore");
#endif
            await Shell.Current.GoToAsync($"//{nameof(HomeView)}");
        }
        base.OnNavigatedTo(args);
    }
}


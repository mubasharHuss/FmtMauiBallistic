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

    private bool opening;

    protected override async void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
        await OpenAsync();
    }

    private async void RetryClicked(object? sender, EventArgs args) => await OpenAsync();

    private async Task OpenAsync()
    {
        if (opening) return;
        opening = true;
        try
        {
            Retry.IsVisible = false;
            Progress.IsRunning = true;
            Status.Text = "Opening your account…";
            Brand.Opacity = 0.7;
            _ = Brand.FadeToAsync(1, 180);
            await RestoreAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Startup failed: {ex.GetType().Name}");
            Status.Text = "Couldn’t open the app. Please try again.";
            Retry.IsVisible = true;
        }
        finally
        {
            Progress.IsRunning = false;
            opening = false;
        }
    }

    private async Task RestoreAsync()
    {
        Preferences.Remove(nameof(App.LoggedInUser));
        using var db = new Data.DatabaseContext();
        await db.RemoveLegacyPasswordsAsync();
        LoggedInUser? user = null;
        try
        {
            user = await SessionStore.ReadAsync(SessionStore.Snapshot);
        }
        catch (Newtonsoft.Json.JsonException)
        {
            // Corrupt serialized data requires a fresh login.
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
    }
}


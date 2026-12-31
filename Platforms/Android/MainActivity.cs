using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using FmtMauiBallistic.Platforms.Android;

namespace FmtMauiBallistic;

[Activity(
    Theme = "@style/Maui.SplashTheme",
    MainLauncher = true,
    ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation |
        ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize |
        ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
    protected override async void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        CreateNotificationFromIntent(Intent);

        if (!OperatingSystem.IsAndroidVersionAtLeast(33))
            return;

        try
        {
            await Permissions.RequestAsync<NotificationPermission>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[MainActivity] Notification permission request failed: {ex}");
        }
    }

    protected override void OnNewIntent(Intent? intent)
    {
        base.OnNewIntent(intent);
        CreateNotificationFromIntent(intent);
    }

    protected override void OnResume()
    {
        base.OnResume();
        global::FmtMauiBallistic.Services.SessionLifecycle.Watch();
        AndroidServiceManager.SetVisible(true);
    }

    protected override void OnPause()
    {
        AndroidServiceManager.SetVisible(false);
        base.OnPause();
    }

    private static void CreateNotificationFromIntent(Intent? intent)
    {
        if (intent is null ||
            (!intent.HasExtra(NotificationManagerService.TitleKey) &&
             !intent.HasExtra(NotificationManagerService.MessageKey)))
            return;

        var title = intent.GetStringExtra(NotificationManagerService.TitleKey);
        var message = intent.GetStringExtra(NotificationManagerService.MessageKey);
        var service = IPlatformApplication.Current?.Services.GetService<INotificationManagerService>();
        service?.ReceiveNotification(title, message);
    }
}

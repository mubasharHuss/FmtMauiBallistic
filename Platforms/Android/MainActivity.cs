using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using AndroidX.Core.Content;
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
        AndroidServiceManager.MainActivity = this;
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

    protected override void OnDestroy()
    {
        if (ReferenceEquals(AndroidServiceManager.MainActivity, this))
            AndroidServiceManager.MainActivity = null;

        base.OnDestroy();
    }

    public void StartMyService()
    {
        var intent = new Intent(this, typeof(FmtForgroundService));
        intent.PutExtra("inputExtra", FmtAppContants.ForgroundServiceDisplayName);

        if (OperatingSystem.IsAndroidVersionAtLeast(26))
            ContextCompat.StartForegroundService(this, intent);
        else
            StartService(intent);
    }

    public void StopMyService()
    {
        StopService(new Intent(this, typeof(FmtForgroundService)));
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

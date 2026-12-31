using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using FmtMauiBallistic.Platforms.Android;

namespace FmtMauiBallistic;

[Activity(
    Theme = "@style/Maui.SplashTheme",
    MainLauncher = true,
    LaunchMode = LaunchMode.SingleTop,
    ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation |
        ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize |
        ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        if (savedInstanceState == null && Intent != null)
            Plugin.LocalNotification.LocalNotificationCenter.NotifyNotificationTapped(Intent);
    }

    protected override void OnNewIntent(Intent? intent)
    {
        base.OnNewIntent(intent);
        if (intent != null) Plugin.LocalNotification.LocalNotificationCenter.NotifyNotificationTapped(intent);
    }

    protected override void OnResume()
    {
        base.OnResume();
        global::FmtMauiBallistic.Services.SessionLifecycle.Watch();
        AndroidServiceManager.SetVisible(true);
        global::FmtMauiBallistic.Services.NotificationNavigation.SetActive(true);
    }

    protected override void OnPause()
    {
        global::FmtMauiBallistic.Services.NotificationNavigation.SetActive(false);
        AndroidServiceManager.SetVisible(false);
        base.OnPause();
    }
}

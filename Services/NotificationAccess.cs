#if IOS
using UserNotifications;
#endif

namespace FmtMauiBallistic.Services;

internal static class NotificationAccess
{
    private const string Requested = "fmt.notifications.requested";
    private const string Explained = "fmt.notifications.explained";
    private static bool checking;

    internal static async Task CheckAsync()
    {
        var session = SessionStore.Snapshot;
        if (checking || session.Length == 0 || App.LoggedInUser == null) return;
        checking = true;
        try
        {
#if ANDROID
            if (OperatingSystem.IsAndroidVersionAtLeast(33) &&
                !Preferences.Get(Requested, false))
            {
                await Permissions.RequestAsync<Platforms.Android.NotificationPermission>();
                Preferences.Set(Requested, true);
            }
            var context = global::Android.App.Application.Context;
            var manager = context.GetSystemService(global::Android.Content.Context.NotificationService)
                as global::Android.App.NotificationManager;
            bool enabled = manager?.AreNotificationsEnabled() == true;
#elif IOS
            var center = UNUserNotificationCenter.Current;
            var settings = await center.GetNotificationSettingsAsync();
            if (settings.AuthorizationStatus == UNAuthorizationStatus.NotDetermined)
            {
                if (session != SessionStore.Snapshot) return;
                await center.RequestAuthorizationAsync(UNAuthorizationOptions.Alert | UNAuthorizationOptions.Sound);
                settings = await center.GetNotificationSettingsAsync();
            }
            bool enabled = settings.AuthorizationStatus != UNAuthorizationStatus.Denied;
#else
            bool enabled = true;
#endif
            if (session != SessionStore.Snapshot) return;
            if (enabled)
            {
                Preferences.Remove(Explained);
                return;
            }
            if (Preferences.Get(Explained, false) || Shell.Current == null) return;
            Preferences.Set(Explained, true);
            bool open = await Shell.Current.DisplayAlertAsync("Notifications are off",
                "Device alerts are disabled. You can still read updates in the Notifications inbox.",
                "Open settings", "Later");
            if (open && session == SessionStore.Snapshot) AppInfo.Current.ShowSettingsUI();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Notification permissions: {ex.GetType().Name}");
        }
        finally { checking = false; }
    }
}

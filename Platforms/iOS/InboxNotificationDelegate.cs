using FmtMauiBallistic.Services;
using UserNotifications;

namespace FmtMauiBallistic.Platforms.iOS;

internal sealed class InboxNotificationDelegate : UNUserNotificationCenterDelegate
{
    internal static void HandleResponse(UNNotificationResponse? response)
    {
        if (response?.IsDefaultAction == true)
            NotificationNavigation.Tapped(response.Notification.Request.Identifier);
    }

    public override void DidReceiveNotificationResponse(UNUserNotificationCenter center,
        UNNotificationResponse response, Action completionHandler)
    {
        try { HandleResponse(response); }
        finally { completionHandler(); }
    }

    public override void WillPresentNotification(UNUserNotificationCenter center,
        UNNotification notification, Action<UNNotificationPresentationOptions> completionHandler)
    {
        string tag = notification.Request.Identifier;
        MainThread.BeginInvokeOnMainThread(() =>
        {
            bool current = NotificationTag.Matches(tag, SessionStore.Snapshot);
            completionHandler(current && Shell.Current?.CurrentPage is not Views.NotificationsView
                ? UNNotificationPresentationOptions.Alert | UNNotificationPresentationOptions.Sound
                : UNNotificationPresentationOptions.None);
        });
    }
}

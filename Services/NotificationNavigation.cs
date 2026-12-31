using FmtMauiBallistic.Views;
using FmtMauiBallistic.ViewModel;

namespace FmtMauiBallistic.Services;

internal static class NotificationNavigation
{
    private static string? ready;
    private static string? pending;
    private static bool active;
    private static string? lastOpened;

    internal static void Tapped(string? tag) => MainThread.BeginInvokeOnMainThread(() =>
    {
        if (tag == lastOpened || !NotificationTag.Matches(tag, SessionStore.Snapshot)) return;
        pending = tag;
        TryOpen();
    });

    internal static void SetActive(bool value)
    {
        active = value;
        if (!active) return;
        TryOpen();
        if (ready == SessionStore.Snapshot) _ = NotificationAccess.CheckAsync();
    }

    internal static void HomeReady()
    {
        ready = SessionStore.Snapshot;
        TryOpen();
        if (active) _ = NotificationAccess.CheckAsync();
    }

    internal static void Clear() => ready = pending = lastOpened = null;

    private static void TryOpen()
    {
        if (!active || pending == null || App.LoggedInUser == null || Shell.Current == null) return;
        var session = SessionStore.Snapshot;
        if (ready != session || !NotificationTag.Matches(pending, session)) return;
        lastOpened = pending;
        pending = null;
        _ = Views.Controls.ControlNavigation.OpenAsync(
            () => new NotificationsView(new NotificationsViewModel()));
    }
}

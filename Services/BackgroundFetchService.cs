using FmtMauiBallistic.Data;

namespace FmtMauiBallistic.Services;

internal static class BackgroundFetchService
{
    private static readonly SemaphoreSlim Gate = new(1, 1);
    private static string? lastSession;
    private static long lastSuccess;
    internal const string CleanupKey = "NotificationCleanupUtcTicks";

    internal static string Snapshot => SessionStore.Snapshot;

    internal static event Action? InboxChanged;

    internal static void NotifyInboxChanged(string snapshot)
    {
        if (InboxChanged == null) return;
        MainThread.BeginInvokeOnMainThread(() =>
        {
            if (snapshot == Snapshot) InboxChanged?.Invoke();
        });
    }

    internal static async Task<bool> SyncAsync(CancellationToken token = default, bool force = false)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
        timeout.CancelAfter(TimeSpan.FromSeconds(22));
        var ct = timeout.Token;
        try
        {
            string id = SessionStore.CurrentId;
            string snapshot = Snapshot;
            if (snapshot.Length == 0)
            {
                if (id.Length != 0) SessionLifecycle.Reject(id);
                return false;
            }
            if (ct.IsCancellationRequested ||
                Connectivity.Current.NetworkAccess != NetworkAccess.Internet) return false;

            await Gate.WaitAsync(ct);
            try
            {
                if (snapshot != Snapshot) return false;
                if (!force && lastSuccess != 0 && lastSession == snapshot &&
                    Environment.TickCount64 - lastSuccess < 30000)
                    return true;

                using var user = await SessionStore.ReadAsync(snapshot);
                if (user == null) return false;
                ct.ThrowIfCancellationRequested();
                await CleanupIfDueAsync(snapshot);
                ct.ThrowIfCancellationRequested();
                if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet) return false;
                using var profiles = new UserProfileGateway();
                var profile = await profiles.GetLogedInUser();
                if (profile == null || snapshot != Snapshot) return false;
                bool sameAccount = profile.UserGuid == Guid.Empty
                    ? string.Equals(profile.UserName, user.UserName, StringComparison.Ordinal)
                    : profile.UserGuid == user.UserGuid;
                if (!sameAccount) return false;

                using var service = new MobileFmtNotificationService();
                var result = await service.FetchAsync(user, snapshot, profile, ct);
                if (result == null || snapshot != Snapshot) return false;
                lastSuccess = Environment.TickCount64;
                lastSession = snapshot;
                return true;
            }
            finally { Gate.Release(); }
        }
        catch (OperationCanceledException) { return false; }
        catch (Exception ex)
        {
            Console.WriteLine($"Notification sync failed: {ex.GetType().Name}");
            return false;
        }
    }

    private static async Task CleanupIfDueAsync(string snapshot)
    {
        try
        {
            long elapsed = DateTime.UtcNow.Ticks - Preferences.Get(CleanupKey, 0L);
            if (elapsed >= 0 && elapsed < TimeSpan.TicksPerDay) return;

            var setting = Preferences.Get(FmtAppContants.AutoDeleteDays, string.Empty);
            var now = DateTime.Now;
            if (!int.TryParse(setting, out int days) || days <= 0 || days > (now - DateTime.MinValue).TotalDays)
            {
#if ANDROID
                days = 10; // Retain the existing Android default.
#else
                return; // iOS previously kept history unless the user chose a retention period.
#endif
            }

            using var db = new DatabaseContext();
            if (await db.DeleteExpiredNotificationsAsync(now.AddDays(-days)) > 0)
                NotifyInboxChanged(snapshot);
            Preferences.Set(CleanupKey, DateTime.UtcNow.Ticks);
        }
        catch (Exception ex)
        {
            // Maintenance failure must not block new alerts.
            Console.WriteLine($"Notification cleanup: {ex.GetType().Name}");
        }
    }
}

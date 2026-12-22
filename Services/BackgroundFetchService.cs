using FmtMauiBallistic.Data;
using FmtMauiBallistic.Models;
using Newtonsoft.Json;

namespace FmtMauiBallistic.Services;

internal static class BackgroundFetchService
{
    private static readonly SemaphoreSlim Gate = new(1, 1);
    private static Guid lastUser;
    private static long lastSuccess;
    internal const string CleanupKey = "NotificationCleanupUtcTicks";

    internal static string Snapshot => Preferences.Get(nameof(App.LoggedInUser), string.Empty);

    internal static LoggedInUser? ReadSession(string snapshot)
    {
        if (string.IsNullOrWhiteSpace(snapshot)) return null;
        try
        {
            var user = JsonConvert.DeserializeObject<LoggedInUser>(snapshot);
            if (string.IsNullOrWhiteSpace(user?.UserName) ||
                string.IsNullOrWhiteSpace(user.JwtToken?.AccessToken) ||
                user.JwtToken.ExpiresOn.ToUniversalTime() <= DateTime.UtcNow)
                return null;
            return user;
        }
        catch (JsonException) { return null; }
    }

    internal static async Task<bool> SyncAsync(CancellationToken token = default)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
        timeout.CancelAfter(TimeSpan.FromSeconds(22));
        var ct = timeout.Token;
        try
        {
            await Gate.WaitAsync(ct);
            try
            {
                var snapshot = Snapshot;
                using var user = ReadSession(snapshot);
                if (user == null) return false;
                if (lastSuccess != 0 && lastUser == user.UserGuid &&
                    Environment.TickCount64 - lastSuccess < 30000)
                    return true;

                await CleanupIfDueAsync();
                ct.ThrowIfCancellationRequested();
                if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet) return false;
                using var profiles = new UserProfileGateway();
                var profile = await profiles.GetLogedInUser();
                if (profile == null || snapshot != Snapshot) return false;

                using var service = new MobileFmtNotificationService();
                var result = await service.FetchAsync(user, snapshot, profile, ct);
                if (result == null) return false;
                lastSuccess = Environment.TickCount64;
                lastUser = user.UserGuid;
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

    private static async Task CleanupIfDueAsync()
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
            await db.DeleteExpiredNotificationsAsync(now.AddDays(-days));
            Preferences.Set(CleanupKey, DateTime.UtcNow.Ticks);
        }
        catch (Exception ex)
        {
            // Maintenance failure must not block new alerts.
            Console.WriteLine($"Notification cleanup: {ex.GetType().Name}");
        }
    }
}

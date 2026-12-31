using MonkeyCache.FileStore;

namespace FmtMauiBallistic.Services;

internal static class SessionLifecycle
{
    private static CancellationTokenSource? expiry;

    // Called on the UI thread after login, restoration and foreground activation.
    internal static void Watch()
    {
        var user = App.LoggedInUser;
        if (user == null) return;
        expiry?.Cancel();
        expiry = new CancellationTokenSource();
        _ = WatchAsync(SessionStore.CurrentId, user.JwtToken.ExpiresOn.ToUniversalTime(), expiry);
    }

    private static async Task WatchAsync(string id, DateTime expires, CancellationTokenSource source)
    {
        try
        {
            while (SessionStore.IsCurrent(id))
            {
                var remaining = expires - DateTime.UtcNow;
                if (remaining <= TimeSpan.Zero || SessionStore.Snapshot.Length == 0)
                {
                    Reject(id);
                    return;
                }
                await Task.Delay(remaining > TimeSpan.FromDays(1) ? TimeSpan.FromDays(1) : remaining, source.Token);
                source.Token.ThrowIfCancellationRequested();
            }
        }
        catch (OperationCanceledException) when (source.IsCancellationRequested) { }
        finally
        {
            if (ReferenceEquals(expiry, source)) expiry = null;
            source.Dispose();
        }
    }

    internal static void Reject(string id)
    {
        MainThread.BeginInvokeOnMainThread(async () =>
        {
            if (!SessionStore.IsCurrent(id)) return;
            try { await SignOutAsync(); }
            catch (Exception ex) { Console.WriteLine($"Session expiration: {ex.GetType().Name}"); }
        });
    }

    internal static async Task SignOutAsync()
    {
        bool hadUser = App.LoggedInUser != null;
        await ClearAsync();
        if (hadUser && App.LoggedInUser == null && Shell.Current != null)
            await Shell.Current.GoToAsync("//LoginView");
    }

    internal static async Task ClearAsync()
    {
        expiry?.Cancel();
        NotificationNavigation.Clear();
        SessionStore.Clear();
        App.LoggedInUser?.Dispose();
        App.LoggedInUser = null;
#if ANDROID
        Platforms.Android.AndroidServiceManager.StopMyService();
#elif IOS
        AppDelegate.CancelRefresh();
#endif
        if (Shell.Current != null) Shell.Current.FlyoutHeader = null;
        try { Barrel.Current.EmptyAll(); }
        catch (Exception ex) { Console.WriteLine($"Cache cleanup: {ex.GetType().Name}"); }
        await MobileFmtNotificationService.ClearAlertsAsync();
    }
}

using Microsoft.Maui.Networking;

namespace FmtMauiBallistic.Services;

// Lifecycle and connectivity transitions are serialized on the UI thread.
// Background work belongs to JobScheduler / BGTaskScheduler.
internal static class ForegroundNotificationSync
{
    private static CancellationTokenSource? running;
    private static string? session;
    private static bool visible;

    internal static void SetVisible(bool value)
    {
        if (visible != value)
        {
            visible = value;
            if (visible) Connectivity.Current.ConnectivityChanged += NetworkChanged;
            else Connectivity.Current.ConnectivityChanged -= NetworkChanged;
        }
        Reconcile();
    }

    private static void NetworkChanged(object? sender, ConnectivityChangedEventArgs args) =>
        MainThread.BeginInvokeOnMainThread(Reconcile);

    internal static void Reconcile()
    {
        var current = SessionStore.Snapshot;
        if (!visible || current.Length == 0 || Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            Stop();
            return;
        }

        if (running != null && session == current) return;
        Stop();
        session = current;
        running = new CancellationTokenSource();
        _ = PollAsync(current, running);
    }

    internal static void Stop()
    {
        var previous = running;
        running = null;
        session = null;
        previous?.Cancel();
    }

    private static async Task PollAsync(string snapshot, CancellationTokenSource source)
    {
        var token = source.Token;
        int failures = 0;
        try
        {
            while (!token.IsCancellationRequested && snapshot == SessionStore.Snapshot)
            {
                bool success = await BackgroundFetchService.SyncAsync(token);
                if (snapshot != SessionStore.Snapshot) break;
                failures = success ? 0 : Math.Min(3, failures + 1);
                // Normal cadence and first retry: 1 minute. Repeated failures: 2, then 4.
                int minutes = failures <= 1 ? 1 : failures == 2 ? 2 : 4;
                await Task.Delay(TimeSpan.FromMinutes(minutes), token);
            }
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
        catch (Exception ex)
        {
            Console.WriteLine($"Foreground notification sync: {ex.GetType().Name}");
        }
        finally
        {
            if (ReferenceEquals(running, source))
            {
                running = null;
                session = null;
            }
            source.Dispose();
        }
    }
}

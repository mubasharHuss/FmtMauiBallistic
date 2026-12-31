using FmtMauiBallistic.Services;
using Microsoft.Maui.Networking;

internal static class ForegroundChecks
{
    internal static void Run()
    {
        var network = Connectivity.Current;
        ForegroundNotificationSync.SetVisible(true);
        Check(0);
        network.Set(NetworkAccess.Internet);
        Check(1);
        var first = BackgroundFetchService.Requests[0];
        ForegroundNotificationSync.SetVisible(true);
        network.Set(NetworkAccess.Internet);
        Check(1);
        network.Set(NetworkAccess.None);
        if (!first.IsCancellationRequested) throw new Exception("Offline request still running");
        network.Set(NetworkAccess.Internet);
        Check(2);
        ForegroundNotificationSync.SetVisible(false);
        if (!BackgroundFetchService.Requests[1].IsCancellationRequested)
            throw new Exception("Foreground work continued after backgrounding");
        network.Set(NetworkAccess.None);
        network.Set(NetworkAccess.Internet);
        Check(2);
        Console.WriteLine("Foreground connectivity checks passed.");
    }

    private static void Check(int count)
    {
        if (BackgroundFetchService.Requests.Count != count)
            throw new Exception($"Expected {count} foreground syncs");
    }
}

namespace FmtMauiBallistic.Services
{
    internal static class MainThread
    {
        internal static void BeginInvokeOnMainThread(Action action) => action();
    }

    internal static class BackgroundFetchService
    {
        internal static readonly List<CancellationToken> Requests = new();

        internal static async Task<bool> SyncAsync(CancellationToken token)
        {
            Requests.Add(token);
            await Task.Delay(Timeout.Infinite, token);
            return true;
        }
    }
}

namespace Microsoft.Maui.Networking
{
    internal enum NetworkAccess { None, Internet }
    internal class ConnectivityChangedEventArgs : EventArgs { }

    internal sealed class Connectivity
    {
        internal static Connectivity Current { get; } = new();
        internal NetworkAccess NetworkAccess { get; private set; }
        internal event EventHandler<ConnectivityChangedEventArgs>? ConnectivityChanged;
        internal void Set(NetworkAccess value)
        {
            NetworkAccess = value;
            ConnectivityChanged?.Invoke(this, new ConnectivityChangedEventArgs());
        }
    }
}

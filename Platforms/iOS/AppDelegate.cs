using System;
using System.Threading;
using System.Threading.Tasks;
using BackgroundTasks;
using FmtMauiBallistic.Services;
using Foundation;
using Microsoft.Maui;
using Microsoft.Maui.Hosting;
using UIKit;

namespace FmtMauiBallistic;

[Register("AppDelegate")]
public class AppDelegate : MauiUIApplicationDelegate
{
    private const string RefreshIdentifier = "com.falconmegasolutions.iosfmt.notifications.refresh";
    internal static void CancelRefresh()
    {
        try { BGTaskScheduler.Shared.Cancel(RefreshIdentifier); }
        catch (Exception ex) { Console.WriteLine($"Refresh cancellation: {ex.GetType().Name}"); }
    }

    private NSObject? _sceneActivatedObserver;
    private NSObject? _sceneBackgroundObserver;
    private bool _refreshRegistered;

    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();

    public override bool FinishedLaunching(UIApplication application, NSDictionary launchOptions)
    {
        if (!base.FinishedLaunching(application, launchOptions))
            return false;

        _refreshRegistered = BGTaskScheduler.Shared.Register(
            RefreshIdentifier, null, task => _ = RunBackgroundRefreshAsync(task));
        Console.WriteLine($"[FMT iOS Sync] Background registration: {_refreshRegistered}");

        _sceneActivatedObserver = NSNotificationCenter.DefaultCenter.AddObserver(
            UIScene.DidActivateNotification, notification => { _ = SyncNotificationsAsync("resume"); });
        _sceneBackgroundObserver = NSNotificationCenter.DefaultCenter.AddObserver(
            UIScene.DidEnterBackgroundNotification, _ => ScheduleBackgroundRefresh());

        return true;
    }

    private void ScheduleBackgroundRefresh()
    {
        using var session = BackgroundFetchService.ReadSession(BackgroundFetchService.Snapshot);
        if (!_refreshRegistered || session == null)
            return;

        using var request = new BGAppRefreshTaskRequest(RefreshIdentifier)
        {
            EarliestBeginDate = NSDate.FromTimeIntervalSinceNow(15 * 60)
        };

        if (BGTaskScheduler.Shared.Submit(request, out var error))
            Console.WriteLine("[FMT iOS Sync] Background refresh scheduled.");
        else
            Console.WriteLine($"[FMT iOS Sync] Background scheduling failed: {error?.Domain}/{error?.Code} {error?.LocalizedDescription}");
    }

    private async Task RunBackgroundRefreshAsync(BGTask task)
    {
        using var expiration = new CancellationTokenSource();
        task.ExpirationHandler = expiration.Cancel;
        bool success = false;

        try
        {
            ScheduleBackgroundRefresh();
            var sync = SyncNotificationsAsync("background", expiration.Token);
            success = await sync.WaitAsync(expiration.Token);
        }
        catch (OperationCanceledException) when (expiration.IsCancellationRequested)
        {
            Console.WriteLine("[FMT iOS Sync] iOS expired the background task.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[FMT iOS Sync] Background task failed: {ex.GetType().Name}");
        }
        finally
        {
            task.ExpirationHandler = null;
            task.SetTaskCompleted(success && !expiration.IsCancellationRequested);
        }
    }

    internal static Task<bool> SyncNotificationsAsync(string trigger, CancellationToken cancellationToken = default)
        => Task.Run(async () =>
        {
            bool success = await BackgroundFetchService.SyncAsync(cancellationToken);
            if (!success) Console.WriteLine($"[FMT iOS Sync] {trigger}: refresh unavailable.");
            return success;
        });

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            RemoveObserver(ref _sceneActivatedObserver);
            RemoveObserver(ref _sceneBackgroundObserver);
        }

        base.Dispose(disposing);
    }

    private static void RemoveObserver(ref NSObject? observer)
    {
        if (observer is null)
            return;

        NSNotificationCenter.DefaultCenter.RemoveObserver(observer);
        observer.Dispose();
        observer = null;
    }
}

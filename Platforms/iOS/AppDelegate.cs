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
    private static readonly object ScheduleLock = new();
    private static string? pendingSession;

    internal static void CancelRefresh()
    {
        ForegroundNotificationSync.Stop();
        lock (ScheduleLock)
        {
            pendingSession = null;
            try { BGTaskScheduler.Shared.Cancel(RefreshIdentifier); }
            catch (Exception ex) { Console.WriteLine($"Refresh cancellation: {ex.GetType().Name}"); }
        }
    }

    // UNUserNotificationCenter holds its delegate weakly.
    private readonly Platforms.iOS.InboxNotificationDelegate inboxDelegate = new();
    private NSObject? _sceneActivatedObserver;
    private NSObject? _sceneBackgroundObserver;
    private bool _refreshRegistered;

    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();

    public override bool FinishedLaunching(UIApplication application, NSDictionary launchOptions)
    {
        if (!base.FinishedLaunching(application, launchOptions))
            return false;

        UserNotifications.UNUserNotificationCenter.Current.Delegate = inboxDelegate;
        _refreshRegistered = BGTaskScheduler.Shared.Register(
            RefreshIdentifier, null, task => _ = RunBackgroundRefreshAsync(task));
        Console.WriteLine($"[FMT iOS Sync] Background registration: {_refreshRegistered}");

        _sceneActivatedObserver = NSNotificationCenter.DefaultCenter.AddObserver(
            UIScene.DidActivateNotification, _ =>
            {
                SessionLifecycle.Watch();
                ForegroundNotificationSync.SetVisible(true);
                NotificationNavigation.SetActive(true);
            });
        _sceneBackgroundObserver = NSNotificationCenter.DefaultCenter.AddObserver(
            UIScene.DidEnterBackgroundNotification, _ =>
            {
                NotificationNavigation.SetActive(false);
                ForegroundNotificationSync.SetVisible(false);
                ScheduleBackgroundRefresh();
            });

        return true;
    }

    private void ScheduleBackgroundRefresh(bool previousStarted = false)
    {
        lock (ScheduleLock)
        {
            if (previousStarted) pendingSession = null;
            string session = SessionStore.Snapshot;
            // Resubmitting the same identifier replaces the pending request and
            // pushes its earliest start back on every brief app switch.
            if (!_refreshRegistered || session.Length == 0 || pendingSession == session)
                return;

            try
            {
                using var request = new BGAppRefreshTaskRequest(RefreshIdentifier)
                {
                    EarliestBeginDate = NSDate.FromTimeIntervalSinceNow(15 * 60)
                };
                if (BGTaskScheduler.Shared.Submit(request, out var error))
                    pendingSession = session;
                else
                    Console.WriteLine($"[FMT iOS Sync] Scheduling failed: {error?.Domain}/{error?.Code}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[FMT iOS Sync] Scheduling failed: {ex.GetType().Name}");
            }
        }
    }

    private async Task RunBackgroundRefreshAsync(BGTask task)
    {
        using var expiration = new CancellationTokenSource();
        task.ExpirationHandler = expiration.Cancel;
        bool success = false;

        try
        {
            if (SessionStore.Snapshot.Length == 0)
            {
                success = true;
                return;
            }
            ScheduleBackgroundRefresh(previousStarted: true);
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
            ForegroundNotificationSync.SetVisible(false);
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

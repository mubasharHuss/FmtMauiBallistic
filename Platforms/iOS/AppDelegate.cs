using System;
using System.Threading;
using System.Threading.Tasks;
using BackgroundTasks;
using FmtMauiBallistic.Data;
using FmtMauiBallistic.Interfaces;
using FmtMauiBallistic.Services;
using FmtMauiBallistic.Views;
using Foundation;
using Microsoft.Maui;
using Microsoft.Maui.Hosting;
using UIKit;

namespace FmtMauiBallistic;

[Register("AppDelegate")]
public class AppDelegate : MauiUIApplicationDelegate
{
    private const string RefreshIdentifier = "com.falconmegasolutions.iosfmt.notifications.refresh";
    private static readonly SemaphoreSlim FetchGate = new(1, 1);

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
        if (!_refreshRegistered || string.IsNullOrWhiteSpace(App.LoggedInUser?.UserName))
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
        => Task.Run(() => FetchNotificationsAsync(trigger, cancellationToken));

    private static async Task<bool> FetchNotificationsAsync(string trigger, CancellationToken cancellationToken)
    {
        if (!await FetchGate.WaitAsync(0))
        {
            Console.WriteLine($"[FMT iOS Sync] {trigger}: another sync is running.");
            return true;
        }

        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            var session = App.LoggedInUser;
            var userName = session?.UserName;
            if (string.IsNullOrWhiteSpace(userName))
            {
                Console.WriteLine($"[FMT iOS Sync] {trigger}: no active login session.");
                return false;
            }

            using IUserProfileGateway profiles = new UserProfileGateway();
            var profile = await profiles.GetLogedInUser();
            if (profile is null || !ReferenceEquals(session, App.LoggedInUser))
            {
                Console.WriteLine($"[FMT iOS Sync] {trigger}: saved profile unavailable or session changed.");
                return false;
            }

            int cursor = profile.LastIndexOfNotificationReceived;
            Console.WriteLine($"[FMT iOS Sync] {trigger}: requesting alerts after index {cursor}.");

            using var notifications = new MobileFmtNotificationService();
            var items = await notifications.SyncForIosAsync(userName, cursor, cancellationToken);
            if (items is null)
            {
                Console.WriteLine($"[FMT iOS Sync] {trigger}: API returned no response. Check the API connection and session.");
                return false;
            }

            Console.WriteLine($"[FMT iOS Sync] {trigger}: {items.Count} new notification(s).");
            return true;
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine($"[FMT iOS Sync] {trigger}: sync cancelled.");
            return false;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[FMT iOS Sync] {trigger}: {ex.GetType().Name} (0x{ex.HResult:X8}).");
            return false;
        }
        finally
        {
            FetchGate.Release();
        }
    }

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

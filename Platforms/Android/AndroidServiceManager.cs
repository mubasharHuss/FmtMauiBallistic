using Android.App.Job;
using Android.Content;
using FmtMauiBallistic.Services;

namespace FmtMauiBallistic.Platforms.Android;

internal static class AndroidServiceManager
{
    private const int JobId = 1001;
    private static CancellationTokenSource? active;
    private static bool visible;

    private static JobScheduler? Scheduler =>
        global::Android.App.Application.Context.GetSystemService(Context.JobSchedulerService) as JobScheduler;

    internal static void SetVisible(bool value)
    {
        visible = value;
        if (value) StartMyService();
        else active?.Cancel();
    }

    internal static void StartMyService()
    {
        using var session = BackgroundFetchService.ReadSession(BackgroundFetchService.Snapshot);
        if (session == null)
        {
            StopMyService();
            return;
        }

        try
        {
            var scheduler = Scheduler;
            if (scheduler != null && scheduler.GetPendingJob(JobId) == null)
            {
                var component = new ComponentName(global::Android.App.Application.Context,
                    Java.Lang.Class.FromType(typeof(NotificationJobService)));
                using var builder = new JobInfo.Builder(JobId, component);
                builder.SetRequiredNetworkType(global::Android.App.Job.NetworkType.Any);
                builder.SetPersisted(true);
                builder.SetPeriodic(15 * 60 * 1000L);
                if ((int)scheduler.Schedule(builder.Build()!) == 0)
                    Console.WriteLine("Notification job scheduling failed.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Notification schedule: {ex.GetType().Name}");
        }

        if (!visible || active is { IsCancellationRequested: false }) return;
        active = new CancellationTokenSource();
        _ = PollWhileVisibleAsync(active);
    }

    private static async Task PollWhileVisibleAsync(CancellationTokenSource source)
    {
        try
        {
            while (!source.IsCancellationRequested)
            {
                using var user = BackgroundFetchService.ReadSession(BackgroundFetchService.Snapshot);
                if (user == null)
                {
                    StopMyService();
                    break;
                }
                await BackgroundFetchService.SyncAsync(source.Token);
                await Task.Delay(TimeSpan.FromMinutes(1), source.Token);
            }
        }
        catch (OperationCanceledException) when (source.IsCancellationRequested) { }
        finally
        {
            if (ReferenceEquals(active, source)) active = null;
            source.Dispose();
        }
    }

    internal static void StopMyService()
    {
        active?.Cancel();
        try { Scheduler?.Cancel(JobId); }
        catch (Exception ex) { Console.WriteLine($"Notification cancellation: {ex.GetType().Name}"); }
    }
}

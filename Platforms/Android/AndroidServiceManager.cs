using Android.App.Job;
using Android.Content;
using FmtMauiBallistic.Services;

namespace FmtMauiBallistic.Platforms.Android;

internal static class AndroidServiceManager
{
    private const int JobId = 1001;

    private static JobScheduler? Scheduler =>
        global::Android.App.Application.Context.GetSystemService(Context.JobSchedulerService) as JobScheduler;

    internal static void SetVisible(bool value)
    {
        ForegroundNotificationSync.SetVisible(value);
        if (value) ScheduleJob();
    }

    internal static void StartMyService()
    {
        ScheduleJob();
        ForegroundNotificationSync.Reconcile();
    }

    private static void ScheduleJob()
    {
        if (SessionStore.Snapshot.Length == 0)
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
    }

    internal static void StopMyService()
    {
        ForegroundNotificationSync.Stop();
        try { Scheduler?.Cancel(JobId); }
        catch (Exception ex) { Console.WriteLine($"Notification cancellation: {ex.GetType().Name}"); }
    }
}

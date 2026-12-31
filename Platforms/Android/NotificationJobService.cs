using Android.App;
using Android.App.Job;
using FmtMauiBallistic.Services;

namespace FmtMauiBallistic.Platforms.Android;

[Service(Exported = true, Permission = "android.permission.BIND_JOB_SERVICE", DirectBootAware = false)]
public sealed class NotificationJobService : JobService
{
    private CancellationTokenSource? running;

    public override bool OnStartJob(JobParameters? parameters)
    {
        if (parameters == null) return false;
        running = new CancellationTokenSource();
        _ = RunAsync(parameters, running);
        return true;
    }

    private async Task RunAsync(JobParameters parameters, CancellationTokenSource source)
    {
        try
        {
            await Task.Run(() => BackgroundFetchService.SyncAsync(source.Token));
            if (!source.IsCancellationRequested)
            {
                if (SessionStore.Snapshot.Length == 0) AndroidServiceManager.StopMyService();
            }
        }
        finally
        {
            if (ReferenceEquals(running, source)) running = null;
            if (!source.IsCancellationRequested) JobFinished(parameters, false);
            source.Dispose();
        }
    }

    public override bool OnStopJob(JobParameters? parameters)
    {
        var interrupted = running;
        running = null;
        interrupted?.Cancel();
        // Let Android retry an interrupted job once its constraints are satisfied.
        return interrupted != null && SessionStore.Snapshot.Length != 0;
    }
}

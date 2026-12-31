using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using AndroidX.Core.App;
using FalconMegaSolutions.BaseStandard.Interfaces.Mobile;
using FmtMauiBallistic.Data;
using FmtMauiBallistic.Interfaces;
using FmtMauiBallistic.Services;
using FmtMauiBallistic.Views;

namespace FmtMauiBallistic.Platforms.Android;

[Service(
    Name = "com.falconmegasolutions.androidfmt.FmtForgroundService",
    Exported = false,
    ForegroundServiceType = ForegroundService.TypeDataSync)]
public class FmtForgroundService : Service
{
    private const int NotificationId = 1001;
    private const string ChannelId = "fmt_service_channel";
    private CancellationTokenSource? pollingCancellation;

    public override IBinder? OnBind(Intent? intent) => null;

    public override StartCommandResult OnStartCommand(Intent? intent, StartCommandFlags flags, int startId)
    {
        if (pollingCancellation is null)
        {
            StartForeground(NotificationId, CreateNotification());
            var cancellation = new CancellationTokenSource();
            pollingCancellation = cancellation;
            AndroidServiceManager.IsRunning = true;
            _ = RunBackgroundWorkAsync(cancellation.Token);
        }

        return StartCommandResult.Sticky;
    }

    private async Task RunBackgroundWorkAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                var session = Preferences.Get(nameof(App.LoggedInUser), string.Empty);
                if (!string.IsNullOrEmpty(session))
                    await GetLatestNotificationsAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ForegroundService] {ex}");
            }

            try
            {
                await Task.Delay(TimeSpan.FromMinutes(1), cancellationToken);
            }
            catch (System.OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                break;
            }
        }
    }

    private static async Task GetLatestNotificationsAsync(CancellationToken cancellationToken)
    {
        using (IMobileFmtNotificationController gateway = new MobileFmtNotificationService())
        {
            using IUserProfileGateway userGateway = new UserProfileGateway();
            var profile = await userGateway.GetLogedInUser();
            var userName = App.LoggedInUser?.UserName;

            try
            {
                if (!cancellationToken.IsCancellationRequested && !string.IsNullOrEmpty(userName))
                    await gateway.GetLastedFmtNotifications(userName, profile?.LastIndexOfNotificationReceived ?? 0);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ForegroundService] Notification fetch failed: {ex}");
            }
        }

        if (cancellationToken.IsCancellationRequested)
            return;

        var now = DateTime.Now;
        var setting = Preferences.Get(FmtAppContants.AutoDeleteDays, string.Empty);
        var retentionDays = int.TryParse(setting, out var days) &&
                            days > 0 && days <= (now - DateTime.MinValue).TotalDays
            ? days
            : 10;
        var deleteBefore = now.AddDays(-retentionDays);

        using INotificationsGateway notifications = new NotificationsGateway();
        var storedNotifications = await notifications.GetAllNotifications();
        if (storedNotifications is null)
            return;

        foreach (var notification in storedNotifications)
        {
            if (cancellationToken.IsCancellationRequested)
                break;

            if (notification.ReceivedOn <= deleteBefore)
                await notifications.DeleteNotification(notification);
        }
    }

    public override void OnTimeout(int startId, ForegroundService type)
    {
        StopSelf();
    }

    public override void OnDestroy()
    {
        pollingCancellation?.Cancel();
        pollingCancellation?.Dispose();
        pollingCancellation = null;
        AndroidServiceManager.IsRunning = false;
        StopForeground(true);
        base.OnDestroy();
    }

    private Notification CreateNotification()
    {
        if (OperatingSystem.IsAndroidVersionAtLeast(26) &&
            GetSystemService(NotificationService) is NotificationManager manager)
        {
            manager.CreateNotificationChannel(
                new NotificationChannel(ChannelId, "FMT Background Service", NotificationImportance.Low));
        }

        return new NotificationCompat.Builder(this, ChannelId)
            .SetContentTitle("FMT Service")
            .SetContentText("Background sync active")
            .SetSmallIcon(Microsoft.Maui.Controls.Resource.Drawable.fmticon)
            .SetOngoing(true)
            .Build();
    }
}

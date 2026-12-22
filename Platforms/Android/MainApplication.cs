using Android.App;
using Android.Runtime;

namespace FmtMauiBallistic;

[Application]
public class MainApplication : MauiApplication
{
    public static readonly string ChannelId = "backgroundServiceChannel";
    public static readonly string channelName = "FMT Background Service Channel";
    public static readonly string channelDescription = "The default channel for notifications.";

    public MainApplication(IntPtr handle, JniHandleOwnership ownership)
        : base(handle, ownership)
    {
    }

    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();

    public override void OnCreate()
    {
        base.OnCreate();

        if (!OperatingSystem.IsAndroidVersionAtLeast(26))
            return;

        if (GetSystemService(NotificationService) is NotificationManager manager)
        {
            var channel = new NotificationChannel(
                ChannelId, channelName, NotificationImportance.High)
            {
                Description = channelDescription
            };
            manager.CreateNotificationChannel(channel);
        }
    }
}

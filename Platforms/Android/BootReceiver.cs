using Android.App;
using Android.Content;
using AndroidX.Core.Content;

namespace FmtMauiBallistic.Platforms.Android;

[BroadcastReceiver(
    Name = "com.falconmegasolutions.androidfmt.BootReceiver",
    Enabled = true,
    Exported = true,
    DirectBootAware = true)]
[IntentFilter(new[] { Intent.ActionBootCompleted })]
public class BootReceiver : BroadcastReceiver
{
    public override void OnReceive(Context context, Intent intent)
    {
        if (intent.Action != Intent.ActionBootCompleted ||
            OperatingSystem.IsAndroidVersionAtLeast(35))
            return;

        try
        {
            var serviceIntent = new Intent(context, typeof(FmtForgroundService));
            if (OperatingSystem.IsAndroidVersionAtLeast(26))
                ContextCompat.StartForegroundService(context, serviceIntent);
            else
                context.StartService(serviceIntent);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[BootReceiver] {ex}");
        }
    }
}

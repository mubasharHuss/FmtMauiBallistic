using System.Security.Cryptography;
using FmtMauiBallistic.Events;
using Plugin.LocalNotification;

namespace FmtMauiBallistic.Platforms.Android;

public class NotificationManagerService : INotificationManagerService
{
    public const string TitleKey = "title";
    public const string MessageKey = "message";

    public event EventHandler? NotificationReceived;

    public static NotificationManagerService? Instance { get; private set; }

    public NotificationManagerService()
    {
        Instance ??= this;
    }

    public void SendNotification(string title, string message, DateTime? notifyTime = null)
    {
        _ = ShowNotificationAsync(title, message, notifyTime);
    }

    public void Show(string? title, string? message)
    {
        _ = ShowNotificationAsync(title, message, null);
    }

    internal static async Task ShowNotificationAsync(string? title, string? message, DateTime? notifyTime, string? tag = null)
    {
        try
        {
            var request = new NotificationRequest
            {
                NotificationId = RandomNumberGenerator.GetInt32(10_000, int.MaxValue),
                ReturningData = tag ?? Services.NotificationTag.NewTag(Services.SessionStore.Snapshot),
                Title = title ?? "Notification",
                Description = message ?? "New Updated...",
                Android = new Plugin.LocalNotification.AndroidOption.AndroidOptions
                {
                    AutoCancel = true
                }
            };

            if (notifyTime.HasValue)
            {
                request.Schedule = new NotificationRequestSchedule
                {
                    NotifyTime = notifyTime.Value
                };
            }

            await LocalNotificationCenter.Current.Show(request);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[NotificationManagerService] {ex}");
        }
    }

    public void ReceiveNotification(string? title, string? message)
    {
        NotificationReceived?.Invoke(null, new NotificationEventArgs
        {
            Title = title ?? "Notification",
            Message = message ?? "New Updated..."
        });
    }

    public void Dispose()
    {
        NotificationReceived = null;
        if (ReferenceEquals(Instance, this))
            Instance = null;

        GC.SuppressFinalize(this);
    }
}

public interface INotificationManagerService : IDisposable
{
    event EventHandler? NotificationReceived;
    void SendNotification(string title, string message, DateTime? notifyTime = null);
    void ReceiveNotification(string? title, string? message);
}

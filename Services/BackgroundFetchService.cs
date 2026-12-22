using FmtMauiBallistic.Models;
using Plugin.LocalNotification;
using System;
using System.Threading.Tasks;

namespace FmtMauiBallistic.Services
{
    public class BackgroundFetchService
    {
        public async Task CheckNotificationsAsync()
        {
            try
            {
                if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
                    return; // No internet, skip

                // Show iOS local notification

                Show("Checking","New Message IOS");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"BackgroundFetch Error: {ex.Message}");
            }
        }
        public void Show(string? title, string? message)
        {
            try
            {
                var request = new NotificationRequest
                {
                    NotificationId = 1,
                    Title = title ?? "Notification",
                    Description = message ?? "New Updated...",
                    BadgeNumber = 1,
                    Android = new Plugin.LocalNotification.AndroidOption.AndroidOptions
                    {
                        AutoCancel = true,
                    },
                };
                LocalNotificationCenter.Current.Show(request);
            }
            catch (Exception ex)
            {
                //Android.Util.Log.Error("NotificationManagerService", ex.ToString());
            }
        }
    }
}
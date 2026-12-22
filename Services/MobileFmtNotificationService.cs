using FalconMegaSolutions.BaseStandard.Entity;
using FalconMegaSolutions.BaseStandard.Interfaces.Mobile;
using FmtMauiBallistic.Data;
using FmtMauiBallistic.Interfaces;
using FmtMauiBallistic.Models;
using System.Diagnostics;
using System.Threading;
#if IOS
using UserNotifications;
#endif

namespace FmtMauiBallistic.Services
{
    public class MobileFmtNotificationService : IMobileFmtNotificationController
    {
        private readonly string _urlInitials = $"{FmtApiUrls.BaseUrl}/api/mobile/v1/mobilenotification";

        public Task<List<MobileFmtNotification>?> GetLastedFmtNotifications(
            string userName, int notificationIndexAfter = 0)
            => FetchAndSaveAsync(userName, notificationIndexAfter, false, CancellationToken.None);

#if IOS
        internal Task<List<MobileFmtNotification>?> SyncForIosAsync(
            string userName, int notificationIndexAfter, CancellationToken cancellationToken)
            => FetchAndSaveAsync(userName, notificationIndexAfter, true, cancellationToken);
#endif

        private async Task<List<MobileFmtNotification>?> FetchAndSaveAsync(
            string userName, int notificationIndexAfter, bool reportFailure, CancellationToken cancellationToken)
        {
            var session = App.LoggedInUser;
            List<MobileFmtNotification>? newNotifications = null;

            void CheckSyncState()
            {
                if (!reportFailure)
                    return;

                cancellationToken.ThrowIfCancellationRequested();
                if (!ReferenceEquals(session, App.LoggedInUser))
                    throw new OperationCanceledException("The active login session changed.");
            }

            try
            {
                CheckSyncState();
                string url = $"{_urlInitials}/GetLastedFmtNotifications/{Uri.EscapeDataString(userName)}/{notificationIndexAfter}/";

                using (IinternetApiCallService internetApi = new InternetApiCallService())
                {
                    newNotifications = await internetApi.GetDataFromInternetApiAsync<List<MobileFmtNotification>>(url);
                }

                CheckSyncState();
                if (newNotifications == null || newNotifications.Count == 0)
                    return newNotifications;

                using (INotificationsGateway notiGw = new NotificationsGateway())
                {
                    foreach (var msg in newNotifications)
                    {
                        CheckSyncState();
                        var model = new NotificationsModel
                        {
                            AssetGuid = msg.AssetGuid ?? Guid.Empty,
                            BillingProfileIndex = msg.BillingProfileIndex ?? 0,
                            AssetName = msg.AssetName,
                            MessageType = msg.MessageType,
                            MessageBody = msg.MessageBody,
                            CreatedOn = msg.CreatedOn,
                            ReceivedOn = DateTime.Now,
                            IsRead = false
                        };

                        await notiGw.AddNewNotification(model);
                    }
                }

#if ANDROID
                using (var notificationManager = new Platforms.Android.NotificationManagerService())
                {
                    if (newNotifications.Count == 1)
                    {
                        var n = newNotifications[0];
                        notificationManager.SendNotification(n.MessageType, n.MessageBody);
                    }
                    else
                    {
                        notificationManager.SendNotification($"{newNotifications.Count} new notifications", "Check your updates.");
                    }
                }
#endif

                int lastIndex = newNotifications.OrderByDescending(m => m.CreatedOn).First()
                    .MobileAppNotificationIndex;

#if IOS
                if (reportFailure)
                    lastIndex = newNotifications.Max(n => n.MobileAppNotificationIndex);
#endif

                using (IUserProfileGateway userGw = new UserProfileGateway())
                {
                    var loggedInUser = await userGw.GetLogedInUser();
                    CheckSyncState();
                    if (reportFailure && loggedInUser is null)
                        throw new InvalidOperationException("A saved profile is required to advance the notification cursor.");

                    if (loggedInUser != null)
                    {
                        loggedInUser.LastIndexOfNotificationReceived = lastIndex;
                        await userGw.UpdateUserNameAndPassword(loggedInUser);
                    }
                }

#if IOS
                CheckSyncState();
                await ShowIosNotificationAsync(newNotifications);
#endif
            }
            catch (Exception ex) when (!reportFailure)
            {
                Debug.WriteLine("Notification Error: " + ex.Message);

                if (MainThread.IsMainThread && Shell.Current is { } shell)
                    await shell.DisplayAlertAsync("Notification Error", ex.Message, "OK");
            }

            return newNotifications;
        }

#if IOS
        private static async Task ShowIosNotificationAsync(List<MobileFmtNotification> notifications)
        {
            try
            {
                using var content = new UNMutableNotificationContent
                {
                    Title = notifications.Count == 1 ? "New FMT notification" : $"{notifications.Count} new FMT notifications",
                    Body = "Open FMT Control Panel to view your updates.",
                    Sound = UNNotificationSound.Default
                };

                using var request = UNNotificationRequest.FromIdentifier(
                    Guid.NewGuid().ToString("N"), content, null);

                await UNUserNotificationCenter.Current.AddNotificationRequestAsync(request);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[FMT iOS Sync] Local notification failed: {ex.GetType().Name} (0x{ex.HResult:X8}).");
            }
        }
#endif

        private bool _disposed;

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
                _disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}

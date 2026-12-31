using FalconMegaSolutions.BaseStandard.Entity;
using FalconMegaSolutions.BaseStandard.Interfaces.Mobile;
using FmtMauiBallistic.Data;
using FmtMauiBallistic.Models;
using System.Threading;
#if IOS
using UserNotifications;
#endif

namespace FmtMauiBallistic.Services
{
    public class MobileFmtNotificationService : IMobileFmtNotificationController
    {
        // Logout waits for an in-flight post. Queued old posts recheck the session.
        private static readonly SemaphoreSlim Delivery = new(1, 1);

        internal static async Task ClearAlertsAsync()
        {
            await Delivery.WaitAsync();
            try
            {
#if ANDROID
                var context = global::Android.App.Application.Context;
                var manager = context.GetSystemService(global::Android.Content.Context.NotificationService)
                    as global::Android.App.NotificationManager;
                manager?.CancelAll();
#elif IOS
                var center = UNUserNotificationCenter.Current;
                center.RemoveAllPendingNotificationRequests();
                center.RemoveAllDeliveredNotifications();
#endif
            }
            catch (Exception ex) { Console.WriteLine($"Notification cleanup: {ex.GetType().Name}"); }
            finally { Delivery.Release(); }
        }

        private readonly string _urlInitials = $"{FmtApiUrls.BaseUrl}/api/mobile/v1/mobilenotification";

        public async Task<List<MobileFmtNotification>?> GetLastedFmtNotifications(
            string userName, int notificationIndexAfter = 0)
        {
            var snapshot = BackgroundFetchService.Snapshot;
            using var user = await SessionStore.ReadAsync(snapshot);
            if (user == null || user.UserName != userName) return null;
            using var profiles = new UserProfileGateway();
            var profile = await profiles.GetLogedInUser();
            if (profile == null) return null;
            return await FetchAsync(user, snapshot, profile, CancellationToken.None, notificationIndexAfter);
        }

        internal async Task<List<MobileFmtNotification>?> FetchAsync(LoggedInUser user, string snapshot,
            UserProfileModel profile, CancellationToken token, int requestedIndex = 0)
        {
            void CheckSession()
            {
                token.ThrowIfCancellationRequested();
                if (snapshot != BackgroundFetchService.Snapshot)
                    throw new OperationCanceledException("Login changed.");
            }

            CheckSession();
            int cursor = Math.Max(profile.LastIndexOfNotificationReceived, requestedIndex);
            string url = $"{_urlInitials}/GetLastedFmtNotifications/{Uri.EscapeDataString(user.UserName)}/{cursor}/";
            var response = await InternetApiCallService.BackgroundGetAsync<List<MobileFmtNotification>>(
                url, user.JwtToken.AccessToken, token, snapshot);
            CheckSession();
            var items = response?.Where(m => m.MobileAppNotificationIndex > cursor)
                .DistinctBy(m => m.MobileAppNotificationIndex).ToList();
            if (items == null || items.Count == 0) return items;

            var now = DateTime.Now;
            var rows = items.Select(msg => new NotificationsModel
            {
                AssetGuid = msg.AssetGuid ?? Guid.Empty,
                BillingProfileIndex = msg.BillingProfileIndex ?? 0,
                AssetName = msg.AssetName,
                MessageType = msg.MessageType,
                MessageBody = msg.MessageBody,
                CreatedOn = msg.CreatedOn,
                ReceivedOn = now,
                IsRead = false
            }).ToList();

            using var db = new DatabaseContext();
            await db.SaveNotificationsAsync(profile, items.Max(m => m.MobileAppNotificationIndex), rows, CheckSession);
            BackgroundFetchService.NotifyInboxChanged(snapshot);
            await Delivery.WaitAsync(token);
            try
            {
                CheckSession();
#if ANDROID
                await Platforms.Android.NotificationManagerService.ShowNotificationAsync(
                    items.Count == 1 ? items[0].MessageType : $"{items.Count} new notifications",
                    items.Count == 1 ? items[0].MessageBody : "Check your updates.", null, NotificationTag.NewTag(snapshot));
#elif IOS
                await ShowIosNotificationAsync(items, snapshot);
#endif
            }
            finally { Delivery.Release(); }
            return items;
        }

#if IOS
        private static async Task ShowIosNotificationAsync(List<MobileFmtNotification> notifications, string snapshot)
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
                    NotificationTag.NewTag(snapshot), content, null);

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

using FmtMauiBallistic.Interfaces;
using FmtMauiBallistic.Models;
using FmtMauiBallistic.Services;
using System.Linq.Expressions;

namespace FmtMauiBallistic.Data
{
    internal class NotificationsGateway : INotificationsGateway
    {
        public NotificationsGateway() { }


        public async Task<int> AddNewNotification(NotificationsModel dboNotification)
        {
            using (DatabaseContext db = new())
            {
                return await db.AddItemAsync(dboNotification);
            }
        }

        public async Task<bool> DeleteNotification(NotificationsModel dboNotification)
        {
            using (DatabaseContext db = new())
            {
                return await db.DeleteItemAsync(dboNotification);
            }
        }

        public async Task<List<NotificationsModel>?> GetAllNotifications()
        {
            List<NotificationsModel> toReturn = new List<NotificationsModel>();
            using (MobileFmtNotificationService gw = new MobileFmtNotificationService())
            {
                using (DatabaseContext db = new())
                {
                    var list = await db.GetAllAsync<NotificationsModel>();
                    if (list != null && list.Any())
                    {
                        list.Sort((x, y) => y.ReceivedOn.CompareTo(x.ReceivedOn));
                        foreach (var item in list)
                        {
                            var n = new NotificationsModel();
                            n.MobileNotificationIndex = item.MobileNotificationIndex;
                            n.AssetGuid = item.AssetGuid;
                            n.BillingProfileIndex = item.BillingProfileIndex;
                            n.MessageBody = item.MessageBody;
                            n.MessageType = item.MessageType;
                            n.ReceivedOn = item.ReceivedOn;
                            n.IsRead = item.IsRead;
                            toReturn.Add(n);
                        }
                    }
                }
                return toReturn;
            }
        }
        public async Task<List<NotificationsModel>?> GetUnReadNotification()
        {
            List<NotificationsModel> toReturn = new List<NotificationsModel>();
            using (DatabaseContext db = new())
            {
                Expression<Func<NotificationsModel, bool>> myExpression = a => a.IsRead == false;
                toReturn = await db.GetFileteredAsync<NotificationsModel>(myExpression);
            }
            return toReturn;
        }

        public async Task<bool> MarkAsReadAllNotifications()
        {
            var toReturn = false;
            using (DatabaseContext db = new())
            {
                Expression<Func<NotificationsModel, bool>> myExpression = a => a.IsRead == false;
                var unReadNotifications = await db.GetFileteredAsync<NotificationsModel>(myExpression);
                if (unReadNotifications != null)
                {
                    foreach (var n in unReadNotifications)
                    {
                        n.IsRead = true;
                        await db.UpdateItemAsync<NotificationsModel>(n);
                    }
                }
            }
            return toReturn;
        }

        public async Task<bool> UpdateNotification(NotificationsModel notification)
        {
            bool toReturn = false;
            using (DatabaseContext db = new())
            {
                if (notification != null)
                {
                    toReturn = await db.UpdateItemAsync(notification);
                }
                return toReturn;
            }
        }

        public async Task<NotificationsModel> DeleteAllNotifications()
        {
            using (DatabaseContext db = new())
            {
                await db.DeleteAllAsync<NotificationsModel>();
            }
            return new NotificationsModel();
        }

        private bool disposedValue;
        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    // TODO: dispose managed state (managed objects)
                }

                // TODO: free unmanaged resources (unmanaged objects) and override finalizer
                // TODO: set large fields to null
                disposedValue = true;
            }
        }

        // // TODO: override finalizer only if 'Dispose(bool disposing)' has code to free unmanaged resources
        // ~UserSettingsGateway()
        // {
        //     // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
        //     Dispose(disposing: false);
        // }

        public void Dispose()
        {
            // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }


    }
}

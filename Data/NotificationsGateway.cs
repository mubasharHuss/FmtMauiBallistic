using FmtMauiBallistic.Interfaces;
using FmtMauiBallistic.Models;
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
            using var db = new DatabaseContext();
            var list = await db.GetAllAsync<NotificationsModel>() ?? new List<NotificationsModel>();
            list.Sort((x, y) => y.ReceivedOn.CompareTo(x.ReceivedOn));
            return list;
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
            using var db = new DatabaseContext();
            return await db.MarkAllNotificationsReadAsync();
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

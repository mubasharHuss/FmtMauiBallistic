using FmtMauiBallistic.Models;

namespace FmtMauiBallistic.Interfaces
{
    public interface INotificationsGateway : IDisposable
    {
        Task<List<NotificationsModel>?> GetAllNotifications();
        Task<List<NotificationsModel>?> GetUnReadNotification();
        Task<bool> MarkAsReadAllNotifications();
        Task<int> AddNewNotification(NotificationsModel dboNotification);
        Task<bool> UpdateNotification(NotificationsModel dboNotification);
        Task<bool> DeleteNotification(NotificationsModel dboNotification);
        Task<NotificationsModel> DeleteAllNotifications();

    }
}

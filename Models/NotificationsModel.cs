using CommunityToolkit.Mvvm.ComponentModel;
using SQLite;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;

namespace FmtMauiBallistic.Models
{
    public class NotificationsModel
    {
        [PrimaryKey, AutoIncrement]
        public int MobileNotificationIndex { get; set; }

        public int? BillingProfileIndex { get; set; }

        public Guid? AssetGuid { get; set; }

        public string AssetName { get; set; } = string.Empty;

        public string MessageType { get; set; } = string.Empty;

        public string MessageBody { get; set; } = string.Empty;

        public bool IsRead { get; set; }

        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        public DateTime ReceivedOn { get; set; }

        /// <summary>
        /// Returns "time ago" style timestamp e.g. "now", "5m", "2h", "3d"
        /// </summary>
        public string DisplayCreatedOn => GetTimeAgo(ReceivedOn);

        private string GetTimeAgo(DateTime date)
        {
            var diff = DateTime.UtcNow - date.ToUniversalTime();

            if (diff.TotalMinutes < 1)
                return "now";

            if (diff.TotalMinutes < 60)
                return $"{Math.Floor(diff.TotalMinutes)}m";

            if (diff.TotalHours < 24)
                return $"{Math.Floor(diff.TotalHours)}h";

            if (diff.TotalDays <= 5)
                return $"{Math.Floor(diff.TotalDays)}d";

            return date.ToString("dd/MM/yyyy");
        }
    }

    public partial class NotificationItem : ObservableObject
    {
        public NotificationsModel Notification { get; set; }

        [ObservableProperty]
        private bool isSelected;
    }

    public partial class NotificationDateGroup : ObservableObject
    {
        public DateTime Date { get; set; }
        public ObservableCollection<NotificationItem> Notifications { get; set; } = new();

        public bool IsAllSelected => Notifications.Any() && Notifications.All(x => x.IsSelected);

        public int SelectedItemsCount => Notifications.Count(x => x.IsSelected);

        public NotificationDateGroup()
        {
            Notifications.CollectionChanged += Notifications_CollectionChanged;
        }

        private void Notifications_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.NewItems != null)
            {
                foreach (var obj in e.NewItems)
                {
                    if (obj is NotificationItem item)
                        item.PropertyChanged += NotificationItem_PropertyChanged;
                }
            }

            if (e.OldItems != null)
            {
                foreach (var obj in e.OldItems)
                {
                    if (obj is NotificationItem item)
                        item.PropertyChanged -= NotificationItem_PropertyChanged;
                }
            }

            OnPropertyChanged(nameof(IsAllSelected));
            OnPropertyChanged(nameof(SelectedItemsCount));
        }

        private void NotificationItem_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(NotificationItem.IsSelected))
            {
                OnPropertyChanged(nameof(IsAllSelected));
                OnPropertyChanged(nameof(SelectedItemsCount));
            }
        }
    }
}

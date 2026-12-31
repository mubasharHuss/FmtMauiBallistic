using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FmtMauiBallistic.Data;
using FmtMauiBallistic.Models;
using FmtMauiBallistic.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace FmtMauiBallistic.ViewModel
{
    public partial class NotificationsViewModel : BaseViewModel
    {
        public NotificationsViewModel()
        {
            NavbarString = "Notifications";
        }

        public ObservableCollection<NotificationsModel> NotificationList { get; set; } = new();
        public ObservableCollection<NotificationDateGroup> NotificationDateGroups { get; set; } = new();
        
        [ObservableProperty]
        private bool isSelectionMode;

        public string SelectedCountDisplay => NavbarString == "0" ? string.Empty : NavbarString;


        [ObservableProperty]
        public string navbarString = string.Empty;

        private int visibility;
        private bool reloadPending;

        internal void OpenInbox()
        {
            Interlocked.Increment(ref visibility);
            BackgroundFetchService.InboxChanged -= ReloadInbox;
            BackgroundFetchService.InboxChanged += ReloadInbox;
            ReloadInbox();
        }

        internal void CloseInbox()
        {
            BackgroundFetchService.InboxChanged -= ReloadInbox;
            Interlocked.Increment(ref visibility);
            reloadPending = false;
            CancelSelection();
            NotificationDateGroups.Clear();
            NotificationList.Clear();
        }

        private void ReloadInbox()
        {
            if (IsBusy || IsSelectionMode)
            {
                reloadPending = true;
                return;
            }
            _ = LoadInboxAsync(false);
        }

        internal void FlushPendingReload()
        {
            if (reloadPending && !IsBusy && !IsSelectionMode) ReloadInbox();
        }

        private async Task LoadInboxAsync(bool force)
        {
            int generation = visibility;
            string session = SessionStore.Snapshot;
            bool Current() => generation == Volatile.Read(ref visibility)
                && session.Length > 0 && session == SessionStore.Snapshot;

            IsBusy = true;
            reloadPending = false;
            try
            {
                bool synced = !force || await BackgroundFetchService.SyncAsync(force: true);
                if (!Current()) return;
                // Include any batch committed while waiting for the server.
                reloadPending = false;
                using var gateway = new NotificationsGateway();
                var rows = await gateway.GetAllNotifications();
                if (!Current()) return;
                NotificationList.Clear();
                if (rows != null)
                    foreach (var row in rows) NotificationList.Add(row);
                CreateNotificationGroups();

                if (rows?.Any(n => !n.IsRead) == true)
                {
                    using var db = new DatabaseContext();
                    await db.MarkInboxReadThroughAsync(rows.Max(n => n.MobileNotificationIndex), Current);
                }
                if (!synced && Current())
                    await showToast("Could not refresh. Showing saved notifications.");
            }
            catch (Exception ex)
            {
                if (Current()) await Shell.Current.DisplayAlertAsync("Notification Error!", ex.Message, "OK");
            }
            finally
            {
                IsBusy = false;
                IsRefresh = false;
                FlushPendingReload();
            }
        }

        [RelayCommand]
        public async Task DeleteNotificaion(NotificationsModel notification)
        {
            if (IsBusy) return;
            try
            {
                IsBusy = true;
                using var gateway = new NotificationsGateway();
                if (NotificationList.Contains(notification) && await gateway.DeleteNotification(notification))
                {
                    NotificationList.Remove(notification);
                    CreateNotificationGroups();
                    CancelSelection();
                }
            }
            catch (Exception ex) { Console.WriteLine($"Notification deletion: {ex.GetType().Name}"); }
            finally { IsBusy = false; FlushPendingReload(); }
        }

        [RelayCommand]
        public async Task Refresh()
        {
            if (IsBusy || IsSelectionMode)
            {
                IsRefresh = false;
                return;
            }
            await LoadInboxAsync(true);
        }

        [RelayCommand]
        private void EnterSelectionMode(NotificationItem item)
        {
            if (!IsBusy && item != null)
            {
                IsSelectionMode = true;
                item.IsSelected = true;
            }            
        }


        #region Private_Methods
        private void UpdateSelectedItemsCount()
        {
            NavbarString = NotificationDateGroups.Sum(x => x.SelectedItemsCount).ToString() + " Selected";
            OnPropertyChanged(nameof(SelectedCountDisplay));
        }
        private void NotificationDateGroup_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(NotificationDateGroup.SelectedItemsCount))
            {
                UpdateSelectedItemsCount();
            }
        }

        public void CreateNotificationGroups()
        {
            foreach (var existing in NotificationDateGroups)
                existing.PropertyChanged -= NotificationDateGroup_PropertyChanged;
            NotificationDateGroups.Clear();

            var grouped = NotificationList
                .GroupBy(x => x.CreatedOn.Date)
                .OrderByDescending(x => x.Key);

            foreach (var group in grouped)
            {
                var dateGroup = new NotificationDateGroup
                {
                    Date = group.Key
                };

                foreach (var notification in group)
                {
                    dateGroup.Notifications.Add(new NotificationItem
                    {
                        Notification = notification
                    });
                }
                dateGroup.PropertyChanged += NotificationDateGroup_PropertyChanged;
                NotificationDateGroups.Add(dateGroup);
            }
        }

        public void CancelSelection()
        {
            IsSelectionMode = false;

            foreach (var group in NotificationDateGroups)
            {
                foreach (var item in group.Notifications)
                {
                    item.IsSelected = false;
                }
            }
            NavbarString = "Notifications";
            FlushPendingReload();
        }
        #endregion
    }
}
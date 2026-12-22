using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FmtMauiBallistic.Data;
using FmtMauiBallistic.Interfaces;
using FmtMauiBallistic.Models;
using FmtMauiBallistic.Views;
using Plugin.LocalNotification;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace FmtMauiBallistic.ViewModel
{
    public partial class NotificationsViewModel : BaseViewModel
    {
        public NotificationsViewModel()
        {
            LocalNotificationCenter.Current.NotificationReceived += onReceivedNewNotification;
            LocalNotificationCenter.Current.NotificationActionTapped += Current_NotificationActionTapped;
            LocalNotificationCenter.Current.ClearAll();
            NavbarString = "Notifications";
        }

        public ObservableCollection<NotificationsModel> NotificationList { get; set; } = new();
        public ObservableCollection<NotificationDateGroup> NotificationDateGroups { get; set; } = new();
        
        [ObservableProperty]
        private bool isSelectionMode;

        public string SelectedCountDisplay => NavbarString == "0" ? string.Empty : NavbarString;


        [ObservableProperty]
        public string navbarString = string.Empty;

        [RelayCommand]
        public async Task GetLatestNotifications()
        {
            if (IsBusy)
                return;
            try
            {
                NotificationList.Clear();
                IsBusy = true;
                using (INotificationsGateway gw = new NotificationsGateway())
                {
                    var getlatestNotificationsList = await gw.GetAllNotifications();
                    if (getlatestNotificationsList != null && getlatestNotificationsList.Any())
                    {
                        foreach (var n in getlatestNotificationsList)
                            NotificationList.Add(n);

                        CreateNotificationGroups();
                    }
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Notification Error!", ex.Message, "OK");
            }
            finally
            {
                IsBusy = false;
                IsRefresh = false;
            }
        }

        [RelayCommand]
        public async Task DeleteNotificaion(NotificationsModel notification)
        {
            try
            {
                if (IsBusy)
                    return;
                else
                {
                    IsBusy = true;
                    using (INotificationsGateway gw = new NotificationsGateway())
                    {
                        if (NotificationList.Contains(notification))
                        {
                            var result = await gw.DeleteNotification(notification);
                            if (result)
                            {
                                NotificationList.Remove(notification);
                            }

                        }
                    }
                    IsBusy = false;
                }
            }
            catch (Exception ex) { Console.WriteLine($"NotificatioVIewMOdel.Error: {ex}"); }
        }

        [RelayCommand]
        public async Task Refresh()
        {
            if (IsRefresh)
            {
                await GetLatestNotifications();
            }
        }

        [RelayCommand]
        private void EnterSelectionMode(NotificationItem item)
        {
            if(item != null)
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
        private async void onReceivedNewNotification(Plugin.LocalNotification.EventArgs.NotificationEventArgs e)
        {
            await GetLatestNotifications();
        }
        private async void Current_NotificationActionTapped(Plugin.LocalNotification.EventArgs.NotificationActionEventArgs e)
        {
            string title = Shell.Current.CurrentPage.Title;
            if (e.IsTapped)
            {
                if (title != "Notifications")
                {
                    await Shell.Current.Navigation.PushAsync(new NotificationsView(new NotificationsViewModel()));
                }
            }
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
        }
        #endregion
    }
}
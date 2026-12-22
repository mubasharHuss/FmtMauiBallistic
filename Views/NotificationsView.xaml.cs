using FmtMauiBallistic.Data;
using FmtMauiBallistic.Interfaces;
using FmtMauiBallistic.Models;
using FmtMauiBallistic.ViewModel;

namespace FmtMauiBallistic.Views;

public partial class NotificationsView : ContentPage
{
    private readonly NotificationsViewModel _vm;

    public NotificationsView(NotificationsViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;

        notificationsCollectionView.SelectionMode = SelectionMode.Single;
        Loaded += NotificationsView_Loaded;
    }

    private async void NotificationsView_Loaded(object? sender, EventArgs e)
    {
        await LoadNotificationsAsync();
    }

    private async Task LoadNotificationsAsync()
    {
        await _vm.GetLatestNotifications();

        using var gw = new NotificationsGateway();

        var unread = await gw.GetUnReadNotification();
        if (unread?.Any() == true)
        {
            await gw.MarkAsReadAllNotifications();
        }
    }

    protected override async void OnNavigatedFrom(NavigatedFromEventArgs args)
    {
        await _vm.GetLatestNotifications();
        base.OnNavigatedFrom(args);
    }  

    private void cancel_Clicked(object sender, EventArgs e)
    {
        _vm.CancelSelection();
    }    

    private async void delete_Clicked(object sender, EventArgs e)
    {
        var itemsToDelete = _vm.NotificationDateGroups
            .SelectMany(x => x.Notifications)
            .Where(x => x.IsSelected)
            .Select(x => x.Notification)
            .ToList();

        if (!itemsToDelete.Any())
            return;

        _vm.IsBusy = true;

        try
        {
            using var gw = new NotificationsGateway();

            foreach (var item in itemsToDelete)
            {
                var result = await gw.DeleteNotification(item);

                if (result)
                {
                    _vm.NotificationList.Remove(item);
                }
            }

            _vm.CreateNotificationGroups();
            _vm.CancelSelection();
        }
        finally
        {
            _vm.IsBusy = false;
        }
    }

    private void selectAll_Clicked(object sender, EventArgs e)
    {
        if (!_vm.NotificationDateGroups.Any())
            return;

        _vm.IsSelectionMode = true;

        foreach (var group in _vm.NotificationDateGroups)
        {
            foreach (var item in group.Notifications)
            {
                item.IsSelected = true;
            }
        }
    }

    private void DateCheckBox_Tapped(object sender, TappedEventArgs e)
    {
        if (sender is Grid grid && grid.BindingContext is NotificationDateGroup group)
        {
            bool selectAll = !group.IsAllSelected;

            foreach (var item in group.Notifications)
            {
                item.IsSelected = selectAll;
            }
        }
    }

    protected override bool OnBackButtonPressed()
    {
        if (BindingContext is NotificationsViewModel vm && vm.IsSelectionMode)
        {
            vm.CancelSelection();
            return true;
        }

        return base.OnBackButtonPressed();
    }
}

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
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.OpenInbox();
    }

    protected override void OnDisappearing()
    {
        _vm.CloseInbox();
        base.OnDisappearing();
    }

    private void cancel_Clicked(object sender, EventArgs e)
    {
        _vm.CancelSelection();
    }    

    private async void delete_Clicked(object sender, EventArgs e)
    {
        if (_vm.IsBusy) return;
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
            _vm.FlushPendingReload();
        }
    }

    private void selectAll_Clicked(object sender, EventArgs e)
    {
        if (_vm.IsBusy || !_vm.NotificationDateGroups.Any())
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
        if (!_vm.IsBusy && sender is Grid grid && grid.BindingContext is NotificationDateGroup group)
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

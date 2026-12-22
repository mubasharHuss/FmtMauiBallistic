using FalconMegaSolutions.BaseStandard.Enums;
using FmtMauiBallistic.Data;
using FmtMauiBallistic.Interfaces;
using FmtMauiBallistic.ViewModel;
using Plugin.LocalNotification;

namespace FmtMauiBallistic.Views
{
    public partial class HomeView : ContentPage
    {
        private readonly HomeViewModel _vm;

        public HomeView(HomeViewModel vm)
        {
            InitializeComponent();

            BindingContext = _vm = vm;

            notificationCounterFrame.IsVisible = false;

            Loaded += HomeView_Loaded;
            LocalNotificationCenter.Current.NotificationReceived += OnNotificationReceived;
        }

        private async void HomeView_Loaded(object sender, EventArgs e)
        {
            await _vm.InitializeAsync();
            UpdateNotificationBadge();
        }

        private void OnNotificationReceived(Plugin.LocalNotification.EventArgs.NotificationEventArgs e)
        {
            UpdateNotificationBadge();
        }

        protected override void OnNavigatedTo(NavigatedToEventArgs args)
        {
            UpdateNotificationBadge();
            base.OnNavigatedTo(args);
        }

        private void UpdateNotificationBadge()
        {
            Dispatcher.Dispatch(async () =>
            {
                using INotificationsGateway gw = new NotificationsGateway();
                var unread = await gw.GetUnReadNotification();

                if (unread is { Count: > 0 })
                {
                    notificationCounterFrame.IsVisible = true;
                    notificationCounterLable.Text = unread.Count >= 99 ? "99+" : unread.Count.ToString();
                }
                else
                {
                    notificationCounterFrame.IsVisible = false;
                }
            });
        }

        private void btnFlyOutBar_Pressed(object sender, TappedEventArgs e)
        {
            Shell.Current.FlyoutIsPresented = true;
        }

        private void btnNotifications_Pressed(object sender, TappedEventArgs e)
        {
            Shell.Current.Navigation.PushAsync(new NotificationsView(new NotificationsViewModel()));
        }

        private async void ActivatedAssetsTapGesture_Tapped(object sender, TappedEventArgs e)
        {
            await Shell.Current.Navigation.PushAsync(
                new AssetListView(new AssetListViewModel(new Page { Title = nameof(AssetDetailView) },
                FmtAssetsListTypeAssociatedWithServiceMobApp.ActivatedTrackingService)));
        }

        private async void DeActivatedAssetsTapGesture_Tapped(object sender, TappedEventArgs e)
        {
            await Shell.Current.Navigation.PushAsync(
                new AssetListView(new AssetListViewModel(new Page { Title = nameof(AssetDetailView) },
                FmtAssetsListTypeAssociatedWithServiceMobApp.DeactivatedTrackingService)));
        }

        private async void btnNameInitials_Pressed(object sender, TappedEventArgs e)
        {
            await Shell.Current.Navigation.PushAsync(new AccountDetailsView(new AccountDetailsViewModel()));
        }
    }
}

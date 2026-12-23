using FalconMegaSolutions.BaseStandard.Enums;
using FmtMauiBallistic.Data;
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
        }

        private int badgeGeneration;

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            LocalNotificationCenter.Current.NotificationReceived += OnNotificationReceived;
            notificationCounterFrame.IsVisible = false;
            await Task.WhenAll(_vm.InitializeAsync(), UpdateBadgeAsync());
        }

        protected override void OnDisappearing()
        {
            LocalNotificationCenter.Current.NotificationReceived -= OnNotificationReceived;
            badgeGeneration++;
            base.OnDisappearing();
        }

        private async void RefreshDashboard(object? sender, EventArgs e)
        {
            try { await Task.WhenAll(_vm.InitializeAsync(true), UpdateBadgeAsync()); }
            finally { Dashboard.IsRefreshing = false; }
        }

        private void OnNotificationReceived(Plugin.LocalNotification.EventArgs.NotificationEventArgs e)
        {
            Dispatcher.Dispatch(() => { _ = UpdateBadgeAsync(); });
        }

        private async Task UpdateBadgeAsync()
        {
            var session = App.LoggedInUser;
            int request = ++badgeGeneration;
            try
            {
                using var db = new DatabaseContext();
                int count = await db.CountUnreadAsync();
                if (request != badgeGeneration || !ReferenceEquals(session, App.LoggedInUser)) return;
                notificationCounterLable.Text = count > 99 ? "99+" : count.ToString();
                notificationCounterFrame.IsVisible = count > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Badge: {ex.GetType().Name}");
            }
        }

        private void btnFlyOutBar_Pressed(object? sender, TappedEventArgs e)
        {
            Shell.Current.FlyoutIsPresented = true;
        }

        private async void btnNotifications_Pressed(object? sender, TappedEventArgs e)
        {
            await Shell.Current.Navigation.PushAsync(new NotificationsView(new NotificationsViewModel()));
        }

        private async void ActivatedAssetsTapGesture_Tapped(object? sender, TappedEventArgs e)
        {
            await Shell.Current.Navigation.PushAsync(
                new AssetListView(new AssetListViewModel(new Page { Title = nameof(AssetDetailView) },
                FmtAssetsListTypeAssociatedWithServiceMobApp.ActivatedTrackingService)));
        }

        private async void DeActivatedAssetsTapGesture_Tapped(object? sender, TappedEventArgs e)
        {
            await Shell.Current.Navigation.PushAsync(
                new AssetListView(new AssetListViewModel(new Page { Title = nameof(AssetDetailView) },
                FmtAssetsListTypeAssociatedWithServiceMobApp.DeactivatedTrackingService)));
        }

        private async void btnNameInitials_Pressed(object? sender, TappedEventArgs e)
        {
            await Shell.Current.Navigation.PushAsync(new AccountDetailsView(new AccountDetailsViewModel()));
        }
    }
}

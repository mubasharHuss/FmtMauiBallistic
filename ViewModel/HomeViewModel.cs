using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FalconMegaSolutions.BaseStandard.Entities;
using FalconMegaSolutions.BaseStandard.Enums;
using FmtMauiBallistic.Models;
using FmtMauiBallistic.Services;
using FmtMauiBallistic.Views;

namespace FmtMauiBallistic.ViewModel
{
    public partial class HomeViewModel : BaseViewModel
    {
        private FmtUsersListTypeAssociatedLoggedInWithRoleMobApp customerListTypeAsPerRole = FmtUsersListTypeAssociatedLoggedInWithRoleMobApp.All;
        private Guid? lastAccount;
        private int generation;

        [ObservableProperty, NotifyPropertyChangedFor(nameof(HasFleetStatus))]
        public partial string FleetStatus { get; set; } = string.Empty;
        public bool HasFleetStatus => !string.IsNullOrEmpty(FleetStatus);
        public bool ShowBillingSection => IsBillingTabShow || IsSellUnitsTabShow;

        public async Task InitializeAsync(bool forceRefresh = false)
        {
            var user = App.LoggedInUser;
            if (user == null) return;
            int request = ++generation;
            bool current() => request == generation && ReferenceEquals(user, App.LoggedInUser);
            try
            {
                IsBusy = true;
                if (lastAccount != user.UserGuid)
                {
                    ActivatedAssets = "— Active assets";
                    DeActivatedAssets = "— Deactivated assets";
                    lastAccount = user.UserGuid;
                }
                LoadUserInformation();
                OnPropertyChanged(nameof(ShowBillingSection));
                FleetStatus = "Updating fleet…";
                using var api = new InternetApiCallService();
                string url = $"{FmtApiUrls.BaseUrl}/api/CommonOperation/getAllTerminalsByStatus/";
                var data = await api.GetDataFromInternetApiOrCasheAsync<Dictionary<string, int>>(url, forceRefresh);
                if (!current()) return;
                if (data == null || data.Count == 0)
                {
                    FleetStatus = "Fleet counts unavailable. Pull down to retry.";
                    return;
                }

                ActivatedAssets = data.TryGetValue("Online", out int online) ? $"{online} Active assets" : "— Active assets";
                DeActivatedAssets = data.TryGetValue("Deactivated", out int inactive) ? $"{inactive} Deactivated assets" : "— Deactivated assets";
                FleetStatus = Connectivity.Current.NetworkAccess == NetworkAccess.Internet
                    ? string.Empty : "Offline · Showing saved counts";
            }
            catch (Exception ex)
            {
                if (current()) FleetStatus = "Couldn’t update fleet counts. Pull down to retry.";
                System.Diagnostics.Debug.WriteLine($"Dashboard: {ex.GetType().Name}");
            }
            finally
            {
                if (request == generation) IsBusy = false;
            }
        }

        private void LoadUserInformation()
        {
            var user = App.LoggedInUser;
            var name = $"{user.FirstName} {user.LastName}".Trim();
            LoggedInUserFirstAndLastName = $"Hi, {(name.Length == 0 ? user.UserName : name)}";
            LoggedInUserName = user.UserName;
            LoggedUserRole = user.UserRole ?? string.Empty;
            static string Initial(string? text) => string.IsNullOrWhiteSpace(text)
                ? string.Empty : System.Globalization.StringInfo.GetNextTextElement(text.Trim());
            NameInitials = (Initial(user.FirstName) + Initial(user.LastName)).ToUpperInvariant();
            if (NameInitials.Length == 0) NameInitials = Initial(user.UserName).ToUpperInvariant();

            IsCustomerTabShow = IsSellUnitsTabShow = IsResellerTabShow = IsBillingTabShow = false;
            customerListTypeAsPerRole = FmtUsersListTypeAssociatedLoggedInWithRoleMobApp.All;
            var roles = user.LoggedInUserRoles;
            if (roles == null) return;

            if (roles.Any(r => r is FmtUserRole.FMTSupport or FmtUserRole.FMTSuperUser or FmtUserRole.FmtDeveloper or FmtUserRole.Reseller))
            {
                IsCustomerTabShow = true;
                IsSellUnitsTabShow = true;
                IsResellerTabShow = false;
                if (roles.Any(r => r is FmtUserRole.Reseller))
                    customerListTypeAsPerRole = FmtUsersListTypeAssociatedLoggedInWithRoleMobApp.Customers;
            }
            else if (roles.Any(r => r is FmtUserRole.Distributor or FmtUserRole.DistributorAssistant or FmtUserRole.DistributorTechnical))
            {
                IsCustomerTabShow = true;
                IsResellerTabShow = true;
                IsSellUnitsTabShow = true;
                IsBillingTabShow = true;
                customerListTypeAsPerRole = FmtUsersListTypeAssociatedLoggedInWithRoleMobApp.Customers;
            }
            else if (roles.Any(r => r is FmtUserRole.MktTeamLead or FmtUserRole.MktDataEntry or FmtUserRole.Customer or FmtUserRole.CustomerView or FmtUserRole.CustomerAssistant))
            {
                IsBillingTabShow = true;
            }
        }

        // Observable Properties
        [ObservableProperty]
        public partial string LoggedInUserFirstAndLastName { get; set; }

        [ObservableProperty]
        public partial string LoggedInUserName { get; set; }

        [ObservableProperty]
        public partial string LoggedUserRole { get; set; }

        [ObservableProperty]
        public partial string NameInitials { get; set; }

        [ObservableProperty]
        public partial string ActivatedAssets { get; set; } = "— Active assets";

        [ObservableProperty]
        public partial string DeActivatedAssets { get; set; } = "— Deactivated assets";

        [ObservableProperty]
        public partial bool IsShadow { get; set; }

        [ObservableProperty]
        public partial bool IsCustomerTabShow { get; set; }

        [ObservableProperty]
        public partial bool IsResellerTabShow { get; set; }

        [ObservableProperty]
        public partial bool IsSellUnitsTabShow { get; set; }

        [ObservableProperty]
        public partial bool IsBillingTabShow { get; set; }

        // Commands
        [RelayCommand] private Task MyAccountTapped() => Navigate(new AccountDetailsView(new AccountDetailsViewModel()));
        [RelayCommand] private Task CustomersTapped() => Navigate(new CustomersListView(new CustomersListViewModel(new Page { Title = nameof(CustomersListView) }, customerListTypeAsPerRole)));
        [RelayCommand] private Task ResellersTapped() => Navigate(new CustomersListView(new CustomersListViewModel(new Page { Title = nameof(CustomersListView) }, FmtUsersListTypeAssociatedLoggedInWithRoleMobApp.Reseller)));
        [RelayCommand] private Task SellUnitsTapped() => Navigate(new CustomersListView(new CustomersListViewModel(new Page { Title = nameof(CustomersListView) }, FmtUsersListTypeAssociatedLoggedInWithRoleMobApp.Distributor)));
        [RelayCommand] private Task BillingSummaryTapped() => Navigate(new BillingSummaryView(new BillingSummaryViewModel(App.LoggedInUser.UserGuid)));
        [RelayCommand] private Task AssetsTapped() => Navigate(new AssetListView(new AssetListViewModel(new Page { Title = nameof(AssetDetailView) }, FmtAssetsListTypeAssociatedWithServiceMobApp.GetAllAssets)));
        [RelayCommand] private Task NotificationsTapped() => Navigate(new AssetListView(new AssetListViewModel(new Page { Title = nameof(FmtNotificationView) }, FmtAssetsListTypeAssociatedWithServiceMobApp.GetAllAssets)));
        [RelayCommand] private Task AprIntervalTapped() => Navigate(new AssetListView(new AssetListViewModel(new Page { Title = nameof(AprIntervalSettingsView) }, FmtAssetsListTypeAssociatedWithServiceMobApp.ActiveNonFixedBillingPlanAssets)));
        [RelayCommand] private Task SsasTapped() => Navigate(new AssetListView(new AssetListViewModel(new Page { Title = nameof(SsasView) }, FmtAssetsListTypeAssociatedWithServiceMobApp.ActiveSsasModelsWithTracking)));
        [RelayCommand] private Task PollPositionTapped() => Navigate(new AssetListView(new AssetListViewModel(new Page { Title = nameof(PollCurrentPositionView) }, FmtAssetsListTypeAssociatedWithServiceMobApp.ActiveNonFixedBillingPlanAssets)));
        [RelayCommand] private Task PollPowerTapped() => Navigate(new AssetListView(new AssetListViewModel(new Page { Title = nameof(PollPowerStatusView) }, FmtAssetsListTypeAssociatedWithServiceMobApp.ActiveNonFixedBillingPlanAssets)));
        [RelayCommand] private Task PowerAlertSettingTapped() => Navigate(new AssetListView(new AssetListViewModel(new Page { Title = nameof(PowerAlertSettingView) }, FmtAssetsListTypeAssociatedWithServiceMobApp.ActiveNonFixedBillingPlanAssets)));
        [RelayCommand] private Task MapTapped() => Navigate(new MapView(new AssetBase()));
        [RelayCommand] private Task SatVmailTapped() => Navigate(new VmailListView(new VmailListViewModel()));
        [RelayCommand] private Task IdpVmailTapped() => Navigate(new AssetListView(new AssetListViewModel(new Page { Title = nameof(IdpVmailView) }, FmtAssetsListTypeAssociatedWithServiceMobApp.AllAssetsWithIdpTerminal)));
        [RelayCommand] private Task AisTapped() => Navigate(new AisView(new AisServiceViewModel()));
        [RelayCommand] private Task NauticalChartTapped() => Navigate(new NauticalChartView(new NauticalChartsViewModel()));
    }
}

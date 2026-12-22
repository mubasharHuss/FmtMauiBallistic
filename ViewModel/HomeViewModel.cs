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
        public HomeViewModel()
        {
            LoggedInUserFirstAndLastName = "Hi, User";
            LoggedInUserName = "Username";
            LoggedUserRole = "User Role";
            NameInitials = "UU";
        }

        public async Task InitializeAsync()
        {
            try
            {
                IsBusy = true;

                if (App.LoggedInUser != null)
                    LoadUserInformation();

#if ANDROID
                IsShadow = true;
#endif

                await LoadAssetsStatisticsAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Home init error: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void LoadUserInformation()
        {
            LoggedInUserFirstAndLastName = $"Hi, {App.LoggedInUser.FirstName} {App.LoggedInUser.LastName}";
            LoggedInUserName = App.LoggedInUser.UserName;
            LoggedUserRole = App.LoggedInUser.UserRole;
            NameInitials = $"{App.LoggedInUser.FirstName[0]}{App.LoggedInUser.LastName[0]}";

            var roles = App.LoggedInUser.LoggedInUserRoles;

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

        private async Task LoadAssetsStatisticsAsync()
        {
            using IinternetApiCallService api = new InternetApiCallService();

            string url = $"{FmtApiUrls.BaseUrl}/api/CommonOperation/getAllTerminalsByStatus/";
            var data = await api.GetDataFromInternetApiOrCasheAsync<Dictionary<string, int>>(url);

            if (data == null || !data.Any())
                return;

            data.TryGetValue("Online", out int online);
            data.TryGetValue("Deactivated", out int deactivated);

            ActivatedAssets = $"{online} Active Assets";
            DeActivatedAssets = $"{deactivated} Deactivated Assets";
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
        public partial string ActivatedAssets { get; set; } = ".. Active Assets";

        [ObservableProperty]
        public partial string DeActivatedAssets { get; set; } = ".. Deactivated Assets";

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

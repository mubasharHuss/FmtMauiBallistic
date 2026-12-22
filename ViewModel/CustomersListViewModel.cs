using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FalconMegaSolutions.BaseStandard.Enums;
using FalconMegaSolutions.BaseStandard.Interfaces.Mobile;
using FmtMauiBallistic.Models;
using FmtMauiBallistic.Services;
using FmtMauiBallistic.Views;
using System.Collections.ObjectModel;

namespace FmtMauiBallistic.ViewModel
{
    public partial class CustomersListViewModel : BaseViewModel
    {
        FmtUsersListTypeAssociatedLoggedInWithRoleMobApp _userListType = FmtUsersListTypeAssociatedLoggedInWithRoleMobApp.Customers;
        public Page _page = new Page { Title = "CustomersListView" };
        public CustomersListViewModel(Page page, FmtUsersListTypeAssociatedLoggedInWithRoleMobApp userListType)
        {
            PageTitle = "Customers";
            SearchbarPlaceholder = "Search Customer";
            _page = page;
            _userListType = userListType;
            if (_userListType == FmtUsersListTypeAssociatedLoggedInWithRoleMobApp.Reseller)
            {
                PageTitle = "Resellers";
                SearchbarPlaceholder = "Search Reseller";
            }
            if (App.LoggedInUser != null)
            {
                if (App.LoggedInUser.LoggedInUserRoles.Where(r => r == FmtUserRole.Customer || r == FmtUserRole.CustomerView || r == FmtUserRole.CustomerAssistant).Any())
                {
                    ShouldShowRefreshing = false;
                }
            }
        }

        [ObservableProperty]
        public partial string PageTitle { get; set; }

        [ObservableProperty]
        public partial string SearchbarPlaceholder { get; set; }

        [ObservableProperty]
        public partial ObservableCollection<FmtBillingUserProfileModel> BillingUsers { get; set; } = new();

        public ObservableCollection<FmtBillingUserProfileModel> tempBillingUsers { get; set; } = new();

        [ObservableProperty]
        public partial string CountLabel { get; set; } = string.Empty;

        [ObservableProperty]
        public partial bool ShouldShowRefreshing { get; set; }

        [ObservableProperty]
        public partial FmtBillingUserProfileModel? SelectedBillingUser { get; set; }

        [ObservableProperty]
        public partial string SearchText { get; set; } = "";

        [RelayCommand]
        void RefreshGetBillableUsers()
        {
            if (IsBusy)
            {
                _ = Shell.Current.DisplayAlertAsync("Warning", "Already Processing...", "OK");
            }
            else
            {
                ShouldShowRefreshing = true;
                GetBillableUsersAsync().ConfigureAwait(false);
            }
        }

        [RelayCommand]
        public async Task GetBillableUsersAsync()
        {
            try
            {
                IsBusy = true;
                tempBillingUsers.Clear();
                BillingUsers.Clear();

                using (IUserController gw = new UserManagerService())
                {
                    var fmtBillingUsers = await gw.GetBillableUsers((short)_userListType).ConfigureAwait(false);
                    if (fmtBillingUsers?.Count > 0)
                    {
                        foreach (var billingUser in fmtBillingUsers)
                        {
                            var item = new FmtBillingUserProfileModel
                            {
                                UserGuid = billingUser.UserGuid,
                                UserName = billingUser.UserName,
                                CompanyName = billingUser.CompanyName,
                            };
                            tempBillingUsers.Add(item);
                            BillingUsers.Add(item);
                        }
                        UpdateCountLabel(BillingUsers.Count);
                    }
                    else
                        CountLabel = "No record found ";
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK");
            }
            finally
            {
                IsBusy = false;
                ShouldShowRefreshing = false;
            }
        }

        private void UpdateCountLabel(int count)
        {
            CountLabel = count == 1
                ? "1 result"
                : $"{count} results";
        }

        [RelayCommand]
        public async Task UnloadUsersAsync()
        {
            try
            {
                if (!ShouldShowRefreshing)
                {
                    IsBusy = true;
                }

                BillingUsers?.Clear();

                OnPropertyChanged(nameof(BillingUsers));
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK", FlowDirection.LeftToRight).ConfigureAwait(false);
            }
            finally
            {
                IsBusy = false;
                ShouldShowRefreshing = false;
            }

        }

        public void CustomerSearchChanged(string search)
        {
            try
            {
                search = search.Trim().ToLower();
                var filtered = tempBillingUsers.Where(a =>
                    (!string.IsNullOrEmpty(a.UserName) && a.UserName.ToLower().Contains(search)) ||
                    (!string.IsNullOrEmpty(a.CompanyName) && a.CompanyName.ToLower().Contains(search))
                ).ToList();

                BillingUsers.Clear();

                foreach (var item in filtered)
                    BillingUsers.Add(item);

                UpdateCountLabel(BillingUsers.Count);
            }
            catch (Exception ex)
            {
                Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK");
            }
        }

        partial void OnSelectedBillingUserChanged(FmtBillingUserProfileModel? value)
        {
            if (value == null)
                return;

            if (SelectedBillingUser != null)
            {
                MainThread.BeginInvokeOnMainThread(async () =>
                {
                    _ = onSelectionChanged(_page, SelectedBillingUser);

                    SelectedBillingUser = null;
                });
            }
        }


        public async Task onSelectionChanged(Page _Prevpage, FmtBillingUserProfileModel selectedUserProfile)
        {
            if (selectedUserProfile is not null)
            {
                if (_Prevpage.Title == nameof(NauticalChartsBillingProfileServiceView))
                {
                    await Shell.Current.Navigation.PushAsync(new NauticalChartsBillingProfileServiceView(new NauticalChartsBillingProfileServiceViewModel(selectedUserProfile.UserGuid)));
                }
                else
                {
                    if (_userListType == FmtUsersListTypeAssociatedLoggedInWithRoleMobApp.Customers || _userListType == FmtUsersListTypeAssociatedLoggedInWithRoleMobApp.Reseller ||
                        _userListType == FmtUsersListTypeAssociatedLoggedInWithRoleMobApp.All)
                    {
                        await Shell.Current.Navigation.PushAsync(new CustomerDetailView(new CustomerDetailViewModel(selectedUserProfile.UserGuid)));
                    }
                    else if (_userListType == FmtUsersListTypeAssociatedLoggedInWithRoleMobApp.Distributor)
                    {
                        await Shell.Current.Navigation.PushAsync(new SellAirTimesView(new SellAirTimesViewModel(selectedUserProfile.UserGuid)));
                    }
                    else
                    {
                        await Shell.Current.DisplayAlertAsync("Warning!", "Selected Page not found!", "OK");
                    }
                }
            }
        }
    }
}

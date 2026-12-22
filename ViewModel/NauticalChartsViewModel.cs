using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FalconMegaSolutions.BaseStandard.Entities;
using FalconMegaSolutions.BaseStandard.Enums;
using FmtMauiBallistic.Models;
using FmtMauiBallistic.Services;
using FmtMauiBallistic.Views;
using System.Collections.ObjectModel;

namespace FmtMauiBallistic.ViewModel
{
    public partial class NauticalChartsViewModel : BaseViewModel
    {
        Page page = new Page { Title = nameof(NauticalChartsBillingProfileServiceView) };

        public NauticalChartsViewModel()
        {
            page = new Page { Title = nameof(NauticalChartsBillingProfileServiceView) };
            GetUserAssetsListByNauticalChartsServiceStatus().GetAwaiter().OnCompleted(() =>
            {
                _ = GetNauticalChartsStatisticsDetail();
                ShouldShowRefreshing = false;
            });
        }

        [ObservableProperty]
        public partial bool IsNotCustomer { get; set; } = false;

        [ObservableProperty]
        public partial string EnabledServiceCount { get; set; } = "Active  ";

        [ObservableProperty]
        public partial string DisabledServiceCount { get; set; } = "Disabled  ";

        [ObservableProperty]
        public partial string ExpiredServiceCount { get; set; } = "Expired  ";

        [ObservableProperty]
        public partial ObservableCollection<AssetModel> AssetsFound { get; set; } = new();

        public ObservableCollection<AssetModel> tempAssetList { get; set; } = new();

        [ObservableProperty]
        public partial AssetModel? SelectedAsset { get; set; } = new();

        [ObservableProperty]
        public partial bool ShouldShowRefreshing { get; set; } = false;

        [ObservableProperty]
        public partial string SearchText { get; set; } = "";

        public short serviceStatusForAssetList = (short)FmtServiceStatus.Enabled;

        [ObservableProperty]
        public partial string EmptyFilteredAssetListDescription { get; set; } = "To Add Service to a customer's account, click 'Add Nautical Charts Service' button below.";

        [RelayCommand]
        public async Task UnloadAssetsAsync()
        {
            try
            {
                if (!ShouldShowRefreshing)
                {
                    IsBusy = true;
                }

                AssetsFound?.Clear();
                OnPropertyChanged(nameof(AssetsFound));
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

        public async Task GetNauticalChartsStatisticsDetail()
        {
            if (!ShouldShowRefreshing)
                IsBusy = true;

            using (NauticalChartsService service = new NauticalChartsService())
            {
                try
                {
                    FmtServiceStatistics response = await service.GetNauticalChartsServiceStatistics();
                    if (response != null && response.OperationResult == OperationResult.Successful)
                    {
                        EnabledServiceCount += "(" + response.ActiveServiceCount.ToString() + ")";
                        DisabledServiceCount += "(" + response.DisabledServiceCount.ToString() + ")";
                        ExpiredServiceCount += "(" + response.ExpiredServiceCount.ToString() + ")";
                    }
                }
                catch(Exception ex)
                {
                    await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK");
                }
                finally
                {
                    IsBusy = false;
                    ShouldShowRefreshing = false;
                }
            }
        }

        public async Task GetUserAssetsListByNauticalChartsServiceStatus()
        {
            if (!ShouldShowRefreshing)
                IsBusy = true;

            AssetsFound.Clear();
            tempAssetList.Clear();

            if (App.LoggedInUser.LoggedInUserRoles.Where(r => r == FmtUserRole.CustomerAssistant || r == FmtUserRole.CustomerView || r == FmtUserRole.Customer).Any())
            {
                EmptyFilteredAssetListDescription = "To Add Service to a your account, click 'Add Nautical Charts Service' button below.";
            }
            else
            {
                IsNotCustomer = true;
            }

                try
            {
                using (NauticalChartsService service = new NauticalChartsService())
                {
                    var response = await service.GetUserAssetsListByNauticalChartsServiceStatus(serviceStatusForAssetList).ConfigureAwait(false);
                    if (response?.Count > 0)
                    {
                        foreach (var a in response)
                        {
                            var item = new AssetModel
                            {
                                AssetGuid = a.AssetGuid,
                                AssetName = a.AssetName,
                                MobileID = a.MobileID
                            };
                            AssetsFound.Add(item);
                            tempAssetList.Add(item);
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK");
            }
            finally
            {
                IsBusy = false;
                ShouldShowRefreshing = false;
            }
        }

        [RelayCommand]
        async Task RefreshGetAssetsAsync()
        {
            if (!IsBusy)
            {
                ShouldShowRefreshing = true;
                await GetUserAssetsListByNauticalChartsServiceStatus();
                ShouldShowRefreshing = false;
            }
            else
                await Shell.Current.DisplayAlertAsync("Warning", "Already Processing", "OK");
        }

        [RelayCommand]
        public async Task ManageServiceClicked()
        {
            if (App.LoggedInUser.LoggedInUserRoles.Where(r => r == FmtUserRole.Customer || r == FmtUserRole.CustomerAssistant).Any())
            {
                await Shell.Current.Navigation.PushAsync(new NauticalChartsBillingProfileServiceView(new NauticalChartsBillingProfileServiceViewModel(App.LoggedInUser.UserGuid)));
            }
            else
            {
                await Shell.Current.Navigation.PushAsync(new CustomersListView(new CustomersListViewModel(page, FmtUsersListTypeAssociatedLoggedInWithRoleMobApp.Customers)));
            }                
        }


        partial void OnSelectedAssetChanged(AssetModel? value)
        {
            if (value == null)
                return;

            _ = onSelectionChanged(value.AssetGuid);
        }

        public async Task onSelectionChanged(Guid? assetGuid)
        {
            try
            {
                IsBusy = true;
                if (assetGuid != null && assetGuid != Guid.Empty)
                {
                    if (App.LoggedInUser.LoggedInUserRoles.Where(r => r == FmtUserRole.FMTSupport || r == FmtUserRole.FMTSuperUser || r == FmtUserRole.Distributor
                    || r == FmtUserRole.DistributorTechnical || r == FmtUserRole.DistributorAssistant || r == FmtUserRole.Reseller).Any())
                    {
                        NauticalChartsAssetServiceViewModel vm = new(assetGuid.Value);
                        await Shell.Current.Navigation.PushAsync(new NauticalChartsAssetServiceView(vm));
                    }
                    else
                    {
                        Models.AssetModel model = new Models.AssetModel();
                        model.AssetGuid = assetGuid.Value;
                        AssetDetailViewModel vm = new AssetDetailViewModel(model);
                        await Shell.Current.Navigation.PushAsync(new AssetDetailView(vm));
                    }
                }
                else
                {
                    await Shell.Current.DisplayAlertAsync("Warning!", "Selected Page not found!", "OK");
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        public void GetAssetSearchResult(string search)
        {
            try
            {
                IsBusy = true;
                try
                {
                    search = search.Trim().ToLower();
                    var filtered = tempAssetList.Where(a =>
                        (!string.IsNullOrEmpty(a.AssetName) && a.AssetName.ToLower().Contains(search)) ||
                        (!string.IsNullOrEmpty(a.MobileID) && a.MobileID.ToLower().Contains(search))
                    ).ToList();

                    AssetsFound.Clear();

                    foreach (var item in filtered)
                        AssetsFound.Add(item);
                }
                catch (Exception ex)
                {
                    Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK");
                }

            }
            catch (Exception ex)
            {
                _ = Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }      
    }
}

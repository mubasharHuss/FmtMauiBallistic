using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FalconMegaSolutions.BaseStandard.Entities;
using FalconMegaSolutions.BaseStandard.Entity;
using FalconMegaSolutions.BaseStandard.Enums;
using FmtMauiBallistic.Services;
using FmtMauiBallistic.Views;
using System;
using System.Collections.Generic;
using System.Text;

namespace FmtMauiBallistic.ViewModel
{
    public partial class AisServiceViewModel : BaseViewModel
    {
        Page page = new Page { Title = nameof(AisManageAssetServiceView) };
        public AisServiceViewModel()
        {
            page = new Page { Title = nameof(AisManageAssetServiceView) };
            GetUserAssetsListAisServiceStatus().GetAwaiter().OnCompleted(() =>
            {
                GetAisServiceStatisticsDetail().GetAwaiter();
                ShouldShowRefreshing = false;
            });
        }

        [ObservableProperty]
        public partial string EnabledServiceCount { get; set; } = "Active  ";

        [ObservableProperty]
        public partial string DisabledServiceCount { get; set; } = "Disabled  ";

        [ObservableProperty]
        public partial string ExpiredServiceCount { get; set; } = "Expired  ";

        [ObservableProperty]
        public partial List<AssetBase> AssetsFound { get; set; } = new();

        public List<AssetBase> tempAssetList { get; set; } = new();

        [ObservableProperty]
        public partial bool ShouldShowRefreshing { get; set; } = false;

        [ObservableProperty]
        public partial string SearchText { get; set; } = "";

        public short serviceStatusForAssetList = (short)FmtServiceStatus.Enabled;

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

        public async Task GetAisServiceStatisticsDetail()
        {
            if (!ShouldShowRefreshing)
                IsBusy = true;

            using (AisService service = new AisService())
            {
                try
                {
                    FmtServiceStatistics response = await service.GetAisServiceStatistics();
                    if (response != null && response.OperationResult == OperationResult.Successful)
                    {
                        EnabledServiceCount += "(" + response.ActiveServiceCount.ToString() + ")";
                        DisabledServiceCount += "(" + response.DisabledServiceCount.ToString() + ")";
                        ExpiredServiceCount += "(" + response.ExpiredServiceCount.ToString() + ")";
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
        }

        public async Task GetUserAssetsListAisServiceStatus()
        {
            if (!ShouldShowRefreshing)
                IsBusy = true;

            AssetsFound?.Clear();
            tempAssetList?.Clear();

            try
            {
                using (AisService service = new AisService())
                {
                    var response = await service.GetUserAssetsListByAisServiceStatus(serviceStatusForAssetList).ConfigureAwait(false);
                    if (response != null && response.Count > 0)
                    {
                        tempAssetList = AssetsFound = response;
                    }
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

        [RelayCommand]
        async Task RefreshGetAssetsAsync()
        {
            if (!IsBusy)
            {
                ShouldShowRefreshing = true;
                await GetUserAssetsListAisServiceStatus();
                ShouldShowRefreshing = false;
            }
            else
                await Shell.Current.DisplayAlertAsync("Warning", "Already Processing", "OK");
        }

        [RelayCommand]
        public async Task ManageServiceClicked()
        {
            await Shell.Current.Navigation.PushAsync(new AssetListView(new AssetListViewModel(page, FmtAssetsListTypeAssociatedWithServiceMobApp.GetAllAssets)));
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
                if (!string.IsNullOrWhiteSpace(search))
                {
                    search = search.Trim().ToLower();
                    SearchText = search;
                }
                if (tempAssetList.Count > 1)
                {
                    AssetsFound = tempAssetList.Where(a => (a.AssetName != null && a.AssetName.ToLower().Contains(search)) ||
                                         (a.MobileID != null && a.MobileID.ToLower().Contains(search))).ToList();
                }
                OnPropertyChanged(nameof(AssetsFound));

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

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FalconMegaSolutions.BaseStandard.Entities;
using FalconMegaSolutions.BaseStandard.Enums;
using FalconMegaSolutions.BaseStandard.Interfaces.Mobile;
using FmtMauiBallistic.Models;
using FmtMauiBallistic.Services;
using FmtMauiBallistic.Views;
using System.Collections.ObjectModel;

namespace FmtMauiBallistic.ViewModel
{
    public partial class AssetListViewModel : BaseViewModel
    {
        public Page _page = new Page { Title = "Fleet" };
        FmtAssetsListTypeAssociatedWithServiceMobApp _fmtAssetsListType = FmtAssetsListTypeAssociatedWithServiceMobApp.ActivatedTrackingService;
        public AssetListViewModel()
        {
            _page = new Page { Title = "Fleet" };
            ShouldShowRefreshing = false;
        }
        public AssetListViewModel(Page page, FmtAssetsListTypeAssociatedWithServiceMobApp fmtAssetsListType)
        {
            _page = page;
            _fmtAssetsListType = fmtAssetsListType;
            ShouldShowRefreshing = false;
        }

        #region ObservableProperties
        [ObservableProperty]
        public partial ObservableCollection<AssetModel> AssetList { get; set; } = new();
        public ObservableCollection<AssetModel> tempAssetList { get; set; } = new();

        [ObservableProperty]
        public partial string SearchText { get; set; } = "";

        [ObservableProperty]
        public partial string CountLabel { get; set; } = string.Empty;

        [ObservableProperty]
        public partial bool ShouldShowRefreshing { get; set; } = false;

        [ObservableProperty]
        public partial string SearchbarAssetSearch { get; set; } = string.Empty;

        [ObservableProperty]
        public partial AssetModel? SelectedAsset { get; set; } = new();
        #endregion

        [RelayCommand]
        async Task RefreshGetAssetsAsync()
        {
            if (!IsBusy)
            {
                ShouldShowRefreshing = true;
                SearchbarAssetSearch = string.Empty;
                await GetFleetAsync();
                ShouldShowRefreshing = false;
            }
            else
            {
                await Shell.Current.DisplayAlertAsync("Warning", "Already Processing", "OK");
            }
        }

        public async Task GetFleetAsync()
        {
            try
            {
                IsBusy = true;

                AssetList.Clear();
                tempAssetList.Clear();

                using (IAssetGateway gw = new AssetService())
                {
                    var assets = await gw.GetAssetsHavingAssociatedServiceAsync((short)_fmtAssetsListType);
                    if (assets?.Count > 0)
                    {
                        foreach (var a in assets)
                        {
                            var item = new AssetModel
                            {
                                AssetGuid = a.AssetGuid,
                                AssetName = a.AssetName,
                                MobileID = a.MobileID
                            };
                            AssetList.Add(item);
                            tempAssetList.Add(item);
                        }

                        UpdateCountLabel(AssetList.Count);
                    }
                    else
                    {
                        CountLabel = "No record found";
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


        public void GetAssetSearchResult(string search)
        {
            try
            {
                search = search.Trim().ToLower();
                var filtered = tempAssetList.Where(a =>
                    (!string.IsNullOrEmpty(a.AssetName) && a.AssetName.ToLower().Contains(search)) ||
                    (!string.IsNullOrEmpty(a.MobileID) && a.MobileID.ToLower().Contains(search))
                ).ToList();

                AssetList.Clear();

                foreach (var item in filtered)
                    AssetList.Add(item);

                UpdateCountLabel(AssetList.Count);
            }
            catch (Exception ex)
            {
                Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK");
            }
        }

        private void UpdateCountLabel(int count)
        {
            CountLabel = count == 1
                ? "1 result"
                : $"{count} results";
        }

        [RelayCommand]
        public async Task UnloadAssetsAsync()
        {
            try
            {
                if (!ShouldShowRefreshing)
                {
                    IsBusy = true;
                }

                AssetList?.Clear();
                OnPropertyChanged(nameof(AssetList));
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

        partial void OnSelectedAssetChanged(AssetModel? value)
        {
            if (value == null)
                return;

            _ = HandleSelectionAsync(value);
        }

        private async Task HandleSelectionAsync(AssetModel value)
        {
            try
            {
                if (_page.Title == nameof(SsasView))
                {
                    await Shell.Current.Navigation.PushAsync(new SsasView(value));
                }
                else if (_page.Title == nameof(PollCurrentPositionView))
                {
                    await Shell.Current.Navigation.PushAsync(new PollCurrentPositionView(value));
                }
                else if (_page.Title == nameof(PollPowerStatusView))
                {
                    await Shell.Current.Navigation.PushAsync(new PollPowerStatusView(value));
                }
                else if (_page.Title == nameof(FmtNotificationView))
                {
                    await Shell.Current.Navigation.PushAsync(
                        new FmtNotificationView(new FmtNotificationViewModel(value)));
                }
                else if (_page.Title == nameof(AprIntervalSettingsView))
                {
                    await Shell.Current.Navigation.PushAsync(
                        new AprIntervalSettingsView(new AprIntervalSettingsViewModel(value)));
                }
                else if (_page.Title == nameof(PowerAlertSettingView))
                {
                    await Shell.Current.Navigation.PushAsync(
                        new PowerAlertSettingView(new PowerAlertSettingViewModel(value.AssetGuid)));
                }
                else if (_page.Title == nameof(AisManageAssetServiceView))
                {
                    await Shell.Current.Navigation.PushAsync(
                        new AisManageAssetServiceView(new AisManageAssetServiceViewModel(value.AssetGuid)));
                }
                else if(_page.Title == nameof(IdpVmailView))
                {
                    await Shell.Current.Navigation.PushAsync(
                        new IdpVmailView(new IdpVmailViewModel(value.AssetGuid)));
                }
                else
                {
                    await Shell.Current.Navigation.PushAsync(
                        new AssetDetailView(new AssetDetailViewModel(value)));
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK");
            }
            finally
            {
                SelectedAsset = null; // clear selection
            }
        }
    }
}

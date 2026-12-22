using CommunityToolkit.Maui.Core.Extensions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FmtMauiBallistic.Models;
using FmtMauiBallistic.Services;
using FmtMauiBallistic.Views;
using System.Collections.ObjectModel;

namespace FmtMauiBallistic.ViewModel
{
    public partial class VmailListViewModel : BaseViewModel
    {
        private bool _isNavigating = false;
        ObservableCollection<FmtInternetVmailModel> tempList { get; set; } = new();

        [ObservableProperty]
        public partial ObservableCollection<FmtInternetEmailAddressesGroup> AssetInternetVmailAddressesList { get; set; } = new();

        [ObservableProperty]
        public partial bool ShouldShowRefreshing { get; set; }

        [ObservableProperty]
        public partial string SearchText { get; set; } = "";
        public VmailListViewModel()
        { }

        [RelayCommand]
        async Task RefreshGetVmailAsync()
        {
            if (!IsBusy)
            {
                ShouldShowRefreshing = true;
                SearchText = string.Empty;
                await Initialized_VmailAddressesList();
                ShouldShowRefreshing = false;
            }
            else
            {
                await Shell.Current.DisplayAlertAsync("Warning", "Already Processing", "OK");
            }
        }

        public async Task Initialized_VmailAddressesList()
        {
            if (!ShouldShowRefreshing)
                IsBusy = true;

            try
            {
                var data = await LoadDataSub();

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    AssetInternetVmailAddressesList.Clear();
                    foreach (var g in data)
                        AssetInternetVmailAddressesList.Add(g);
                });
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
        private async Task<List<FmtInternetEmailAddressesGroup>> LoadDataSub()
        {
            var result = await new InternetVmailService().GetInternetVmailAddressesList();

            if (result == null || result.Count == 0)
                return new List<FmtInternetEmailAddressesGroup>();

            var assets = result.Select(x => new FmtInternetVmailModel
            {
                AssetIndex = x.AssetIndex,
                AssetName = x.AssetName,
                InternetEmailAddress = x.InternetEmailAddress,
                VesselInternetEMailAddressIndex = x.VesselInternetEMailAddressIndex
            }).ToObservableCollection();
            tempList = assets;
            return BuildGroups(assets);
        }

        public void GetVmailAddressesSearchResult(string search)
        {
            if (string.IsNullOrWhiteSpace(search) || search.Length <= 2)
            {
                UpdateUI(BuildGroups(tempList));
                return;
            }

            search = search.ToLower();

            var filtered = tempList
                .Where(x => x.InternetEmailAddress?.ToLower().Contains(search) == true);

            UpdateUI(BuildGroups(filtered));
        }

        private void UpdateUI(List<FmtInternetEmailAddressesGroup> groups)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                AssetInternetVmailAddressesList.Clear();
                foreach (var g in groups)
                    AssetInternetVmailAddressesList.Add(g);
            });
        }
        private List<FmtInternetEmailAddressesGroup> BuildGroups(IEnumerable<FmtInternetVmailModel> data)
        {
            return data
                .GroupBy(x => x.AssetName)
                .Select(g => new FmtInternetEmailAddressesGroup(g.Key, g.ToList()))
                .OrderBy(g => g.AssetName)
                .ToList();
        }

        [RelayCommand]
        private async Task VmailCollectionViewItemTapped(FmtInternetVmailModel vmail)
        {
            if (_isNavigating || vmail == null)
                return;

            try
            {
                _isNavigating = true;

                if (vmail.AssetIndex == null)
                {
                    await Shell.Current.DisplayAlertAsync("V-Mail Error", "V-Mail Asset not found.", "OK");
                    return;
                }

                var page = new VmailDetailView(
                    new VmailDetailViewModel(
                        vmail.AssetIndex,
                        vmail.VesselInternetEMailAddressIndex));

                await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    await Navigate(page);
                });
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK");
            }
            finally
            {
                _isNavigating = false;
            }
        }

        public Task UnloadAssetsAsync()
        {
            try
            {
                if (!ShouldShowRefreshing)
                    IsBusy = true;

                AssetInternetVmailAddressesList?.Clear();
                tempList?.Clear();
            }
            catch (Exception ex)
            {
                MainThread.BeginInvokeOnMainThread(async () =>
                {
                    await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK");
                });
            }
            finally
            {
                IsBusy = false;
                ShouldShowRefreshing = false;
            }
            return Task.CompletedTask;
        }
    }

    public class FmtInternetEmailAddressesGroup : ObservableCollection<FmtInternetVmailModel>
    {
        public string AssetName { get; }

        public FmtInternetEmailAddressesGroup(string assetName, List<FmtInternetVmailModel> items)
            : base(items)
        {
            AssetName = assetName;
        }
    }
}

using CommunityToolkit.Mvvm.ComponentModel;
using FalconMegaSolutions.BaseStandard.Entity;
using FmtMauiBallistic.Services;

namespace FmtMauiBallistic.ViewModel
{
    public partial class VmailDetailViewModel : BaseViewModel
    {
        [ObservableProperty]
        public partial FmtInternetVmailSettingEntity? AssetInternetVmailAddressSettings { get; set; }

        [ObservableProperty]
        public partial bool IsSelectedAssetHaveVmail { get; set; } = false;

        [ObservableProperty]
        public partial string AssetName { get; set; } = "";
        public VmailDetailViewModel(int? assetIndex, int vMailIndex)
        {
            getVmailSettingsAsync(assetIndex, vMailIndex);
        }
        private async void getVmailSettingsAsync(int? assetIndex, int vMailIndex)
        {
            try
            {
                IsBusy = true;
                if (assetIndex > 0)
                {
                    var assetInternetVmailAddresses = await new InternetVmailService().InternetVmailAddressSettings(assetIndex.Value, vMailIndex);
                    if (assetInternetVmailAddresses != null)
                    {
                        AssetInternetVmailAddressSettings = assetInternetVmailAddresses;
                    }
                    else
                    {
                        await Shell.Current.DisplayAlertAsync("Warning", "Selected internet V-Mail account not found!", "OK");
                    }
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", $"{ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}

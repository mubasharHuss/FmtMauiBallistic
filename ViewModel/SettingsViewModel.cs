using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Text.RegularExpressions;

//Use secure storage
//https://learn.microsoft.com/en-us/dotnet/maui/platform-integration/storage/secure-storage?view=net-maui-9.0&tabs=windows
//Default Settings Save on Create App => MainActivity.OnCreate
namespace FmtMauiBallistic.ViewModel
{
    public partial class SettingsViewModel : BaseViewModel
    {
        readonly string _appUrl = "https://play.google.com/store/apps/details?id=" + FmtAppContants.BundleID;
        public SettingsViewModel() { }

        [RelayCommand]
        private void AutoDeleteNotificationsAfterNumberOfDaysClicked()
        {
            if (!AutoDeleteNotificationsAfterNumberOfDaysPicker)
                AutoDeleteNotificationsAfterNumberOfDaysPicker = true;
            else
                AutoDeleteNotificationsAfterNumberOfDaysPicker = false;
        }

        [RelayCommand]
        private async Task CheckForUpdatesAsync()
        {
            await showToast("Checking...");

            var currentVersion = Version;
            var remoteVersion = await GetLatestVersionAvailableOnStores();

            Func<string, string, bool> CompareNaturalStringsOfAppVersion = (currentVersion, remoteVersion) =>
            {
                string[] currVer = currentVersion.Split('.');
                string[] remoVer = remoteVersion.Split('.');

                for (int i = 0; i < currVer.Length; i++)
                {
                    int intCurrVer = Convert.ToInt32(currVer[i]);
                    int intRemoVer = Convert.ToInt32(remoVer[i]);

                    if (intCurrVer < intRemoVer)
                        // currentVersion is lower
                        return true;
                    else if (intCurrVer > intRemoVer)
                        // remoteVersion is lower
                        return false;
                }
                // both strings are equal
                return false;
            };

            bool needToUpdateApp = CompareNaturalStringsOfAppVersion(currentVersion, remoteVersion);
            if (needToUpdateApp)
            {
                var update = await Shell.Current.DisplayAlertAsync("New Version", $"There is a new version({remoteVersion}) of FMT Control Panle available. Would you like to update now?", "Yes", "No");
                if (update)
                {
                    Uri uri = new Uri($"{_appUrl}");
                    await Browser.Default.OpenAsync(uri, BrowserLaunchMode.SystemPreferred);
                }
            }
            else
                await showToast("App is upto date");
        }

        public async Task<string> GetLatestVersionAvailableOnStores()
        {
            string remoteVersion = "";
            bool IsAndroid = DeviceInfo.Current.Platform == DevicePlatform.Android;
            using (HttpClient httpClient = new HttpClient())
            {
                string raw = await httpClient.GetStringAsync(new Uri(_appUrl));
                if (IsAndroid)
                {
                    var versionMatch = Regex.Match(raw, @"\[\[""\d+.\d+.\d+""\]\]");
                    if (versionMatch.Groups.Count == 1)
                    {
                        var versionMatchGroup = versionMatch.Groups[0];
                        if (versionMatchGroup.Success)
                            remoteVersion = versionMatch.Value.Replace("[", "").Replace("]", "").Replace("\"", "");
                    }
                }
                else
                {
                    await showToast("This feature is only availabe for android.");
                }
            }

            await showToast($"Remote Verion {remoteVersion}");
            return remoteVersion;
        }

        [ObservableProperty]
        public partial bool AutoDeleteNotificationsAfterNumberOfDaysPicker { get; set; } = false;
    }
}

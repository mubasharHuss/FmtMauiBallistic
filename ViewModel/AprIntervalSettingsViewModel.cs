using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FalconMegaSolutions.BaseStandard.Entity;
using FalconMegaSolutions.BaseStandard.Enums;
using FmtMauiBallistic.Data;
using FmtMauiBallistic.Models;
using FmtMauiBallistic.Services;
using FmtMauiBallistic.Views;
using System.Collections.ObjectModel;

namespace FmtMauiBallistic.ViewModel
{
    public partial class AprIntervalSettingsViewModel : BaseViewModel
    {
        AssetModel _assetModel;

        [ObservableProperty]
        public partial PositionReportFrequencyAndPowerAlerts? PositionReportFrequency { get; set; } = new();

        [ObservableProperty]
        public partial bool IsLoggedInSupportUser { get; set; } = false;

        public ObservableCollection<KeyValuePair<int, string>> TimeIntervalList { get; set; } = new();

        public ObservableCollection<KeyValuePair<int, string>> DistanceIntervalList { get; set; } = new();

        [ObservableProperty]
        public partial KeyValuePair<int, string> SelectedTimeInterval { get; set; }
        
        [ObservableProperty]
        public partial KeyValuePair<int, string> SelectedDistanceInterval { get; set; }

        public AprIntervalSettingsViewModel(AssetModel assetModel)
        {
            _assetModel = assetModel;
        }

        public async void initializeAprSettintsView()
        {
            try
            {
                #region IsLoggedInSupportUser
                if (App.LoggedInUser.LoggedInUserRoles != null &&
                    App.LoggedInUser.LoggedInUserRoles.Where(r => r == FmtUserRole.FMTSupport || r == FmtUserRole.FMTSuperUser || r == FmtUserRole.FmtDeveloper).Any())
                {
                    IsLoggedInSupportUser = true;
                }
                #endregion
                using (var gw = new AprIntervalSettingsService())
                {
                    NetworkAccess accessType = Connectivity.Current.NetworkAccess;
                    if (accessType == NetworkAccess.Internet)
                    {
                        var postionIntervalSettings = await gw.GetPositionReportFrequencyDetailsAsync(_assetModel.AssetGuid);

                        if (postionIntervalSettings != null)
                        {
                            PositionReportFrequency = postionIntervalSettings;

                            if(postionIntervalSettings.NumberOfPositionList != null && postionIntervalSettings.NumberOfPositionList.Count > 0)
                            {
                                foreach (var s in postionIntervalSettings.NumberOfPositionList)
                                {
                                    TimeIntervalList.Add(s);
                                    if (s.Key == postionIntervalSettings.PositionInternalInMinutes)
                                        SelectedTimeInterval = s;
                                }
                            }

                            for(int i = 0; i <= 100; i++)
                            {
                                if (i == 0)
                                {
                                    DistanceIntervalList.Add(new KeyValuePair<int, string>(0, "Disabled"));
                                    if (postionIntervalSettings.NuticalMilesTrackByDistance == i)
                                        SelectedDistanceInterval = new KeyValuePair<int, string>(0, "Disabled");
                                }

                                else
                                {
                                    DistanceIntervalList.Add(new KeyValuePair<int, string>(i, i.ToString()));
                                    if (postionIntervalSettings.NuticalMilesTrackByDistance == i)
                                        SelectedDistanceInterval = new KeyValuePair<int, string>(i, i.ToString());
                                }
                            }
                        }
                        else
                        {
                            await Shell.Current.DisplayAlertAsync("Error", "APR Interval Settings not found against selected vessel.", "OK");
                        }
                    }
                    else
                    {
                        await Shell.Current.DisplayAlertAsync("Error", "Please check your internet connection.", "OK");
                    }
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK", FlowDirection.LeftToRight);
            }
        }

        [RelayCommand]
        public async Task UpdateSetting()
        {
            using (var gw = new AprIntervalSettingsService())
            {
                if(PositionReportFrequency != null)
                {
                    var response = await gw.UpdatePositionReportFrequencyDetailsAsync(PositionReportFrequency.AssetGuid, SelectedTimeInterval.Key, SelectedDistanceInterval.Key);
                    if(response != null)
                    {
                        if(response.Value == OperationResult.Successful)
                            await showToast("Operation Successfull");
                        else if (response.Value == OperationResult.TimeOut)
                            await Shell.Current.DisplayAlertAsync("APR update unconfirmed", "The terminal may still respond. Check the current reporting interval before retrying.", "OK");
                        else if (response.Value == OperationResult.Failed)
                            await Shell.Current.DisplayAlertAsync("Error", "There was some problem in updating the APR Interval over the air! Please try again later.", "OK");
                    }
                    else
                        await Shell.Current.DisplayAlertAsync("Error: ", "There was some unknown error. Please contact the system admin.", "OK");
                }  
            }

            //initializeAprSettintsView();
        }        
    }
}

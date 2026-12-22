using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FalconMegaSolutions.BaseStandard.Entities;
using FalconMegaSolutions.BaseStandard.Interfaces.Mobile;
using FmtMauiBallistic.Models;
using FmtMauiBallistic.Services;
using FmtMauiBallistic.Views;

namespace FmtMauiBallistic.ViewModel
{
    public partial class FmtNotificationViewModel : BaseViewModel
    {
        public AssetModel _assetModel;
        public FmtNotificationViewModel(AssetModel assetModel)
        {
            _assetModel = assetModel;
        }

        public async void initialized()
        {
            IsBusy = true;
            try
            {
                using (IFmtNotificationSettingsController gw = new FmtNotifcationSettingsService())
                {
                    var notificationSettings = await gw.GetNotificationSettingsByAssetGuid(_assetModel.AssetGuid);
                    if (notificationSettings != null)
                    {
                        NotificationSettingsModel = notificationSettings;

                        if (NotificationSettingsModel.NotificationSettings != null && NotificationSettingsModel.NotificationSettings.Any())  
                            IsNotificationSettingsListEmpty = false;
                        else
                            IsNotificationSettingsListEmpty = true;
                    }
                    else
                    {
                        NetworkAccess accessType = Connectivity.Current.NetworkAccess;
                        if (accessType != NetworkAccess.Internet)
                        {
                            await Shell.Current.DisplayAlertAsync("Error", "Please check your internet connection.", "OK");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error Occurred: FmtNotificationViewModel.getNotificationSettingsByAssetGuid : {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public async Task DeleteFmtNotificaion(NotificationSettingModel notification)
        {
            IsBusy = true;
            try
            {
                bool result = await Shell.Current.DisplayAlertAsync("Please confirm", "Do you want to delete notification?", "Yes", "No");
                if (result)
                {
                    using (IFmtNotificationSettingsController gw = new FmtNotifcationSettingsService())
                    {
                        var status = await gw.DeleteTerminalNotificationById(_assetModel.AssetGuid, notification.NotificationSettingIndex);
                        if (status.ForwardMessageID == 1)
                        {
                            if (NotificationSettingsModel.NotificationSettings.Contains(notification))
                            {
                                await Shell.Current.DisplayAlertAsync("Operation Successful", $"{status.OperationResult}", "OK", FlowDirection.LeftToRight);
                                NotificationSettingsModel.NotificationSettings.Remove(notification);
                                //OnPropertyChanged(nameof(NotificationSettingsModel.NotificationSettings));
                                initialized();
                            }
                        }
                        else
                        {
                            await Shell.Current.DisplayAlertAsync("Operation Failed", $"{status.ErrorMessage}", "OK", FlowDirection.LeftToRight);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", $"{ex.Message}", "OK", FlowDirection.LeftToRight);
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public async Task EditFmtNotificaion(NotificationSettingModel notification)
        {
            await Shell.Current.Navigation.PushAsync(new AddNewFmtNotificationView(new AddNewFmtNotificationViewModel(notification))).ConfigureAwait(false);
        }


        [RelayCommand]
        public async Task ChangeFmtNotificaionStatus(NotificationSettingModel notification)
        {
            await Shell.Current.Navigation.PushAsync(new ChangeFmtNotificationStatusView(new ChangeFmtNotificationStatusViewModel(notification))).ConfigureAwait(false);
        }

        #region ObservableProperties
        [ObservableProperty]
        public partial AssetNotificationSettingsModel NotificationSettingsModel { get; set; } = new();

        [ObservableProperty]
        public partial bool IsNotificationSettingsListEmpty { get; set; } = false;
        #endregion
    }
}

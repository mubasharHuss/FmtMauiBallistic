using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FalconMegaSolutions.BaseStandard.Entities;
using FalconMegaSolutions.BaseStandard.Interfaces.Mobile;
using FmtMauiBallistic.Services;

namespace FmtMauiBallistic.ViewModel
{
    public partial class ChangeFmtNotificationStatusViewModel : BaseViewModel
    {
        NotificationSettingModel _notification;
        public ChangeFmtNotificationStatusViewModel(NotificationSettingModel notification)
        {
            if (notification != null)
            {
                _notification = notification;
                ActiveNotificationStatus = "Freeze";
                if (notification.IsActive)
                {
                    ActiveNotificationStatus = "Active";
                }
            }
        }

        [RelayCommand]
        public async Task ChangeNotificationButtonPresed()
        {
            IsBusy = true;
            try
            {
                IsActiveNotification = false;
                if (ActiveNotificationStatus == "Active")
                {
                    IsActiveNotification = true;
                }
                if (ChangeNotificationStatusComment.Length > 5)
                {
                    using (IFmtNotificationSettingsController gw = new FmtNotifcationSettingsService())
                    {
                        var status = await gw.ChangeFmtNotificationStatus(new ChangeNotificationStatusEntity()
                        {
                            AssetGuid = _notification.AssetGuid,
                            NotificationIndex = _notification.NotificationSettingIndex,
                            IsActive = IsActiveNotification,
                            Comment = ChangeNotificationStatusComment
                        });

                        if (status.ForwardMessageID > 0)
                        {
                            await Shell.Current.DisplayAlertAsync("Operation Successful", $"{status.OperationResult}", "OK", FlowDirection.LeftToRight);
                            await Shell.Current.Navigation.PopAsync();
                        }
                        else
                        {
                            await Shell.Current.DisplayAlertAsync("Operation Successful", $"{status.ErrorMessage}", "OK", FlowDirection.LeftToRight);
                        }
                    }
                }
                else
                {
                    await Shell.Current.DisplayAlertAsync("Error", $"Please enter comment to change the notification status.", "OK", FlowDirection.LeftToRight);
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

        [ObservableProperty]
        public partial bool IsActiveNotification { get; set; } = false;

        [ObservableProperty]
        public partial string ActiveNotificationStatus { get; set; } = "Freeze";

        [ObservableProperty]
        public partial string ChangeNotificationStatusComment { get; set; } = "";
    }
}
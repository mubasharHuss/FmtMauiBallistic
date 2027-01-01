using CommunityToolkit.Mvvm.ComponentModel;
using FalconMegaSolutions.BaseStandard.Entities;
using FmtMauiBallistic.Services;
using System.Threading;

namespace FmtMauiBallistic.ViewModel
{
    public partial class PowerAlertSettingViewModel : BaseViewModel
    {
        private readonly CancellationTokenSource _cts = new();
        private PowerAlertsSettings _backupSettings = new();

        public Guid AssetGuid { get; }

        public PowerAlertSettingViewModel(Guid ag)
        {
            AssetGuid = ag;
            LoadSettingsAsync(ag);   // Async init, no blocking
        }


        [ObservableProperty]
        public partial PowerAlertsSettings Setting { get; set; } = new();

        [ObservableProperty]
        public partial string SelectedHours { get; set; } = "3";

        [ObservableProperty]
        public partial bool ShouldShowNotApplicableMessage { get; set; }

        private async void LoadSettingsAsync(Guid ag)
        {
            IsBusy = true;

            try
            {
                using var service = new PowerAlertSettingService();

                var result = await service.GetPowerAlertSettingAsync(ag, _cts.Token);

                if (result != null)
                {
                    Setting = result;
                    _backupSettings = DeepCopy(result);

                    SelectedHours = (Setting.RepeatPowerFailureAlertInMinutes / 60).ToString();
                    ShouldShowNotApplicableMessage = !result.IsPowerAlertSettingApplicable;
                }
                else
                {
                    await Shell.Current.DisplayAlertAsync("Error", "Unable to fetch settings.", "OK");
                }
            }
            catch (TaskCanceledException) { }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Exception", ex.Message, "OK");
            }

            IsBusy = false;
        }

        public async Task UpdatePowerAlertSettingAsync()
        {
            if (IsBusy || !_backupSettings.IsPowerAlertSettingApplicable) return;
            IsBusy = true;

            try
            {
                using var service = new PowerAlertSettingService();

                // Convert UI → minutes
                Setting.RepeatPowerFailureAlertInMinutes = int.Parse(SelectedHours) * 60;

                // 1) OTA update
                var otaResult = await service.SetPowerAlertSettingOTAAsync(
                    AssetGuid,
                    Setting.EnablePowerAlerts,
                    Setting.RepeatPowerFailureAlerts,
                    Setting.RepeatPowerFailureAlertInMinutes,
                    _cts.Token);

                if (otaResult == null)
                {
                    Rollback();
                    await ShowError("OTA update failed. Try again.");
                    return;
                }

                if (otaResult.OperationResult != FalconMegaSolutions.BaseStandard.Enums.OperationResult.Successful)
                {
                    Rollback();
                    await ShowError(otaResult.Message);
                    return;
                }

                // 2) DB update
                var dbResult = await service.UpdatePowerAlertSettingsInDbAsync(
                    AssetGuid,
                    Setting.EnablePowerAlerts,
                    Setting.RepeatPowerFailureAlerts,
                    Setting.RepeatPowerFailureAlertInMinutes,
                    _cts.Token);

                if (dbResult == null || !dbResult.IsSuccessStatusCode)
                {
                    Rollback();
                    await ShowError("OTA succeeded but DB update failed.");
                    return;
                }

                await showToast("Updated Successfully!");
            }
            catch (TaskCanceledException) { }
            catch (Exception ex)
            {
                Rollback();
                await ShowError(ex.Message);
            }

            IsBusy = false;
        }


        private async Task ShowError(string msg)
        {
            await Shell.Current.DisplayAlertAsync("Error", msg, "OK");
        }

        private void Rollback()
        {
            Setting = DeepCopy(_backupSettings);
            SelectedHours = (Setting.RepeatPowerFailureAlertInMinutes / 60).ToString();
        }

        private PowerAlertsSettings DeepCopy(PowerAlertsSettings src)
        {
            return new PowerAlertsSettings
            {
                AssetGuid = src.AssetGuid,
                EnablePowerAlerts = src.EnablePowerAlerts,
                RepeatPowerFailureAlerts = src.RepeatPowerFailureAlerts,
                RepeatPowerFailureAlertInMinutes = src.RepeatPowerFailureAlertInMinutes,
                Message = src.Message,
                IsPowerAlertSettingApplicable = src.IsPowerAlertSettingApplicable,
                OperationResult = src.OperationResult
            };
        }

        // Call this from View (LoginView, PowerSettingPage) if needed
        public void CancelOperations() => _cts.Cancel();
    }
}

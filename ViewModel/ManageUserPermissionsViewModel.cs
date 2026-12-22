using CommunityToolkit.Mvvm.ComponentModel;
using FalconMegaSolutions.BaseStandard.Entities;
using FmtMauiBallistic.Services;
using FalconMegaSolutions.BaseStandard.Enums;

namespace FmtMauiBallistic.ViewModel
{
    public partial class ManageUserPermissionsViewModel : BaseViewModel
    {
        public ManageUserPermissionsViewModel(Guid ug)
        {
            GetAdditionalClaimsSetting(ug).GetAwaiter();
        }

        [ObservableProperty]
        public partial UserAdditionalClaimsSetting Setting { get; set; } = new();

        public UserAdditionalClaimsSetting tempSetting = new();

        public async Task GetAdditionalClaimsSetting(Guid ug)
        {
            IsBusy = true;
            try
            {
                using(UserManagerService service = new UserManagerService())
                {
                    var response = await service.GetInternalUserAdditionalClaims(ug);
                    if (response != null)
                    {
                        tempSetting = Setting = response;
                    }
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", $"{ex.Message}", "OK");
            }
            IsBusy = false;
        }

        public async Task UpdateAdditionalClaimsSetting()
        {
            IsBusy = true;
            try
            {
                using (UserManagerService service = new UserManagerService())
                {
                    var response = await service.UpdateInternalUserAdditionalClaims(Setting);
                    if (response != null)
                    {
                        if(response.OperationResult != OperationResult.Successful)
                        {
                            Setting = tempSetting;
                            await Shell.Current.DisplayAlertAsync("Operation Failed! ", response.Message, "OK", FlowDirection.LeftToRight);
                        }
                        else
                        {
                            await showToast("Updated Successfully!");
                            await Shell.Current.Navigation.PopAsync();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", $"{ex.Message}", "OK");
            }
            IsBusy = false;
        }
    }
}

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FalconMegaSolutions.BaseStandard.Entities;
using FalconMegaSolutions.BaseStandard.Enums;
using FmtMauiBallistic.Services;

namespace FmtMauiBallistic.ViewModel
{
    public partial class ChangePasswordViewModel : BaseViewModel
    {
        public ChangePasswordViewModel(Guid ug)
        {
            GetUserCredentialDetail(ug).GetAwaiter();
            if (App.LoggedInUser.LoggedInUserRoles.Where(r => r == FmtUserRole.FMTSupport || r == FmtUserRole.FMTSuperUser || r == FmtUserRole.FmtDeveloper).Any())
                ShouldAskForCurrentPassword = false;
            else
                ShouldAskForCurrentPassword = true;

        }

        [ObservableProperty]
        public partial UserPaswordManagementDetail PasswordDetail { get; set; } = new();

        [ObservableProperty]
        public partial bool ShouldAskForCurrentPassword { get; set; }

        [ObservableProperty]
        public partial bool HideNewEntryAsPassword { get; set; } = true;

        [ObservableProperty]
        public partial bool HideConfirmNewEntryAsPassword { get; set; } = true;

        [ObservableProperty]
        public partial bool HideCurrentAsPassword { get; set; } = true;

        [ObservableProperty]
        public partial string CurrentHideIcon { get; set; } = "eye";

        [ObservableProperty]
        public partial string NewHideIcon { get; set; } = "eye";

        [ObservableProperty]
        public partial string ConfirmNewHideIcon { get; set; } = "eye";

        [ObservableProperty]
        public partial string PasswordStrengthCaption { get; set; } = "Bad";

        public int passwordStreangthCount = 0;

        public async Task GetUserCredentialDetail(Guid ug)
        {
            using(UserManagerService service = new UserManagerService())
            {
                var detail = await service.GetUserPasswordDetail(ug);

                if(detail != null)
                    PasswordDetail = detail;
            }
        }

        public async Task UpdateUserPassword()
        {
            IsBusy = true;
            using(UserManagerService service = new UserManagerService())
            {
                if (string.IsNullOrEmpty(PasswordDetail.NewPassword))
                {
                    await Shell.Current.DisplayAlertAsync("Field Required! ", "Please Enter Input in 'New Password' Field.", "OK", FlowDirection.LeftToRight);
                }
                else if (string.IsNullOrEmpty(PasswordDetail.ConfirmNewPassword))
                {
                    await Shell.Current.DisplayAlertAsync("Field Required! ", "Please Enter Input in 'Confirm New Password' Field.", "OK", FlowDirection.LeftToRight);
                }
                else if (PasswordDetail.ConfirmNewPassword != PasswordDetail.NewPassword)
                {
                    await Shell.Current.DisplayAlertAsync("Found Mismatch! ", "'New Password' and 'Confirm New Password' do NOT match.", "OK", FlowDirection.LeftToRight);
                }
                else
                {
                    var response = await service.UpdateUserPasswordDetail(PasswordDetail.UserGuid, PasswordDetail.CurrentPassword, PasswordDetail.NewPassword);

                    if (response == null)
                    {
                        await Shell.Current.DisplayAlertAsync("Could NOT Change Password! ", "There was an exceoptional error! Please try again later or contact system admin.", "OK", FlowDirection.LeftToRight);
                    }
                    else
                    {
                        if (response.OperationResult == OperationResult.Successful)
                        {
                            await showToast(response.Message);
                            await Shell.Current.Navigation.PopAsync();
                        }
                        else
                        {
                            await Shell.Current.DisplayAlertAsync("Operation Failed! ", response.Message, "OK", FlowDirection.LeftToRight);
                        }
                    }
                }
            }
            IsBusy = false;
        }


        [RelayCommand]
        void ShowCurrentPasswordTapped()
        {
            if (HideCurrentAsPassword)
            {
                HideCurrentAsPassword = false;
                CurrentHideIcon = "eye-slash";
            }
            else
            {
                HideCurrentAsPassword = true;
                CurrentHideIcon = "eye";
            }
        }

        [RelayCommand]
        void ShowNewPasswordTapped()
        {
            if (HideNewEntryAsPassword)
            {
                HideNewEntryAsPassword = false;
                NewHideIcon = "eye-slash";
            }
            else
            {
                HideNewEntryAsPassword = true;
                NewHideIcon = "eye";
            }
        }

        [RelayCommand]
        void ShowConfirmPasswordTapped()
        {
            if (HideConfirmNewEntryAsPassword)
            {
                HideConfirmNewEntryAsPassword = false;
                ConfirmNewHideIcon = "eye-slash";
            }
            else
            {
                HideConfirmNewEntryAsPassword = true;
                ConfirmNewHideIcon = "eye";
            }
        }
    }
}

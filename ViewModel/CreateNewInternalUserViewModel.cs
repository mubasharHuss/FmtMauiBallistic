using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FalconMegaSolutions.BaseStandard.Entities;
using FalconMegaSolutions.BaseStandard.Entity;
using FmtMauiBallistic.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FmtMauiBallistic.ViewModel
{
    public partial class CreateNewInternalUserViewModel : BaseViewModel
    {
        public CreateNewInternalUserViewModel()
        {
            GetUserAccountTypes().GetAwaiter();
        }

        [ObservableProperty]
        public partial FmtUserAccountDetail AccountDetail { get; set; } = new FmtUserAccountDetail();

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

        [ObservableProperty]
        public partial List<KeyValuePair<string, string>> AccountTypes { get; set; } = new();

        [ObservableProperty]
        public partial KeyValuePair<string, string> SelectedAccountType { get; set; }

        [ObservableProperty]
        public partial string Prefix { get; set; } = "Mr";

        public async Task GetUserAccountTypes()
        {
            try
            {
                using(UserManagerService service = new UserManagerService())
                {
                    var response = await service.GetAccountTypesOptionsForInternalUser();

                    if (response != null)
                    {
                        AccountTypes = response;
                        SelectedAccountType = AccountTypes.FirstOrDefault();
                        AccountDetail.Prefix = "Mr";
                    }
                }
            }
            catch(Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", $"{ex.Message}", "OK");
            }
        }
        public async Task CreateNewInternalUser()
        {
            IsBusy = true;
            try
            {
                using (UserManagerService service = new UserManagerService())
                {
                    AccountDetail.Prefix = Prefix;
                    var response = await service.CreateNewInrenalUser(AccountDetail);
                    if(response == null)
                    {
                        await Shell.Current.DisplayAlertAsync("Operation Failed! ", "Please try again OR Contact System admin.", "OK", FlowDirection.LeftToRight);
                    }
                    else
                    {
                        if(response.OperationResult != FalconMegaSolutions.BaseStandard.Enums.OperationResult.Successful)
                            await Shell.Current.DisplayAlertAsync("Error! ", response.Message, "OK", FlowDirection.LeftToRight);
                        
                        else
                        {
                            Preferences.Set("ShoudlRefreshInternalUsersList", true);
                            await showToast(response.Message);
                            await Shell.Current.Navigation.PopAsync();
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Exceptional Error: ", ex.Message, "OK", FlowDirection.LeftToRight);
            }
            IsBusy = false;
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

using CommunityToolkit.Mvvm.ComponentModel;
using FalconMegaSolutions.BaseStandard.Entities;
using FalconMegaSolutions.BaseStandard.Entity;
using FmtMauiBallistic.Services;
using FmtMauiBallistic.Models;

namespace FmtMauiBallistic.ViewModel
{
    public partial class EditAccountDetailsViewModel : BaseViewModel
    {
        public Guid userGuid = Guid.Empty;
        public bool isInternalUser = false;

        public EditAccountDetailsViewModel(CustomerDetail cd)
        {
            Prefix = cd.Prefix;
            FirstName = cd.FirstName;
            LastName = cd.LastName;
            EmailAddress = cd.Email;
            ShouldSendLoginEmail = cd.ShouldSendLoginConfirmationEmail;
            userGuid = cd.UserGuid;
            LoginID = cd.LoginID;
            UserTypeDetail = cd.UserTypeDetail;
        }

        public EditAccountDetailsViewModel(FmtUserAccountDetailModel ad)
        {
            Prefix = ad.Prefix;
            FirstName = ad.FirstName;
            LastName = ad.LastName;
            EmailAddress = ad.EmailAddress;
            ShouldSendLoginEmail = ad.ShouldSendLoginConfirmationEmail;
            userGuid = ad.UserID;
            LoginID = ad.UserName;

            foreach(var t in ad.UserRoles)
            {
                UserTypeDetail += $"{t}, ";
            }
            isInternalUser = true;
        }

        [ObservableProperty]
        public partial string Prefix { get; set; } = "";

        [ObservableProperty]
        public partial string FirstName { get; set; } = "";

        [ObservableProperty]
        public partial string LastName { get; set; } = "";

        [ObservableProperty]
        public partial string EmailAddress { get; set; } = "";

        [ObservableProperty]
        public partial string UserTypeDetail { get; set; } = "";

        [ObservableProperty]
        public partial string LoginID { get; set; } = "";

        [ObservableProperty]
        public partial bool ShouldSendLoginEmail { get; set; } = false;


        public async Task UpdateBillingProfile()
        {
            using (UserManagerService service = new UserManagerService())
            {
                IsBusy = true;
                var isUpdated = await service.UpdateBillableCompanyProfile(userGuid, Prefix, FirstName, LastName, ShouldSendLoginEmail);

                IsBusy = false;
                if (isUpdated)
                {
                    Preferences.Set("ShoudlRefreshInternalUsersList", true);
                    await showToast("Updated Successfully!");
                    
                    await Shell.Current.Navigation.PopAsync();
                }  

                else
                    await Shell.Current.DisplayAlertAsync("Operation Failed! ", "Could NOT update Account Detail. Try Again Later OR contact system admin.", "OK", FlowDirection.LeftToRight);
            }
        }
    }
}

using FalconMegaSolutions.BaseStandard.Entities;
using FalconMegaSolutions.BaseStandard.Entity;
using FalconMegaSolutions.BaseStandard.Enums;
using FalconMegaSolutions.BaseStandard.Interfaces.Mobile;

namespace FmtMauiBallistic.Services
{
    public class UserManagerService : IUserController
    {
        string urlInitials = $"{FmtApiUrls.BaseUrl}/api/mobile/v2/usermobappv2";
        public async Task<List<FmtBillingUserProfileBase>?> GetBillableUsers(int userType)
        {
            List<FmtBillingUserProfileBase> listToReturn = new List<FmtBillingUserProfileBase>();

            using (IinternetApiCallService gw = new InternetApiCallService())
            {
                string url = $"{urlInitials}/getbillableusers/{userType}/";
                listToReturn = await gw.GetDataFromInternetApiOrCasheAsync<List<FmtBillingUserProfileBase>>(url).ConfigureAwait(false);
            }
            return listToReturn;
        }

        public async Task<CustomerDetail?> GetBillableUserDetail(Guid userGuid)
        {
            CustomerDetail customer = new CustomerDetail();
            try
            {
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    string url = $"{urlInitials}/getbillableuserdetail/{userGuid}";
                    customer = await gw.GetDataFromInternetApiAsync<CustomerDetail>(url);
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK", FlowDirection.LeftToRight);
            }
            return customer;
        }

        internal Task<CustomerDetail?> GetLoginProfileAsync(string token) =>
            InternetApiCallService.BackgroundGetAsync<CustomerDetail>(
                $"{urlInitials}/getbillablecompanyprofile/", token, CancellationToken.None);

        internal Task<List<FmtUserRole>?> GetLoginRolesAsync(string token) =>
            InternetApiCallService.BackgroundGetAsync<List<FmtUserRole>>(
                $"{urlInitials}/getloggedinuserroles/", token, CancellationToken.None);

        public async Task<CustomerDetail?> GetBillableCompanyProfile()
        {
            CustomerDetail customer = new CustomerDetail();
            try
            {
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    string url = $"{urlInitials}/getbillablecompanyprofile/";
                    customer = await gw.GetDataFromInternetApiAsync<CustomerDetail>(url);
                }

            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK", FlowDirection.LeftToRight);
            }
            return customer;
        }

        public async Task<List<FmtUserRole>?> GetLoggedInUserRoles()
        {
            var UserInRoles = new List<FmtUserRole>();
            try
            {
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    string url = $"{urlInitials}/getloggedinuserroles/";
                    UserInRoles = await gw.GetDataFromInternetApiAsync<List<FmtUserRole>>(url);
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK", FlowDirection.LeftToRight);
            }
            return UserInRoles;
        }

        public async Task<FmtInternalUsersDetail?> GetInternalUsers(Guid ug)
        {
            var internalUsersDetail = new FmtInternalUsersDetail();
            try
            {
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    string url = $"{urlInitials}/getinternalusers/{ug}";
                    internalUsersDetail = await gw.GetDataFromInternetApiAsync<FmtInternalUsersDetail>(url);
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK", FlowDirection.LeftToRight);
            }
            return internalUsersDetail;
        }

        public async Task<UserAdditionalClaimsSetting?> GetInternalUserAdditionalClaims(Guid ug)
        {
            UserAdditionalClaimsSetting setting = new UserAdditionalClaimsSetting();
            try
            {
                using (IinternetApiCallService s = new InternetApiCallService())
                {
                    string url = $"{urlInitials}/getuserpermissions/{ug}";
                    setting = await s.GetDataFromInternetApiAsync<UserAdditionalClaimsSetting>(url);
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK", FlowDirection.LeftToRight);
            }

            return setting;
        }

        public async Task<UserAdditionalClaimsSetting?> UpdateInternalUserAdditionalClaims(UserAdditionalClaimsSetting setting)
        {
            try
            {
                using (IinternetApiCallService s = new InternetApiCallService())
                {
                    string url = $"{urlInitials}/updateuserpermissions/";
                    setting = await s.UpdateDataFromInternetApiAsync<UserAdditionalClaimsSetting>(url,setting);
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK", FlowDirection.LeftToRight);
            }

            return setting;
        }

        public async Task<FmtUserAccountDetail?> CreateNewInrenalUser(FmtUserAccountDetail detail)
        {
            try
            {
                using (IinternetApiCallService s = new InternetApiCallService())
                {
                    string url = $"{urlInitials}/createnewinternaluser/";
                    detail = await s.UpdateDataFromInternetApiAsync<FmtUserAccountDetail>(url, detail);
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK", FlowDirection.LeftToRight);
            }

            return detail;
        }

        public async Task<BillingProfile?> GetUserBillingProfile(Guid userGuid)
        {
            BillingProfile profile = new BillingProfile();
            try
            {
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    string url = $"{urlInitials}/getuserbillingprofile/{userGuid}";
                    profile = await gw.GetDataFromInternetApiAsync<BillingProfile>(url);
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK", FlowDirection.LeftToRight);
            }
            return profile;

        }

        public async Task<bool?> DeleteInternlUserAccount(Guid ug)
        {
            try
            {
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    string url = $"{urlInitials}/deleteinternaluseraccount/{ug}";
                    var response = await gw.PostDataFromInternetApiAsync<bool>(url);

                    return response;
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK", FlowDirection.LeftToRight);
            }

            return false;
        } 

        public async Task<bool> SendLoggedInConfirmationEmail(string userName, string plateform, string fmtAppVersion)
        {
            bool toReturn = false;

            try
            {
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    string url = $"{urlInitials}/sendloggedinconfirmationemail/{userName}/{plateform}/{fmtAppVersion}/";
                    toReturn = await gw.GetDataFromInternetApiAsync<bool>(url);
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK", FlowDirection.LeftToRight);
            }
            return toReturn;
        }

        public async Task<bool> UpdateBillableCompanyProfile(Guid userGuid, string prefix, string firstName, string lastName, bool shouldSendLoginConfirmationEmail)
        {
            bool isUpdated = false;

            var serviceDetail = new NauticalChartServiceDetail();

            var currentDetail = new
            {
                UserGuid = userGuid,
                Prefix = prefix,
                FirstName = firstName,
                LastName = lastName,
                ShouldSendLoginConfirmationEmail = shouldSendLoginConfirmationEmail
            };

            try
            {
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    string url = $"{urlInitials}/updatebillablecompanyprofile";
                    isUpdated = await gw.UpdateDataFromInternetApiAsync<bool>(url, currentDetail).ConfigureAwait(false);
                }

            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK", FlowDirection.LeftToRight);
            }

            return isUpdated;
        }

        public async Task<UserPaswordManagementDetail?> GetUserPasswordDetail (Guid userGuid)
        {
            UserPaswordManagementDetail detail = new UserPaswordManagementDetail();
            try
            {
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    string url = $"{urlInitials}/getUserPasswordDetail/{userGuid}";
                    detail = await gw.GetDataFromInternetApiAsync<UserPaswordManagementDetail>(url);
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK", FlowDirection.LeftToRight);
            }

            return detail;
        }

        public async Task<UserPaswordManagementDetail?> UpdateUserPasswordDetail(Guid userGuid,string currentPassword, string newPassword)
        {

            var currentDetail = new
            {
                UserGuid = userGuid,
                CurrentPassword = currentPassword,
                NewPassword = newPassword
            };

            UserPaswordManagementDetail response = new UserPaswordManagementDetail();
            
            try
            {
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    string url = $"{urlInitials}/updateUserPasswordDetail";
                    response = await gw.UpdateDataFromInternetApiAsync<UserPaswordManagementDetail>(url,currentDetail);
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK", FlowDirection.LeftToRight);
            }

            return response;
        }  

        public async Task<List<KeyValuePair<int,string>>?> GetAccountTypesOptionsForUser()
        {
            List<KeyValuePair<int, string>> toReturen = new List<KeyValuePair<int, string>>();
            try
            {
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    string url = $"{urlInitials}/getaccounttypesoptionsforuser/";
                    toReturen = await gw.GetDataFromInternetApiAsync<List<KeyValuePair<int, string>>>(url);
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK", FlowDirection.LeftToRight);
            }
            return toReturen;
        }
        public async Task<List<KeyValuePair<string,string>>?> GetAccountTypesOptionsForInternalUser()
        {
            List<KeyValuePair<string, string>> toReturen = new List<KeyValuePair<string, string>>();
            try
            {
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    string url = $"{urlInitials}/getaccounttypesoptionsforinternaluser/";
                    toReturen = await gw.GetDataFromInternetApiAsync<List<KeyValuePair<string, string>>>(url);
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK", FlowDirection.LeftToRight);
            }
            return toReturen;
        }

        private bool disposedValue;
        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    // TODO: dispose managed state (managed objects)
                }

                // TODO: free unmanaged resources (unmanaged objects) and override finalizer
                // TODO: set large fields to null
                disposedValue = true;
            }
        }

        // // TODO: override finalizer only if 'Dispose(bool disposing)' has code to free unmanaged resources
        // ~UserSettingsGateway()
        // {
        //     // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
        //     Dispose(disposing: false);
        // }
        public void Dispose()
        {
            // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }
}

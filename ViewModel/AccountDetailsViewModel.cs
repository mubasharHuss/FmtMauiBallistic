using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FalconMegaSolutions.BaseStandard.Entities;
using FalconMegaSolutions.BaseStandard.Entity;
using FalconMegaSolutions.BaseStandard.Enums;
using FalconMegaSolutions.BaseStandard.Interfaces.Mobile;
using FmtMauiBallistic.Models;
using FmtMauiBallistic.Services;
using FmtMauiBallistic.Views;
using System.Collections.ObjectModel;

namespace FmtMauiBallistic.ViewModel
{
    public partial class AccountDetailsViewModel : BaseViewModel
    {
        public bool shoudlRefresh = false;
        private bool _isInitialized;

        public AccountDetailsViewModel()
        {
        }

        [ObservableProperty]
        public partial StandardHeaderCardModel Header { get; set; }

        [ObservableProperty]
        public partial CustomerDetail CompanyProfile { get; set; } = new CustomerDetail();

        [ObservableProperty]
        public partial string CreatedByOnStr { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string UpdatedByOnStr { get; set; } = string.Empty;

        [ObservableProperty]
        public partial ObservableCollection<FmtUserAccountDetailModel> InternalUsersCollection { get; set; } = new();

        [ObservableProperty]
        public partial bool ShouldShowRunning { get; set; } = false;

        public async Task InitializeAsync()
        {
            if (_isInitialized)
                return;

            _isInitialized = true;
            await GetCompanyProfile();
        }

        private void LoadInternalUsers(List<FmtUserAccountDetail> users)
        {
            InternalUsersCollection.Clear();

            var list = users.Select(item => new FmtUserAccountDetailModel
            {
                UserID = item.UserID,
                UserName = item.UserName,
                FullNameString = $"{item.FirstName} {item.LastName}",
                EmailAddress = item.EmailAddress,
                IsLocked = item.IsLocked,
                IsNeededToBeManagedByOtherUsers = item.IsNeededToBeManagedByOtherUsers,
                FirstName = item.FirstName,
                LastName = item.LastName,
                UserRolesEntityList = item.UserRolesEntityList,
                CanManageInternalUsers = item.CanManageInternalUsers,
                CreatedBy = item.CreatedBy,
                CreatedOn = item.CreatedOn,
                ModifiedOn = item.ModifiedOn,
                ModifiedBy = item.ModifiedBy,
                LockedOn = item.LockedOn,
                IsDeleted = item.IsDeleted,
                LastLoginDateTime = item.LastLoginDateTime,
                OperationResult = item.OperationResult,
                UserRoles = item.UserRoles,
                ParrentAccountID = item.ParrentAccountID,
                Password = item.Password,
                Prefix = item.Prefix,
                ShouldSendLoginConfirmationEmail = item.ShouldSendLoginConfirmationEmail,
                UserGuidStr = item.UserGuidStr
            }).ToList();

            foreach (var user in list)
                InternalUsersCollection.Add(user);
        }

        public async Task GetCompanyProfile()
        {
            IsBusy = true;

            try
            {
                using (IUserController gw = new UserManagerService())
                {
                    var billingUser = await gw.GetBillableCompanyProfile();

                    if (billingUser == null) return;

                    CompanyProfile = billingUser;

                    CreatedByOnStr = $"Created by {CompanyProfile.CreatedBy} On {CompanyProfile.CreatedOnFormatted}";
                    UpdatedByOnStr = $"Updated by {CompanyProfile.ModifiedBy} On {CompanyProfile.ModifiedOnFormatted}";

                    Header = new StandardHeaderCardModel
                    {
                        Heading = CompanyProfile.Prefix + ". " + CompanyProfile.FirstName + " " + CompanyProfile.LastName,
                        PrimaryLabel = CompanyProfile.LoginID,
                        SecondaryLabel = CompanyProfile.UserTypeDetail,
                        IconGlyph = Application.Current?.Resources["IconUser"]?.ToString() ?? string.Empty
                    };

                    var internalUsers = await gw.GetInternalUsers(CompanyProfile.UserGuid);

                    if (internalUsers?.OperationResult == OperationResult.Successful)
                    {
                        LoadInternalUsers(internalUsers.FmtUserAccounts);
                    }
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        public async Task RefreshInternalUserList()
        {
            IsBusy = true;

            try
            {
                using (IUserController gw = new UserManagerService())
                {
                    var internalUsers = await gw.GetInternalUsers(CompanyProfile.UserGuid);

                    if (internalUsers?.OperationResult == OperationResult.Successful)
                    {
                        LoadInternalUsers(internalUsers.FmtUserAccounts);
                    }
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public async Task EditAccountDetail()
        {
            shoudlRefresh = true;
            await Shell.Current.Navigation.PushAsync(new EditAccountDetailsView(new EditAccountDetailsViewModel(CompanyProfile)));
        }


        public async Task DeleteInternalUser(Guid ug)
        {
            IsBusy = true;

            try
            {
                using (UserManagerService gw = new UserManagerService())
                {
                    bool? isDeleted = await gw.DeleteInternlUserAccount(ug);

                    if (isDeleted == true)
                    {
                        await showToast("Account Deleted");

                        var userToRemove = InternalUsersCollection
                            .FirstOrDefault(x => x.UserID == ug);

                        if (userToRemove != null)
                            InternalUsersCollection.Remove(userToRemove);
                    }
                    else
                    {
                        await Shell.Current.DisplayAlertAsync("Error",
                            "Operation Failed. Try again later OR contact system admin.", "OK");
                    }
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}

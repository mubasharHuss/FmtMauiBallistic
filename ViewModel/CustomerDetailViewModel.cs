using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FalconMegaSolutions.BaseStandard.Entity;
using FalconMegaSolutions.BaseStandard.Enums;
using FalconMegaSolutions.BaseStandard.Interfaces.Mobile;
using FmtMauiBallistic.Services;
using FmtMauiBallistic.Views;
using FmtMauiBallistic.Models;

namespace FmtMauiBallistic.ViewModel
{
    public partial class CustomerDetailViewModel : BaseViewModel
    {
        public Guid thisCustomerUserGuid;


        public CustomerDetailViewModel(Guid loggedInUserGuid)
        {
            thisCustomerUserGuid = loggedInUserGuid;
        }

        [ObservableProperty]
        public partial StandardHeaderCardModel Header { get; set; } = new();

        [ObservableProperty]
        public partial bool ShouldDistributorSeeThisCustomerBillingProfile { get; set; }

        [ObservableProperty]
        public partial CustomerDetail SelectedCustomer { get; set; } = new CustomerDetail();

        [ObservableProperty]
        public partial BillingProfile UserProfile { get; set; } = new BillingProfile();

        [ObservableProperty]
        public partial bool ShowAccountManager { get; set; }

        [ObservableProperty]
        public partial string CreatedByOnStr { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string IsSoftwareAsServiceEnabled { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string ShouldApiKeyTabShowToCustomer { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string UserProfileCreatedByOnStr { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string UserProfileModifiedByOnStr { get; set; } = string.Empty;
        [ObservableProperty]
        public partial bool IsIndicatorBusy { get; set; } = false;

        public async void GetCustomerLoginDetail(Guid customerGuid)
        {
            try
            {
                using (IUserController gw = new UserManagerService())
                {
                    SelectedCustomer = await gw.GetBillableUserDetail(customerGuid);
                    CreatedByOnStr = "Created by: " + SelectedCustomer.CreatedBy + " On " + SelectedCustomer.CreatedOnFormatted;

                    if (SelectedCustomer.UserTypeDetail == FmtUserRole.Customer.ToString() || SelectedCustomer.UserTypeDetail == FmtUserRole.Reseller.ToString())
                    {
                        ShowAccountManager = true;
                    }
                    else
                    {
                        ShowAccountManager = false;
                    }                    
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK", FlowDirection.LeftToRight);
            }
        }

        public async void GetBillingProfileDetail(Guid customerGuid)
        {
            try
            {
                using (IUserController gw = new UserManagerService())
                {
                    var bilingUserProfile = await gw.GetUserBillingProfile(customerGuid);
                    if (bilingUserProfile != null)
                    {
                        if(bilingUserProfile.BillingAccountTypeIndex == (short)FmtBillingUserAccountType.Reseller && (App.LoggedInUser.LoggedInUserRoles != null && App.LoggedInUser.LoggedInUserRoles.Where(r => r == FmtUserRole.Distributor || r == FmtUserRole.DistributorAssistant || r == FmtUserRole.DistributorTechnical).Any()))
                        {
                            ShouldDistributorSeeThisCustomerBillingProfile = false;
                        }
                        else
                        {
                            ShouldDistributorSeeThisCustomerBillingProfile = true;
                        }

                        UserProfile = bilingUserProfile;
                        UserProfile.CreatedOnFormated = UserProfile.CreatedOn.ToString("dd-MMM-yy HH:mm");
                        UserProfile.ModifiedOnFormated = UserProfile.ModifiedOn.ToString("dd-MMM-yy HH:mm");
                        UserProfileCreatedByOnStr = "Created by: " + UserProfile.CreatedBy + " On " + UserProfile.CreatedOnFormated;
                        UserProfileModifiedByOnStr = "Created by: " + UserProfile.ModifiedBy + " On " + UserProfile.ModifiedOn;

                        if (UserProfile.CanProvideTrackingAsService)
                        {
                            IsSoftwareAsServiceEnabled = "Yes";
                        }
                        else
                        {
                            IsSoftwareAsServiceEnabled = "No";
                        }

                        if (UserProfile.AllowTrackingApiKeyManagementToCustomer.HasValue)
                        {
                            if (UserProfile.AllowTrackingApiKeyManagementToCustomer.Value == true)
                            {
                                ShouldApiKeyTabShowToCustomer = "Yes";
                            }
                            else
                            {
                                ShouldApiKeyTabShowToCustomer = "No";
                            }
                        }

                        Header = new StandardHeaderCardModel
                        {
                            Heading = UserProfile.CompanyName,
                            PrimaryLabel = UserProfile.BillingAccountTypeDisplayName,
                            SecondaryLabel = UserProfile.AccountStatus,
                            IconGlyph = Application.Current?.Resources["IconUser"]?.ToString() ?? string.Empty
                        };

                    }
                    else
                    {
                        await Shell.Current.DisplayAlertAsync("Error", "Selected User not found!", "OK");
                    }
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK", FlowDirection.LeftToRight);
            }
        }

        [RelayCommand]
        public async Task BtnSummaryClicked()
        {

            BillingSummaryViewModel vm = new BillingSummaryViewModel(thisCustomerUserGuid);
            await Shell.Current.Navigation.PushAsync(new BillingSummaryView(vm));
        }
    }


}

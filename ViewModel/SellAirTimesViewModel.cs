using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FalconMegaSolutions.BaseStandard.Entity;
using FalconMegaSolutions.BaseStandard.Interfaces.Mobile;
using FmtMauiBallistic.Models;
using FmtMauiBallistic.Services;
using FmtMauiBallistic.Validations;

namespace FmtMauiBallistic.ViewModel
{
    public partial class SellAirTimesViewModel : BaseViewModel
    {
        public readonly Guid _selectedUserGuid;

        [ObservableProperty]
        public partial StandardHeaderCardModel Header { get; set; } = new();

        [ObservableProperty]
        public partial BillingProfile SelectedCustomer { get; set; } = new BillingProfile();

        [ObservableProperty]
        public partial string CurrentFmtBlanceOfSelectedUser { get; set; }

        [ObservableProperty]
        public partial ValidatableObject<string> NumberOfFmtUnitsToAdd { get; set; } = new();
        public SellAirTimesViewModel(Guid selectedUserGuid)
        {
            _selectedUserGuid = selectedUserGuid;
            addValidations();
        }

        public async void GetCustomerLoginDetailsAsync(Guid customerGuid)
        {
            try
            {
                using (IUserController gw = new UserManagerService())
                {
                    SelectedCustomer = await gw.GetUserBillingProfile(customerGuid);
                    
                }
                using (IBillingController gwa = new BillingService())
                {
                    var currentBalance = await gwa.GetBillalbeUserCurrentFmtUnitsBalance(customerGuid);
                    CurrentFmtBlanceOfSelectedUser = $"{(int)currentBalance} Units";
                }

                if (SelectedCustomer != null)
                {
                    Header = new StandardHeaderCardModel
                    {
                        Heading = CurrentFmtBlanceOfSelectedUser,
                        HeadingSuffix = " Current Balance",
                        PrimaryLabel = SelectedCustomer.CompanyName,
                        PrimaryLabelSuffix = " -- " + SelectedCustomer.Login,
                        SecondaryLabel = SelectedCustomer.BillingAccountTypeDisplayName,
                        IconGlyph = Application.Current?.Resources["IconUser"]?.ToString() ?? string.Empty
                    }; 
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK", FlowDirection.LeftToRight);
            }
        }

        void addValidations()
        {
            NumberOfFmtUnitsToAdd.Validations.Add(new IsNotNullOrEmptyRule<string>() { ValidationMessage = "Please enter valid units." });
        }

        [RelayCommand]
        async Task AddFmtUnitsAsync()
        {
            try
            {
                IsBusy = true;
                ValidateNumberOFUnits();
                if (!isNumberOfUnitsValid)
                {
                    IsBusy = false;
                    return;
                }
                var numberOfUnits = NumberOfFmtUnitsToAdd.Value;
                if (numberOfUnits != null)
                {
                    var units = int.Parse(numberOfUnits);
                    using (IBillingController gwa = new BillingService())
                    {
                        var status = await gwa.SellFmtAirTimeUnits(_selectedUserGuid, units);
                        if (status.ForwardMessageID == 1)
                        {
                            await Shell.Current.DisplayAlertAsync("Operation Successful", $"{status.OperationResult}", "OK", FlowDirection.LeftToRight);
                            await Shell.Current.Navigation.PopAsync();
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
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK", FlowDirection.LeftToRight);
            }
            finally
            {
                IsBusy = false;
            }
        }

        private bool isNumberOfUnitsValid { get; set; }

        [RelayCommand]
        void ValidateNumberOFUnits()
        {
            isNumberOfUnitsValid = NumberOfFmtUnitsToAdd.Validate();
        }
    }
}

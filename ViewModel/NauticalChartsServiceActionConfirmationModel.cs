using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FalconMegaSolutions.BaseStandard.Entities;
using FalconMegaSolutions.BaseStandard.Enums;
using FmtMauiBallistic.Services;
using FmtMauiBallistic.Views;

namespace FmtMauiBallistic.ViewModel
{
    public partial class NauticalChartsServiceActionConfirmationModel : BaseViewModel
    {
        public bool isThisConfirmationForBillingProfile { get; set; }
        public double requiredBalanceForService {  get; set; }
        public NauticalChartServiceDetail _servicedetail { get; set; }

        public string _updatedRecipientStr { get; set; }

        public NauticalChartsServiceActionConfirmationModel(NauticalChartServiceDetail detail, string updatedRecipientStr)
        {
            _servicedetail = detail;
            _updatedRecipientStr = updatedRecipientStr;
            ServiceExpiresOn = DateTime.UtcNow.AddMonths(_servicedetail.NumberOfMonthsForService).ToString("dd-MMM-yyyy");
            setPropertiesForUI();
        }

        #region Observable Properties
        [ObservableProperty]
        public partial double CurrentBalance { get; set; }
        [ObservableProperty]
        public partial double RequiredBalance { get; set; }
        [ObservableProperty]
        public partial double FinalBalance { get; set; }
        [ObservableProperty]
        public partial string ServiceExpiresOn { get; set; } 
        [ObservableProperty]
        public partial string DemoConfirmationMessage { get; set; } = string.Empty;
        [ObservableProperty]
        public partial string LowBalanceMessage { get; set; } = string.Empty;
        [ObservableProperty]
        public partial bool ShowDemoServiceLayout { get; set; } = false;
        [ObservableProperty]
        public partial bool ShowEnableAddOnServiceLayout { get; set; } = false;
        [ObservableProperty]
        public partial bool ShowDisableServiceLayout { get; set; } = false;
        [ObservableProperty]
        public partial bool ShowLowBalanceLayout { get; set; } = false;
        [ObservableProperty]
        public partial bool CanSellUnits { get; set; } = false;
        [ObservableProperty]
        public partial bool CanNotSellUnits { get; set; } = true;

        [ObservableProperty]
        public partial bool IsAddService { get; set; } = false;
        [ObservableProperty]
        public partial bool IsUpdateService { get; set; } = false;
        [ObservableProperty]
        public partial Color FinalBalanceColor { get; set; }
        #endregion

        public void setPropertiesForUI()
        {
            CurrentBalance = _servicedetail.CurrentUnitsBalance != null ? Math.Round((double)_servicedetail.CurrentUnitsBalance.Value, 2) : 0;
            var oneAssetPerMonthUnits = _servicedetail.ServiceUnitCharges != null ? Math.Round((double)_servicedetail.ServiceUnitCharges.Value, 2) : 0;

            RequiredBalance = oneAssetPerMonthUnits * _servicedetail.NumberOfMonthsForService * _servicedetail.ActiveTrackingAssetListCount;

            FinalBalance = CurrentBalance - RequiredBalance;

            FinalBalanceColor = (Color)Application.Current.Resources["GoodHighlightTextColor"];
            if (FinalBalance < 0)
            {
                FinalBalanceColor = (Color)Application.Current.Resources["BadHighlightTextColor"];
            }

            if (_servicedetail.ServiceStatus == FmtServiceStatus.Enabled.ToString() || _servicedetail.ServiceStatus == FmtServiceStatus.Updated.ToString())
            {
                if (CurrentBalance < RequiredBalance)
                {
                    ShowLowBalanceLayout = true;
                    LowBalanceMessage = $"Current Balance: {CurrentBalance} FMT Units, is NOT enough for this operation. Total balance required is {RequiredBalance} FMT Units. Please add {RequiredBalance - CurrentBalance} more units.";

                    var roles = App.LoggedInUser.LoggedInUserRoles;

                    if (!roles.Any(r => r is FmtUserRole.Customer or FmtUserRole.CustomerAssistant))
                    {
                        CanNotSellUnits = false;
                        CanSellUnits = true;
                    }
                        
                }
                else
                {
                    if (_servicedetail.ServiceStatus == FmtServiceStatus.Enabled.ToString())
                        IsAddService = true;
                    
                    else
                        IsUpdateService = true;
                    
                    ShowEnableAddOnServiceLayout = true;
                } 
            }
            else if (_servicedetail.ServiceStatus == FmtServiceStatus.Disabled.ToString())
            {
                ShowDisableServiceLayout = true;
            }
            else if (_servicedetail.ServiceStatus == FmtServiceStatus.Demo.ToString())
            {
                ShowDemoServiceLayout = true;
                DemoConfirmationMessage = $"This is a one-time demo of 14 days and shall expire on {DateTime.UtcNow.AddDays(14).ToString("dd-MMM-yyyy")}.";
            }
        }

        #region Commands
        [RelayCommand]
        async Task AddDemo()
        {
            using (NauticalChartsService service = new NauticalChartsService())
            {
                var response = await service.AddNauticalChartsServiceDemo(_servicedetail.AssetIndex, _servicedetail.MasterUserID, _updatedRecipientStr, _servicedetail.NotificationRecipientsList);
                if (response != null)
                {
                    if (response.OperationResult == OperationResult.Successful)
                    {
                        await showToast($"Demo added Successfully!");
                        await Shell.Current.Navigation.PushAsync(new NauticalChartsBillingProfileServiceView(new NauticalChartsBillingProfileServiceViewModel(_servicedetail.MasterUserID)));
                    }
                    else
                        await Shell.Current.DisplayAlertAsync("Error: Operation Failed!", response.Message, "OK", FlowDirection.LeftToRight);
                }
                else
                    await Shell.Current.DisplayAlertAsync("Error: Operation Failed!", "Please contact System Admin.", "OK", FlowDirection.LeftToRight);
            }
        }

        [RelayCommand]
        async Task AddService()
        {
            using (NauticalChartsService service = new NauticalChartsService())
            {
                var response = await service.AddBillingProfileNauticalChartsService(_servicedetail.MasterUserID, _servicedetail.NumberOfMonthsForService, _updatedRecipientStr, _servicedetail.NotificationRecipientsList);
                if (response != null)
                {
                    if (response.OperationResult == OperationResult.Successful)
                    {
                        await showToast($"Service Added Successfully!");
                        await Shell.Current.Navigation.PushAsync(new NauticalChartsBillingProfileServiceView(new NauticalChartsBillingProfileServiceViewModel(_servicedetail.MasterUserID)));
                    }
                    else
                        await Shell.Current.DisplayAlertAsync("Error: Operation Failed!", response.Message, "OK", FlowDirection.LeftToRight);
                }
                else
                    await Shell.Current.DisplayAlertAsync("Error: Operation Failed!", "Please contact System Admin.", "OK", FlowDirection.LeftToRight);
            }
        }

        [RelayCommand]
        async Task UpdateService()
        {
            using (NauticalChartsService service = new NauticalChartsService())
            {
                TimeSpan t = new TimeSpan();
                long secondsSinceEpoch = 0;

                if (_servicedetail.PreviousExpiryOn != null)
                    secondsSinceEpoch = ((DateTimeOffset)_servicedetail.PreviousExpiryOn).ToUnixTimeSeconds();

                var response = await service.UpdateBillingProfileNauticalChartsService(_servicedetail.MasterUserID, _servicedetail.NumberOfMonthsForService, secondsSinceEpoch, _servicedetail.IsPreviouslyEnabled, _servicedetail.IsServiceOnDemo, _servicedetail.IsPreviouslyOnDemo ?? false, _updatedRecipientStr, _servicedetail.NotificationRecipientsList);
                if (response != null)
                {
                    if (response.OperationResult == OperationResult.Successful)
                    {
                        await showToast($"Updated Successfully!");
                        //await Shell.Current.Navigation.PushAsync(new NauticalChartsBillingProfileServiceView(new NauticalChartsBillingProfileServiceViewModel(_servicedetail.MasterUserID)));
                        await Shell.Current.Navigation.PopAsync();
                    }
                    else
                        await Shell.Current.DisplayAlertAsync("Error: Operation Failed!", response.Message, "OK", FlowDirection.LeftToRight);
                }
                else
                    await Shell.Current.DisplayAlertAsync("Error: Operation Failed!", "Please contact System Admin.", "OK", FlowDirection.LeftToRight);
            }
        }

        [RelayCommand]
        async Task DisableService()
        {
            using (NauticalChartsService service = new NauticalChartsService())
            {
                var response = await service.DisableBillingProfileNauticalChartsService(_servicedetail.MasterUserID);
                if(response != null)
                {
                    if(response.OperationResult == OperationResult.Successful)
                    {
                        await showToast($"Service Diasbled Successfully!");
                        await Shell.Current.Navigation.PushAsync(new NauticalChartsBillingProfileServiceView(new NauticalChartsBillingProfileServiceViewModel(_servicedetail.MasterUserID)));
                    }
                    else
                        await Shell.Current.DisplayAlertAsync("Error: Operation Failed!", response.Message,"OK", FlowDirection.LeftToRight);
                }
                else
                    await Shell.Current.DisplayAlertAsync("Error: Operation Failed!", "Please contact System Admin.", "OK", FlowDirection.LeftToRight);
            }
        }

        [RelayCommand]
        async Task CancelDecision()
        {
            await Shell.Current.Navigation.PushAsync(new NauticalChartView(new NauticalChartsViewModel()));
        }

        [RelayCommand]
        async Task ReduceMonths()
        {
            await Shell.Current.Navigation.PopAsync();
        }

        [RelayCommand]
        async Task sellUnits()
        {
            await Shell.Current.Navigation.PushAsync(new SellAirTimesView(new SellAirTimesViewModel(_servicedetail.MasterUserID)));
        }
        #endregion
    }
}
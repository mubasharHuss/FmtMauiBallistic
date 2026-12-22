using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FalconMegaSolutions.BaseStandard.Entities;
using FalconMegaSolutions.BaseStandard.Enums;
using FalconMegaSolutions.BaseStandard.Interfaces.Mobile;
using FmtMauiBallistic.Services;
using System.Net.Mail;

namespace FmtMauiBallistic.ViewModel
{
    public partial class AddNewFmtNotificationViewModel : BaseViewModel
    {
        Guid _assetGuid;
        
        
        public AddNewFmtNotificationViewModel(NotificationSettingModel notification)
        {
            _assetGuid = notification.AssetGuid;
            if (notification != null)
            {
                initializationAddNewAndEditFmtNotificationViewModel(notification);
            }
        }

        async void initializationAddNewAndEditFmtNotificationViewModel(NotificationSettingModel notification)
        {
            IsBusy = true;
            try
            {
                if (notification.NotificationSettingIndex > 0)
                {
                    NotificationSettingsModel = notification;
                    NotificationViewTitle = "Edit Notification";
                    setupViewAccordingToSendingReportType(notification.NotificationSendingMethod);
                }
                else
                {

                    using (IFmtNotificationSettingsController gw = new FmtNotifcationSettingsService())
                    {
                        if (notification.AssetGuid != Guid.Empty)
                        {
                            var result = await gw.AddNewNotificationSettingsGetByAssetGuid(notification.AssetGuid);
                            if (result != null)
                            {
                                NotificationSettingsModel = result;
                                NotificationViewTitle = "Add New Notification";
                            }
                        }
                        else
                        {
                            await Shell.Current.DisplayAlertAsync("Operation Failed", $"Selected Asset not found!", "OK", FlowDirection.LeftToRight);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", $"{ex.Message}", "OK", FlowDirection.LeftToRight);
            }
            finally
            {
                IsBusy = false;
            }
        }

        [ObservableProperty]
        public partial NotificationSettingModel NotificationSettingsModel { get; set; } = new();

        [RelayCommand]
        async Task NotificationUpdateButtonClickedAsync()
        {
            IsBusy = true;
            try
            {
                bool shouldSendCommand = true;
                if (NotificationSettingsModel.ToUserName == null)
                {
                    await Shell.Current.DisplayAlertAsync("Error", $"Please enter to User Name!", "OK", FlowDirection.LeftToRight);
                    shouldSendCommand = false;
                }
                if (NotificationSettingsModel.NotificationSendingMethodIndex < 0 && shouldSendCommand)
                {
                    await Shell.Current.DisplayAlertAsync("Error", $"Please select sending method!", "OK", FlowDirection.LeftToRight);
                    shouldSendCommand = false;
                }
                else
                {
                    if (NotificationSettingsModel.NotificationSendingMethodIndex == (short)NotificationSendingMethods.EMAIL && shouldSendCommand)
                    {
                        var isValidEmailAddress = IsValidEmail(NotificationSettingsModel.EmailAddress);
                        if (NotificationSettingsModel.EmailAddress == null || !isValidEmailAddress)
                        {
                            await Shell.Current.DisplayAlertAsync("Error", $"Please enter valid email address!", "OK", FlowDirection.LeftToRight);
                            shouldSendCommand = false;
                        }
                    }
                    else if (NotificationSettingsModel.NotificationSendingMethodIndex == (short)NotificationSendingMethods.SMS && shouldSendCommand
                        || NotificationSettingsModel.NotificationSendingMethodIndex == (short)NotificationSendingMethods.WhatsApp && shouldSendCommand)
                    {
                        if (NotificationSettingsModel.CountryCode == null || NotificationSettingsModel.MobileNumber == null)
                        {
                            await Shell.Current.DisplayAlertAsync("Error", $"Please enter valid country code or number!", "OK", FlowDirection.LeftToRight);
                            shouldSendCommand = false;
                        }
                    }
                }
                if (NotificationSettingsModel.Designation == null && shouldSendCommand)
                {
                    await Shell.Current.DisplayAlertAsync("Error", $"Please select designation!", "OK", FlowDirection.LeftToRight);
                    shouldSendCommand = false;
                }
                if (NotificationSettingsModel.ReportFormatDisplayName == null && shouldSendCommand)
                {
                    await Shell.Current.DisplayAlertAsync("Error", $"Please select report format!", "OK", FlowDirection.LeftToRight);
                    shouldSendCommand = false;
                }
                if (!NotificationSettingsModel.ListOfReportTypes.Any(a => a.IsEnabled) && shouldSendCommand)
                {
                    await Shell.Current.DisplayAlertAsync("Error", $"Please select any report type which you want!", "OK", FlowDirection.LeftToRight);
                    shouldSendCommand = false;
                }

                if (shouldSendCommand)
                {
                    using (IFmtNotificationSettingsController gw = new FmtNotifcationSettingsService())
                    {
                        NotificationSettingsModel.AssetGuid = _assetGuid;
                        var status = await gw.AddAndUpdateTerminalNotificationSetting(NotificationSettingsModel);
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

        public void setupViewAccordingToSendingReportFormate(string reportFormate, short reportFormatIndex)
        {
            NotificationSettingsModel.ReportFormatIndex = reportFormatIndex;
            NotificationSettingsModel.ReportFormatDisplayName = $"{reportFormate}";
        }

        public async void setupViewAccordingToSendingReportType(string sendingReportType)
        {
            IsBusy = true;
            try
            {
                switch (sendingReportType)
                {
                    case "Email":
                        IsVisibleSmsPicter = false;
                        IsVisibleSmsOrWhatsAppLabel = false;
                        IsVisibleWhatsAppPicter = false;
                        IsVisibleEmailPicterAndLabel = true;
                        NotificationSettingsModel.NotificationSendingMethodIndex = (short)NotificationSendingMethods.EMAIL;
                        NoteString = "Note: No Extra Units Will Be Charged To Send Notificaiton through Email.";
                        IsSmsSelected = false;
                        break;
                    case "SMS":
                        IsVisibleSmsPicter = true;
                        IsVisibleSmsOrWhatsAppLabel = true;
                        IsVisibleWhatsAppPicter = false;
                        IsVisibleEmailPicterAndLabel = false;
                        NotificationSettingsModel.NotificationSendingMethodIndex = (short)NotificationSendingMethods.SMS;
                        NoteString = "Note: WhatsApp Notification is preferred over SMS as it is more reliable.\n1 unit will be charged for sending notification through SMS or WhatsApp.";
                        IsSmsSelected = true;
                        break;
                    case "WhatsApp":
                        IsVisibleSmsPicter = false;
                        IsVisibleSmsOrWhatsAppLabel = true;
                        IsVisibleWhatsAppPicter = true;
                        IsVisibleEmailPicterAndLabel = false;
                        NotificationSettingsModel.NotificationSendingMethodIndex = (short)NotificationSendingMethods.WhatsApp;
                        IsSmsSelected = false;
                        NoteString = "Note: 1 unit will be charged for sending notification through SMS or WhatsApp.";
                        break;
                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", $"{ex.Message}", "OK", FlowDirection.LeftToRight);
            }
            finally
            {
                IsBusy = false;
            }
        }

        public async Task checkNumberValidity()
        {
            IsBusy = true;
            try
            {
                using(FmtNotifcationSettingsService service = new FmtNotifcationSettingsService())
                {
                    string mobileNumner = NotificationSettingsModel.CountryCode + NotificationSettingsModel.MobileNumber;
                    var result = await service.ValidateNotificationRecipientPhoneNumber(mobileNumner);

                    if (result == null) 
                    {
                        await Shell.Current.DisplayAlertAsync("Could NOT Validate Mobile Number", "You may proceed if you believe this number is correct.", "OK", FlowDirection.LeftToRight);
                    }
                    else
                    {
                        if (!result.IsValid) 
                        {
                            await Shell.Current.DisplayAlertAsync("Information", $"{result.Message}", "OK", FlowDirection.LeftToRight);
                        }
                    }
                }
            }
            catch (Exception ex) 
            {
                await Shell.Current.DisplayAlertAsync("Error", $"There was an exceptional error: {ex.Message}", "OK", FlowDirection.LeftToRight);
            }
            IsBusy = false;
        }


        public async Task checkCountryCodeAvailability()
        {
            IsBusy = true;
            try
            {
                using (FmtNotifcationSettingsService service = new FmtNotifcationSettingsService())
                {
                    OperationResult? result = OperationResult.Bad;

                    if (NotificationSettingsModel.NotificationSendingMethod == "SMS")
                         result = await service.CheckSmsAppServiceAvailableForCountry(NotificationSettingsModel.CountryCode);
                    else if (NotificationSettingsModel.NotificationSendingMethod == "WhatsApp")
                         result = await service.CheckWhatsAppServiceAvailableForCountry(NotificationSettingsModel.CountryCode);

                    if (result == null)
                    {
                        await Shell.Current.DisplayAlertAsync("Error", "Could NOT Validate country code. Pleas contact sytem admin.", "OK", FlowDirection.LeftToRight);
                        IsCountryCodeValid = false;
                    }
                    else
                    {
                        if (result != OperationResult.OK)
                        {
                            if (result == OperationResult.NotFound)
                                await Shell.Current.DisplayAlertAsync("Error", $"{NotificationSettingsModel.CountryCode} Country Code Details Not Found", "OK", FlowDirection.LeftToRight);
                            else if(result == OperationResult.Bad)
                                await Shell.Current.DisplayAlertAsync("Error", $"{NotificationSettingsModel.CountryCode} Country Code is not available for {NotificationSettingsModel.NotificationSendingMethod} Notification service", "OK", FlowDirection.LeftToRight);

                            IsCountryCodeValid = false;
                        }
                        else
                        {
                            IsCountryCodeValid = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", $"There was an exceptional error: {ex.Message}", "OK", FlowDirection.LeftToRight);
            }
            IsBusy = false;
        }

        [ObservableProperty]
        public partial bool IsVisibleSmsPicter { get; set; } = false;

        [ObservableProperty]
        public partial string NotificationViewTitle { get; set; } = "Notification Settings";

        [ObservableProperty]
        public partial bool IsVisibleWhatsAppPicter { get; set; } = false;

        [ObservableProperty]
        public partial bool IsVisibleSmsOrWhatsAppLabel { get; set; } = false;

        [ObservableProperty]
        public partial bool IsVisibleEmailPicterAndLabel { get; set; } = false;

        [ObservableProperty]
        public partial bool IsCountryCodeValid { get; set; } = true;

        [ObservableProperty]
        public partial bool IsSmsSelected { get; set; } = false;

        [ObservableProperty]
        public partial string NoteString { get; set; } = "";

        public bool IsValidEmail(string emailaddress)
        {
            try
            {
                MailAddress m = new MailAddress(emailaddress);
                return true;
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
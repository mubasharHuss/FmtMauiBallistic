using FalconMegaSolutions.BaseStandard.Entities;
using FalconMegaSolutions.BaseStandard.Enums;
using FalconMegaSolutions.BaseStandard.Interfaces.Mobile;

namespace FmtMauiBallistic.Services
{

    public class FmtNotifcationSettingsService : IFmtNotificationSettingsController
    {
        string urlInitials = $"{FmtApiUrls.BaseUrl}/api/mobile/v1/fmtnotificationsettingsmobapp";
        public async Task<AssetNotificationSettingsModel?> GetNotificationSettingsByAssetGuid(Guid assetGuid)
        {
            AssetNotificationSettingsModel assetNotificationSettings = new AssetNotificationSettingsModel();
            try
            {
                string url = $"{urlInitials}/getnotificationdettingsbyassetguid/{assetGuid}";
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    assetNotificationSettings = await gw.GetDataFromInternetApiAsync<AssetNotificationSettingsModel>(url);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message} :{ReturnType.Default}");
            }
            return assetNotificationSettings;
        }

        public async Task<ForwardMessageActionResult?> DeleteTerminalNotificationById(Guid assetGuid, int notificationId)
        {
            var toReturn = new FalconMegaSolutions.BaseStandard.Entities.ForwardMessageActionResult();
            try
            {
                string url = $"{urlInitials}/deleteterminalnotificationbyid/{assetGuid}/{notificationId}";
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    toReturn = await gw.GetDataFromInternetApiAsync<FalconMegaSolutions.BaseStandard.Entities.ForwardMessageActionResult>(url);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message} :{ReturnType.Default}");
            }
            return toReturn;
        }

        public async Task<ForwardMessageActionResult?> AddAndUpdateTerminalNotificationSetting(NotificationSettingModel notification)
        {
            var toReturn = new FalconMegaSolutions.BaseStandard.Entities.ForwardMessageActionResult();
            try
            {
                string url = $"{urlInitials}/addandupdateterminalnotificationsetting";
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    toReturn = await gw.UpdateDataFromInternetApiAsync<FalconMegaSolutions.BaseStandard.Entities.ForwardMessageActionResult>(url, notification);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message} :{ReturnType.Default}");
            }
            return toReturn;
        }

        public async Task<NotificationSettingModel?> GetReportNotificationByNotificationId(int notificationId)
        {
            var toReturn = new NotificationSettingModel();
            try
            {
                string url = $"{urlInitials}/getreportnotificationbynotificationid/{notificationId}";
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    toReturn = await gw.GetDataFromInternetApiAsync<NotificationSettingModel>(url);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message} :{ReturnType.Default}");
            }
            return toReturn;
        }

        public async Task<NotificationSettingModel?> AddNewNotificationSettingsGetByAssetGuid(Guid assetGuid)
        {
            var toReturn = new NotificationSettingModel();
            try
            {
                string url = $"{urlInitials}/addnewnotificationsettingsgetbyassetguid/{assetGuid}";
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    toReturn = await gw.GetDataFromInternetApiAsync<NotificationSettingModel>(url);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message} :{ReturnType.Default}");
            }
            return toReturn;
        }

        public async Task<ForwardMessageActionResult?> ChangeFmtNotificationStatus(ChangeNotificationStatusEntity changeNotification)
        {
            var toReturn = new FalconMegaSolutions.BaseStandard.Entities.ForwardMessageActionResult();
            try
            {
                string url = $"{urlInitials}/changefmtnotificationstatus";
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    toReturn = await gw.UpdateDataFromInternetApiAsync<FalconMegaSolutions.BaseStandard.Entities.ForwardMessageActionResult>(url, changeNotification);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message} :{ReturnType.Default}");
            }
            return toReturn;
        }

        public async Task<TwilioFetchedNumberDetail?> ValidateNotificationRecipientPhoneNumber(string phoneNumber)
       {
            TwilioFetchedNumberDetail detail = new TwilioFetchedNumberDetail();
            try
            {
                string url = $"{urlInitials}/validatenotificationrecipientphonenumber/{phoneNumber}";
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    detail = await gw.PostDataFromInternetApiAsync<TwilioFetchedNumberDetail>(url);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message} :{ReturnType.Default}");
            }
            return detail;
        }

        public async Task<OperationResult?> CheckSmsAppServiceAvailableForCountry(string countryCode)
        {
            OperationResult result = OperationResult.Bad;
            try
            {
                string url = $"{urlInitials}/checksmsserviceavailableforcountry/{countryCode}";
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    result = await gw.PostDataFromInternetApiAsync<OperationResult>(url);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message} :{ReturnType.Default}");
            }
            return result;
        }

        public async Task<OperationResult?> CheckWhatsAppServiceAvailableForCountry(string countryCode)
        {
            OperationResult result = OperationResult.Bad;
            try
            {
                string url = $"{urlInitials}/checkwhatsappServiceavailableforcountry/{countryCode}";
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    result = await gw.PostDataFromInternetApiAsync<OperationResult>(url);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message} :{ReturnType.Default}");
            }
            return result;
        }

        #region Disposed_Private_Method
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
        // ~FmtNotifcationSettingsService()
        // {
        //     // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
        //     Dispose(disposing: false);
        // }

        void IDisposable.Dispose()
        {
            // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
        #endregion
    }
}

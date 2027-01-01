using FalconMegaSolutions.BaseStandard.Entity;
using FalconMegaSolutions.BaseStandard.Enums;
using FmtMauiBallistic.Models;

namespace FmtMauiBallistic.Services
{
    public class AprIntervalSettingsService : IDisposable
    {
        string urlInitials = $"{FmtApiUrls.BaseUrl}/api/mobile/v1/aprintervalsettingsmobapp";
        public async Task<PositionReportFrequencyAndPowerAlerts?> GetPositionReportFrequencyDetailsAsync(Guid assetGuid)
        {
            var positionReportFrequency = new PositionReportFrequencyAndPowerAlerts();
            try
            {
                NetworkAccess accessType = Connectivity.Current.NetworkAccess;
                if (accessType == NetworkAccess.Internet)
                {
                    string url = $"{urlInitials}/getpositionreportfrequencydetails/{assetGuid}/";
                    using (IinternetApiCallService gw = new InternetApiCallService())
                    {
                        positionReportFrequency = await gw.GetDataFromInternetApiAsync<PositionReportFrequencyAndPowerAlerts>(url);
                    }
                }
                else
                {
                    await Shell.Current.DisplayAlertAsync("Error", "Please check your internet connection!", "OK");
                    return null;
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", $"Error Occurred while getting Position Frequency Details: {ex}", "OK");
                return null;
            }
            return positionReportFrequency;
        }

        public async Task<OperationResult?> UpdatePositionReportFrequencyDetailsAsync(Guid ag, int aprMinutes, int distanceNM)
        {
            OperationResult toReturn = OperationResult.Failed;
            try
            {
                NetworkAccess accessType = Connectivity.Current.NetworkAccess;
                if (accessType == NetworkAccess.Internet)
                {
                    string url = $"{FmtApiUrls.BaseUrl}/api/tracking/updatePositionReportFrequencyOTA/{ag}/{aprMinutes}/{distanceNM}";
                    using (IinternetApiCallService gw = new InternetApiCallService())
                    {
                        var fResult = await gw.PostDataFromInternetApiAsync<ForwardMessageActionResult>(url);

                        if(fResult == null)
                        {
                            return OperationResult.Failed;
                        }
                        else
                        {
                            var status = await DeliveryPoll.WaitAsync(token =>
                                GetForwardMessageStatus(ag, fResult.ForwardMessageID, token));
                            if (status == null)
                                return OperationResult.TimeOut;

                            if (await ConfirmtAprIntervalUpdate(ag, fResult.ForwardMessageID, aprMinutes, distanceNM))
                                toReturn = OperationResult.Successful;
                        }
                    }
                }
                else
                {
                    await Shell.Current.DisplayAlertAsync("Error", "Please check your internet connection!", "OK");
                    return null;
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", $"Error Occurred while getting Position Frequency Details: {ex}", "OK");
                return null;
            }
            return toReturn;
        }

        #region Private Methods
        private async Task<string?> GetForwardMessageStatus(Guid ag, int forwardMessageId, CancellationToken token)
        {
            using IinternetApiCallService gw = new InternetApiCallService();
            return await gw.GetDataFromInternetApiAsync<string>(
                $"{FmtApiUrls.BaseUrl}/api/tracking/getForwardMessageStatus/{ag}/{forwardMessageId}", token);
        }

        private async Task<bool> ConfirmtAprIntervalUpdate(Guid ag, int forwardMessageId, int aprMinutes, int distanceNM)
        {
            bool hasReceived = false;

            using (IinternetApiCallService gw = new InternetApiCallService())
            {
                var confirmfwdMessageStatus = await gw.PostDataFromInternetApiAsync<string>($"{FmtApiUrls.BaseUrl}/api/tracking/confirmCustomerPositionReportFr/{ag}/{forwardMessageId}/{aprMinutes}/{distanceNM}");

                if (confirmfwdMessageStatus != null && confirmfwdMessageStatus == "Successful")
                    hasReceived = true;
            }

            return hasReceived;
        }
        #endregion

        #region IDisposable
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
        // ~AprIntervalSettingsService()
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
        #endregion
    }
}

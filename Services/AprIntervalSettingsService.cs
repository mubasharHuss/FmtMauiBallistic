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
                            bool hasReceived = false;
                            int count = 0;
                            while (!hasReceived)
                            {
                                if (count <= 20)
                                {
                                    hasReceived = await GetForwardMessageStatus(ag, fResult.ForwardMessageID);

                                    if (hasReceived)
                                    {
                                        bool isConfirmed = await ConfirmtAprIntervalUpdate(ag, fResult.ForwardMessageID, aprMinutes, distanceNM);
                                        if (isConfirmed)
                                        {
                                            toReturn = OperationResult.Successful;
                                            break;
                                        }
                                    }

                                    await Task.Delay(TimeSpan.FromSeconds(8));
                                    count++;
                                }
                                else
                                {
                                    toReturn = OperationResult.TimeOut;
                                    break;
                                }
                            }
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
        private async Task<bool> GetForwardMessageStatus(Guid ag, int forwardMessageId)
        {
            bool hasReceived = false;

            using (IinternetApiCallService gw = new InternetApiCallService())
            {
                var fwdMessageStatus = await gw.GetDataFromInternetApiAsync<string>($"{FmtApiUrls.BaseUrl}/api/tracking/getForwardMessageStatus/{ag}/{forwardMessageId}");

                if (fwdMessageStatus != null && fwdMessageStatus == "RECEIVED")
                    hasReceived = true;
            }

            return hasReceived;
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

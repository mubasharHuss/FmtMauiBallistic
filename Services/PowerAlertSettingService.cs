using FalconMegaSolutions.BaseStandard.Entities;

namespace FmtMauiBallistic.Services
{
    public sealed class PowerAlertSettingService : IDisposable
    {
        private readonly string _controllerUrl = $"{FmtApiUrls.BaseUrl}/api/mobile/v1/poweralertsettings";
        private bool _disposed;

        // PUBLIC API
        public Task<PowerAlertsSettings?> GetPowerAlertSettingAsync(
            Guid assetGuid,
            CancellationToken cancellationToken = default)
        {
            if (assetGuid == Guid.Empty)
                throw new ArgumentException("Asset GUID cannot be empty.", nameof(assetGuid));

            string url = $"{_controllerUrl}/getpoweralertsettings/{assetGuid}";
            return ExecuteGetAsync<PowerAlertsSettings>(url, cancellationToken);
        }

        public Task<PowerAlertsSettings?> SetPowerAlertSettingOTAAsync(
            Guid assetGuid,
            bool enablePowerAlerts,
            bool repeatFailureAlerts,
            int repeatAlertMinutes,
            CancellationToken cancellationToken = default)
        {
            if (assetGuid == Guid.Empty)
                throw new ArgumentException("Asset GUID cannot be empty.", nameof(assetGuid));

            if (repeatAlertMinutes < 0)
                throw new ArgumentOutOfRangeException(nameof(repeatAlertMinutes), "Repeat minutes must be positive.");

            string url =
                $"{_controllerUrl}/setpoweralertsettingsota/" +
                $"{assetGuid}/{enablePowerAlerts}/{repeatFailureAlerts}/{repeatAlertMinutes}";

            return ExecutePostAsync<PowerAlertsSettings>(url, cancellationToken);
        }

        public Task<HttpResponseMessage?> UpdatePowerAlertSettingsInDbAsync(
            Guid assetGuid,
            bool enablePowerAlerts,
            bool repeatFailureAlerts,
            int repeatAlertMinutes,
            CancellationToken cancellationToken = default)
        {
            if (assetGuid == Guid.Empty)
                throw new ArgumentException("Asset GUID cannot be empty.", nameof(assetGuid));

            string url =
                $"{_controllerUrl}/updatepoweralertsettingsindb/" +
                $"{assetGuid}/{enablePowerAlerts}/{repeatFailureAlerts}/{repeatAlertMinutes}";

            return ExecutePostAsync<HttpResponseMessage>(url, cancellationToken);
        }


        private async Task<T?> ExecuteGetAsync<T>(string url, CancellationToken token)
        {
            try
            {
                using IinternetApiCallService api = new InternetApiCallService();
                return await api.GetDataFromInternetApiOrCasheAsync<T>(url, false, 15, token)
                                .ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                LogError(nameof(ExecuteGetAsync), url, ex);
                return default;
            }
        }

        private async Task<T?> ExecutePostAsync<T>(string url, CancellationToken token)
        {
            try
            {
                using IinternetApiCallService api = new InternetApiCallService();
                return await api.PostDataFromInternetApiAsync<T>(url, token)
                                .ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                LogError(nameof(ExecutePostAsync), url, ex);
                return default;
            }
        }


        private static void LogError(string methodName, string url, Exception ex)
        {
            Console.WriteLine(
                $"\n[PowerAlertSettingService] ERROR in {methodName}\n" +
                $"URL: {url}\n" +
                $"Exception: {ex.Message}\n" +
                $"StackTrace: {ex.StackTrace}\n");
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _disposed = true;
                GC.SuppressFinalize(this);
            }
        }
    }
}

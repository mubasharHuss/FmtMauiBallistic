using FalconMegaSolutions.BaseStandard.Entities;
using FalconMegaSolutions.BaseStandard.Entity;

namespace FmtMauiBallistic.Services
{
    public class AisService : IDisposable
    {
        private static readonly string s_baseUrl = $"{FmtApiUrls.BaseUrl}/api/mobile/v3/aisservice";

        public Task<FmtServiceStatistics?> GetAisServiceStatistics() =>
            GetAsync<FmtServiceStatistics>($"{s_baseUrl}/getaisservicestatistics");

        public Task<List<AssetBase>?> GetUserAssetsListByAisServiceStatus(short statType) =>
            GetAsync<List<AssetBase>>($"{s_baseUrl}/getuserassetslistbyaisservicestatus/{statType}");

        public Task<AisServiceDetailEntity?> GetDetailToAddAisServiceToAsset(Guid assetGuid) =>
            GetAsync<AisServiceDetailEntity>($"{s_baseUrl}/getdetailtoaddaisservicetoasset/{assetGuid}");

        /// <summary>
        /// Single place for the API call + error handling. On failure it logs and returns an empty
        /// instance (same contract as before), so callers that don't null-check keep working.
        /// </summary>
        private static async Task<T?> GetAsync<T>(string url) where T : class, new()
        {
            try
            {
                using IinternetApiCallService api = new InternetApiCallService();
                return await api.GetDataFromInternetApiOrCasheAsync<T>(url).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"AisService request failed ({url}): {ex}");
                return new T();
            }
        }

        // No unmanaged resources, so no finalizer or full dispose pattern is needed.
        public void Dispose() => GC.SuppressFinalize(this);
    }
}
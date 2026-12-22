using FalconMegaSolutions.BaseStandard.Entities;
using FalconMegaSolutions.BaseStandard.Entity;

namespace FmtMauiBallistic.Services
{
    public class NauticalChartsService : IDisposable
    {
        string urlInitials = $"{FmtApiUrls.BaseUrl}/api/mobile/v1/nauticalchartsmobapp";

        ~NauticalChartsService()
        {
            Dispose(false);
        }
        public async Task<FmtServiceStatistics?> GetNauticalChartsServiceStatistics()
        {
            var serviceDetail = new FmtServiceStatistics();
            try
            {
                string url = $"{urlInitials}/getnauticalchartsstatistics";
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    serviceDetail = await gw.GetDataFromInternetApiOrCasheAsync<FmtServiceStatistics>(url).ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return serviceDetail;
        }
        public async Task<List<AssetBase>?> GetUserAssetsListByNauticalChartsServiceStatus(short statType)
        {
            var serviceDetail = new List<AssetBase>();
            try
            {
                string url = $"{urlInitials}/getuserassetslistbynauticalchartsservicestatus/" + statType;
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    serviceDetail = await gw.GetDataFromInternetApiOrCasheAsync<List<AssetBase>>(url).ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return serviceDetail;
        }
        public async Task<NauticalChartServiceDetail?> GetBillingProfileNauticalChartsServiceDetail(Guid ug)
        {
            var serviceDetail = new NauticalChartServiceDetail();
            try
            {
                string url = $"{urlInitials}/getbillingprofilenauticalchartsservicedetail/" + ug;
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    serviceDetail = await gw.GetDataFromInternetApiOrCasheAsync<NauticalChartServiceDetail>(url).ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return serviceDetail;
        }
        public async Task<NauticalChartServiceDetail?> GetSingleAssetNauticalChartsServiceDetail(Guid ag)
        {
            var serviceDetail = new NauticalChartServiceDetail();
            try
            {
                string url = $"{urlInitials}/getsingleassetnauticalchartsservicedetail/" + ag;
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    serviceDetail = await gw.GetDataFromInternetApiOrCasheAsync<NauticalChartServiceDetail>(url).ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return serviceDetail;
        }
        public async Task<NauticalChartServiceDetail?> AddNauticalChartsServiceDemo(int demoAssetIndex,Guid userGuid, string updatedRecipientStr, List<BillingProfileNotificationSettings> notificationRecipientsList)
        {
            var serviceDetail = new NauticalChartServiceDetail();

            var currentDetail = new
            {
                UserGuid = userGuid,
                DemoAssetIndex = demoAssetIndex,
                UpdatedRecipientStr = updatedRecipientStr,
                NotificationRecipientsList = notificationRecipientsList
            };

            try
            {
                string url = $"{urlInitials}/addnauticalchartsservicedemo";
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    serviceDetail = await gw.UpdateDataFromInternetApiAsync<NauticalChartServiceDetail>(url, currentDetail).ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return serviceDetail;
        }
        public async Task<NauticalChartServiceDetail?> AddBillingProfileNauticalChartsService(Guid ug,int numberOfMonths, string updatedRecipientStr, List<BillingProfileNotificationSettings> notificationRecipientsList)
        {
            var serviceDetail = new NauticalChartServiceDetail();

            var currentDetail = new
            {
                UserGuid = ug,
                NumberOfMonths = numberOfMonths,
                UpdatedRecipientStr = updatedRecipientStr,
                NotificationRecipientsList = notificationRecipientsList
            };

            try
            {
                string url = $"{urlInitials}/addbillingprofilenauticalchartsservice";
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    serviceDetail = await gw.UpdateDataFromInternetApiAsync<NauticalChartServiceDetail>(url, currentDetail).ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return serviceDetail;
        }
        public async Task<NauticalChartServiceDetail?> UpdateBillingProfileNauticalChartsService(Guid ug,int numberOfMonths, long prevExpiry, bool? isPrevEnabled, bool? isOnDemo, bool? isPrevOnDemo, string updatedRecipientStr, List<BillingProfileNotificationSettings> recipientsList)
        {
            var serviceDetail = new NauticalChartServiceDetail();

            var currentDetail = new
            {
                UserGuid = ug,
                NumberOfMonths = numberOfMonths,
                PreviousExpiry = prevExpiry,
                IsPreviouslyEnabled = isPrevEnabled,
                IsOnDemo = isOnDemo,
                IsPreviouslyOnDemo = isPrevOnDemo,
                UpdatedRecipientStr = updatedRecipientStr,
                NotificationRecipientsList = recipientsList
            };

            try
            {
                string url = $"{urlInitials}/updatebillingprofilenauticalchartsservice";
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    serviceDetail = await gw.UpdateDataFromInternetApiAsync<NauticalChartServiceDetail>(url, currentDetail).ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return serviceDetail;
        }
        public async Task<NauticalChartServiceDetail?> DisableBillingProfileNauticalChartsService(Guid ug)
        {
            var serviceDetail = new NauticalChartServiceDetail();
            var currentDetail = new
            {
                Ug = ug,
            };
            try
            {
                string url = $"{urlInitials}/disablebillingprofilenauticalchartsservice/";
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    serviceDetail = await gw.UpdateDataFromInternetApiAsync<NauticalChartServiceDetail>(url,currentDetail).ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return serviceDetail;
        }
        public async Task<NauticalChartServiceDetail?> EnableOrDisableSingleAssetNauticalChartsService(int assetId, bool isEnabled)
        {
            var serviceDetail = new NauticalChartServiceDetail();

            var currentDetail = new
            {
                AssetId = assetId,
                IsEnabled = isEnabled
            };

            try
            {
                string url = $"{urlInitials}/enableordisablesingleassetnauticlechartsservice";
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    serviceDetail = await gw.UpdateDataFromInternetApiAsync<NauticalChartServiceDetail>(url, currentDetail).ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return serviceDetail;
        }

        #region Disposed_Private Method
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
        // ~UserSettingsGateway()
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

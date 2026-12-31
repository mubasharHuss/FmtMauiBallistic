using FalconMegaSolutions.BaseStandard.Entities;
using FalconMegaSolutions.BaseStandard.Entity;
using FalconMegaSolutions.BaseStandard.Interfaces.Mobile;
using System.Runtime.InteropServices;

namespace FmtMauiBallistic.Services
{
    public class AssetService : IAssetGateway
    {
        string urlInitials = $"{FmtApiUrls.BaseUrl}/api/mobile/v2/assetmobappv2";
        public async Task<List<AssetBase>?> GetAllAssetsListAsync()
        {
            var assetList = new List<AssetBase>();
            try
            {
                string url = $"{urlInitials}/getallassetslistasync";
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    assetList = await gw.GetDataFromInternetApiOrCasheAsync<List<AssetBase>>(url).ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return assetList;
        }

        public Task<List<AssetBase>?> GetAssetsHavingAssociatedServiceAsync(int assetsListType) =>
            GetAssetsHavingAssociatedServiceAsync(assetsListType, false);

        public async Task<List<AssetBase>?> GetAssetsHavingAssociatedServiceAsync(int assetsListType, bool forceRefresh)
        {
            List<AssetBase>? assetList = null;
            try
            {
                string url = $"{urlInitials}/getassetshavingassociatedserviceasync/{assetsListType}";
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    assetList = await gw.GetDataFromInternetApiOrCasheAsync<List<AssetBase>>(url, forceRefresh).ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return assetList;
        }

        public async Task<AssetDetail?> GetAssetByAssetGuidAsync(Guid ag)
        {
            AssetDetail assetDetail = null;
            try
            {
                string url = $"{urlInitials}/getassetbyassetguidasync/{ag}";
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    assetDetail = await gw.GetDataFromInternetApiAsync<AssetDetail>(url);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return assetDetail;
        }

        // Let callers distinguish a failed request from an inactive terminal.
        internal async Task<AssetTerminal?> FetchTerminalAsync(Guid ag, CancellationToken token = default)
        {
            using IinternetApiCallService gw = new InternetApiCallService();
            return await gw.GetDataFromInternetApiAsync<AssetTerminal>(
                $"{urlInitials}/getassetterminalbyassetguidasync/{ag}", token);
        }

        public async Task<AssetTerminal?> GetAssetTerminalByAssetGuidAsync(Guid ag)
        {
            var assetTerminal = new AssetTerminal();
            try
            {
                assetTerminal = await FetchTerminalAsync(ag);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return assetTerminal;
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

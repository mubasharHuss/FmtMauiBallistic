using FalconMegaSolutions.BaseStandard.Entities;
using FalconMegaSolutions.BaseStandard.Interfaces.Mobile;
using System;
using System.Collections.Generic;
using System.Text;

namespace FmtMauiBallistic.Services
{
    public class MapLayerManagementService : IMapLayersManagementController
    {
        private bool disposedValue;
        string urlInitials = $"{FmtApiUrls.BaseUrl}/api/mobile/v1/maplayermanagementmobapp";

       public async Task<MapTrackingLayerApiResponse?> GetUserAllowedLayers()
        {
            try
            {
                string url = $"{urlInitials}/getuserallowedlayers/";
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    return await gw.GetDataFromInternetApiAsync<MapTrackingLayerApiResponse>(url).ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message} :{ReturnType.Default}");
            }
        }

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
        // ~MapLayerManagementService()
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
    }
}

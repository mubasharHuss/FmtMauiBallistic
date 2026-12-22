using FalconMegaSolutions.BaseStandard.Entity;
using FalconMegaSolutions.BaseStandard.Interfaces.Mobile;
using Microsoft.Maui;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FmtMauiBallistic.Services
{

    public class AssetTrackingService : IAssetTrackingController
    {
        string urlInitials = $"{FmtApiUrls.BaseUrl}/api/mobile/v1/assettrackingmobapp";
        public async Task<List<AssetPositionMessage>?> GetAssetPositions(Guid assetGuid, int numberofRows)
        {
            var positions = new List<AssetPositionMessage>();
            try
            {
                string url = $"{urlInitials}/getassetPositions/{assetGuid}/{numberofRows}";
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    positions = await gw.GetDataFromInternetApiOrCasheAsync<List<AssetPositionMessage>>(url);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message} :{ReturnType.Default}");
            }
            return positions;
        }

        public async Task<MarkerWeatherDetails?> GetMarkerWeatherDetailsByReturnMessageIndex(int returnMessageIndex, bool shouldShowRouteStatistics)
        {
            MarkerWeatherDetails markerDetails = new();
            try
            {
                string url = $"{urlInitials}/getmarkerweatherdetailsbyreturnmessageindex/{returnMessageIndex}/{shouldShowRouteStatistics}";
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    markerDetails = await gw.GetDataFromInternetApiAsync<MarkerWeatherDetails>(url);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message} :{ReturnType.Default}");
            }
            return markerDetails;
        }

        public async Task<List<AssetPositionMessageWithProximity>?> GetAllAssetPosition()
        {
            List<AssetPositionMessageWithProximity> allAssetPositions = new();
            try
            {
                string url = $"{urlInitials}/getallassetposition";
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    allAssetPositions = await gw.GetDataFromInternetApiOrCasheAsync<List<AssetPositionMessageWithProximity>>(url);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message} :{ReturnType.Default}");
            }
            return allAssetPositions;
        }

        public async Task<List<AssetPositionMessage>?> GetAssetPositionByDateInterval(Guid assetGuid, string fromDate, string toDate)
        {
            List<AssetPositionMessage> positions = new();
            try
            {
                string url = $"{urlInitials}/getassetpositionsbydateinterval/{assetGuid}/{fromDate}/{toDate}";
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    positions = await gw.GetDataFromInternetApiOrCasheAsync<List<AssetPositionMessage>>(url);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message} :{ReturnType.Default}");
            }
            return positions;
        }

        #region Disposed_Method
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

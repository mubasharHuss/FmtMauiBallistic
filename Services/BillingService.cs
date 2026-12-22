using FalconMegaSolutions.BaseStandard.Entities;
using FalconMegaSolutions.BaseStandard.Interfaces.Mobile;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace FmtMauiBallistic.Services
{
    public class BillingService : IBillingController
    {
        string urlInitials = $"{FmtApiUrls.BaseUrl}/api/mobile/v1/billingmobapp";

        public async Task<decimal> GetBillalbeUserCurrentFmtUnitsBalance(Guid ug)
        {
            decimal currentFmtUnits = 0;
            try
            {
                string url = $"{urlInitials}/getbillalbeusercurrentfmtunitsbalance/{ug}";
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    currentFmtUnits = await gw.GetDataFromInternetApiAsync<decimal>(url);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return currentFmtUnits;
        }

        public async Task<ForwardMessageActionResult?> SellFmtAirTimeUnits(Guid ug, int numberOfUnits)
        {
            ForwardMessageActionResult status = new ForwardMessageActionResult();
            try
            {
                string url = $"{urlInitials}/sellfmtairtimeunits/{ug}/{numberOfUnits}";
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    status = await gw.GetDataFromInternetApiAsync<ForwardMessageActionResult>(url);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return status;
        }

        public async Task<ClosingMonthBalanceDetail?> GetClosingMonthBalanceDetails(Guid ug)
        {
            ClosingMonthBalanceDetail closingBalanceDetail = new ClosingMonthBalanceDetail();
            try
            {
                string url = $"{urlInitials}/getclosingmonthbalancedetails/{ug}";
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    closingBalanceDetail = await gw.GetDataFromInternetApiAsync<ClosingMonthBalanceDetail>(url);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return closingBalanceDetail;
        }

        public async Task<List<FmtUnitTransaction>?> GetAirtimeHistory(Guid ug, DateTime fromDate, DateTime toDate)
        {
            List<FmtUnitTransaction> transactions = new List<FmtUnitTransaction>();
            try
            {
                DateTimeOffset dto = new DateTimeOffset(fromDate);
                long epochFromDate = dto.ToUnixTimeSeconds();
                
                dto = new DateTimeOffset(toDate);
                long epochToDate = dto.ToUnixTimeSeconds();

                string url = $"{urlInitials}/gettransactionhistory/{ug}/{epochFromDate}/{epochToDate}";
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    transactions = await gw.GetDataFromInternetApiAsync<List<FmtUnitTransaction>>(url);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return transactions;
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

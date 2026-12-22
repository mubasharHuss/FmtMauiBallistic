
using CommunityToolkit.Mvvm.ComponentModel;

namespace FmtMauiBallistic.Models
{
    public class BillingHistoryModel
    {
        public string AssetName { get; set; }
        public int AssetID { get; set; }
        public decimal TotalUnitBalance { get; set; }
        public List<TransactionSummary> Transactions { get; set; }

        public class TransactionSummary
        {
            public string TransactionType { get; set; }
            public string TransactionID { get; set; }
            public string TransactionTypeName { get; set; }
            public decimal TransactionUnits { get; set; }
        }
    }

    public class BillingTransactonModel
    {
        public DateTime? TransactionDate { get; set; }

        public List<TransactionDetail> TrasactionDetailList { get; set; }
    }

    public class TransactionDetail
    {
        public int UnitsItemTypeIndex { get; set; }
        public string CreditItemType { get; set; }
        public decimal Units { get; set; }
        public string AssetName { get; set; }
        public string CompanyName { get; set; }
        public Color ItemBackGroundColor { get; set; }
    }
}

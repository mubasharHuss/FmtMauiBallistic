using CommunityToolkit.Mvvm.ComponentModel;
using FalconMegaSolutions.BaseStandard.Entities;

namespace FmtMauiBallistic.Models
{


    public partial class AssetModel : ObservableObject
    {
        [ObservableProperty]
        public partial int AssetID { get; set; }

        [ObservableProperty]
        public partial Guid AssetGuid { get; set; }

        [ObservableProperty]
        public partial string AssetName { get; set; }

        [ObservableProperty]
        public partial Guid MasterUserID { get; set; }

        [ObservableProperty]
        public partial string MobileID { get; set; }

        [ObservableProperty]
        public partial Guid AccountManagerID { get; set; }

        [ObservableProperty]
        public partial string AssetNameAndMobileID { get; set; }
        [ObservableProperty]
        public partial DateTime MessageUTC { get; set; }
        [ObservableProperty]
        public partial string ReceiveUTCString { get; set; } 
        [ObservableProperty]
        public partial string PositionMessageTypeName { get; set; }
        [ObservableProperty]
        public partial string NetworkTypeDisplayName { get; set; }

        [ObservableProperty]
        public partial IEnumerable<AssetsAssociatedService> AssetsAssociatedServices { get; set; }
    }
}
using CommunityToolkit.Mvvm.ComponentModel;
using FalconMegaSolutions.BaseStandard.Entities;
using FalconMegaSolutions.BaseStandard.Entity;
using FmtMauiBallistic.Models;
using FmtMauiBallistic.Services;
using System.Collections.ObjectModel;

namespace FmtMauiBallistic.ViewModel
{
    public partial class AisManageAssetServiceViewModel : BaseViewModel
    {
        bool _isInitialized = false;
        public Guid _ag;
        public AisManageAssetServiceViewModel(Guid ag)
        {
            GetAssetAisDetail(ag).GetAwaiter();
        }

        [ObservableProperty]
        public partial ObservableCollection<AssetModel> AssetList { get; set; } = new();

        public ObservableCollection<AssetModel> assets { get; set; } = new(); // normal property

        [ObservableProperty]
        public partial string StatusLabel { get; set; } = "";

        [ObservableProperty]
        public partial string DurationLabel { get; set; } = "";

        [ObservableProperty]
        public partial string SelectedNoOfMonths { get; set; } = "3";

        [ObservableProperty]
        public partial string BtnAddOrUpdateText { get; set; } = "";

        [ObservableProperty]
        public partial bool IsNotAdded { get; set; } = false;

        [ObservableProperty]
        public partial bool IsDisableActionApplicable { get; set; } = false;

        [ObservableProperty]
        public partial AisServiceDetailEntity ServiceDetail { get; set; } = new();



        public async Task InitializeAsync()
        {
            if (_isInitialized)
                return;

            _isInitialized = true;
        }
        public async Task GetAssetAisDetail(Guid ag)
        {
            try
            {
                using(AisService service = new AisService())
                {
                    var result = await service.GetDetailToAddAisServiceToAsset(ag);

                    if(result == null)
                    {
                        await Shell.Current.DisplayAlertAsync("Error", "Could not get asset detail to add AIS Service. Try again later.", "OK");
                    }
                    else
                    {
                        ServiceDetail = result;
                        DurationLabel = "Add Duration By";
                        BtnAddOrUpdateText = "Update Service";
                        IsDisableActionApplicable = true;
                        if (result.IsServiceEnabled == null)
                        {
                            StatusLabel = "Ais Service is NOT Enabled for this asset";
                            BtnAddOrUpdateText = "Add Service";
                            IsNotAdded = true;
                            IsDisableActionApplicable = false;
                        }
                            
                        else if (result.IsServiceEnabled == false)
                            StatusLabel = "Ais Service is disabled for this asset";
                        else
                        {
                            if(result.ServiceExpiresOn != null)
                            {
                                if (result.ServiceExpiresOn < DateTime.UtcNow)
                                    StatusLabel = "Ais Service of this asset is Expired";
                            }
                            else
                            {
                                DurationLabel = "Increase Duration";
                            }
                        }
                    }
                }
            }
            catch(Exception)
            {
                await Shell.Current.DisplayAlertAsync("Exceptional Error!", "Operation failed! Please contact system admin.", "OK");
            }
        }
    }    
}

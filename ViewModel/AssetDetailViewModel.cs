using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FalconMegaSolutions.BaseStandard.Entities;
using FalconMegaSolutions.BaseStandard.Enums;
using FalconMegaSolutions.BaseStandard.Interfaces.Mobile;
using FmtMauiBallistic.Models;
using FmtMauiBallistic.Services;
using FmtMauiBallistic.Views;

namespace FmtMauiBallistic.ViewModel
{
    public partial class AssetDetailViewModel : BaseViewModel
    {

        public AssetDetailViewModel(AssetModel model)
        {
            GetAssetDetailAsync(model.AssetGuid);
        }

        #region ObservableProperty
        [ObservableProperty]
        public partial StandardHeaderCardModel Header { get; set; } = new();
        [ObservableProperty]
        public partial AssetDetail SelectedAsset { get; set; }

        [ObservableProperty]
        public partial AssetTerminal? SelectedAssetTerminal { get; set; }

        [ObservableProperty]
        public partial string HomePort { get; set; }

        [ObservableProperty]
        public partial string Accomodation { get; set; }

        [ObservableProperty]
        public partial string Classification { get; set; }

        [ObservableProperty]
        public partial string Text { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string AssetCategory { get; set; }

        [ObservableProperty]
        public partial string SerialNumberOrMobileID { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string SatelliteGatewayAccount { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string DeactivationReason { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string ActivationStatus { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string StatusInfoColor { get; set; } = string.Empty;

        [ObservableProperty]
        public partial bool ImnVisibility { get; set; }

        [ObservableProperty]
        public partial bool SatelliteGatewayVisibility { get; set; }

        [ObservableProperty]
        public partial bool HardwareVersionVisibility { get; set; }

        [ObservableProperty]
        public partial bool SsasStatusVisibility { get; set; }

        [ObservableProperty]
        public partial bool SsasStatusLabelVisibility { get; set; }

        [ObservableProperty]
        public partial bool SsasSuspendedInfoVisibility { get; set; }

        [ObservableProperty]
        public partial string SsasStatus { get; set; }

        [ObservableProperty]
        public partial string PositionIntervalDetail { get; set; }

        [ObservableProperty]
        public partial ImageSource SsasStatusImageSource { get; set; }

        [ObservableProperty]
        public partial ImageSource ActivationStatusImageSource { get; set; }
        #endregion

        async void GetAssetDetailAsync(Guid assetGuid)
        {
            IsBusy = true;
            try
            {
                using (IAssetGateway gw = new AssetService())
                {
                    var response = await gw.GetAssetByAssetGuidAsync(assetGuid);
                    if (response != null)
                    {
                        SelectedAsset = response;
                        Classification = response.Classification == null ? "Undefined" : response.Classification;
                        HomePort = response.HomePort == null ? "N.A" : response.HomePort;
                        Accomodation = response.Accomodation == null ? "N.A" : response.Accomodation;

                        var terminalResponse = await gw.GetAssetTerminalByAssetGuidAsync(assetGuid);
                        if (terminalResponse != null)
                        {
                            SelectedAssetTerminal = terminalResponse;
                            if (terminalResponse.PositionReportIntervalInMinutes != null)
                            {
                                var intervalHours = terminalResponse.PositionReportIntervalInMinutes / 60;
                                if (intervalHours > 0)
                                {
                                    var positionCount = 24 / intervalHours;
                                    PositionIntervalDetail = $@"Time: {terminalResponse.PositionReportIntervalInMinutes} Min(s); ({intervalHours}h-00m); {positionCount} Positions per day Distance: {terminalResponse.AprDistance} NM Set by {terminalResponse.PositionIntervalModifiedBy} On {terminalResponse.PositionIntervalModifiedOnFormated}";
                                }
                                else
                                {
                                    PositionIntervalDetail = "N.A";
                                }
                            }

                            if (terminalResponse.TerminalServiceProvider == (short)SbdTrackingServiceProviders.OrbComm_IDP_FMT)
                            {
                                Text = "Mobile ID";
                                SerialNumberOrMobileID = terminalResponse.MobileID;

                                ImnVisibility = false;
                                SatelliteGatewayVisibility = true;
                                HardwareVersionVisibility = true;
                            }
                            else
                            {
                                Text = "Serial Number";
                                SerialNumberOrMobileID = terminalResponse.TerminalSerialNumber;

                                ImnVisibility = true;
                                SatelliteGatewayVisibility = false;
                                HardwareVersionVisibility = false;
                            }

                            SelectedAssetTerminal.PowerPackHardwareVersion = !string.IsNullOrEmpty(terminalResponse.PowerPackHardwareVersion) ? terminalResponse.PowerPackHardwareVersion : "unkown";

                            DeactivationReason = (terminalResponse.DeactivationReasonIndex != null ? ((TerminalDeactivationReason)terminalResponse.DeactivationReasonIndex).ToString() : "NA");

                            if (terminalResponse.FmtActivationCode == (short)FmtActivationStatus.Active)
                            {
                                SsasStatusVisibility = true;
                                SsasSuspendedInfoVisibility = false;
                                SsasStatusLabelVisibility = true;
                                StatusInfoColor = "Green";
                                ActivationStatus = "Activated";
                                ActivationStatusImageSource = ImageSource.FromResource("FmtMauiBallistic.Resources.Images.green.png");

                                if (terminalResponse.IsSsasServiceSuspended.HasValue && terminalResponse.IsSsasServiceSuspended == true)
                                {
                                    SsasSuspendedInfoVisibility = true;
                                    SsasStatusVisibility = false;
                                    string unSuspendsOn = "";
                                    string SuspendedOn = "";
                                    string suspendedBy = "";
                                    if (terminalResponse.SsasServiceUnsuspendDataTime.HasValue)
                                        unSuspendsOn = " till " + terminalResponse.SsasServiceUnsuspendDataTime.Value.ToString("dd-MMM-yyyy HH:mm");
                                    if (terminalResponse.SsasSuspendedOn.HasValue)
                                        SuspendedOn = " on " + terminalResponse.SsasSuspendedOn.Value.ToString("dd-MMM-yyyy HH:mm");
                                    if (!string.IsNullOrEmpty(terminalResponse.SsasSuspendedBy))
                                        suspendedBy = " by " + terminalResponse.SsasSuspendedBy;
                                    SsasStatus = "Suspended" + suspendedBy + SuspendedOn + unSuspendsOn;
                                }
                                else
                                {
                                    if (terminalResponse.IsWebSetTestModeON != true && terminalResponse.SsasLastAlertType == (short)NotificationSettingReportType.Ship_Security_Alert)
                                    {
                                        SsasStatus = "SSAS Alert";
                                        SsasStatusImageSource = ImageSource.FromResource("FmtMauiBallistic.Resources.Images.panic_red.png");
                                    }
                                    else if (terminalResponse.IsWebSetTestModeON == true)
                                    {
                                        SsasStatus = "SSAS Test Mode";
                                        SsasStatusImageSource = ImageSource.FromResource("FmtMauiBallistic.Resources.Images.orangecircle.png");
                                        SsasStatusImageSource = "orangecircle.png";
                                    }
                                    else
                                    {
                                        SsasStatus = "Normal";
                                        SsasStatusImageSource = ImageSource.FromResource("FmtMauiBallistic.Resources.Images.green.png");
                                    }
                                }
                            }
                            else
                            {
                                SsasStatusVisibility = false;
                                StatusInfoColor = "Red";
                                ActivationStatus = "De-activated";
                                ActivationStatusImageSource = ImageSource.FromResource("FmtMauiBallistic.Resources.Images.delete.png");
                            }
                        }
                        else
                        {
                            SelectedAssetTerminal = null;
                        }

                        Header = new StandardHeaderCardModel
                        {
                            Heading = SelectedAsset.AssetName,
                            PrimaryLabel = SelectedAsset.AssetTypeName,
                            SecondaryLabel = SelectedAsset.AssetCategory == 1 ? "Sea Asset" : "Land Asset",
                            IconGlyph = Application.Current?.Resources["IconShip"]?.ToString() ?? string.Empty
                        };
                    }
                    else
                    {
                        NetworkAccess accessType = Connectivity.Current.NetworkAccess;
                        if (accessType != NetworkAccess.Internet)
                        {
                            await Shell.Current.DisplayAlertAsync("Error", "Please check your internet connection.", "OK");
                        }
                        else
                        {
                            await Shell.Current.DisplayAlertAsync("Error", "Please check your internet connection and try again.", "OK");
                        }
                    }
                }
                IsBusy = false;
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK", FlowDirection.LeftToRight);
            }
        }

        [RelayCommand]
        public async Task BtnMapClicked()
        {
            await Shell.Current.Navigation.PushAsync(new MapView(new AssetBase() { AssetGuid = SelectedAsset.AssetGuid, AssetName = SelectedAsset.AssetName }));
        }


        [RelayCommand]
        public async Task NotificationSetting()
        {
            await Shell.Current.Navigation.PushAsync(new FmtNotificationView(new FmtNotificationViewModel(new AssetModel() { AssetGuid = SelectedAsset.AssetGuid })));
        }
    }
}

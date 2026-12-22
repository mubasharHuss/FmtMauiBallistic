using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FalconMegaSolutions.BaseStandard.Entities;
using FalconMegaSolutions.BaseStandard.Enums;
using FmtMauiBallistic.Services;
using FmtMauiBallistic.Views;
using FmtMauiBallistic.Models;

namespace FmtMauiBallistic.ViewModel
{
    public partial class NauticalChartsAssetServiceViewModel : BaseViewModel
    {
        bool ShouldShowRefreshing = false;
        Guid ag = Guid.Empty;
        public NauticalChartsAssetServiceViewModel(Guid assetGuid)
        {
            if(assetGuid != Guid.Empty)
            {
                getAssetNauticalChartsServiceDetail(assetGuid).GetAwaiter();
                ag = assetGuid;
            }
        }

        [ObservableProperty]
        public partial NauticalChartServiceDetail ServiceDetail { get; set; } = new();

        [ObservableProperty]
        public partial string ServiceStatus { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string StatusChangedOnLabel { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string BtnEnableOrDisableText { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string ServiceStatusChangeOnStr { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string ServiceExpiresOnDatetimeStr { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string StatusLabelColor { get; set; } = string.Empty;
        [ObservableProperty]
        public partial string UnsuccessfulMessage { get; set; } = string.Empty;
        [ObservableProperty]
        public partial bool IsAssetActive { get; set; } = false;
        [ObservableProperty]
        public partial bool IsAssetNotActiveOrError { get; set; } = false;

        private async Task getAssetNauticalChartsServiceDetail(Guid assetGuid)
        {
            NauticalChartsService service = new NauticalChartsService();

            var detail = await service.GetSingleAssetNauticalChartsServiceDetail(assetGuid);
            setUiAsPerApiResult(detail);
        }

        [RelayCommand]
        public async Task EnableOrDisableServiceClicked()
        {
            Console.WriteLine("In");
            try
            {
                if (!ShouldShowRefreshing)
                    IsBusy = true;

                NauticalChartsService service = new NauticalChartsService();
                NauticalChartServiceDetail? result = new NauticalChartServiceDetail();

                if (ServiceDetail.IsServiceEnabled.HasValue)
                {
                    result = await service.EnableOrDisableSingleAssetNauticalChartsService(ServiceDetail.AssetIndex, ServiceDetail.IsServiceEnabled.Value);
                    setUiAsPerApiResult(result);
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK", FlowDirection.LeftToRight).ConfigureAwait(false);
            }
            finally
            {
                IsBusy = false;
                ShouldShowRefreshing = false;
            }
        }

        private void setUiAsPerApiResult(NauticalChartServiceDetail? detail)
        {
            if(detail != null)
            {
                ServiceDetail = detail;
                if (ServiceDetail.OperationResult == OperationResult.Failed)
                {
                    IsAssetNotActiveOrError = true;

                    if (ServiceDetail.TerminalActivationStatus == (short)FmtActivationStatus.NotActive)
                        UnsuccessfulMessage = ServiceDetail.Message;
                    else
                    {
                        if (!string.IsNullOrEmpty(ServiceDetail.ErrorDetail))
                            UnsuccessfulMessage = ServiceDetail.ErrorDetail;
                        else
                            UnsuccessfulMessage = ServiceDetail.Message;
                    }
                }
                else
                {
                    IsAssetActive = true;
                    if (detail.IsServiceEnabled.HasValue)
                    {
                        if (detail.IsServiceEnabled == false)
                        {
                            ServiceStatus = "Disabled";
                            StatusChangedOnLabel = "Last Disabled On";
                            BtnEnableOrDisableText = "Enable";
                            StatusLabelColor = "Red";
                        }
                        else
                        {
                            if (ServiceDetail.ServiceExpiresOn > DateTime.UtcNow)
                            {
                                ServiceStatus = "Enabled";
                                StatusChangedOnLabel = "Last Enabled On";
                                BtnEnableOrDisableText = "Disable";
                                StatusLabelColor = "Green";
                            }
                            else
                            {
                                ServiceStatus = "Expired";
                                StatusChangedOnLabel = "Last Enabled On";
                                BtnEnableOrDisableText = "Disable";
                                StatusLabelColor = "Orange";
                            }

                        }

                        ServiceStatusChangeOnStr = detail.ServiceEnabledChangedOn != null ? detail.ServiceEnabledChangedOn.Value.ToString("dd-MMM-yyyy HH:mm") + " By " + detail.ServiceEnabledChangedBy : "NA";
                        ServiceExpiresOnDatetimeStr = detail.ServiceExpiresOn.HasValue ? detail.ServiceExpiresOn.Value.ToString("dd-MMM-yyyy HH:mm") : "NA";
                    }
                }                
            }
        }

        [RelayCommand]
        async Task GotoAssetDetail ()
        {
            AssetModel model = new AssetModel()
            {
                AssetGuid = ag
            };
            await Shell.Current.Navigation.PushAsync(new AssetDetailView(new AssetDetailViewModel(model)));
        }

        [RelayCommand]
        async Task CancelDecision()
        {
            await Shell.Current.Navigation.PopAsync();
        }
    }
}

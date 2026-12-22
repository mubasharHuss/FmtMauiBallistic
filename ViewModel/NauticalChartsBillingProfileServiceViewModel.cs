using CommunityToolkit.Mvvm.ComponentModel;
using FalconMegaSolutions.BaseStandard.Entities;
using FalconMegaSolutions.BaseStandard.Entity;
using FalconMegaSolutions.BaseStandard.Enums;
using FmtMauiBallistic.Models;
using FmtMauiBallistic.Services;
using FmtMauiBallistic.Views;
using System.Collections.ObjectModel;

namespace FmtMauiBallistic.ViewModel
{
    public partial class NauticalChartsBillingProfileServiceViewModel : BaseViewModel
    {
        public Guid userGuid;
        public int demoAssetIndex;
        public List<BillingProfileNotificationSettings> recipientList = new();
        public NauticalChartsBillingProfileServiceViewModel(Guid ug)
        {
            userGuid = ug;            
        }

        #region Observable Properties

        [ObservableProperty]
        public partial NauticalChartServiceDetail ServiceDetail { get; set; } = new NauticalChartServiceDetail();

        [ObservableProperty]
        public partial StandardHeaderCardModel Header { get; set; } = new();

        [ObservableProperty]
        public partial bool IsEnabled { get; set; } = false;
        [ObservableProperty]
        public partial bool ShowNotEnabledDetail { get; set; } = false;

        [ObservableProperty]
        public partial bool IsNotAdded { get; set; } = false;

        [ObservableProperty]
        public partial bool IsDisabled { get; set; } = false;

        [ObservableProperty]
        public partial bool IsExpired { get; set; } = false;

        [ObservableProperty]
        public partial bool IsDisableActionApplicable { get; set; } = false;

        [ObservableProperty]
        public partial bool IsAssetListPopulated { get; set; } = false;

        [ObservableProperty]
        public partial bool ShouldShowNoAssetMessage { get; set; } = false;

        [ObservableProperty]
        public partial List<AssetBase> AssetsForDemoList { get; set; } = new();

        [ObservableProperty]
        public partial string ServiceExpiresOnStr { get; set; } = "";

        [ObservableProperty]
        public partial string ServiceType { get; set; } = "";

        [ObservableProperty]
        public partial string BtnAddOrUpdateText { get; set; } = "";

        [ObservableProperty]
        public partial string CurrentServiceDetailMessage { get; set; } = "";

        [ObservableProperty]
        public partial string SelectedNoOfMonths { get; set; } = "";
        [ObservableProperty]
        public partial ObservableCollection<BillingProfileNotificationSettings> AllRecipientList { get; set; } = new();

        #endregion

        #region Internal Methods

        public async Task InitializeAsync()
        {
            try
            {
                await getBillingProfileNauticalChartsDetail(userGuid);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex); 
            }
        }

        async Task checkServiceCurrentStatus(NauticalChartServiceDetail? res)
        {
            IsBusy = true;
            BtnAddOrUpdateText = "\u271A Add Service";
            CurrentServiceDetailMessage = "Nautical Charts Service is NOT enabled for this customer!";

            if (res != null)
            {
                if(res.AssetListForDemoAssetSelection != null && res.AssetListForDemoAssetSelection.Count > 0)
                    AssetsForDemoList = res.AssetListForDemoAssetSelection;

                if (res.ActiveTrackingAssetListCount <= 0)
                    ShouldShowNoAssetMessage = true;
                else
                {
                    IsAssetListPopulated = !(res.IsAssetListEmpty != null ? res.IsAssetListEmpty.Value : false);
                    IsAssetListPopulated = !(res.IsAssetListEmpty != null ? res.IsAssetListEmpty.Value : false); 
                    ShouldShowNoAssetMessage = !IsAssetListPopulated;
                    recipientList.Clear();
                    AllRecipientList.Clear();

                    if (res.NotificationRecipientsList != null)
                    {
                        foreach(var s in res.NotificationRecipientsList)
                        {
                            AllRecipientList.Add(s);
                        }
                        recipientList = res.NotificationRecipientsList;
                    }
                        

                    SelectedNoOfMonths = res.NumberOfMonthsForService.ToString();

                    if (res.OperationResult == OperationResult.NotFound)
                    {
                        IsNotAdded = true;
                        ShowNotEnabledDetail = true;
                        ServiceDetail = res;
                        if (ServiceDetail.ServiceUnitCharges == null)
                            ServiceDetail.ServiceUnitCharges = 90;
                    }
                    else if (res.OperationResult == OperationResult.Successful)
                    {
                        string secondaryHeaderLabel = "Status: Enabled";
                        ImageSource? secondayHeaderImage = ImageSource.FromResource("FmtMauiBallistic.Resources.Images.green.png");

                        if (res.IsServiceOnDemo.HasValue && res.IsServiceOnDemo == true)
                            ServiceType = "Demo";
                        else
                            ServiceType = "Add-On";

                        ServiceDetail = res;

                        if (ServiceDetail.ServiceUnitCharges == null)
                            ServiceDetail.ServiceUnitCharges = 90;

                        if (res.ServiceExpiresOn.HasValue)
                            ServiceExpiresOnStr = res.ServiceExpiresOn.Value.ToString("dd-MMM-yyyy HH:mm");

                        if (res.IsServiceEnabled.HasValue)
                        {
                            if (res.IsServiceEnabled != true) // disabled
                            {
                                IsDisabled = true;
                                BtnAddOrUpdateText = "Enable";
                                ShowNotEnabledDetail = true;
                                //secondaryHeaderLabel = "Status: Disabled";
                                //secondayHeaderImage = ImageSource.FromResource("FmtMauiBallistic.Resources.Images.panic_red.png");

                                CurrentServiceDetailMessage = "Nautical Charts Service is NOT enabled for this customer!";
                            }
                            else //enabled
                            {
                                IsDisableActionApplicable = true;
                                if (res.ServiceExpiresOn.HasValue && res.ServiceExpiresOn > DateTime.UtcNow) //active
                                    IsEnabled = true;

                                else //expired
                                {
                                    ShowNotEnabledDetail = true;
                                    IsExpired = true;
                                    CurrentServiceDetailMessage = "Nautical Charts Service has expired on " + ServiceExpiresOnStr;
                                    //secondaryHeaderLabel = "Status: Expired";
                                    //secondayHeaderImage = ImageSource.FromResource("FmtMauiBallistic.Resources.Images.orangecircle.png");
                                }
                                BtnAddOrUpdateText = "Update";
                            }

                            Header = new StandardHeaderCardModel
                            {
                                Heading = ServiceDetail.CompanyName,
                                HeadingSuffix = " -- " + ServiceDetail.LoginId,
                                PrimaryLabel = "Active Assets: " + ServiceDetail.ActiveTrackingAssetListCount,
                                SecondaryLabelIsVisible = true,
                                IconGlyph = Application.Current?.Resources["IconUser"]?.ToString() ?? string.Empty,
                                SecondaryLabel = secondaryHeaderLabel,
                                SecondaryLabelSuffixImage = secondayHeaderImage
                            };
                        }
                        else
                        {
                            ShowNotEnabledDetail = true;
                        }
                    }
                    else
                    {
                        if (res.OperationResult != OperationResult.NotFound)
                            await Shell.Current.DisplayAlertAsync("Error: Operation Failed!", res.Message, "OK", FlowDirection.LeftToRight);

                        if (res.IsServiceEnabled == null)
                        {
                            ShowNotEnabledDetail = true;
                            IsNotAdded = true;
                        }
                            
                        else if (res.IsServiceEnabled == true)
                        {
                            if (res.ServiceExpiresOn > DateTime.UtcNow)
                                IsEnabled = true;
                            else
                                IsExpired = true;
                        }
                        else
                            IsDisabled = true;
                    }
                }
            }
            else  //not added
                IsNotAdded = true;
            
            IsBusy = false;
        }
        async Task getBillingProfileNauticalChartsDetail(Guid ug)
        {
            using (NauticalChartsService service = new NauticalChartsService())
            {
                var response = await service.GetBillingProfileNauticalChartsServiceDetail(ug);
                await checkServiceCurrentStatus(response);
            }
        }
        
        #endregion

        public async Task getNauticalChartsServiceActionConfirmationFromUser(string updatedRecipientStr, FmtServiceStatus requestedAction)
        {
            if (requestedAction == FmtServiceStatus.Enabled)
            {
                if (IsNotAdded == false)
                    ServiceDetail.IsServiceAlreadyAdded = true;

                ServiceDetail.ServiceStatus = FmtServiceStatus.Enabled.ToString();
            }
            else if (requestedAction == FmtServiceStatus.Disabled)
            {
                ServiceDetail.ServiceStatus = FmtServiceStatus.Disabled.ToString();
            }
            else if (requestedAction == FmtServiceStatus.Updated)
            {
                ServiceDetail.ServiceStatus = FmtServiceStatus.Updated.ToString();
                ServiceDetail.PreviousExpiryOn = ServiceDetail.PreviousExpiryOn;
            }
            else if (requestedAction == FmtServiceStatus.Demo) 
            {
                ServiceDetail.AssetIndex = demoAssetIndex;
                ServiceDetail.ServiceStatus = FmtServiceStatus.Demo.ToString();
            }

            ServiceDetail.MasterUserID = userGuid;
            ServiceDetail.RecipientIndexesStr = updatedRecipientStr;
           

            await Shell.Current.Navigation.PushAsync(new NauticalChartsServiceActionConfirmationView(new NauticalChartsServiceActionConfirmationModel(ServiceDetail,updatedRecipientStr)));
        }
    }
}

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FalconMegaSolutions.BaseStandard.Entities;
using FalconMegaSolutions.BaseStandard.Enums;
using FalconMegaSolutions.BaseStandard.Interfaces.Mobile;
using FmtMauiBallistic.Services;
using FmtMauiBallistic.Views;

namespace FmtMauiBallistic.ViewModel
{
    public partial class BillingSummaryViewModel : BaseViewModel
    {
        private Guid _ug;
        public BillingSummaryViewModel()
        {
            _ug = Guid.Empty;
            getBillingDetail(_ug);
        }

        public BillingSummaryViewModel(Guid uGuid)
        {
            _ug = uGuid;
            getBillingDetail(_ug);
        }

        public static string billingMonth = "(" + DateTime.UtcNow.ToString("MMM") + " " + DateTime.UtcNow.Year + ")";

        public List<KeyValuePair<string, decimal>> purchases = new List<KeyValuePair<string, decimal>>();

        [ObservableProperty]
        public partial ClosingMonthBalanceDetail BillingDetail { get; set; } = new();

        [ObservableProperty]
        public partial bool IsFleetAccount { get; set; } = true;

        [ObservableProperty]
        public partial string UnitsSoldOrUsageLabelTitle { get; set; } = string.Empty;

        [ObservableProperty]
        public partial Color TextColorPerWarning { get; set; }
        [ObservableProperty]
        public partial bool ShowSummaryMessage { get; set; } = false;

        async void getBillingDetail(Guid ug)
        {
            try
            {
                using (IBillingController bw = new BillingService())
                {
                    ClosingMonthBalanceDetail res = new ClosingMonthBalanceDetail();

                    res = await bw.GetClosingMonthBalanceDetails(ug);

                    if (res != null && res.BillingUserProfile != null)
                    {
                        BillingDetail = res;
                        if (!string.IsNullOrEmpty(res.SumaryMessage))
                            ShowSummaryMessage = true;
                        TextColorPerWarning = Color.Parse("lightgreen");
                        purchases = res.ThisMonthPurchaseOrCreditEarned;

                        if (res.CurrentBalance < res.BillingUserProfile.CriticalLimit || res.CurrentBalance <= 0)
                        {
                            TextColorPerWarning = (Color)Application.Current.Resources["RemoveOrDeleteBtnColor"];
                        }
                        else
                        {
                            TextColorPerWarning = Color.Parse("Orange");
                        }

                        if (res.BillingUserProfile.FmtBillingAccountTypeIndex == (short)FmtBillingUserAccountType.FleetAccount)
                        {
                            IsFleetAccount = true;
                            UnitsSoldOrUsageLabelTitle = "Usage till Date";
                        }
                        else
                        {
                            IsFleetAccount = false;
                            UnitsSoldOrUsageLabelTitle = "Units Sold till Date";
                        }
                    }
                    else
                    {
                        await Shell.Current.DisplayAlertAsync("Error", "Could not get Billing Summary! Contact System Admin.", "OK");
                    }
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK", FlowDirection.LeftToRight);
            }

        }

        [RelayCommand]
        public async Task ShowAirtimeHistory()
        {
            await Shell.Current.Navigation.PushAsync(new BillingAirtimeHistoryView(new BillingAirtimeHistoryViewModel(_ug)));
        }
    }
}

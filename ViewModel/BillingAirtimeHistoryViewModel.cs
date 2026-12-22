using ClosedXML.Excel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FmtMauiBallistic.Models;
using FmtMauiBallistic.Services;
using Microsoft.Maui.Controls.PlatformConfiguration;
using System.Collections.ObjectModel;
using static FmtMauiBallistic.Models.BillingHistoryModel;

namespace FmtMauiBallistic.ViewModel
{
    public partial class BillingAirtimeHistoryViewModel : BaseViewModel
    {
        public Guid _ug;
        public BillingAirtimeHistoryViewModel(Guid ug)
        {
            _ug = ug;
        }

        public ObservableCollection<BillingHistoryModel> TransactionList { get; set; }  = new();
        public ObservableCollection<BillingTransactonModel> AllTransactionsForDetail { get; set; }  = new();

        [ObservableProperty]
        public partial string TotalCurrentBalance { get; set; } = string.Empty;
        [ObservableProperty]
        public partial string NoTransactionMessage { get; set; } = string.Empty;
        [ObservableProperty]
        public partial bool ShowTransactionList { get; set; } = false;
        [ObservableProperty]
        public partial bool ShowDetailList { get; set; } = false;
        [ObservableProperty]
        public partial bool ShowNoTransactionMessage{ get; set; } = false;
        [ObservableProperty]
        public partial bool IsIndicatorBusy { get; set; } = false;
        
        public async Task getAirtimeHistoryOfThisCustomer(Guid ug, DateTime from, DateTime to)
        {
            IsIndicatorBusy = true;
            try
            {
                using (BillingService service = new BillingService())
                {
                    TransactionList.Clear();
                    var response = await service.GetAirtimeHistory(ug, from, to);

                    if (response != null && response.Count > 0)
                    {
                        var groupedBillingHistory = response.GroupBy(x => new
                        {
                            x.AssetIndex,
                            x.AssetName
                        })
                            .Select(v => new BillingHistoryModel
                            {
                                AssetName = !string.IsNullOrEmpty(v.Key.AssetName) ? v.Key.AssetName : "Transaction",
                                TotalUnitBalance = Math.Round((decimal)v.Sum(x => x.Units), 0),

                                Transactions = v.GroupBy(t => t.CreditItemType)
                                .Select(t => new TransactionSummary
                                {
                                    TransactionType = t.Key,
                                    TransactionUnits = Math.Round((decimal)t.Sum(x => x.Units), 0)
                                }).OrderByDescending(x => x.TransactionUnits).ToList()

                            }).OrderByDescending(x => x.TotalUnitBalance).ToList();

                        if (groupedBillingHistory != null && groupedBillingHistory.Count > 0)
                        {
                            foreach (var item in groupedBillingHistory)
                            {
                                TransactionList.Add(item);
                            }
                        }

                        var groupedTransactions = response.GroupBy(x => x.CreatedOn?.Date).OrderByDescending(x => x.Key);
                        AllTransactionsForDetail.Clear();
                        
                        foreach (var group in groupedTransactions)
                        {
                            AllTransactionsForDetail.Add(new BillingTransactonModel
                            {
                                TransactionDate = group.Key,

                                TrasactionDetailList = group
                                    .Select(x => new TransactionDetail
                                    {
                                        CreditItemType = x.CreditItemType,
                                        Units = x.Units,
                                        AssetName = x.AssetName,
                                        CompanyName = x.CompanyName
                                    }).ToList()
                            });
                            
                        }

                        int count = 1;
                        foreach (var item in AllTransactionsForDetail)
                        {
                            var detailItemList = item.TrasactionDetailList;                            
                            foreach(var i in detailItemList)
                            {
                                i.ItemBackGroundColor = count % 2 == 0 ? Application.Current.RequestedTheme == AppTheme.Dark ? (Color)Application.Current.Resources["CollectionViewItemColorDarkMode"] : (Color)Application.Current.Resources["CollectionViewItemColorLightMode"] :
                                        Application.Current.RequestedTheme == AppTheme.Dark ? (Color)Application.Current.Resources["CollectionViewItemColorDarkMode"] : (Color)Application.Current.Resources["CollectionViewItemColorLightMode"];
                                //currently even and odd both items in zebra table have same colors
                                count++;
                            }
                        }

                        if (ShowDetailList == true)
                            ShowTransactionList = false;
                        else
                            ShowTransactionList = true;

                        ShowNoTransactionMessage = false;

                    }
                    else
                    {
                        ShowTransactionList = false;
                        ShowNoTransactionMessage = true;
                    }

                    var totalBalance = await service.GetBillalbeUserCurrentFmtUnitsBalance(_ug);
                    TotalCurrentBalance = Math.Round((double)totalBalance, 2) + " Units";
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex);
            }
            finally
            {
                IsIndicatorBusy = false;
            }
            
        }

        public async Task ExportBillingHistoryAsync()
        {
            IsIndicatorBusy = true;
            using var workbook = new XLWorkbook();
            string companyName = AllTransactionsForDetail!=null&& AllTransactionsForDetail.Count>0 ? AllTransactionsForDetail.First().TrasactionDetailList.First().CompanyName : string.Empty;

            var worksheet = workbook.Worksheets.Add("Billing History");

            worksheet.Cell(1, 1).Value = "Date";
            worksheet.Cell(1, 2).Value = "Transaction Type";
            worksheet.Cell(1, 3).Value = "Units";
            worksheet.Cell(1, 4).Value = "Asset";

            int row = 2;

            if(AllTransactionsForDetail != null)
            {
                foreach (var dateGroup in AllTransactionsForDetail)
                {
                    foreach (var transaction in dateGroup.TrasactionDetailList)
                    {
                        worksheet.Cell(row, 1).Value = dateGroup.TransactionDate;
                        worksheet.Cell(row, 1).Style.DateFormat.Format = "dd-MMM-yyyy";

                        worksheet.Cell(row, 2).Value = transaction.CreditItemType;
                        worksheet.Cell(row, 3).Value = transaction.Units;
                        worksheet.Cell(row, 4).Value = transaction.AssetName;

                        row++;
                    }
                }

                worksheet.Columns().AdjustToContents();

                string fileName =
                    $"{companyName}_BillingHistory_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                string filePath =
                    Path.Combine(FileSystem.AppDataDirectory, fileName);
                IsIndicatorBusy = false;

                workbook.SaveAs(filePath);

                await Share.Default.RequestAsync(new ShareFileRequest
                {
                    Title = "Export Billing History",
                    File = new ShareFile(filePath)
                });
            }
            
        }

        [RelayCommand]
        private async Task ExportToExcel()
        {
            await ExportBillingHistoryAsync();
        }
    }
}

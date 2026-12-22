using CommunityToolkit.Maui.Views;
using FmtMauiBallistic.Resources.Styles;
using FmtMauiBallistic.ViewModel;

namespace FmtMauiBallistic.Views;

public partial class BillingAirtimeHistoryView : ContentPage
{
    BillingAirtimeHistoryViewModel _vm;
    public BillingAirtimeHistoryView(BillingAirtimeHistoryViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
        _vm = vm;
	}

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            var datetime = DateTime.UtcNow;

            DateTime endOfMonth = new DateTime(datetime.Year, datetime.Month, DateTime.DaysInMonth(datetime.Year, datetime.Month));
            endOfMonth = endOfMonth.AddDays(1).AddTicks(-1);

            DateTime startOfMonth = new DateTime(datetime.Year, datetime.Month, 1);
            await _vm.getAirtimeHistoryOfThisCustomer(_vm._ug, startOfMonth, endOfMonth);
            noTransactionLabel.Text = "No transaction record of this month found.";
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error during initialization: {ex.Message}");
        }
    }

    private async void StyledPicker_SelectedIndexChanged(object sender, EventArgs e)
    {
        var picker = (StyledPicker)sender;
        int selectedIndex = picker.SelectedIndex;

        if(selectedIndex == 0)
        {
            dateRangeStack.IsVisible = false;
            var datetime = DateTime.UtcNow;

            DateTime endOfMonth = new DateTime(datetime.Year, datetime.Month, DateTime.DaysInMonth(datetime.Year, datetime.Month));
            endOfMonth = endOfMonth.AddDays(1).AddTicks(-1);

            DateTime startOfMonth = new DateTime(datetime.Year, datetime.Month, 1);
            await _vm.getAirtimeHistoryOfThisCustomer(_vm._ug, startOfMonth, endOfMonth);

            if (_vm.ShowNoTransactionMessage)
                noTransactionLabel.Text = "No transaction record of this month found.";
        }
        else if (selectedIndex == 1)
        {
            dateRangeStack.IsVisible = false;
            var datetime = DateTime.UtcNow.AddMonths(-1);

            DateTime endOfMonth = new DateTime(datetime.Year, datetime.Month, DateTime.DaysInMonth(datetime.Year, datetime.Month));
            endOfMonth = endOfMonth.AddDays(1).AddTicks(-1);

            DateTime startOfMonth = new DateTime(datetime.Year, datetime.Month, 1);
            await _vm.getAirtimeHistoryOfThisCustomer(_vm._ug, startOfMonth, endOfMonth);

            if (_vm.ShowNoTransactionMessage)
                noTransactionLabel.Text = "No transaction record of last month found.";
        }
        else if (selectedIndex == 2)
        {
            dateRangeStack.IsVisible = true;
        }

        if (_vm.ShowTransactionList)
            _vm.ShowDetailList = false;
        else
            _vm.ShowTransactionList = false;
    }

    private async void GetDateRangeHistory(object sender, TappedEventArgs e)
    {
        if(sender is Grid grid)
        {
            if (fromDatePicker.Date == null)
            {
                await Shell.Current.DisplayAlertAsync("'From' date not selected", "Please select the starting date for the range.", "OK");
            }
            else if (toDatePicker.Date == null) 
            {
                await Shell.Current.DisplayAlertAsync("'To' date not selected", "Please select the ending date for the range.", "OK");
            }
            else
            {
                await _vm.getAirtimeHistoryOfThisCustomer(_vm._ug, fromDatePicker.Date.Value, toDatePicker.Date.Value);
            }
        }
    }

    private void Expander_ExpandedChanged(object sender, CommunityToolkit.Maui.Core.ExpandedChangedEventArgs e)
    {
        var expander = (Expander)sender;
        Label? label = null;
        if (expander.Header is Grid grid)
        {
            label = grid.FindByName<Label>("IconCaret");
        }
        else if(expander.Header is HorizontalStackLayout horizontalStackLayout)
        {
            label = horizontalStackLayout.FindByName<Label>("IconCaret");
        }

        if (label != null && Application.Current != null)
        {
            label.Text = e.IsExpanded
                ? (string)Application.Current.Resources["IconCaretUp"]
                : (string)Application.Current.Resources["IconCaretDown"];
        }
    }

    private void DeatilButtonClicked(object sender, EventArgs e)
    {
        _vm.ShowNoTransactionMessage = false;
        _vm.IsIndicatorBusy = true;
        _vm.ShowTransactionList = false;

        if(_vm.TransactionList.Count > 0)
            _vm.ShowDetailList = true;
        else
            _vm.ShowNoTransactionMessage = true;

        btnSummary.BackgroundColor = Colors.Transparent;

        btnSummary.TextColor = Application.Current.RequestedTheme == AppTheme.Dark ? (Color)Application.Current.Resources["TextDarkModeColor"]
                : (Color)Application.Current.Resources["TextLightModeColor"];

        btnDetail.BackgroundColor = Application.Current.RequestedTheme == AppTheme.Dark ? (Color)Application.Current.Resources["ButtonDarkModeColor"]
                : (Color)Application.Current.Resources["ButtonLightModeColor"];

        btnDetail.TextColor = Color.FromArgb("#f5f5f5");
        _vm.IsIndicatorBusy = false;
    }

    private void SummaryButtonClicked(object sender, EventArgs e)
    {
        _vm.ShowNoTransactionMessage = false;
        _vm.IsIndicatorBusy = true;
        
        if (_vm.TransactionList.Count > 0)
            _vm.ShowTransactionList = true;
        else
            _vm.ShowNoTransactionMessage = true;

        _vm.ShowDetailList = false;

        btnDetail.BackgroundColor = Colors.Transparent;

        btnDetail.TextColor = Application.Current.RequestedTheme == AppTheme.Dark ? (Color)Application.Current.Resources["TextDarkModeColor"]
                : (Color)Application.Current.Resources["TextLightModeColor"];

        btnSummary.BackgroundColor = Application.Current.RequestedTheme == AppTheme.Dark ? (Color)Application.Current.Resources["ButtonDarkModeColor"]
                : (Color)Application.Current.Resources["ButtonLightModeColor"];

        btnSummary.TextColor = Color.FromArgb("#f5f5f5");
        _vm.IsIndicatorBusy = false;
    }
}
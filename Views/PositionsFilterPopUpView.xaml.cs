using CommunityToolkit.Maui.Views;

namespace FmtMauiBallistic.Views;

public partial class PositionsFilterPopUpView : Popup
{
    enum PositionsFilterByType
    {
        FilterByPositions = 0,
        FilterByDateInterval = 1
    }

    MapView _mapView;
    int numberOfPosition = 5;
    int positionFilterIndex = -1;
    bool isPositionFilter;
    int _isPosFilter = -1;
    int isPopUpSetBefore;

    DateTime? fromDate;
    public PositionsFilterPopUpView(MapView mapView)
    {
        InitializeComponent();
        if (mapView != null)
        {
            _mapView = mapView;

            isPopUpSetBefore = Preferences.Default.Get("isPopupSetBefore", 0);

            _isPosFilter = Preferences.Default.Get("isPositionFilter", 1);

            if (isPopUpSetBefore == 1)
            {
                _isPosFilter = Preferences.Default.Get("isPositionFilter", 1);

                if (_isPosFilter == 1)
                {
                    numberOfPosition = Preferences.Get("numberOfPositions", 5);
                    positionFilterIndex = Preferences.Get("positionFilterIndex", 0);
                    isPositionFilter = true;
                }
                else
                {
                    isPositionFilter = false;
                }
            }
            else
            {
                Preferences.Default.Set("isPositionFilter", 1);
                Preferences.Default.Set("positionFilterIndex", 0);
                Preferences.Default.Set("numberOfPositions", 5);
                isPositionFilter = true;
            }
        }


        if (isPopUpSetBefore == 1)
        {
            if (isPositionFilter)
            {
                numberOfPositionsPicker.SelectedIndex = positionFilterIndex != -1 ? positionFilterIndex : 0;
                btn_Pos.IsChecked = true;
                btn_Date.IsChecked = false;
            }
            else
            {
                btn_Pos.IsChecked = false;
                btn_Date.IsChecked = true;
            }
        }
        else
        {
            numberOfPositionsPicker.SelectedIndex = 0;
            btn_Pos.IsChecked = true;
        }
    }
    private void onChangedNumberOfPosition(object sender, EventArgs e)
    {
        var picker = (Picker)sender;
        var pickerSelectedIndex = picker.SelectedIndex;
        if (pickerSelectedIndex != -1)
        {
            int.TryParse(picker.Items[pickerSelectedIndex], out numberOfPosition);
        }
    }
    private void onChangedFromDatePicker(object sender, EventArgs e)
    {
        fromDate = fromDateTimePicker.Date;
        toDateTimePicker.MinimumDate = fromDate.Value.AddDays(1);
    }
    private void onChangedToDatePicker(object sender, EventArgs e)
    {
        bool isToDatePresentInPreference = Preferences.Default.ContainsKey("ToDate");

        if (isToDatePresentInPreference)
            toDateTimePicker.Date = Preferences.Default.Get("toDate", DateTime.UtcNow);
    }
    private async void searchPositionsWithFilterClicked(object sender, EventArgs e)
    {
        if (btn_Pos.IsChecked == true && btn_Date.IsChecked == false)
        {
            Preferences.Default.Set("isPositionFilter", 1);
            Preferences.Default.Set("positionFilterIndex", numberOfPositionsPicker.SelectedIndex);
            Preferences.Default.Set("numberOfPositions", numberOfPosition);
            Preferences.Default.Set("isPopupSetBefore", 1);
            await _mapView.getPositionOnSearchCriteria(numberOfPosition);
        }
        else if (btn_Pos.IsChecked == false && btn_Date.IsChecked == true)
        {
            Preferences.Default.Set("toDate", toDateTimePicker.Date);
            Preferences.Default.Set("fromDate", fromDateTimePicker.Date);
            Preferences.Default.Set("isPositionFilter", 0);
            Preferences.Default.Set("isPopupSetBefore", 1);
            _mapView.loadPositionsByDateInterval(fromDateTimePicker.Date, toDateTimePicker.Date);
        }
        await CloseAsync();
    }

    private void RadioButton_CheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        if (btn_Pos.IsChecked == true && btn_Date.IsChecked == false)
        {
            positionFilterSelected();
        }
        else if (btn_Pos.IsChecked == false && btn_Date.IsChecked == true)
        {
            dateFilterSelected();
        }
    }

    private void positionFilterSelected()
    {
        positionPickerLabel.IsVisible = true;
        numberOfPositionsPicker.IsVisible = true;
        isPositionFilter = true;
        toDateTimePicker.IsVisible = false;
        fromDateTimePicker.IsVisible = false;
        LabelToDatePckr.IsVisible = false;
        LabelFrmDatePckr.IsVisible = false;
        btn_Pos.IsChecked = true;
        btn_Date.IsChecked = false;
        numberOfPositionsPicker.SelectedIndex = positionFilterIndex != -1 ? positionFilterIndex : 0;
    }

    private void dateFilterSelected()
    {
        positionPickerLabel.IsVisible = false;
        numberOfPositionsPicker.IsVisible = false;
        toDateTimePicker.IsVisible = true;
        fromDateTimePicker.IsVisible = true;
        LabelToDatePckr.IsVisible = true;
        LabelFrmDatePckr.IsVisible = true;
        isPositionFilter = false;
        btn_Pos.IsChecked = false;
        btn_Date.IsChecked = true;

        toDateTimePicker.Date = Preferences.Default.Get("toDate", DateTime.UtcNow);
        fromDateTimePicker.Date = Preferences.Default.Get("fromDate", DateTime.UtcNow.AddDays(-7));

        toDateTimePicker.MinimumDate = DateTime.UtcNow.AddDays(1);

        toDateTimePicker.MaximumDate = DateTime.UtcNow;

        fromDateTimePicker.MinimumDate = DateTime.UtcNow.AddYears(-2);

        fromDateTimePicker.MaximumDate = DateTime.UtcNow.AddDays(-1);
    }
}
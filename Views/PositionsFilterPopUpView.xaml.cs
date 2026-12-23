using CommunityToolkit.Maui.Views;

namespace FmtMauiBallistic.Views;

public partial class PositionsFilterPopUpView : Popup
{
    private static readonly int[] Counts = [5, 10, 15, 20, 25, 30];
    private readonly MapView _mapView;
    private readonly List<Button> _choices = new();
    private int _index;
    private bool _byDate;
    private bool _closing;

    public PositionsFilterPopUpView(MapView mapView)
    {
        InitializeComponent();
        _mapView = mapView;
        WidthRequest = mapView.Width > 0 ? Math.Min(360, mapView.Width - 40) : 300;
        if (mapView.Height > 60)
            MaximumHeightRequest = mapView.Height - 48;

        if (mapView._asset.AssetGuid == Guid.Empty)
        {
            AssetPicker.IsVisible = true;
            AssetPicker.ItemsSource = mapView.FilterAssets
                .Select(a => string.IsNullOrWhiteSpace(a.MobileID) ? a.AssetName : $"{a.AssetName} ({a.MobileID})")
                .ToList();
        }

        var prefs = Preferences.Default;
        var saved = prefs.Get("isPopupSetBefore", 0) == 1;
        _index = saved ? Math.Clamp(prefs.Get("positionFilterIndex", 0), 0, Counts.Length - 1) : 0;
        for (int i = 0; i < Counts.Length; i++)
        {
            var choice = new Button { Text = Counts[i].ToString() };
            choice.Clicked += ChangeCount;
            CountGrid.Add(choice, i % 3, i / 3);
            _choices.Add(choice);
        }

        var today = DateTime.UtcNow.Date;
        FromDate.MinimumDate = today.AddYears(-2);
        FromDate.MaximumDate = today.AddDays(-1);
        FromDate.Date = ClampDate(prefs.Get("fromDate", today.AddDays(-7)), today.AddYears(-2), today.AddDays(-1));
        ToDate.MaximumDate = today;
        UpdateEndDate(prefs.Get("toDate", today));
        FromDate.DateSelected += (_, _) => UpdateEndDate(ToDate.Date ?? today);
        SetMode(saved && prefs.Get("isPositionFilter", 1) == 0);
    }

    private static DateTime ClampDate(DateTime value, DateTime min, DateTime max) =>
        value.Date < min ? min : value.Date > max ? max : value.Date;

    private void UpdateEndDate(DateTime end)
    {
        if (FromDate.Date is not DateTime start) return;
        var earliest = start.Date.AddDays(1);
        ToDate.MinimumDate = earliest;
        ToDate.Date = ClampDate(end, earliest, DateTime.UtcNow.Date);
    }

    private void MarkChoice(Button button, bool selected)
    {
        button.Style = (Style)Resources[selected ? "SelectedChoice" : "Choice"];
        SemanticProperties.SetHint(button, selected ? "Selected" : string.Empty);
    }

    private void ChangeMode(object sender, EventArgs e) => SetMode(sender == DatesButton);

    private void SetMode(bool byDate)
    {
        _byDate = byDate;
        MarkChoice(RecentButton, !byDate);
        MarkChoice(DatesButton, byDate);
        DateFields.IsVisible = byDate;
        RecentFields.IsVisible = !byDate;
        UpdateChoices();
    }

    private void ChangeCount(object sender, EventArgs e)
    {
        _index = _choices.IndexOf((Button)sender);
        UpdateChoices();
    }

    private void UpdateChoices()
    {
        for (int i = 0; i < _choices.Count; i++)
            MarkChoice(_choices[i], i == _index);
    }

    private async void CancelFilter(object sender, EventArgs e)
    {
        if (_closing) return;
        _closing = true;
        await CloseAsync();
    }

    private async void ApplyFilter(object sender, EventArgs e)
    {
        if (_closing) return;
        if (AssetPicker.IsVisible && AssetPicker.SelectedIndex < 0)
        {
            AssetPicker.Focus();
            return;
        }
        var start = FromDate.Date;
        var end = ToDate.Date;
        if (_byDate && (start == null || end == null || start >= end))
        {
            await Shell.Current.DisplayAlertAsync("Date range", "Choose an end date after the start date.", "OK");
            return;
        }

        _closing = true;
        var assetId = AssetPicker.IsVisible
            ? _mapView.FilterAssets[AssetPicker.SelectedIndex].AssetGuid
            : _mapView._asset.AssetGuid;
        var prefs = Preferences.Default;
        prefs.Set("isPopupSetBefore", 1);
        prefs.Set("isPositionFilter", _byDate ? 0 : 1);
        if (_byDate)
        {
            prefs.Set("fromDate", start!.Value);
            prefs.Set("toDate", end!.Value);
        }
        else
        {
            prefs.Set("positionFilterIndex", _index);
            prefs.Set("numberOfPositions", Counts[_index]);
        }

        await CloseAsync();
        if (_mapView._asset.AssetGuid != assetId && !await _mapView.SelectFleetAsset(assetId.ToString())) return;
        if (_byDate)
            await _mapView.loadPositionsByDateInterval(start, end);
        else
            await _mapView.getPositionOnSearchCriteria(Counts[_index]);
    }
}

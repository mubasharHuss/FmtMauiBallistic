using FmtMauiBallistic.ViewModel;
using Plugin.Maui.BottomSheet;

namespace FmtMauiBallistic.Views;

public partial class MapViewBottomSheet : BottomSheet
{
    public event EventHandler OnClickBottomSheetControls;
    MapViewBottomSheetViewModel _vm;
    public MapViewBottomSheet(MapViewBottomSheetViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    private async void GotoHomeView_Tapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.Navigation.PushAsync(new HomeView(new HomeViewModel()));
    }

    private async void ResetSsasView_Tapped(object sender, TappedEventArgs e)
    {
        if (_vm._isTerminalActive)
        {
            var result = await Shell.Current.DisplayAlertAsync("Please confirm!", $"Do you want to Reset SSAS.", "Yes", "No");
            if (result)
            {
                OnClickBottomSheetControls?.Invoke(nameof(SsasView), EventArgs.Empty);
            }
        }
        else
        {
            await Shell.Current.DisplayAlertAsync("Warning", $"Selected Terminal is not Activated.", "OK");
        }
    }

    private async void PollPowerView_Tapped(object sender, TappedEventArgs e)
    {
        if (_vm._isTerminalActive)
        {
            var result = await Shell.Current.DisplayAlertAsync("Please confirm!", $"Do you want to Poll Power Status.", "Yes", "No");
            if (result)
            {
                OnClickBottomSheetControls?.Invoke(nameof(PollPowerStatusView), EventArgs.Empty);
            }
        }
        else
        {
            await Shell.Current.DisplayAlertAsync("Warning", $"Selected Terminal is not Activated.", "OK");
        }
    }

    private async void PollPositionView_Tapped(object sender, TappedEventArgs e)
    {
        if (_vm._isTerminalActive)
        {
            var result = await Shell.Current.DisplayAlertAsync("Please confirm!", $"Do you want to Poll Position.", "Yes", "No");
            if (result)
            {
                OnClickBottomSheetControls?.Invoke(nameof(PollCurrentPositionView), EventArgs.Empty);
            }
        }
        else
        {
            await Shell.Current.DisplayAlertAsync("Warning", $"Selected Terminal is not Activated.", "OK");
        }
    }
}
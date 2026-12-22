using FmtMauiBallistic.ViewModel;

namespace FmtMauiBallistic.Views;

public partial class AprIntervalSettingsView : ContentPage
{
    readonly AprIntervalSettingsViewModel _vm;
    public AprIntervalSettingsView(AprIntervalSettingsViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
        this.Loaded += AprIntervalSettingsView_Loaded;
    }

    private void AprIntervalSettingsView_Loaded(object? sender, EventArgs e)
    {
        _vm.initializeAprSettintsView();
    }
}
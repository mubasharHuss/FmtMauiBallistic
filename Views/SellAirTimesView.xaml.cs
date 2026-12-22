using FmtMauiBallistic.ViewModel;
using System.Windows.Input;

namespace FmtMauiBallistic.Views;

public partial class SellAirTimesView : ContentPage
{
    readonly SellAirTimesViewModel _vm;
    public SellAirTimesView(SellAirTimesViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override void OnAppearing()
    {
        _vm.GetCustomerLoginDetailsAsync(_vm._selectedUserGuid);
        base.OnAppearing();
    }
}
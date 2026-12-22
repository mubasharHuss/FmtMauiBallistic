using FmtMauiBallistic.ViewModel;

namespace FmtMauiBallistic.Views;

public partial class BillingSummaryView : ContentPage
{
    public BillingSummaryView(BillingSummaryViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;

    }
}
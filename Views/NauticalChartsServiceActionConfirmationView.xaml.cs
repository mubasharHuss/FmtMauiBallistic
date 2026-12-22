using FmtMauiBallistic.ViewModel;

namespace FmtMauiBallistic.Views;

public partial class NauticalChartsServiceActionConfirmationView : ContentPage
{
	NauticalChartsServiceActionConfirmationModel _vm;
    public NauticalChartsServiceActionConfirmationView(NauticalChartsServiceActionConfirmationModel vm)
	{
		_vm = vm;
		InitializeComponent();
		BindingContext = vm;
	}
}
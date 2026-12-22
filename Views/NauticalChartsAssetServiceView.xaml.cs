using FmtMauiBallistic.ViewModel;

namespace FmtMauiBallistic.Views;

public partial class NauticalChartsAssetServiceView : ContentPage
{
	private NauticalChartsAssetServiceViewModel _vm;
    public NauticalChartsAssetServiceView(NauticalChartsAssetServiceViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
		_vm = vm;
	}
}
using FmtMauiBallistic.ViewModel;

namespace FmtMauiBallistic.Views;

public partial class VmailDetailView : ContentPage
{
    private VmailDetailViewModel _vm;
    public VmailDetailView(VmailDetailViewModel vm)
    {
        BindingContext = _vm = vm;
        InitializeComponent();
    }
}
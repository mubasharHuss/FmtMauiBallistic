using FmtMauiBallistic.ViewModel;

namespace FmtMauiBallistic.Views;

public partial class VmailListView : ContentPage
{
    VmailListViewModel _vm;
    public VmailListView(VmailListViewModel vm)
    {
        BindingContext = _vm = vm;
        InitializeComponent();
        Loaded += VmailListView_Loaded;
        this.Unloaded += VmailListView_Unloaded;
    }

    private async void VmailListView_Loaded(object? sender, EventArgs e)
    {
        await _vm.Initialized_VmailAddressesList();
    }
    
    private async void VmailListView_Unloaded(object? sender, EventArgs e)
    {
        await _vm.UnloadAssetsAsync();
    }

    private void searchBar_TextChanged(object sender, TextChangedEventArgs e)
    {
        _vm?.GetVmailAddressesSearchResult(e.NewTextValue);
    }
}
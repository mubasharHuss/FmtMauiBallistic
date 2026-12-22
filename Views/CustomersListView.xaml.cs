using FmtMauiBallistic.ViewModel;
namespace FmtMauiBallistic.Views;


public partial class CustomersListView : ContentPage
{
    CustomersListViewModel _vm;
    public CustomersListView(CustomersListViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
        this.Loaded += CustomersListView_Loaded;
        this.Unloaded += CustomersListView_Unloaded;
    }

    private async void CustomersListView_Unloaded(object? sender, EventArgs e)
    {
        await _vm.UnloadUsersAsync();

    }

    private async void CustomersListView_Loaded(object? sender, EventArgs e)
    {
        try
        {
            await _vm.GetBillableUsersAsync();
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK", FlowDirection.LeftToRight);
        }
    }

    private void searchBar_TextChanged(object sender, TextChangedEventArgs e)
    {
        _vm?.CustomerSearchChanged(e.NewTextValue);
    }
}
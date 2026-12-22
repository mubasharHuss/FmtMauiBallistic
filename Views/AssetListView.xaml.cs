using FmtMauiBallistic.ViewModel;

namespace FmtMauiBallistic.Views;

public partial class AssetListView : ContentPage
{
    private AssetListViewModel _vm;
    public AssetListView(AssetListViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
        this.Loaded += AssetListView_Loaded;
        this.Unloaded += AssetListView_Unloaded;
    }

    private async void AssetListView_Unloaded(object? sender, EventArgs e)
    {
        await _vm.UnloadAssetsAsync();
    }

    private async void AssetListView_Loaded(object? sender, EventArgs e)
    {
        try
        {
            await _vm.GetFleetAsync();
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK", FlowDirection.LeftToRight);
        }
    }

    private void searchBar_TextChanged(object sender, TextChangedEventArgs e)
    {
        _vm?.GetAssetSearchResult(e.NewTextValue);
    }
}
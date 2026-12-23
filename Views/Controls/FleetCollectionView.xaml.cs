using FalconMegaSolutions.BaseStandard.Interfaces.Mobile;
using FmtMauiBallistic.Models;
using FmtMauiBallistic.Services;

namespace FmtMauiBallistic.Views.Controls;

public partial class FleetCollectionView : Grid
{
    private List<AssetModel>? _assets;
    private bool _loading;

    public FleetCollectionView()
    {
        InitializeComponent();
        Loaded += LoadFleet;
    }

    private async void LoadFleet(object? sender, EventArgs e)
    {
        if (_loading || _assets != null) return;
        _loading = true;
        try
        {
            using IAssetGateway gateway = new AssetService();
            var results = await gateway.GetAllAssetsListAsync();
            if (results == null)
            {
                fleetSearchResults.EmptyView = "Unable to load assets.";
                return;
            }

            _assets = results.Select(asset => new AssetModel
            {
                AssetGuid = asset.AssetGuid,
                AssetName = asset.AssetName ?? string.Empty,
                MobileID = asset.MobileID ?? string.Empty
            }).ToList();
            fleetSearchResults.EmptyView = "No assets found.";
            Filter(fleetSearch.Text);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            fleetSearchResults.EmptyView = "Unable to load assets.";
        }
        finally
        {
            _loading = false;
        }
    }

    private void OnTextChanged(object sender, TextChangedEventArgs e) => Filter(e.NewTextValue);

    private void Filter(string? text)
    {
        if (_assets == null) return;
        string query = text?.Trim() ?? string.Empty;
        fleetSearchResults.ItemsSource = query.Length == 0 ? _assets : _assets.Where(asset =>
            asset.AssetName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            asset.MobileID.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();
    }
}

using FalconMegaSolutions.BaseStandard.Entities;
using FalconMegaSolutions.BaseStandard.Entity;
using FalconMegaSolutions.BaseStandard.Interfaces.Mobile;
using FmtMauiBallistic.Services;

namespace FmtMauiBallistic.Views.Controls;

public partial class FleetCollectionView : VerticalStackLayout
{
    List<AssetBase> assetList;
    public FleetCollectionView()
    {
        InitializeComponent();
        onInitilizeFleetCollectionView();
    }

    private async void onInitilizeFleetCollectionView()
    {
        try
        {
            using (IAssetGateway gw = new AssetService())
            {
                assetList = await gw.GetAllAssetsListAsync();
                fleetSearchResults.ItemsSource = assetList;
            }
        }
        catch (Exception) { }
    }

    private void OnTextChanged(object sender, TextChangedEventArgs e)
    {
        SearchBar searchBar = (SearchBar)sender;
        if (searchBar.Text == string.Empty)
        {
            fleetSearchResults.ItemsSource = assetList;
        }
        else
        {
            getSearchResult(searchBar.Text);
        }
    }

    private void getSearchResult(string searchQuerry)
    {
        if (searchQuerry != string.Empty)
        {
            try
            {
                List<AssetBase> assets = new List<AssetBase>();

                fleetSearchResults.ItemsSource = null;

                if (!string.IsNullOrWhiteSpace(searchQuerry))
                {
                    searchQuerry.Trim().ToLower();

                    if (searchQuerry.Length > 0)
                    {
                        if (assetList != null)
                        {
                            assets.Clear();
                            foreach (var a in assetList)
                            {
                                string assetName = a.AssetName.ToLower();
                                string mobileId = string.Empty;

                                if (!string.IsNullOrEmpty(a.MobileID))
                                {
                                    mobileId = a.MobileID.ToLower();
                                }

                                if (!string.IsNullOrEmpty(assetName))
                                {
                                    if (assetName.Contains(searchQuerry) || mobileId.Contains(searchQuerry))
                                    {
                                        assets.Add(a);
                                    }
                                }
                            }
                            if (assets == null)
                            {
                                assetList.Insert(0, new AssetBase { AssetName = "No record found " });
                            }
                        }
                    }
                }
                fleetSearchResults.ItemsSource = assets;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error:this:", ex.Message, "OK", FlowDirection.LeftToRight);
            }
        }
    }

    private void onSelectAsset(object sender, SelectedItemChangedEventArgs e)
    {
     
    }
}
using FmtMauiBallistic.ViewModel;
using System.Drawing.Text;

namespace FmtMauiBallistic.Views;

public partial class AssetDetailView : ContentPage
{
    private AssetDetailViewModel model;
    public AssetDetailView(AssetDetailViewModel vm)
    {
        InitializeComponent(); 
        BindingContext = model = vm;
        frameTerminalDetail.IsVisible = false;
        frameTrackingNotAdded.IsVisible = false;
    }

    private void btnAssetDetail_Clicked(object sender, EventArgs e)
    {
        btnTerminalDetail.BackgroundColor = Colors.Transparent;

        btnTerminalDetail.TextColor = Application.Current.RequestedTheme == AppTheme.Dark ? (Color)Application.Current.Resources["TextDarkModeColor"]
                : (Color)Application.Current.Resources["TextLightModeColor"];

        btnAssetDetail.BackgroundColor = Application.Current.RequestedTheme == AppTheme.Dark ? (Color)Application.Current.Resources["ButtonDarkModeColor"]
                : (Color)Application.Current.Resources["ButtonLightModeColor"];

        btnAssetDetail.TextColor = Color.FromArgb("#f5f5f5");

        frameAssetDetail.IsVisible = true;
        frameTerminalDetail.IsVisible = false;
        frameTrackingNotAdded.IsVisible = false;
    }

    private void btnTerminalDetail_Clicked(object sender, EventArgs e)
    {
        if (model.SelectedAssetTerminal != null)
        {
            btnAssetDetail.BackgroundColor = Colors.Transparent;

            btnAssetDetail.TextColor = Application.Current.RequestedTheme == AppTheme.Dark ? (Color)Application.Current.Resources["TextDarkModeColor"]
                : (Color)Application.Current.Resources["TextLightModeColor"];

            btnTerminalDetail.BackgroundColor = Application.Current.RequestedTheme == AppTheme.Dark? (Color)Application.Current.Resources["ButtonDarkModeColor"]
                : (Color)Application.Current.Resources["ButtonLightModeColor"];

            btnTerminalDetail.TextColor = Color.FromArgb("#f5f5f5");

            frameAssetDetail.IsVisible = false;
            frameTerminalDetail.IsVisible = true;
            frameTrackingNotAdded.IsVisible = false;
        }
        else
        {
            frameAssetDetail.IsVisible = false;
            frameTerminalDetail.IsVisible = false;
            frameTrackingNotAdded.IsVisible = true;
        }
    }
}
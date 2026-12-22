using FmtMauiBallistic.ViewModel;
namespace FmtMauiBallistic.Views;

public partial class CustomerDetailView : ContentPage
{
    private CustomerDetailViewModel model;
    public CustomerDetailView(CustomerDetailViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
        model = vm;

        frameBillingProfile.IsVisible = false;
        frameLoginDetail.IsVisible = true;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            model.GetCustomerLoginDetail(model.thisCustomerUserGuid);
            model.GetBillingProfileDetail(model.thisCustomerUserGuid);

            showLoginDeatilView();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error during initialization: {ex.Message}");
        }
    }

    private void btnLoginDetail_Clicked(object sender, EventArgs e)
    {
        showLoginDeatilView();
    }

    private void btnBillingProfile_Clicked(object sender, EventArgs e)
    {
        btnLoginDetail.BackgroundColor = Colors.Transparent;
        btnBillingSummary.BackgroundColor = Colors.Transparent;

        btnLoginDetail.TextColor = Application.Current.RequestedTheme == AppTheme.Dark ? (Color)Application.Current.Resources["TextDarkModeColor"]
                : (Color)Application.Current.Resources["TextLightModeColor"];

        btnBillingSummary.TextColor = Application.Current.RequestedTheme == AppTheme.Dark ? (Color)Application.Current.Resources["TextDarkModeColor"]
                : (Color)Application.Current.Resources["TextLightModeColor"];

        btnBillingProfile.BackgroundColor = Application.Current.RequestedTheme == AppTheme.Dark ? (Color)Application.Current.Resources["ButtonDarkModeColor"]
                : (Color)Application.Current.Resources["ButtonLightModeColor"];

        btnBillingProfile.TextColor = Color.FromArgb("#f5f5f5");

        frameLoginDetail.IsVisible = false;
        frameBillingProfile.IsVisible = true;
    }

    private void btnBillingSummary_Clicked(object sender, EventArgs e)
    {
        model.IsIndicatorBusy = true;
        btnLoginDetail.BackgroundColor = Colors.Transparent;
        btnBillingProfile.BackgroundColor = Colors.Transparent;

        btnLoginDetail.TextColor = Application.Current.RequestedTheme == AppTheme.Dark ? (Color)Application.Current.Resources["TextDarkModeColor"]
                : (Color)Application.Current.Resources["TextLightModeColor"];

        btnBillingProfile.TextColor = Application.Current.RequestedTheme == AppTheme.Dark ? (Color)Application.Current.Resources["TextDarkModeColor"]
                : (Color)Application.Current.Resources["TextLightModeColor"];

        btnBillingSummary.BackgroundColor = Application.Current.RequestedTheme == AppTheme.Dark ? (Color)Application.Current.Resources["ButtonDarkModeColor"]
                : (Color)Application.Current.Resources["ButtonLightModeColor"];

        btnBillingSummary.TextColor = Color.FromArgb("#f5f5f5");

        model.IsIndicatorBusy = false;
    }

    protected override bool OnBackButtonPressed()
    {
        Shell.Current.Navigation.PopAsync();
        AppShell.Current.Unfocus();
        return true;
    }

    private void showLoginDeatilView()
    {
        btnBillingProfile.BackgroundColor = Colors.Transparent;
        btnBillingSummary.BackgroundColor = Colors.Transparent;

        btnBillingProfile.TextColor = Application.Current.RequestedTheme == AppTheme.Dark ? (Color)Application.Current.Resources["TextDarkModeColor"]
                : (Color)Application.Current.Resources["TextLightModeColor"];

        btnBillingSummary.TextColor = Application.Current.RequestedTheme == AppTheme.Dark ? (Color)Application.Current.Resources["TextDarkModeColor"]
                : (Color)Application.Current.Resources["TextLightModeColor"];

        btnLoginDetail.BackgroundColor = Application.Current.RequestedTheme == AppTheme.Dark ? (Color)Application.Current.Resources["ButtonDarkModeColor"]
                : (Color)Application.Current.Resources["ButtonLightModeColor"];

        btnLoginDetail.TextColor = Color.FromArgb("#f5f5f5");

        frameLoginDetail.IsVisible = true;
        frameBillingProfile.IsVisible = false;
    }
}
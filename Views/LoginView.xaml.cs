using FmtMauiBallistic.ViewModel;

namespace FmtMauiBallistic.Views;

public partial class LoginView : ContentPage
{
    private readonly LoginViewModel _vm;

    public LoginView(LoginViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            await _vm.InitializeAsync();
        }
        catch (Exception ex)
        {
            // async void: never let an exception escape or the app can crash.
            System.Diagnostics.Debug.WriteLine($"LoginView init failed: {ex}");
        }
    }
}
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

    private void OnViewportChanged(object? sender, EventArgs e)
    {
        // Keep the form independent of the measured width of validation messages.
        if (sender is ScrollView viewport && viewport.Width > 40)
            LoginForm.WidthRequest = Math.Min(360, viewport.Width - 40);
    }

    private void TogglePasswordVisibility(object? sender, EventArgs e)
    {
        if (_vm.IsBusy) return;
        var cursor = PasswordField.CursorPosition;
        var selection = PasswordField.SelectionLength;
        _vm.ShowPasswordTappedCommand.Execute(null);
#if ANDROID
        // Some Android keyboards leave password transformation active after an input type change.
        if (PasswordField.Handler?.PlatformView is global::Android.Widget.EditText editor)
        {
            editor.TransformationMethod = _vm.IsPassword
                ? global::Android.Text.Method.PasswordTransformationMethod.Instance
                : null;
        }
#endif
        var length = PasswordField.Text?.Length ?? 0;
        cursor = Math.Clamp(cursor, 0, length);
        PasswordField.CursorPosition = cursor;
        PasswordField.SelectionLength = Math.Clamp(selection, 0, length - cursor);
    }

    private void FocusPassword(object? sender, EventArgs e) => PasswordField.Focus();

    private void LoginChanged(object? sender, TextChangedEventArgs e)
    {
        if (BindingContext is LoginViewModel vm && !vm.LoginID.IsValid)
            vm.ValidateLoginIDCommand.Execute(null);
    }

    private void PasswordChanged(object? sender, TextChangedEventArgs e)
    {
        if (BindingContext is LoginViewModel vm && !vm.Password.IsValid)
            vm.ValidatePasswordCommand.Execute(null);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        _vm.IsPassword = true;
        _vm.PasswordToggleText = "Show";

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
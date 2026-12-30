namespace FmtMauiBallistic.Views.Controls;

public partial class FlyoutHeaderControlView : StackLayout
{
    public FlyoutHeaderControlView()
    {
        InitializeComponent();
        if (App.LoggedInUser != null)
        {
            loggedInUserFirstAndLastName.Text = "Hi, " + App.LoggedInUser.FirstName + " " + App.LoggedInUser.LastName;
            var username = App.LoggedInUser.UserName?.Trim();
            var role = App.LoggedInUser.UserRole?.Trim();
            loggedInUserName.Text = username;
            loggedUserRole.Text = string.IsNullOrEmpty(username) || string.IsNullOrEmpty(role)
                ? role
                : $" - {role}";
        }
    }
    private async void btnUserProfile_Pressed(object sender, TappedEventArgs e)
    {
        Shell.Current.FlyoutIsPresented = false;
        await ControlNavigation.OpenAsync(() => new AccountDetailsView(new ViewModel.AccountDetailsViewModel()));
    }
}

namespace FmtMauiBallistic.Views.Controls;

public partial class FlyoutHeaderControlView : StackLayout
{
    public FlyoutHeaderControlView()
    {
        InitializeComponent();
        if (App.LoggedInUser != null)
        {
            loggedInUserFirstAndLastName.Text = "Hi, " + App.LoggedInUser.FirstName + " " + App.LoggedInUser.LastName;
            loggedInUserName.Text = App.LoggedInUser.UserName;
            loggedUserRole.Text = App.LoggedInUser.UserRole;
        }
    }
    private async void btnUserProfile_Pressed(object sender, TappedEventArgs e)
    {
        Shell.Current.FlyoutIsPresented = false;
        await ControlNavigation.OpenAsync(() => new AccountDetailsView(new ViewModel.AccountDetailsViewModel()));
    }
}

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
    private void btnUserProfile_Pressed(object sender, TappedEventArgs e)
    {
        Shell.Current.Navigation.PushAsync(new AccountDetailsView(new ViewModel.AccountDetailsViewModel()));
        Shell.Current.FlyoutIsPresented = false;
    }
}
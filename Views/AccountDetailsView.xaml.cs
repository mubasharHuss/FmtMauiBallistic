using FalconMegaSolutions.BaseStandard.Entities;
using FmtMauiBallistic.Models;
using FmtMauiBallistic.ViewModel;

namespace FmtMauiBallistic.Views;

public partial class AccountDetailsView : ContentPage
{
    AccountDetailsViewModel _vm;
    public AccountDetailsView(AccountDetailsViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
        internalUsersGrid.IsVisible = false;
        btnAddNewInternalUser.IsVisible = false;
    }

    protected async override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is AccountDetailsViewModel vm)
        {
            await vm.InitializeAsync();
            if (Preferences.ContainsKey("ShoudlRefreshInternalUsersList"))
            {
                if (Preferences.Get("ShoudlRefreshInternalUsersList", false))
                    _vm.RefreshInternalUserList().GetAwaiter();
                Preferences.Remove("ShoudlRefreshInternalUsersList");
            }

            if (_vm.shoudlRefresh)
            {
                _vm.GetCompanyProfile().GetAwaiter();
                _vm.shoudlRefresh = false;
            }
        }
    }

    private void btnAccountDetail_Clicked(object sender, EventArgs e)
    {
        btnInternalUsers.BackgroundColor = Colors.Transparent;

        btnInternalUsers.TextColor = Application.Current.RequestedTheme == AppTheme.Dark ? (Color)Application.Current.Resources["TextDarkModeColor"]
                : (Color)Application.Current.Resources["TextLightModeColor"];

        btnAccountDetail.BackgroundColor = Application.Current.RequestedTheme == AppTheme.Dark ? (Color)Application.Current.Resources["ButtonDarkModeColor"]
                : (Color)Application.Current.Resources["ButtonLightModeColor"];

        btnAccountDetail.TextColor = Color.FromArgb("#f5f5f5");

        _vm.ShouldShowRunning = true;
        internalUsersGrid.IsVisible = false;
        userDetailCard.IsVisible = true;
        frameAccountDetail.IsVisible = true;
        btnAddNewInternalUser.IsVisible = false;
        editToolbarIcon.IsEnabled = true;
        _vm.ShouldShowRunning = false;
    }

    private void btnInternalUsers_Clicked(object sender, EventArgs e)
    {
        btnAccountDetail.BackgroundColor = Colors.Transparent;

        btnAccountDetail.TextColor = Application.Current.RequestedTheme == AppTheme.Dark ? (Color)Application.Current.Resources["TextDarkModeColor"]
                : (Color)Application.Current.Resources["TextLightModeColor"];

        btnInternalUsers.BackgroundColor = Application.Current.RequestedTheme == AppTheme.Dark ? (Color)Application.Current.Resources["ButtonDarkModeColor"]
                : (Color)Application.Current.Resources["ButtonLightModeColor"];

        btnInternalUsers.TextColor = Color.FromArgb("#f5f5f5");

        _vm.ShouldShowRunning = true;
        btnAddNewInternalUser.IsVisible = true;
        internalUsersGrid.IsVisible = true;
        frameAccountDetail.IsVisible = false;
        userDetailCard.IsVisible = false;
        editToolbarIcon.IsEnabled = false;
        _vm.ShouldShowRunning = false;
    }

    private async void OnEditTapped(object sender, TappedEventArgs e)
    {
        if (sender is Label label && label.BindingContext is FmtUserAccountDetailModel item)
        {
            await Shell.Current.Navigation.PushAsync(
                new EditAccountDetailsView(
                    new EditAccountDetailsViewModel(item)
                ));
        }
    }

    private async void OnChangePasswordTapped(object sender, TappedEventArgs e)
    {
        if (sender is Label label && label.BindingContext is FmtUserAccountDetailModel item)
        {
            var context = label.BindingContext;
            await Shell.Current.Navigation.PushAsync(
                new ChangePasswordView(
                    new ChangePasswordViewModel(item.UserID)
                ));
        }
    }

    private async void OnManagePermissionsTapped(object sender, TappedEventArgs e)
    {
        if (sender is Label label && label.BindingContext is FmtUserAccountDetailModel item)
        {
            await Shell.Current.Navigation.PushAsync(
                new ManageUserPermissionsView(
                    new ManageUserPermissionsViewModel(item.UserID)
                ));
        }
    }

    private async void OnDeleteTapped(object sender, TappedEventArgs e)
    {
        if (sender is Label label && label.BindingContext is FmtUserAccountDetailModel item)
        {
            bool ans = await DisplayAlertAsync("Please Confirm!", "This action is irreversible. Are you sure you want to delete this internal account?", "Yes", "No");

            if (ans)
            {
                await _vm.DeleteInternalUser(item.UserID);
            }
        }
    }

    private async void btnAddNewInternalUser_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.Navigation.PushAsync(new CreateNewInternalUserView(new CreateNewInternalUserViewModel()));
    }
}


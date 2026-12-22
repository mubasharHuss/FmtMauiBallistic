using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FalconMegaSolutions.BaseStandard.Security;
using FalconMegaSolutions.Security;
using FmtMauiBallistic.Data;
using FmtMauiBallistic.Exceptions;
using FmtMauiBallistic.Interfaces;
using FmtMauiBallistic.Models;
using FmtMauiBallistic.Services;
using FmtMauiBallistic.Validations;
using FmtMauiBallistic.Views;
using FmtMauiBallistic.Views.Controls;
using Newtonsoft.Json;
using System.Security.Authentication;

namespace FmtMauiBallistic.ViewModel
{
    public partial class LoginViewModel : BaseViewModel
    {
        private const int TokenLifetimeMinutes = 30;

        // Profile row currently saved in the local DB (null = nothing remembered yet).
        private UserProfileModel? _storedProfile;
        // Plain-text values as loaded, used to detect changes. (Encrypt() output can differ
        // on every call, so comparing ciphertext is unreliable.)
        private string _storedUsername = string.Empty;
        private string _storedPassword = string.Empty;
        private bool _initialized;

        public LoginViewModel()
        {
            AddValidations();
        }

        // ---------- Bindable properties ----------
        [ObservableProperty] public partial ValidatableObject<string> LoginID { get; set; } = new();
        [ObservableProperty] public partial ValidatableObject<string> Password { get; set; } = new();
        [ObservableProperty] public partial bool IsPassword { get; set; } = true;
        [ObservableProperty] public partial string IsPasswordIcon { get; set; } = "eye";
        [ObservableProperty] public partial string AppVersion { get; set; } = string.Empty;
        [ObservableProperty] public partial bool IsValid { get; set; }
        [ObservableProperty] public partial bool IsLoginIdValid { get; set; }
        [ObservableProperty] public partial bool IsPasswordValid { get; set; }

        // ---------- Initialization (called from the view's OnAppearing) ----------
        public async Task InitializeAsync()
        {
            AppVersion = $"{nameof(Version)} {Version}";

            // OnAppearing fires again after popups/back navigation; don't overwrite what the user typed.
            if (_initialized) return;
            _initialized = true;

            await LoadRememberedCredentialsAsync();
        }

        private async Task LoadRememberedCredentialsAsync()
        {
            try
            {
                using var userGw = new UserProfileGateway();
                var profile = await userGw.GetLogedInUser();

                if (profile is null
                    || string.IsNullOrWhiteSpace(profile.UserName)
                    || string.IsNullOrEmpty(profile.Password))
                    return;

                string plainPassword = FmtCryptographer.Decrypt(profile.Password);

                LoginID.Value = profile.UserName;
                Password.Value = plainPassword;

                _storedProfile = profile;
                _storedUsername = profile.UserName;
                _storedPassword = plainPassword;
            }
            catch (Exception ex)
            {
                // Corrupt/undecryptable saved credentials shouldn't block login.
                System.Diagnostics.Debug.WriteLine($"Load credentials failed: {ex}");
                _storedProfile = null;
            }
        }

        // ---------- Validation ----------
        private void AddValidations()
        {
            LoginID.Validations.Add(new IsNotNullOrEmptyRule<string> { ValidationMessage = "Login ID is required" });
            Password.Validations.Add(new IsNotNullOrEmptyRule<string> { ValidationMessage = "Password is required" });
        }

        private bool ValidateAll()
        {
            // Evaluate both so both error labels show at once.
            bool loginOk = LoginID.Validate();
            bool passwordOk = Password.Validate();
            return IsValid = loginOk && passwordOk;
        }

        [RelayCommand] private void ValidateLoginID() => IsLoginIdValid = LoginID.Validate();
        [RelayCommand] private void ValidatePassword() => IsPasswordValid = Password.Validate();

        // ---------- Login ----------
        [RelayCommand]
        private async Task LoginUserAsync()
        {
            if (IsBusy) return;          // ignore double taps / keyboard "Done" while busy
            if (!ValidateAll()) return;

            IsBusy = true;
            try
            {
                string userName = LoginID.Value.Trim();

                JwtTokenModel? jwtToken = await new AppUsersService()
                    .AuthenticateUser(userName, Password.Value);

                if (jwtToken is null)
                {
                    await Shell.Current.DisplayAlertAsync("Login Error",
                        "The server returned an empty response. Please try again.", "OK");
                    return;
                }

                jwtToken.ExpiresOn = DateTime.Now.AddMinutes(TokenLifetimeMinutes);

                // The services below read the token from App.LoggedInUser, so set it first.
                App.LoggedInUser = new LoggedInUser { JwtToken = jwtToken };

                using var userService = new UserManagerService();
                var userDetails = await userService.GetBillableCompanyProfile();
                var roles = await userService.GetLoggedInUserRoles();

                var loggedInUser = new LoggedInUser
                {
                    UserGuid = userDetails.UserGuid,
                    FirstName = userDetails.FirstName,
                    LastName = userDetails.LastName,
                    UserName = userDetails.LoginID,
                    UserRole = userDetails.UserTypeDetail,
                    UserRoleType = userDetails.UserType,
                    LoggedInUserRoles = roles,
                    JwtToken = jwtToken
                };

                App.LoggedInUser = loggedInUser;

                AppShell.Current.FlyoutHeader = new FlyoutHeaderControlView();

                await SaveCredentialsAsync(userName);
                Preferences.Set(nameof(App.LoggedInUser), JsonConvert.SerializeObject(loggedInUser));

#if ANDROID
                FmtMauiBallistic.Platforms.Android.AndroidServiceManager.StartMyService();
#elif IOS
                global::UserNotifications.UNUserNotificationCenter.Current.RequestAuthorization(
                    global::UserNotifications.UNAuthorizationOptions.Alert |
                    global::UserNotifications.UNAuthorizationOptions.Sound,
                    (granted, error) =>
                    {
                        if (error != null)
                            System.Diagnostics.Debug.WriteLine($"[iOS notification permission] {error}");
                        _ = global::FmtMauiBallistic.AppDelegate.SyncNotificationsAsync("login");
                    });
#endif

                await showToast($"{App.LoggedInUser.UserName} logged in successfully.");
                await Shell.Current.GoToAsync($"//{nameof(HomeView)}");

            }
            catch (Exception ex) when (ex is AuthenticationException or FmtException)
            {
                await Shell.Current.DisplayAlertAsync("Login Error", ex.Message, "OK");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Login failed: {ex}");
                await Shell.Current.DisplayAlertAsync("Login Error",
                    "Something went wrong while signing in. Please try again.", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        // ---------- Remember credentials ----------
        private async Task SaveCredentialsAsync(string userName)
        {
            string password = Password.Value;

            using var userGw = new UserProfileGateway();

            // First time: nothing stored yet.
            if (_storedProfile is null)
            {
                var newProfile = new UserProfileModel
                {
                    UserName = userName,
                    Password = FmtCryptographer.Encrypt(password)
                };
                await userGw.AddUserProfileSettings(newProfile);
                _storedProfile = newProfile;
                _storedUsername = userName;
                _storedPassword = password;
                return;
            }

            bool userChanged = !string.Equals(userName, _storedUsername, StringComparison.Ordinal);
            bool passwordChanged = !string.Equals(password, _storedPassword, StringComparison.Ordinal);
            if (!userChanged && !passwordChanged) return;

            // Update the existing row (keeps its key) instead of sending a keyless model.
            if (userChanged)
                _storedProfile.LastIndexOfNotificationReceived = 0;
            else
                _storedProfile.LastIndexOfNotificationReceived =
                    (await userGw.GetLogedInUser())?.LastIndexOfNotificationReceived ?? 0;
            _storedProfile.UserName = userName;
            _storedProfile.Password = FmtCryptographer.Encrypt(password);
            await userGw.UpdateUserNameAndPassword(_storedProfile);

            if (userChanged)
            {
                // Notifications belong to the previous user.
                using INotificationsGateway ngw = new NotificationsGateway();
                await ngw.DeleteAllNotifications();
            }

            _storedUsername = userName;
            _storedPassword = password;
        }

        // ---------- Other commands ----------
        [RelayCommand]
        private void ShowPasswordTapped()
        {
            IsPassword = !IsPassword;
            IsPasswordIcon = IsPassword ? "eye" : "eye-slash";
        }

        [RelayCommand]
        private async Task ClearCredentialsTappedAsync()
        {
            bool confirmed = await Shell.Current.DisplayAlertAsync("Confirm", "Clear saved credentials?", "Yes", "No");
            if (!confirmed) return;

            try
            {
                if (_storedProfile is not null)
                {
                    using var userGw = new UserProfileGateway();
                    await userGw.ClearUserCredentials(_storedProfile);
                }

                _storedProfile = null;
                _storedUsername = string.Empty;
                _storedPassword = string.Empty;

                LoginID.Value = string.Empty;
                Password.Value = string.Empty;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Clear credentials failed: {ex}");
                await Shell.Current.DisplayAlertAsync("Error", "Could not clear saved credentials.", "OK");
            }
        }

        [RelayCommand]
        private Task SignUpTappedAsync() =>
            Shell.Current.DisplayAlertAsync("Contact", "Contact support@falconmegasolutions.com", "OK");

        [RelayCommand]
        private Task ForgotPasswordTappedAsync() =>
            Shell.Current.DisplayAlertAsync("Contact", "Visit FMT Control Panel or email support.", "OK");
    }
}
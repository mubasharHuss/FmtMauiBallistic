using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FmtMauiBallistic.Data;
using FmtMauiBallistic.Exceptions;
using FmtMauiBallistic.Interfaces;
using FmtMauiBallistic.Models;
using FmtMauiBallistic.Services;
using FmtMauiBallistic.Validations;
using FmtMauiBallistic.Views;
using FmtMauiBallistic.Views.Controls;
using System.Security.Authentication;

namespace FmtMauiBallistic.ViewModel
{
    public partial class LoginViewModel : BaseViewModel
    {
        private bool _initialized;
        public LoginViewModel()
        {
            AddValidations();
            LoginID.PropertyChanged += (_, args) =>
            {
                if (args.PropertyName == nameof(LoginID.Value) && IsAutofilled)
                    RememberMe = false;
            };
        }

        // ---------- Bindable properties ----------
        [ObservableProperty] public partial ValidatableObject<string> LoginID { get; set; } = new();
        [ObservableProperty] public partial ValidatableObject<string> Password { get; set; } = new();
        [ObservableProperty] public partial bool IsPassword { get; set; } = true;
        [ObservableProperty] public partial string PasswordToggleText { get; set; } = "Show";
        [ObservableProperty] public partial bool RememberMe { get; set; }
        [ObservableProperty] public partial bool IsAutofilled { get; set; }

        partial void OnRememberMeChanged(bool value)
        {
            if (value) return;
            SavedLogin.Forget();
            ClearAutofill();
        }

        private void ClearAutofill()
        {
            if (!IsAutofilled) return;
            Password.Value = string.Empty;
            IsAutofilled = false;
            PasswordToggleText = "Show";
        }

        [ObservableProperty, NotifyPropertyChangedFor(nameof(HasLoginError))]
        public partial string LoginError { get; set; } = string.Empty;
        public bool HasLoginError => !string.IsNullOrEmpty(LoginError);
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

            IsBusy = true;
            try
            {
                using var userGw = new UserProfileGateway();
                var profile = await userGw.GetLogedInUser();
                if (string.IsNullOrWhiteSpace(profile?.UserName) || !string.IsNullOrEmpty(LoginID.Value))
                    return;

                var login = profile.UserName;
                if (!SavedLogin.Matches(profile.UserGuid, login)) return;
                var password = await SavedLogin.ReadAsync(profile.UserGuid, login);
                if (!string.IsNullOrEmpty(LoginID.Value) || !string.IsNullOrEmpty(Password.Value)) return;
                LoginID.Value = login;
                if (string.IsNullOrEmpty(password))
                {
                    LoginError = "Saved password unavailable. Please enter it again.";
                    return;
                }

                RememberMe = true;
                IsPassword = true;
                IsAutofilled = true;
                PasswordToggleText = "Clear saved password";
                Password.Value = password;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Profile unavailable: {ex.GetType().Name}");
            }
            finally { IsBusy = false; }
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
            LoginError = string.Empty;
            if (!ValidateAll()) return;

            IsBusy = true;
            try
            {
                string userName = LoginID.Value.Trim();

                string password = Password.Value;
                JwtTokenModel? jwtToken = await new AppUsersService()
                    .AuthenticateUser(userName, password);

                if (jwtToken == null || !SessionStore.IsValid(jwtToken))
                    throw new AuthenticationException("No valid session was returned. Please sign in again.");

                using var userService = new UserManagerService();
                var profileTask = userService.GetLoginProfileAsync(jwtToken.AccessToken);
                var rolesTask = userService.GetLoginRolesAsync(jwtToken.AccessToken);
                await Task.WhenAll(profileTask, rolesTask);
                var userDetails = await profileTask;
                var roles = await rolesTask;
                if (userDetails == null || userDetails.UserGuid == Guid.Empty ||
                    string.IsNullOrWhiteSpace(userDetails.LoginID) || roles == null)
                    throw new AuthenticationException("Unable to load account details. Please retry.");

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

                await SessionLifecycle.ClearAsync();
                using var db = new DatabaseContext();
                await db.PrepareProfileAsync(userName, loggedInUser.UserGuid, RememberMe);
                await SessionStore.SaveAsync(loggedInUser);
                App.LoggedInUser = loggedInUser;
                try
                {
                    AppShell.Current.FlyoutHeader = new FlyoutHeaderControlView();
                    await Shell.Current.GoToAsync($"//{nameof(HomeView)}");
                }
                catch
                {
                    await SessionLifecycle.ClearAsync();
                    throw;
                }

                SessionLifecycle.Watch();
                bool saveFailed = RememberMe && (!IsAutofilled || !SavedLogin.Matches(loggedInUser.UserGuid, userName)) &&
                    !await SavedLogin.SaveAsync(loggedInUser.UserGuid, userName, password);
                if (saveFailed) RememberMe = false;
                if (!RememberMe) SavedLogin.Forget();

                ClearAutofill();
                Password.Value = string.Empty;
                LoginID.Value = string.Empty;
                _initialized = false;
                IsPassword = true;
                PasswordToggleText = "Show";

                try
                {
#if ANDROID
                    FmtMauiBallistic.Platforms.Android.AndroidServiceManager.StartMyService();
#elif IOS
                    ForegroundNotificationSync.Reconcile();
#endif
                    NotificationNavigation.HomeReady();

                    await showToast(saveFailed
                        ? "Signed in, but your password could not be saved securely."
                        : $"{loggedInUser.UserName} logged in successfully.");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Post-login setup: {ex.GetType().Name}");
                }
            }
            catch (Exception ex) when (ex is AuthenticationException or FmtException)
            {
                LoginError = ex.Message;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Login failed: {ex.GetType().Name}");
                LoginError = "Unable to sign in. Please try again.";
            }
            finally
            {
                IsBusy = false;
            }
        }

        // ---------- Other commands ----------
        [RelayCommand]
        private void ShowPasswordTapped()
        {
            if (IsBusy) return;
            if (IsAutofilled)
            {
                SavedLogin.Forget();
                ClearAutofill();
                return;
            }
            IsPassword = !IsPassword;
            PasswordToggleText = IsPassword ? "Show" : "Hide";
        }

        [RelayCommand]
        private async Task ClearCredentialsTappedAsync()
        {
            if (IsBusy) return;
            bool confirmed = await Shell.Current.DisplayAlertAsync("Confirm", "Clear the saved login ID and password?", "Yes", "No");
            if (!confirmed || IsBusy) return;

            try
            {
                using var db = new DatabaseContext();
                SavedLogin.Forget();
                await db.ForgetLoginNameAsync();
                RememberMe = false;
                LoginError = string.Empty;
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
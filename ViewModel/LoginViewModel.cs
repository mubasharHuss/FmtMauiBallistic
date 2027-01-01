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
        private Guid _savedAccount;

        public LoginViewModel()
        {
            AddValidations();
            LoginID.PropertyChanged += (_, args) =>
            {
                if (args.PropertyName != nameof(LoginID.Value)) return;
                if (_savedAccount != Guid.Empty)
                {
                    _savedAccount = Guid.Empty;
                    RememberPassword = false;
                    Password.Value = string.Empty;
                }
            };
        }

        // ---------- Bindable properties ----------
        [ObservableProperty] public partial ValidatableObject<string> LoginID { get; set; } = new();
        [ObservableProperty] public partial ValidatableObject<string> Password { get; set; } = new();
        [ObservableProperty] public partial bool IsPassword { get; set; } = true;
        [ObservableProperty] public partial string PasswordToggleText { get; set; } = "Show";
        [ObservableProperty] public partial bool RememberPassword { get; set; }
        [ObservableProperty] public partial string PasswordHint { get; set; } = "Password";

        partial void OnRememberPasswordChanged(bool value)
        {
            if (value) RememberLoginId = true;
            else
            {
                _savedAccount = Guid.Empty;
                PasswordHint = "Password";
                SavedLogin.Forget();
            }
        }

        partial void OnRememberLoginIdChanged(bool value)
        {
            if (!value) RememberPassword = false;
        }

        private bool HasSavedPassword => RememberPassword && _savedAccount != Guid.Empty &&
            SavedLogin.Matches(_savedAccount, LoginID.Value?.Trim() ?? "");

        [ObservableProperty] public partial bool RememberLoginId { get; set; }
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

            await LoadRememberedCredentialsAsync();
        }

        private async Task LoadRememberedCredentialsAsync()
        {
            try
            {
                using var userGw = new UserProfileGateway();
                var profile = await userGw.GetLogedInUser();

                if (!string.IsNullOrWhiteSpace(profile?.UserName) && string.IsNullOrEmpty(LoginID.Value))
                {
                    LoginID.Value = profile.UserName;
                    if (SavedLogin.Matches(profile.UserGuid, profile.UserName))
                    {
                        _savedAccount = profile.UserGuid;
                        RememberPassword = true;
                        PasswordHint = "Saved password";
                    }
                    RememberLoginId = true;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Profile unavailable: {ex.GetType().Name}");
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
            bool passwordOk = HasSavedPassword || Password.Validate();
            return IsValid = loginOk && passwordOk;
        }

        [RelayCommand] private void ValidateLoginID() => IsLoginIdValid = LoginID.Validate();
        [RelayCommand] private void ValidatePassword() => IsPasswordValid = HasSavedPassword || Password.Validate();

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

                string? password = Password.Value;
                bool useSaved = string.IsNullOrEmpty(password) && HasSavedPassword;
                if (useSaved)
                {
                    password = await SavedLogin.ReadAsync(_savedAccount, userName);
                    if (string.IsNullOrEmpty(password))
                    {
                        RememberPassword = false;
                        LoginError = "Saved password unavailable. Enter your password again.";
                        return;
                    }
                }

                JwtTokenModel? jwtToken = await new AppUsersService()
                    .AuthenticateUser(userName, password!);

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
                await db.PrepareProfileAsync(userName, loggedInUser.UserGuid, RememberLoginId);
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
                Password.Value = string.Empty;
                bool saveFailed = false;
                if (RememberPassword)
                {
                    if (!useSaved || _savedAccount != loggedInUser.UserGuid)
                    {
                        if (await SavedLogin.SaveAsync(loggedInUser.UserGuid, userName, password!))
                        {
                            _savedAccount = loggedInUser.UserGuid;
                            PasswordHint = "Saved password";
                        }
                        else
                        {
                            RememberPassword = false;
                            saveFailed = true;
                        }
                    }
                }
                else SavedLogin.Forget();

                IsPassword = true;
                PasswordToggleText = "Show";
                if (!RememberLoginId) LoginID.Value = string.Empty;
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
                RememberLoginId = false;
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
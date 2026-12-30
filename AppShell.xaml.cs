using FmtMauiBallistic.Interfaces;
using FmtMauiBallistic.Services;
using FmtMauiBallistic.ViewModel;

namespace FmtMauiBallistic
{
    public partial class AppShell : Shell
    {
        public static string FlyoutVersion => $"Version {AppInfo.Current.VersionString}";

        private bool _isLoggingOut;

        public AppShell(ShellViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }

        private async void LogoutButton_Clicked(object? sender, EventArgs e)
        {
            if (_isLoggingOut) return;   // ignore repeated taps while the confirm dialog / logout is running
            _isLoggingOut = true;

            try
            {
                using IAppUsersService service = new AppUsersService();
                await service.LogOutCurrentSession();
            }
            catch (Exception ex)
            {
                // async void: an escaped exception would crash the app.
                System.Diagnostics.Debug.WriteLine($"Logout failed: {ex}");
            }
            finally
            {
                _isLoggingOut = false;
            }
        }
    }
}
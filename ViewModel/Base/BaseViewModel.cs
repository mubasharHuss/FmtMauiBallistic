using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;

namespace FmtMauiBallistic.ViewModel
{
    public partial class BaseViewModel : ObservableObject
    {
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsNotBusy))]
        public partial bool IsBusy { get; set; }

        [ObservableProperty]
        public partial string Title { get; set; } = string.Empty;

        [ObservableProperty]
        public partial bool IsRefresh { get; set; }
        public bool IsNotBusy => !IsBusy;
        public string DeviceModel => DeviceInfo.Current.Model;
        public string Manufacturer => DeviceInfo.Current.Manufacturer;
        public string Name => DeviceInfo.Current.Name;
        public string OSVersion => DeviceInfo.Current.VersionString;
        public DeviceIdiom Idiom => DeviceInfo.Current.Idiom;
        public DevicePlatform Platform => DeviceInfo.Current.Platform;
        public string AppName => AppInfo.Current.Name;
        public string PackageName => AppInfo.Current.PackageName;
        public string Version => AppInfo.Current.VersionString;
        public string Build => AppInfo.Current.BuildString;
        public Task Navigate(Page page) => Shell.Current.Navigation.PushAsync(page);


#pragma warning disable CA1416 // Validate platform compatibility
        public async Task showToast(string message, ToastDuration duration = ToastDuration.Short)
        {
            double fontSize = 13;
            CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
            var toast = Toast.Make(message, duration, fontSize);
            await toast.Show(cancellationTokenSource.Token);
        }

        public async Task<bool> snackBar(string message, string actionButtonText = "Click Here to Dismiss")
        {
            bool isSnackBarTabbed = false;
            CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
            Action action = () => isSnackBarTabbed = true;
            TimeSpan duration = TimeSpan.FromSeconds(3);

            var snackbarOptions = new SnackbarOptions
            {
                BackgroundColor = Colors.White,
                TextColor = Colors.Black,
                ActionButtonTextColor = Colors.Black,
                CornerRadius = new CornerRadius(10),
                Font = Microsoft.Maui.Font.SystemFontOfSize(14),
                ActionButtonFont = Microsoft.Maui.Font.SystemFontOfSize(14),
                CharacterSpacing = 0
            };

            var snackbar = Snackbar.Make(message, action, actionButtonText, duration, snackbarOptions);
            await snackbar.Show(cancellationTokenSource.Token);
            return isSnackBarTabbed;
        }
#pragma warning restore CA1416 // Validate platform compatibility
    }
}

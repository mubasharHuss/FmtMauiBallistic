using FmtMauiBallistic.Models;
using FmtMauiBallistic.Views.Controls;
using Newtonsoft.Json;

namespace FmtMauiBallistic.Views;

public partial class LoadingView : ContentPage
{
    public LoadingView()
    {
        InitializeComponent();
    }

    protected async override void OnNavigatedTo(NavigatedToEventArgs args)
    {
        var loggedInUserStr = Preferences.Get(nameof(App.LoggedInUser), string.Empty);

        if (loggedInUserStr == string.Empty)
        {
#if ANDROID
            if (FmtMauiBallistic.Platforms.Android.AndroidServiceManager.IsRunning)
                FmtMauiBallistic.Platforms.Android.AndroidServiceManager.StopMyService();
#endif
            await Shell.Current.GoToAsync($"//{nameof(LoginView)}");
        }
        else
        {
            var loggedInUser = JsonConvert.DeserializeObject<LoggedInUser>(loggedInUserStr);
            if (loggedInUser?.JwtToken != null && loggedInUser?.JwtToken.ExpiresOn > DateTime.Now)
            {
                App.LoggedInUser = loggedInUser;
                AppShell.Current.FlyoutHeader = new FlyoutHeaderControlView();
#if ANDROID
                if (!FmtMauiBallistic.Platforms.Android.AndroidServiceManager.IsRunning)
                    FmtMauiBallistic.Platforms.Android.AndroidServiceManager.StartMyService();
#endif
                await Shell.Current.GoToAsync($"//{nameof(HomeView)}");
            }
            else
            {
                Preferences.Clear();
                await Shell.Current.GoToAsync($"//{nameof(LoginView)}");
            }
        }
        base.OnNavigatedTo(args);
    }
}


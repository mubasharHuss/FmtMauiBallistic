using FmtMauiBallistic.Models;
using FmtMauiBallistic.Views.Controls;
using MonkeyCache.FileStore;

namespace FmtMauiBallistic
{
    public partial class App : Application
    {
        public static LoggedInUser LoggedInUser;

        public App()
        {
            InitializeComponent();
            Barrel.ApplicationId = AppInfo.PackageName;
            MainPage = new AppShell(new ViewModel.ShellViewModel());

            Microsoft.Maui.Handlers.EntryHandler.Mapper.AppendToMapping(nameof(BorderlessEntry), (handler, view) =>
                {
                    if (view is BorderlessEntry)
                    {
#if ANDROID
                        handler.PlatformView.SetBackgroundColor(Android.Graphics.Color.Transparent);
#elif IOS
                    handler.PlatformView.BackgroundColor = UIKit.UIColor.Clear;
                    handler.PlatformView.BorderStyle = UIKit.UITextBorderStyle.None;
#endif
                    }
                });

        }
    }
}

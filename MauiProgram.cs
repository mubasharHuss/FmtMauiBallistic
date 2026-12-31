using CommunityToolkit.Maui;
using FmtMauiBallistic.Data;
using FmtMauiBallistic.Resources.Styles;
using FmtMauiBallistic.Services;
using FmtMauiBallistic.ViewModel;
using FmtMauiBallistic.Views;
using FmtMauiBallistic.Views.Controls;
using Microsoft.Extensions.Logging;
using Plugin.LocalNotification;
using Plugin.Maui.BottomSheet.Hosting;
#if ANDROID
using Microsoft.Maui.Platform;
#endif

namespace FmtMauiBallistic
{
    public static class MauiProgram
    {
        static MauiProgram()
        {
            AppContext.SetSwitch("HybridWebView.InvokeJavaScriptThrowsExceptions", isEnabled: true);
        }

        public static MauiApp CreateMauiApp()
        {
            ConfigureHandlers();

            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>()
#if ANDROID
        .ConfigureMauiHandlers(handlers =>
        {
            handlers.AddHandler(
                typeof(Microsoft.Maui.Controls.Shell),
                typeof(Microsoft.Maui.Controls.Handlers.Compatibility.ShellRenderer));
        })
        .UseLocalNotification()
#endif
                .UseBottomSheet()
                .UseMauiCommunityToolkit(options =>
                {
                    options.SetShouldEnableSnackbarOnWindows(true);
                })
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");

                    // Font Awesome
                    fonts.AddFont("Free-Solid-900.otf", "FAS");
                    fonts.AddFont("Free-Regular-400.otf", "FAR");
                    fonts.AddFont("Brands-Regular-400.otf", "FAB");
                });

#if DEBUG
            builder.Services.AddHybridWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            RegisterPlatformServices(builder.Services);
            RegisterServices(builder.Services);
            RegisterViews(builder.Services);
            RegisterViewModels(builder.Services);

            var app = builder.Build();
#if ANDROID
            LocalNotificationCenter.Current.NotificationActionTapped -= OnTapped;
            LocalNotificationCenter.Current.NotificationActionTapped += OnTapped;
#endif
            return app;
        }

#if ANDROID
        private static void OnTapped(Plugin.LocalNotification.EventArgs.NotificationActionEventArgs e)
        {
            if (e.IsTapped) NotificationNavigation.Tapped(e.Request?.ReturningData);
        }

#endif
        // ---------- Handlers ----------
        private static void ConfigureHandlers()
        {
#if ANDROID
            // Underline colour for the styled pickers. Each control type needs its own handler mapping:
            // a DatePicker never goes through PickerHandler, so it must be mapped on DatePickerHandler.
            Microsoft.Maui.Handlers.PickerHandler.Mapper.AppendToMapping("CustomUnderline", (handler, view) =>
            {
                if (view is StyledPicker { UnderlineColor: { } color })
                    TintUnderline(handler.PlatformView, color);
            });

            Microsoft.Maui.Handlers.DatePickerHandler.Mapper.AppendToMapping("CustomUnderline", (handler, view) =>
            {
                if (view is StyledDatePicker { UnderlineColor: { } color })
                    TintUnderline(handler.PlatformView, color);
            });
#endif
        }

#if ANDROID
        private static void TintUnderline(global::Android.Views.View platformView, Color color) =>
            platformView.BackgroundTintList = global::Android.Content.Res.ColorStateList.ValueOf(color.ToPlatform());
#endif

        // ---------- Registrations ----------
        private static void RegisterPlatformServices(IServiceCollection services)
        {
#if ANDROID
            services.AddTransient<Platforms.Android.INotificationManagerService, Platforms.Android.NotificationManagerService>();
#endif
        }

        private static void RegisterServices(IServiceCollection services)
        {
            services.AddSingleton<AppUsersService>();
            services.AddSingleton<BillingService>();
            services.AddSingleton<DatabaseContext>();
            services.AddSingleton<AssetService>();
            services.AddSingleton<InternetVmailService>();
            services.AddTransient<PollCommandsService>();
            services.AddSingleton<UserManagerService>();
        }

        private static void RegisterViews(IServiceCollection services)
        {
            // Landing / main navigation
            services.AddSingleton<LoadingView>();
            services.AddSingleton<LoginView>();
            services.AddSingleton<LogoutView>();
            services.AddSingleton<HomeView>();
            services.AddSingleton<AssetListView>();
            services.AddSingleton<AccountDetailsView>();
            services.AddSingleton<NotificationsView>();
            services.AddSingleton<SettingsView>();

            // Customers / assets
            services.AddSingleton<CustomersListView>();
            services.AddSingleton<AssetDetailView>();
            services.AddSingleton<AisView>();
            services.AddSingleton<AisManageAssetServiceView>();
            services.AddSingleton<MapViewBottomSheet>();

            // Vmail
            services.AddSingleton<VmailListView>();
            services.AddSingleton<VmailDetailView>();
            services.AddSingleton<IdpVmailView>();

            // Notifications / alerts
            services.AddSingleton<FmtNotificationView>();
            services.AddSingleton<AddNewFmtNotificationView>();
            services.AddSingleton<ChangeFmtNotificationStatusView>();
            services.AddSingleton<PowerAlertSettingView>();

            // Polling / tracking
            services.AddSingleton<SsasView>();
            services.AddSingleton<PollPowerStatusView>();
            services.AddSingleton<PollCurrentPositionView>();
            services.AddSingleton<AprIntervalSettingsView>();

            // Nautical charts
            services.AddSingleton<NauticalChartView>();
            services.AddSingleton<NauticalChartsBillingProfileServiceView>();
            services.AddSingleton<NauticalChartsAssetServiceView>();
            services.AddSingleton<NauticalChartsServiceActionConfirmationView>();

            // Billing
            services.AddSingleton<SellAirTimesView>();
            services.AddSingleton<BillingSummaryView>();
            services.AddSingleton<BillingAirtimeHistoryView>();

            // Account management
            services.AddSingleton<EditAccountDetailsView>();
            services.AddSingleton<ChangePasswordView>();
            services.AddSingleton<ManageUserPermissionsView>();
            services.AddSingleton<CreateNewInternalUserView>();

            // Controls
            services.AddSingleton<FlyoutHeaderControlView>();
        }

        private static void RegisterViewModels(IServiceCollection services)
        {
            services.AddSingleton<LoginViewModel>();
            services.AddSingleton<HomeViewModel>();
            services.AddSingleton<AccountDetailsViewModel>();
            services.AddSingleton<AssetListViewModel>();
            services.AddSingleton<AssetDetailViewModel>();
            services.AddSingleton<CustomersListViewModel>();
            services.AddSingleton<SettingsViewModel>();
            services.AddSingleton<AisServiceViewModel>();
            services.AddSingleton<AisManageAssetServiceViewModel>();

            services.AddSingleton<VmailListViewModel>();
            services.AddSingleton<VmailDetailViewModel>();
            services.AddSingleton<IdpVmailViewModel>();

            services.AddSingleton<NotificationsViewModel>();
            services.AddSingleton<FmtNotificationViewModel>();
            services.AddSingleton<AddNewFmtNotificationViewModel>();
            services.AddSingleton<ChangeFmtNotificationStatusViewModel>();
            services.AddSingleton<PowerAlertSettingViewModel>();
            services.AddSingleton<AprIntervalSettingsViewModel>();

            services.AddSingleton<NauticalChartsViewModel>();
            services.AddSingleton<NauticalChartsBillingProfileServiceViewModel>();
            services.AddSingleton<NauticalChartsAssetServiceViewModel>();
            // NOTE: the original file registered "NauticalChartsServiceActionConfirmationView" a second time
            // here. That was almost certainly meant to be the matching ...ViewModel; register it if it exists.

            services.AddSingleton<SellAirTimesViewModel>();
            services.AddSingleton<BillingSummaryViewModel>();
            services.AddSingleton<BillingAirtimeHistoryViewModel>();

            services.AddSingleton<EditAccountDetailsViewModel>();
            services.AddSingleton<ChangePasswordViewModel>();
            services.AddSingleton<ManageUserPermissionsViewModel>();
            services.AddSingleton<CreateNewInternalUserViewModel>();
        }
    }
}
namespace FmtMauiBallistic
{
    internal static class FmtAppContants
    {
        public const string ForgroundServiceDisplayName = "FMT Notification Service";
        private const string dbName = "FmtMauiBallistic.db3";
        public const string BundleID = "com.falconmegasolutions.androidfmt";
        public static string DatabasePath = Path.Combine(FileSystem.AppDataDirectory, dbName);


        //Use secure storage Keys
        public const string AutoDeleteDays = "AutoDeleteDays";
        public const string LastNotificationsDeletedOn = "LastNotificationsDeletedOn";

    }
}

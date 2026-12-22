namespace FmtMauiBallistic.Platforms.Android
{
    public class AndroidServiceManager
    {
        public static MainActivity? MainActivity { get; set; }

        public static bool IsRunning { get; set; }

        public static void StartMyService()
        {
            if (MainActivity == null) return;
            MainActivity.StartMyService();
            IsRunning = true;
        }

        public static void StopMyService()
        {
            if (MainActivity == null) return;
            MainActivity.StopMyService();
            IsRunning = false;
        }
    }
}

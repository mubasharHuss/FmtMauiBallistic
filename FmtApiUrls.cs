namespace FmtMauiBallistic
{
    internal static class FmtApiUrls
    {
        public static string BaseUrl
        {
            get
            {
                string toReturn = "https://falconmegatrack.com/";
#if WINDOWS
#if DEBUG
                toReturn = "http://localhost:8088/";
#endif
#elif ANDROID || IOS
#if DEBUG
                // toReturn = "http://10.0.2.2:45455/";
                toReturn = "http://192.168.10.77:45456/";
#endif
#endif
                if (toReturn.EndsWith("/"))
                {
                    toReturn = toReturn.Remove(toReturn.LastIndexOf("/"), 1);
                }
                return toReturn;

            }
        }

        /// <summary>
        /// Authenticate user
        /// </summary>
        public static string AuthenticateUser = "/api/oAuth/Token";
    }
}
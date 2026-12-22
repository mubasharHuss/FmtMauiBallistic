using FmtMauiBallistic.Exceptions;
using FmtMauiBallistic.Interfaces;
using FmtMauiBallistic.Models;
using FmtMauiBallistic.Views;
using MonkeyCache.FileStore;
using Newtonsoft.Json;
using System.Net;
using System.Security.Authentication;

namespace FmtMauiBallistic.Services
{
    public class AppUsersService : IAppUsersService
    {
        // One shared client avoids socket exhaustion from creating one per call.
        private static readonly HttpClient s_client = new()
        {
            Timeout = TimeSpan.FromSeconds(30)
        };

        public async Task<JwtTokenModel?> AuthenticateUser(string userName, string userPassword)
        {
            string url = FmtApiUrls.BaseUrl + FmtApiUrls.AuthenticateUser;

            using var content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("grant_type", "password"),
                new KeyValuePair<string, string>("username", userName),
                new KeyValuePair<string, string>("password", userPassword)
            });

            try
            {
                using var response = await s_client.PostAsync(url, content);

                if (response.StatusCode != HttpStatusCode.OK)
                    throw BuildAuthFailure(response);

                string body = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrWhiteSpace(body))
                    return null;

                var jwtToken = JsonConvert.DeserializeObject<JwtTokenModel>(body);
                if (jwtToken is null)
                    return null;

                // Wipe the previous session's data only once the new login has succeeded,
                // so a failed attempt can't destroy an existing session's cache.
                Preferences.Clear();
                Barrel.Current.EmptyAll();

                return jwtToken;
            }
            catch (TaskCanceledException)   // HttpClient.Timeout surfaces as TaskCanceledException
            {
                throw new AuthenticationException("The request timed out. Please check your internet connection and try again.");
            }
            catch (HttpRequestException)    // no network, DNS failure, connection refused...
            {
                throw new AuthenticationException("Unable to reach the server. Please check your internet connection.");
            }
        }

        private static Exception BuildAuthFailure(HttpResponseMessage response)
        {
            if (response.Headers.TryGetValues("X-FMT-Owin-Error", out var values))
            {
                string? message = values.FirstOrDefault();
                return new AuthenticationException(
                    string.IsNullOrWhiteSpace(message) ? "Unknown authentication error occurred." : message);
            }

            return new FmtException(
                $"AuthenticateUser API request failed: {(int)response.StatusCode} {response.StatusCode}");
        }

        public async Task LogOutCurrentSession()
        {
            try
            {
                bool confirmed = await Shell.Current.DisplayAlertAsync("Confirm Logout", "Do you want to logout?", "Yes", "No");

                if (!confirmed)
                    return;

#if ANDROID
                FmtMauiBallistic.Platforms.Android.AndroidServiceManager.StopMyService();
#elif IOS
                AppDelegate.CancelRefresh();
#endif

                App.LoggedInUser?.Dispose();
                App.LoggedInUser = null;

                Preferences.Clear();
                Barrel.Current.EmptyAll();

                await Shell.Current.GoToAsync($"//{nameof(LoginView)}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Logout error: {ex}");
                await Shell.Current.DisplayAlertAsync("Error", "Something went wrong during logout.", "OK");
            }
        }

        #region IDisposable
        // Nothing to release (HttpClient is static and shared); kept to satisfy the interface.
        public void Dispose() => GC.SuppressFinalize(this);
        #endregion
    }
}
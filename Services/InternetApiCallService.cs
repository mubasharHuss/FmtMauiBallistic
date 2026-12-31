using CommunityToolkit.Maui.Alerts;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Networking;
using MonkeyCache.FileStore;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;

namespace FmtMauiBallistic.Services
{
    public class InternetApiCallService : IinternetApiCallService
    {
        // One shared client for the whole app: creating one per service instance (and AisService
        // creates a service per call) exhausts sockets. Auth is set per request, never on the
        // shared client, so concurrent calls can't overwrite each other's headers.
        private static readonly HttpClient s_client = new() { Timeout = TimeSpan.FromSeconds(30) };

        private const string NoInternetMessage = "Please check your internet...";

        #region Helpers

        private static bool HasInternet => Connectivity.Current.NetworkAccess == NetworkAccess.Internet;

        private static bool IsLoggedIn
        {
            get
            {
                var id = SessionStore.CurrentId;
                var user = App.LoggedInUser;
                if (user == null) return false;
                if (SessionStore.IsValid(user.JwtToken)) return true;
                SessionLifecycle.Reject(id);
                return false;
            }
        }

        private static async Task ShowToast(string message, CancellationToken token)
        {
            if (token.IsCancellationRequested) return;

            // Toasts must run on the UI thread; callers use ConfigureAwait(false) so we may be on a pool thread.
            await MainThread.InvokeOnMainThreadAsync(() => Toast.Make(message).Show());
        }

        private static void AddAuthHeader(HttpRequestMessage request)
        {
            string? accessToken = App.LoggedInUser?.JwtToken?.AccessToken;
            if (!string.IsNullOrWhiteSpace(accessToken))
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        }

        private static async Task<T?> ReadAsync<T>(HttpResponseMessage response, CancellationToken token)
        {
            string json = await response.Content.ReadAsStringAsync(token);

            if (string.IsNullOrWhiteSpace(json))
                return default;

            // A malformed body throws JsonException; SendAsync logs it and returns default.
            // ("[]" is now deserialized normally, so list endpoints return an empty list, not null.)
            return JsonConvert.DeserializeObject<T>(json);
        }

        /// <summary>
        /// Shared request pipeline for every verb: connectivity check, auth, send, error handling.
        /// Returns default on any failure (same contract as before).
        /// </summary>
        private static async Task<T?> SendAsync<T>(HttpMethod method, string url, HttpContent? content, CancellationToken token, string? backgroundToken = null, string? sessionId = null)
        {
            if (backgroundToken == null) sessionId = SessionStore.Snapshot;
            if (token.IsCancellationRequested || (backgroundToken == null && !IsLoggedIn)) return default;

            if (!HasInternet)
            {
                if (backgroundToken == null) await ShowToast(NoInternetMessage, token);
                return default;
            }

            try
            {
                using var request = new HttpRequestMessage(method, url) { Content = content };
                if (backgroundToken == null)
                    AddAuthHeader(request);
                else
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", backgroundToken);

                if (sessionId != null && !SessionStore.IsCurrent(sessionId)) return default;
                using var response = await s_client.SendAsync(request, token);
                if (sessionId != null && response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    SessionLifecycle.Reject(sessionId);
                    return default;
                }

                if (response.IsSuccessStatusCode)
                {
                    var data = await ReadAsync<T>(response, token);
                    return sessionId == null || sessionId == SessionStore.Snapshot ? data : default;
                }

                System.Diagnostics.Debug.WriteLine($"{method} {url} failed: {(int)response.StatusCode} {response.StatusCode}");
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                System.Diagnostics.Debug.WriteLine($"{method} {url} cancelled.");
            }
            catch (OperationCanceledException)
            {
                // Not cancelled by the caller, so HttpClient.Timeout fired.
                System.Diagnostics.Debug.WriteLine($"{method} {url} timed out.");
                if (backgroundToken == null) await ShowToast("The request timed out. Please try again.", token);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"{method} {url} exception: {ex}");
            }

            return default;
        }

        #endregion

        internal static Task<T?> BackgroundGetAsync<T>(string url, string accessToken, CancellationToken token, string? sessionId = null)
            => SendAsync<T>(HttpMethod.Get, url, null, token, accessToken, sessionId);

        #region Public API calls

        /// <summary>GET with local cache.</summary>
        public async Task<T?> GetDataFromInternetApiOrCasheAsync<T>(string url, bool forceRefresh = false, int minutes = 15, CancellationToken token = default)
        {
            if (token.IsCancellationRequested || !IsLoggedIn)
                return default;

            var session = SessionStore.Snapshot;
            var cacheKey = $"{session}:{url}";
            bool cacheFresh = !Barrel.Current.IsExpired(cacheKey);

            // Fresh cache and no forced refresh -> no network needed.
            if (cacheFresh && !forceRefresh)
                return Barrel.Current.Get<T>(cacheKey);

            // Offline: fall back to whatever is cached (even if stale) rather than showing nothing.
            if (!HasInternet)
            {
                if (Barrel.Current.Exists(cacheKey))
                    return Barrel.Current.Get<T>(cacheKey);

                await ShowToast(NoInternetMessage, token);
                return default;
            }

            var result = await SendAsync<T>(HttpMethod.Get, url, null, token);

            if (session != SessionStore.Snapshot) return default;
            if (result != null)
                Barrel.Current.Add(cacheKey, result, TimeSpan.FromMinutes(minutes));

            return result;
        }

        /// <summary>GET without cache.</summary>
        public Task<T?> GetDataFromInternetApiAsync<T>(string url, CancellationToken token = default) =>
            IsLoggedIn
                ? SendAsync<T>(HttpMethod.Get, url, null, token)
                : Task.FromResult<T?>(default);

        /// <summary>PUT with JSON body.</summary>
        public Task<T?> UpdateDataFromInternetApiAsync<T>(string url, object obj, CancellationToken token = default) =>
            SendAsync<T>(HttpMethod.Put, url, JsonContent.Create(obj), token);

        /// <summary>POST without body.</summary>
        public Task<T?> PostDataFromInternetApiAsync<T>(string url, CancellationToken token = default) =>
            SendAsync<T>(HttpMethod.Post, url, null, token);

        #endregion

        // The HttpClient is static and shared, so there is nothing per-instance to dispose.
        public void Dispose() => GC.SuppressFinalize(this);
    }

    public interface IinternetApiCallService : IDisposable
    {
        Task<T?> GetDataFromInternetApiOrCasheAsync<T>(string url, bool forceRefresh = false, int minutes = 15, CancellationToken token = default);
        Task<T?> GetDataFromInternetApiAsync<T>(string url, CancellationToken token = default);
        Task<T?> PostDataFromInternetApiAsync<T>(string url, CancellationToken token = default);
        Task<T?> UpdateDataFromInternetApiAsync<T>(string url, object obj, CancellationToken token = default);
    }
}
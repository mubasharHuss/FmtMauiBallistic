using FmtMauiBallistic.Models;
using Microsoft.Maui.Storage;
using Newtonsoft.Json;

namespace FmtMauiBallistic.Services;

internal static class SessionStore
{
    // Only an opaque handle and expiration are visible to synchronous OS schedulers.
    private const string Handle = "fmt.session.id";
    private const string Expiration = "fmt.session.until";
    private const string Prefix = "fmt.session.v1.";

    internal static string CurrentId => Preferences.Get(Handle, string.Empty);

    // Expired handles still identify which session needs cleanup.
    internal static bool IsCurrent(string id) => id.Length != 0 && id == CurrentId;

    internal static string Snapshot =>
        Preferences.Get(Expiration, 0L) > DateTime.UtcNow.Ticks
            ? CurrentId : string.Empty;

    internal static bool IsValid(JwtTokenModel? token) =>
        !string.IsNullOrWhiteSpace(token?.AccessToken) &&
        token.ExpiresOn.ToUniversalTime() > DateTime.UtcNow;

    internal static string RequireAccessToken()
    {
        var token = App.LoggedInUser?.JwtToken;
        if (!IsValid(token)) throw new InvalidOperationException("Session expired. Please sign in again.");
        return token!.AccessToken;
    }

    internal static void SetExpiry(JwtTokenModel token, DateTime requestedUtc)
    {
        if (token.ExpiresOn != default)
            token.ExpiresOn = token.ExpiresOn.ToUniversalTime();
        else if (token.ExpiresIn > 0)
            token.ExpiresOn = requestedUtc.AddSeconds(token.ExpiresIn);
        else if (token.ExpiresIn == 0)
            token.ExpiresOn = requestedUtc.AddMinutes(30);
    }

    internal static async Task SaveAsync(LoggedInUser user)
    {
        if (!IsValid(user.JwtToken) || string.IsNullOrWhiteSpace(user.UserName) ||
            user.LoggedInUserRoles == null || user.UserGuid == Guid.Empty)
            throw new InvalidOperationException("Incomplete sign-in.");

        Clear();
        string id = Guid.NewGuid().ToString("N");
        await SecureStorage.Default.SetAsync(Prefix + id, JsonConvert.SerializeObject(user));
        Preferences.Set(Expiration, user.JwtToken.ExpiresOn.ToUniversalTime().Ticks);
        Preferences.Set(Handle, id);
    }

    internal static async Task<LoggedInUser?> ReadAsync(string id)
    {
        if (id.Length == 0 || id != Snapshot) return null;
        var json = await SecureStorage.Default.GetAsync(Prefix + id);
        if (string.IsNullOrEmpty(json) || id != Snapshot) return null;
        var user = JsonConvert.DeserializeObject<LoggedInUser>(json);
        return user != null && IsValid(user.JwtToken) && user.UserGuid != Guid.Empty &&
            !string.IsNullOrWhiteSpace(user.UserName) && user.LoggedInUserRoles != null ? user : null;
    }

    internal static void Clear()
    {
        var id = Preferences.Get(Handle, string.Empty);
        Preferences.Remove(Handle);
        Preferences.Remove(Expiration);
        Preferences.Remove(nameof(App.LoggedInUser));
        if (id.Length == 0) return;
        try { SecureStorage.Default.Remove(Prefix + id); }
        catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Secure cleanup: {ex.GetType().Name}"); }
    }
}

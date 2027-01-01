using Microsoft.Maui.Storage;

namespace FmtMauiBallistic.Services;

// A single device-local pointer. Only SecureStorage holds the password.
internal static class SavedLogin
{
    private const string Pointer = "fmt.login.password.slot";

    private static string Slot(Guid account, string login)
    {
        var identity = System.Text.Encoding.UTF8.GetBytes($"{account:N}:{login}");
        return "fmt.login.password." + Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(identity)) + ".";
    }

    internal static bool Matches(Guid account, string login) =>
        MatchesKey(Preferences.Get(Pointer, ""), account, login);

    private static bool MatchesKey(string key, Guid account, string login) =>
        account != Guid.Empty && !string.IsNullOrWhiteSpace(login) &&
        key.StartsWith(Slot(account, login), StringComparison.Ordinal);

    internal static async Task<string?> ReadAsync(Guid account, string login)
    {
        var key = Preferences.Get(Pointer, "");
        if (!MatchesKey(key, account, login)) return null;
        try
        {
            var password = await SecureStorage.Default.GetAsync(key);
            return Preferences.Get(Pointer, "") == key ? password : null;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Saved login unavailable: {ex.GetType().Name}");
            return null;
        }
    }

    internal static async Task<bool> SaveAsync(Guid account, string login, string password)
    {
        if (account == Guid.Empty || string.IsNullOrWhiteSpace(login) || string.IsNullOrEmpty(password))
            return false;

        Forget();
        string key = Slot(account, login) + Guid.NewGuid().ToString("N");
        try
        {
            await SecureStorage.Default.SetAsync(key, password);
            if (await SecureStorage.Default.GetAsync(key) != password)
            {
                SecureStorage.Default.Remove(key);
                return false;
            }
            Preferences.Set(Pointer, key);
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Saved login write failed: {ex.GetType().Name}");
            return false;
        }
    }

    internal static void Forget()
    {
        string key = Preferences.Get(Pointer, "");
        Preferences.Remove(Pointer);
        if (!key.StartsWith("fmt.login.password.", StringComparison.Ordinal)) return;
        try { SecureStorage.Default.Remove(key); }
        catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Saved login removal: {ex.GetType().Name}"); }
    }
}

using FmtMauiBallistic;
using FmtMauiBallistic.Data;
using FmtMauiBallistic.Models;
using FmtMauiBallistic.Services;
using Microsoft.Maui.Storage;

static void Check(bool ok, string message)
{
    if (!ok) throw new InvalidOperationException(message);
}

var now = DateTime.UtcNow;
var token = new JwtTokenModel { AccessToken = "test-secret", ExpiresIn = 3600 };
SessionStore.SetExpiry(token, now);
Check(token.ExpiresOn == now.AddHours(1), "Relative lifetime");
var expired = new JwtTokenModel { AccessToken = "old", ExpiresOn = now.AddMinutes(-1), ExpiresIn = 999 };
SessionStore.SetExpiry(expired, now);
Check(!SessionStore.IsValid(expired), "Absolute expiry must win");
var user = new LoggedInUser { JwtToken = token, UserName = "A", UserGuid = Guid.NewGuid(), LoggedInUserRoles = [] };
Preferences.Set("theme", "dark");
Preferences.Set("LoggedInUser", "legacy");
await SessionStore.SaveAsync(user);
string id = SessionStore.Snapshot;
Check((await SessionStore.ReadAsync(id))?.UserName == "A", "Restore");
ForegroundChecks.Run();
string notificationTag = NotificationTag.NewTag(id);
Check(NotificationTag.Matches(notificationTag, id), "Accept current inbox tap");
Check(!NotificationTag.Matches(notificationTag, ""), "Reject signed-out tap");
Check(!NotificationTag.Matches(notificationTag + "x", id), "Reject invalid delivery ID");
Check(!NotificationTag.Matches(null, id), "Reject missing delivery ID");
Check(!Preferences.Values.Values.Any(v => v.ToString()!.Contains(token.AccessToken)), "Token in preferences");
user.UserName = "B";
user.UserGuid = Guid.NewGuid();
await SessionStore.SaveAsync(user);
Check(await SessionStore.ReadAsync(id) == null, "Stale session");
string replacement = SessionStore.Snapshot;
Check(!NotificationTag.Matches(notificationTag, replacement), "Reject previous login tap");
Check(!SessionStore.IsCurrent(id) && SessionStore.IsCurrent(replacement), "Ignore previous login rejection");
Preferences.Set("fmt.session.until", DateTime.UtcNow.AddSeconds(-1).Ticks);
Check(SessionStore.Snapshot.Length == 0 && SessionStore.IsCurrent(replacement), "Expired handle available for cleanup");
Check(await SessionStore.ReadAsync(replacement) == null, "Expired login cannot restore");
SessionStore.Clear();
Check(!SessionStore.IsCurrent(replacement) && !SessionStore.IsCurrent(""), "Ignore late rejection after logout");
Check(SessionStore.Snapshot == "" && SecureStorage.Default.Values.Count == 0, "Logout");
Check(Preferences.Values.Count == 1 && Preferences.Get("theme", "") == "dark", "Unrelated settings");
user.LoggedInUserRoles = null;
try { await SessionStore.SaveAsync(user); }
catch (InvalidOperationException) { }
Check(SessionStore.Snapshot == "", "Missing roles");
Console.WriteLine("Session checks passed.");

var firstAccount = Guid.NewGuid();
SecureStorage.Default.DropWrites = true;
Check(!await SavedLogin.SaveAsync(firstAccount, "alice", "test-password"), "Detect failed persistence");
Check(!SavedLogin.Matches(firstAccount, "alice"), "No autofill after failed persistence");
SecureStorage.Default.DropWrites = false;
var secondAccount = Guid.NewGuid();
Check(await SavedLogin.SaveAsync(firstAccount, "alice", "test-password"), "Save password");
Check(!Preferences.Values.Values.Any(v => v.ToString()!.Contains("test-password")), "Password in preferences");
SessionStore.Clear();
Check(await SavedLogin.ReadAsync(firstAccount, "alice") == "test-password", "Remember after logout");
Check(await SavedLogin.ReadAsync(secondAccount, "alice") == null, "Reject different account");
Check(await SavedLogin.ReadAsync(firstAccount, "bob") == null, "Reject different login");
Check(await SavedLogin.SaveAsync(firstAccount, "alice", "edited-password"), "Update remembered password");
SessionStore.Clear();
Check(await SavedLogin.ReadAsync(firstAccount, "alice") == "edited-password", "Restore updated password");
Check(await SavedLogin.SaveAsync(secondAccount, "bob", "replacement"), "Switch login");
Check(!SavedLogin.Matches(firstAccount, "alice") && SecureStorage.Default.Values.Count == 1, "Replace previous login");
SavedLogin.Forget();
Check(await SavedLogin.ReadAsync(secondAccount, "bob") == null && SecureStorage.Default.Values.Count == 0, "Forget login");
Console.WriteLine("Saved login checks passed.");

SQLitePCL.Batteries_V2.Init();
try
{
    using var db = new DatabaseContext();
    var original = new UserProfileModel { UserName = "staff", Password = "legacy", LastIndexOfNotificationReceived = 7 };
    await db.AddItemAsync(original);
    await db.AddItemAsync(new NotificationsModel { ReceivedOn = now });
    await db.RemoveLegacyPasswordsAsync();
    var account = Guid.NewGuid();
    await db.PrepareProfileAsync("staff", account, false);
    var profile = (await db.GetAllAsync<UserProfileModel>())!.Single();
    Check(profile.UserName == "" && profile.Password == "", "Forgotten credentials");
    Check(profile.LastIndexOfNotificationReceived == 7 && await db.CountUnreadAsync() == 1, "Upgrade history");
    await db.SaveNotificationsAsync(profile, 8, [new NotificationsModel { ReceivedOn = now }], () => {});
    await db.PrepareProfileAsync("staff", account, true);
    profile = (await db.GetAllAsync<UserProfileModel>())!.Single();
    Check(profile.LastIndexOfNotificationReceived == 8 && await db.CountUnreadAsync() == 2, "Same account");
    var displayed = (await db.GetAllAsync<NotificationsModel>())!.Max(n => n.MobileNotificationIndex);
    await db.SaveNotificationsAsync(profile, 9, [new NotificationsModel { ReceivedOn = now }], () => {});
    await db.MarkInboxReadThroughAsync(displayed, () => false);
    Check(await db.CountUnreadAsync() == 3, "Closed inbox must not mark rows read");
    await db.MarkInboxReadThroughAsync(displayed, () => true);
    Check(await db.CountUnreadAsync() == 1, "Arrival during refresh stays unread");
    bool rejected = false;
    try
    {
        await db.SaveNotificationsAsync(profile, 9, [new NotificationsModel { ReceivedOn = now }], () => {});
    }
    catch (InvalidOperationException) { rejected = true; }
    Check(rejected && await db.CountUnreadAsync() == 1, "Reject stale duplicate batch");
    await db.PrepareProfileAsync("other", Guid.NewGuid(), true);
    profile = (await db.GetAllAsync<UserProfileModel>())!.Single();
    Check(profile.LastIndexOfNotificationReceived == 0 && await db.CountUnreadAsync() == 0, "Account switch");
    Console.WriteLine("SQLite checks passed.");
}
finally
{
    SQLite.SQLiteAsyncConnection.ResetPool();
    File.Delete(FmtAppContants.DatabasePath);
}

// Platform substitutes for running these checks without Android/iOS workloads.
namespace FalconMegaSolutions.BaseStandard.Enums { public enum FmtUserRole { Customer } }
namespace FmtMauiBallistic
{
    static class App { public static LoggedInUser? LoggedInUser { get; set; } }
    static class FmtAppContants { public static readonly string DatabasePath = Path.GetTempFileName(); }
}
namespace Microsoft.Maui.Storage
{
    static class Preferences
    {
        public static Dictionary<string, object> Values { get; } = new();
        public static T Get<T>(string key, T fallback) => Values.TryGetValue(key, out var value) ? (T)value : fallback;
        public static void Set<T>(string key, T value) => Values[key] = value!;
        public static bool Remove(string key) => Values.Remove(key);
    }
    class SecureStorage
    {
        public static SecureStorage Default { get; } = new();
        public Dictionary<string, string> Values { get; } = new();
        public bool DropWrites { get; set; }
        public Task SetAsync(string key, string value)
        {
            if (!DropWrites) Values[key] = value;
            return Task.CompletedTask;
        }
        public Task<string?> GetAsync(string key) => Task.FromResult(Values.GetValueOrDefault(key));
        public bool Remove(string key) => Values.Remove(key);
    }
}

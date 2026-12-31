using System.Security.Cryptography;
using System.Text;

namespace FmtMauiBallistic.Services;

internal static class NotificationTag
{
    // Only a session fingerprint and a unique delivery ID go into the OS payload.
    private static string Prefix(string session) =>
        "fmt.inbox." + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(session))) + ".";

    internal static string NewTag(string session) => Prefix(session) + Guid.NewGuid().ToString("N");

    internal static bool Matches(string? tag, string session)
    {
        if (session.Length == 0 || tag == null) return false;
        string prefix = Prefix(session);
        return tag.StartsWith(prefix, StringComparison.Ordinal) &&
               Guid.TryParseExact(tag[prefix.Length..], "N", out _);
    }
}

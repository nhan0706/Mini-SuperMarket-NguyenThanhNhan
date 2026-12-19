using System.Security.Cryptography;
using System.Text;

namespace MiniSupermarket.API.Data;

internal static class SessionIdentity
{
    internal const string VersionClaim = "session_version";

    internal static string VersionFor(string passwordHash) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(passwordHash)));
}

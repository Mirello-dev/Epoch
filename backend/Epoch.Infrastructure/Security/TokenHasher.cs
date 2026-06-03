using System.Security.Cryptography;
using System.Text;

namespace Epoch.Infrastructure.Security;

/// <summary>
/// SHA-256 hashing for opaque secrets (refresh tokens, API keys). These are
/// high-entropy random values, so a fast hash with constant-time comparison is
/// sufficient and lets us look rows up by hash.
/// </summary>
public static class TokenHasher
{
    public static string Hash(string value)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(value));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }

    public static bool FixedTimeEquals(string a, string b)
    {
        var ab = Encoding.UTF8.GetBytes(a);
        var bb = Encoding.UTF8.GetBytes(b);
        return CryptographicOperations.FixedTimeEquals(ab, bb);
    }
}

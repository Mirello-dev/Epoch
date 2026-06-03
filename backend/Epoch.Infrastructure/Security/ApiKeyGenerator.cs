using System.Security.Cryptography;

namespace Epoch.Infrastructure.Security;

public record GeneratedApiKey(string PlainText, string Hash);

/// <summary>
/// Generates API keys as 32 cryptographically random bytes. The plaintext is
/// shown to the user exactly once; only the SHA-256 hash is persisted.
/// </summary>
public static class ApiKeyGenerator
{
    public const string Prefix = "epoch_";

    public static GeneratedApiKey Generate()
    {
        var bytes = RandomNumberGenerator.GetBytes(32);
        var plain = Prefix + Base64UrlEncode(bytes);
        return new GeneratedApiKey(plain, TokenHasher.Hash(plain));
    }

    public static string HashOf(string plainKey) => TokenHasher.Hash(plainKey);

    private static string Base64UrlEncode(byte[] bytes) =>
        Convert.ToBase64String(bytes)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
}

using System.Security.Cryptography;

namespace Epoch.Infrastructure.Security;

public static class VerificationCodeGenerator
{
    /// <summary>Generates a uniformly distributed six-digit numeric code.</summary>
    public static string Generate() => RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
}

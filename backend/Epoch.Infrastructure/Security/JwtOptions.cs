namespace Epoch.Infrastructure.Security;

public class JwtOptions
{
    public const string SectionName = "Jwt";

    /// <summary>
    /// Base64-encoded PKCS#8 RSA private key used to sign access tokens with
    /// RS256. When empty (dev/test) an ephemeral key is generated at startup.
    /// </summary>
    public string Secret { get; set; } = string.Empty;

    public string Issuer { get; set; } = "epoch";
    public string Audience { get; set; } = "epoch";
    public int AccessTokenMinutes { get; set; } = 15;
    public int RefreshTokenDays { get; set; } = 30;
}

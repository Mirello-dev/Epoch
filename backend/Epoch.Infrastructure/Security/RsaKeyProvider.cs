using System.Security.Cryptography;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Epoch.Infrastructure.Security;

/// <summary>
/// Owns the RSA key pair used for RS256 JWT signing and validation. In
/// production the private key is supplied via configuration as a base64 PKCS#8
/// blob; in dev/test an ephemeral key is generated so tokens still work without
/// any secret being committed.
/// </summary>
public class RsaKeyProvider : IDisposable
{
    private readonly RSA _rsa;

    public RsaSecurityKey SecurityKey { get; }

    public RsaKeyProvider(IOptions<JwtOptions> options, ILogger<RsaKeyProvider> logger)
    {
        _rsa = RSA.Create(2048);
        var secret = options.Value.Secret;

        if (!string.IsNullOrWhiteSpace(secret))
        {
            try
            {
                _rsa.ImportPkcs8PrivateKey(Convert.FromBase64String(secret), out _);
            }
            catch (Exception ex) when (ex is FormatException or CryptographicException)
            {
                logger.LogWarning(
                    "Jwt:Secret is not a valid base64 PKCS#8 RSA key; falling back to an ephemeral key");
            }
        }
        else
        {
            logger.LogWarning("No Jwt:Secret configured; using an ephemeral RSA key (dev/test only)");
        }

        SecurityKey = new RsaSecurityKey(_rsa);
    }

    public void Dispose() => _rsa.Dispose();
}

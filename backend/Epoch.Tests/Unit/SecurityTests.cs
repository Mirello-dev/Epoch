using Epoch.Core.Entities;
using Epoch.Infrastructure.Security;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using Xunit;

namespace Epoch.Tests.Unit;

public class SecurityTests
{
    [Fact]
    public void Password_hash_verifies_correct_password()
    {
        var hasher = new BCryptPasswordHasher();
        var hash = hasher.Hash("correct horse battery staple");

        Assert.True(hasher.Verify("correct horse battery staple", hash));
        Assert.False(hasher.Verify("wrong password", hash));
    }

    [Fact]
    public void Password_hash_uses_work_factor_12()
    {
        var hash = new BCryptPasswordHasher().Hash("password123");
        Assert.StartsWith("$2", hash);
        Assert.Contains("$12$", hash);
    }

    [Fact]
    public void Api_key_generation_is_unique_and_hashes_consistently()
    {
        var a = ApiKeyGenerator.Generate();
        var b = ApiKeyGenerator.Generate();

        Assert.NotEqual(a.PlainText, b.PlainText);
        Assert.StartsWith(ApiKeyGenerator.Prefix, a.PlainText);
        Assert.Equal(a.Hash, ApiKeyGenerator.HashOf(a.PlainText));
        Assert.NotEqual(a.Hash, b.Hash);
    }

    [Fact]
    public void Token_hasher_is_deterministic_and_fixed_time_compare_works()
    {
        var hash1 = TokenHasher.Hash("some-token");
        var hash2 = TokenHasher.Hash("some-token");

        Assert.Equal(hash1, hash2);
        Assert.True(TokenHasher.FixedTimeEquals("123456", "123456"));
        Assert.False(TokenHasher.FixedTimeEquals("123456", "654321"));
    }

    [Fact]
    public void Jwt_access_token_is_signed_with_rs256_and_validates()
    {
        var keyProvider = new RsaKeyProvider(
            Options.Create(new JwtOptions()), NullLogger<RsaKeyProvider>.Instance);
        var service = new JwtTokenService(keyProvider, Options.Create(new JwtOptions()));

        var user = new User { Id = Guid.NewGuid(), Email = "user@example.com" };
        var token = service.CreateAccessToken(user);

        var handler = new JwtSecurityTokenHandler { MapInboundClaims = false };
        var parameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = "epoch",
            ValidateAudience = true,
            ValidAudience = "epoch",
            ValidateLifetime = true,
            IssuerSigningKey = keyProvider.SecurityKey,
            ValidAlgorithms = [SecurityAlgorithms.RsaSha256]
        };

        var principal = handler.ValidateToken(token, parameters, out var validated);
        Assert.Equal(SecurityAlgorithms.RsaSha256, ((JwtSecurityToken)validated).SignatureAlgorithm);
        Assert.Equal(user.Id.ToString(), principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value);
    }

    [Fact]
    public void Jwt_validation_rejects_token_from_different_key()
    {
        var keyA = new RsaKeyProvider(Options.Create(new JwtOptions()), NullLogger<RsaKeyProvider>.Instance);
        var keyB = new RsaKeyProvider(Options.Create(new JwtOptions()), NullLogger<RsaKeyProvider>.Instance);
        var service = new JwtTokenService(keyA, Options.Create(new JwtOptions()));

        var token = service.CreateAccessToken(new User { Id = Guid.NewGuid(), Email = "x@y.com" });

        var parameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = "epoch",
            ValidateAudience = true,
            ValidAudience = "epoch",
            IssuerSigningKey = keyB.SecurityKey,
            ValidAlgorithms = [SecurityAlgorithms.RsaSha256]
        };

        Assert.ThrowsAny<SecurityTokenException>(() =>
            new JwtSecurityTokenHandler().ValidateToken(token, parameters, out _));
    }

    [Fact]
    public void Verification_code_is_six_digits()
    {
        for (var i = 0; i < 50; i++)
        {
            var code = VerificationCodeGenerator.Generate();
            Assert.Equal(6, code.Length);
            Assert.True(code.All(char.IsDigit));
        }
    }
}

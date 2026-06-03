using Epoch.Infrastructure.Services;

namespace Epoch.Api.Auth;

/// <summary>
/// Centralises issuing and clearing the httpOnly auth cookies so the JWT never
/// touches JS-accessible storage.
/// </summary>
public static class AuthCookies
{
    public const string AccessCookie = "epoch_access";
    public const string RefreshCookie = "epoch_refresh";

    public static void Set(HttpResponse response, AuthTokens tokens, int accessMinutes)
    {
        response.Cookies.Append(AccessCookie, tokens.AccessToken, Build(tokens.RefreshExpiresAt, accessMinutes, isAccess: true));
        response.Cookies.Append(RefreshCookie, tokens.RefreshToken, Build(tokens.RefreshExpiresAt, accessMinutes, isAccess: false));
    }

    public static void Clear(HttpResponse response)
    {
        var options = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Path = "/"
        };
        response.Cookies.Delete(AccessCookie, options);
        response.Cookies.Delete(RefreshCookie, options);
    }

    private static CookieOptions Build(DateTimeOffset refreshExpiry, int accessMinutes, bool isAccess) => new()
    {
        HttpOnly = true,
        Secure = true,
        SameSite = SameSiteMode.Strict,
        Path = "/",
        Expires = isAccess ? DateTimeOffset.UtcNow.AddMinutes(accessMinutes) : refreshExpiry
    };
}

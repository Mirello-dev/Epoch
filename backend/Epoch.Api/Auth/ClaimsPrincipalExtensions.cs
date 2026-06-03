using System.Security.Claims;
using Epoch.Core.Common;

namespace Epoch.Api.Auth;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal principal)
    {
        var value = principal.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? principal.FindFirstValue("sub");

        if (Guid.TryParse(value, out var id))
        {
            return id;
        }

        throw AppException.Unauthorized();
    }

    public static Guid GetApiKeyId(this ClaimsPrincipal principal)
    {
        var value = principal.FindFirstValue(ApiKeyAuthenticationHandler.ApiKeyIdClaim);
        return Guid.TryParse(value, out var id) ? id : throw AppException.Unauthorized();
    }
}

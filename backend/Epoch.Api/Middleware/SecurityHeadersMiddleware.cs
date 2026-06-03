namespace Epoch.Api.Middleware;

/// <summary>
/// Adds hardening headers to every response. The CSP is API-appropriate: no
/// scripts or framed content are served, so everything but self is denied.
/// </summary>
public class SecurityHeadersMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var headers = context.Response.Headers;
        headers["X-Content-Type-Options"] = "nosniff";
        headers["X-Frame-Options"] = "DENY";
        headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
        headers["Permissions-Policy"] = "camera=(), microphone=()";

        // The interactive docs page needs to load scripts/styles; the rest of
        // the API serves only JSON and gets a lock-everything-down policy.
        var path = context.Request.Path;
        var isDocs = path.StartsWithSegments("/scalar") || path.StartsWithSegments("/openapi");
        headers["Content-Security-Policy"] = isDocs
            ? "default-src 'self'; script-src 'self' 'unsafe-inline'; style-src 'self' 'unsafe-inline'; img-src 'self' data:"
            : "default-src 'none'; frame-ancestors 'none'; base-uri 'none'; form-action 'none'";

        await next(context);
    }
}

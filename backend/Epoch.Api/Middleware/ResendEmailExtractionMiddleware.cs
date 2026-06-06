using System.Text.Json;
using Epoch.Core.Dtos;

namespace Epoch.Api.Middleware;

/// <summary>
/// The resend-verification rate limit is keyed per email, but the rate limiter
/// runs before model binding. This middleware buffers the request body for that
/// one route and stashes the email so the limiter partition can read it.
/// </summary>
public class ResendEmailExtractionMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        if (HttpMethods.IsPost(context.Request.Method) &&
            context.Request.Path.Equals("/api/auth/resend-verification", StringComparison.OrdinalIgnoreCase))
        {
            context.Request.EnableBuffering();
            try
            {
                var request = await context.Request.ReadFromJsonAsync<ResendVerificationRequest>();
                if (request is not null && !string.IsNullOrWhiteSpace(request.Email))
                {
                    context.Items["rl_email"] = request.Email.Trim();
                }
            }
            catch (JsonException)
            {
                // Malformed body is handled later by validation.
            }

            context.Request.Body.Position = 0;
        }

        await next(context);
    }
}

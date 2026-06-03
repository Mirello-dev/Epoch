using System.Threading.RateLimiting;
using Epoch.Core.Common;
using Epoch.Core.Dtos;
using Microsoft.AspNetCore.RateLimiting;

namespace Epoch.Api.RateLimiting;

public static class RateLimiterConfig
{
    public const string Heartbeat = "heartbeat";
    public const string Login = "login";
    public const string Signup = "signup";
    public const string ResendVerification = "resend-verification";

    public static void Configure(RateLimiterOptions options) => Configure(options, disableIpLimits: false);

    /// <param name="disableIpLimits">
    /// When true the IP/email partitioned limiters (login, signup, resend) become
    /// no-ops. Used by integration tests, where every request shares one source
    /// IP and would otherwise trip the limits during setup. The per-API-key
    /// heartbeat limiter always stays active.
    /// </param>
    public static void Configure(RateLimiterOptions options, bool disableIpLimits)
    {
        options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
        options.OnRejected = async (context, token) =>
        {
            context.HttpContext.Response.ContentType = "application/json";
            await context.HttpContext.Response.WriteAsJsonAsync(
                ApiResponse<object>.Fail(ErrorCodes.RateLimited, "Too many requests. Please slow down."),
                cancellationToken: token);
        };

        // Heartbeat: max 2 per minute per API key.
        options.AddPolicy(Heartbeat, context => RateLimitPartition.GetFixedWindowLimiter(
            PartitionKey(context, "Authorization", fallbackToIp: false),
            _ => new FixedWindowRateLimiterOptions { PermitLimit = 2, Window = TimeSpan.FromMinutes(1) }));

        // Login: max 10 per minute per IP.
        options.AddPolicy(Login, context => Fixed(disableIpLimits, IpKey(context), 10, TimeSpan.FromMinutes(1)));

        // Signup: max 5 per minute per IP.
        options.AddPolicy(Signup, context => Fixed(disableIpLimits, IpKey(context), 5, TimeSpan.FromMinutes(1)));

        // Resend verification: max 3 per hour per email.
        options.AddPolicy(ResendVerification, context => Fixed(disableIpLimits, EmailKey(context), 3, TimeSpan.FromHours(1)));
    }

    private static RateLimitPartition<string> Fixed(bool disabled, string key, int permit, TimeSpan window) =>
        disabled
            ? RateLimitPartition.GetNoLimiter(key)
            : RateLimitPartition.GetFixedWindowLimiter(
                key, _ => new FixedWindowRateLimiterOptions { PermitLimit = permit, Window = window });

    private static string PartitionKey(HttpContext context, string header, bool fallbackToIp)
    {
        var value = context.Request.Headers[header].ToString();
        if (!string.IsNullOrEmpty(value))
        {
            return value;
        }

        return fallbackToIp ? IpKey(context) : "anonymous";
    }

    private static string IpKey(HttpContext context) =>
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

    private static string EmailKey(HttpContext context)
    {
        // The email is read from the buffered body by the endpoint; fall back to
        // IP partitioning when it has not been stashed yet.
        if (context.Items.TryGetValue("rl_email", out var email) && email is string s && !string.IsNullOrEmpty(s))
        {
            return s.ToLowerInvariant();
        }

        return IpKey(context);
    }
}

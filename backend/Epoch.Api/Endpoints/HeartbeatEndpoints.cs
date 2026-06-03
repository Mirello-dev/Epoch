using Epoch.Api.Auth;
using Epoch.Api.RateLimiting;
using Epoch.Api.Validation;
using Epoch.Core.Common;
using Epoch.Core.Dtos;
using Epoch.Infrastructure.Services;
using FluentValidation;

namespace Epoch.Api.Endpoints;

public static class HeartbeatEndpoints
{
    public static void MapHeartbeatEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/heartbeat", async (
            HeartbeatRequest request,
            IValidator<HeartbeatRequest> validator,
            HeartbeatService heartbeats,
            HttpContext context,
            CancellationToken ct) =>
        {
            await RequestValidator.ValidateAsync(validator, request);
            var userId = context.User.GetUserId();
            var apiKeyId = context.User.GetApiKeyId();
            await heartbeats.IngestAsync(userId, apiKeyId, request, ct);
            return Results.Ok(ApiResponse<HeartbeatAcceptedResponse>.Ok(new HeartbeatAcceptedResponse(true)));
        })
        .WithTags("Heartbeat")
        .RequireAuthorization(policy => policy
            .AddAuthenticationSchemes(ApiKeyAuthenticationHandler.SchemeName)
            .RequireAuthenticatedUser())
        .RequireRateLimiting(RateLimiterConfig.Heartbeat);
    }
}

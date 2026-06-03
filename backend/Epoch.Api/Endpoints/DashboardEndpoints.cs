using Epoch.Api.Auth;
using Epoch.Core.Common;
using Epoch.Core.Dtos;
using Epoch.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace Epoch.Api.Endpoints;

public static class DashboardEndpoints
{
    public static void MapDashboardEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/dashboard")
            .WithTags("Dashboard")
            .RequireAuthorization(policy => policy
                .AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme)
                .RequireAuthenticatedUser());

        group.MapGet("/stats", async (
            string? range,
            DashboardService dashboard,
            HttpContext context,
            CancellationToken ct) =>
        {
            var stats = await dashboard.GetStatsAsync(context.User.GetUserId(), range ?? "today", ct);
            return Results.Ok(ApiResponse<DashboardStatsResponse>.Ok(stats));
        });

        group.MapGet("/leaderboard", async (
            DashboardService dashboard,
            HttpContext context,
            CancellationToken ct) =>
        {
            var board = await dashboard.GetLeaderboardAsync(context.User.GetUserId(), ct);
            return Results.Ok(ApiResponse<LeaderboardResponse>.Ok(board));
        });

        // Public, unauthenticated leaderboard for the /leaderboard page. The
        // current-user highlight is resolved from the optional JWT cookie when
        // present, but auth is never required.
        app.MapGet("/api/leaderboard", async (
            DashboardService dashboard,
            CancellationToken ct) =>
        {
            var board = await dashboard.GetLeaderboardAsync(null, ct);
            return Results.Ok(ApiResponse<LeaderboardResponse>.Ok(board));
        }).WithTags("Dashboard").AllowAnonymous();
    }
}

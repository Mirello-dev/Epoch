using Epoch.Api.Auth;
using Epoch.Core.Common;
using Epoch.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace Epoch.Api.Endpoints;

public static class ExportEndpoints
{
    public static void MapExportEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/export", async (
            string? format,
            string? dataset,
            ExportService export,
            HttpContext context,
            CancellationToken ct) =>
        {
            var userId = context.User.GetUserId();
            var response = context.Response;

            var isCsv = string.Equals(format, "csv", StringComparison.OrdinalIgnoreCase);
            var isJson = format is null || string.Equals(format, "json", StringComparison.OrdinalIgnoreCase);
            if (!isCsv && !isJson)
            {
                throw AppException.Validation("Unsupported export format.");
            }

            // "heartbeats" is the raw, re-importable backup; the default is the
            // aggregated daily-stats view.
            var isHeartbeats = string.Equals(dataset, "heartbeats", StringComparison.OrdinalIgnoreCase);
            if (dataset is not null && !isHeartbeats &&
                !string.Equals(dataset, "stats", StringComparison.OrdinalIgnoreCase))
            {
                throw AppException.Validation("Unsupported export dataset.");
            }

            var ext = isCsv ? "csv" : "json";
            var name = isHeartbeats ? "epoch-heartbeats" : "epoch-export";
            response.ContentType = isCsv ? "text/csv" : "application/json";
            response.Headers.ContentDisposition = $"attachment; filename={name}.{ext}";

            if (isHeartbeats)
            {
                if (isCsv)
                {
                    await export.WriteHeartbeatsCsvAsync(response.Body, userId, ct);
                }
                else
                {
                    await export.WriteHeartbeatsJsonAsync(response.Body, userId, ct);
                }
            }
            else if (isCsv)
            {
                await export.WriteCsvAsync(response.Body, userId, ct);
            }
            else
            {
                await export.WriteJsonAsync(response.Body, userId, ct);
            }

            return Results.Empty;
        })
        .WithTags("Export")
        .RequireAuthorization(policy => policy
            .AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme)
            .RequireAuthenticatedUser());
    }
}

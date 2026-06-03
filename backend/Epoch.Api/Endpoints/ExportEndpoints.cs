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
            ExportService export,
            HttpContext context,
            CancellationToken ct) =>
        {
            var userId = context.User.GetUserId();
            var response = context.Response;

            if (string.Equals(format, "csv", StringComparison.OrdinalIgnoreCase))
            {
                response.ContentType = "text/csv";
                response.Headers.ContentDisposition = "attachment; filename=epoch-export.csv";
                await export.WriteCsvAsync(response.Body, userId, ct);
            }
            else if (format is null || string.Equals(format, "json", StringComparison.OrdinalIgnoreCase))
            {
                response.ContentType = "application/json";
                response.Headers.ContentDisposition = "attachment; filename=epoch-export.json";
                await export.WriteJsonAsync(response.Body, userId, ct);
            }
            else
            {
                throw AppException.Validation("Unsupported export format.");
            }

            return Results.Empty;
        })
        .WithTags("Export")
        .RequireAuthorization(policy => policy
            .AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme)
            .RequireAuthenticatedUser());
    }
}

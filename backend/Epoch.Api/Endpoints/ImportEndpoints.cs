using Epoch.Api.Auth;
using Epoch.Core.Common;
using Epoch.Core.Dtos;
using Epoch.Core.Import;
using Epoch.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Features;

namespace Epoch.Api.Endpoints;

public static class ImportEndpoints
{
    // Personal heartbeat exports can be tens of MB; allow generous uploads while
    // still bounding them.
    private const long MaxUploadBytes = 100L * 1024 * 1024;

    public static void MapImportEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/import")
            .WithTags("Import")
            .RequireAuthorization(policy => policy
                .AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme)
                .RequireAuthenticatedUser());

        // Lists the available providers so the UI can render the import form
        // generically from each provider's descriptor.
        group.MapGet("/providers", (ImportService import) =>
        {
            var providers = import.ListProviders()
                .Select(p => new ImportProviderDto(
                    p.Id,
                    p.Name,
                    p.SourceType == ImportSourceType.File ? "file" : "api",
                    p.AcceptedFormats))
                .ToList();

            return Results.Ok(ApiResponse<ImportProvidersResponse>.Ok(new ImportProvidersResponse(providers)));
        });

        // Runs an import for the given provider. The body is multipart/form-data
        // with an optional "file" (for file providers) and optional "apiKey" /
        // "format" / "options" fields. Form data is read directly so the endpoint
        // is not subject to minimal-API antiforgery binding for IFormFile.
        group.MapPost("/{providerId}", async (
            string providerId,
            ImportService import,
            HttpContext context,
            CancellationToken ct) =>
        {
            var sizeFeature = context.Features.Get<IHttpMaxRequestBodySizeFeature>();
            if (sizeFeature is not null && !sizeFeature.IsReadOnly)
            {
                sizeFeature.MaxRequestBodySize = MaxUploadBytes;
            }

            if (!context.Request.HasFormContentType)
            {
                throw AppException.Validation("Expected multipart/form-data.");
            }

            var form = await context.Request.ReadFormAsync(ct);
            var file = form.Files.GetFile("file");

            var input = new ImportInput
            {
                File = file?.OpenReadStream(),
                FileName = file?.FileName,
                Format = form["format"].FirstOrDefault(),
                ApiKey = form["apiKey"].FirstOrDefault(),
                Options = form["options"].FirstOrDefault()
            };

            var userId = context.User.GetUserId();
            var result = await import.ImportAsync(userId, providerId, input, ct);

            return Results.Ok(ApiResponse<ImportResultResponse>.Ok(
                new ImportResultResponse(result.Parsed, result.Imported, result.Skipped, result.Warnings)));
        })
        .DisableAntiforgery();
    }
}

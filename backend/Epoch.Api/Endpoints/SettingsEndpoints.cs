using Epoch.Api.Auth;
using Epoch.Api.Validation;
using Epoch.Core.Common;
using Epoch.Core.Dtos;
using Epoch.Infrastructure.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace Epoch.Api.Endpoints;

public static class SettingsEndpoints
{
    public static void MapSettingsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/settings")
            .WithTags("Settings")
            .RequireAuthorization(policy => policy
                .AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme)
                .RequireAuthenticatedUser());

        group.MapGet("/api-keys", async (
            ApiKeyService apiKeys,
            HttpContext context,
            CancellationToken ct) =>
        {
            var keys = await apiKeys.ListAsync(context.User.GetUserId(), ct);
            return Results.Ok(ApiResponse<IReadOnlyList<ApiKeyResponse>>.Ok(keys));
        });

        group.MapPost("/api-keys", async (
            CreateApiKeyRequest request,
            IValidator<CreateApiKeyRequest> validator,
            ApiKeyService apiKeys,
            HttpContext context,
            CancellationToken ct) =>
        {
            await RequestValidator.ValidateAsync(validator, request);
            var created = await apiKeys.CreateAsync(context.User.GetUserId(), request, ct);
            return Results.Ok(ApiResponse<CreatedApiKeyResponse>.Ok(created));
        });

        group.MapDelete("/api-keys/{id:guid}", async (
            Guid id,
            ApiKeyService apiKeys,
            HttpContext context,
            CancellationToken ct) =>
        {
            await apiKeys.RevokeAsync(context.User.GetUserId(), id, ct);
            return Results.Ok(ApiResponse<MessageResponse>.Ok(new MessageResponse("API key revoked.")));
        });

        app.MapGet("/api/validate-key", async (
            HttpRequest request,
            ApiKeyService apiKeys,
            CancellationToken ct) =>
        {
            var header = request.Headers.Authorization.ToString();
            const string prefix = "Bearer ";
            if (!header.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                return Results.Ok(ApiResponse<ValidateApiKeyResponse>.Ok(new ValidateApiKeyResponse(false, null, null)));

            var plainKey = header[prefix.Length..].Trim();
            if (string.IsNullOrEmpty(plainKey))
                return Results.Ok(ApiResponse<ValidateApiKeyResponse>.Ok(new ValidateApiKeyResponse(false, null, null)));

            var apiKey = await apiKeys.AuthenticateAsync(plainKey, ct);
            var response = apiKey is null
                ? new ValidateApiKeyResponse(false, null, null)
                : new ValidateApiKeyResponse(true, apiKey.Id, apiKey.UserId);

            return Results.Ok(ApiResponse<ValidateApiKeyResponse>.Ok(response));
        }).WithTags("Settings").AllowAnonymous();

        group.MapPatch("/profile", async (
            UpdateProfileRequest request,
            IValidator<UpdateProfileRequest> validator,
            ProfileService profiles,
            HttpContext context,
            CancellationToken ct) =>
        {
            await RequestValidator.ValidateAsync(validator, request);
            var updated = await profiles.UpdateAsync(context.User.GetUserId(), request, ct);
            return Results.Ok(ApiResponse<AuthUserResponse>.Ok(updated));
        });
    }
}

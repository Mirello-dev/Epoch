using Epoch.Api.Auth;
using Epoch.Api.Validation;
using Epoch.Core.Common;
using Epoch.Core.Dtos;
using Epoch.Infrastructure.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;

namespace Epoch.Api.Endpoints;

public static class AccountEndpoints
{
    public static void MapAccountEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/account", async (
            [FromBody] DeleteAccountRequest request,
            IValidator<DeleteAccountRequest> validator,
            AccountService account,
            HttpContext context,
            HttpResponse response,
            CancellationToken ct) =>
        {
            await RequestValidator.ValidateAsync(validator, request);
            await account.DeleteAsync(context.User.GetUserId(), request, ct);
            AuthCookies.Clear(response);
            return Results.Ok(ApiResponse<MessageResponse>.Ok(new MessageResponse("Account deleted.")));
        })
        .WithTags("Account")
        .RequireAuthorization(policy => policy
            .AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme)
            .RequireAuthenticatedUser());
    }
}

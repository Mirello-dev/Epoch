using Epoch.Api.Auth;
using Epoch.Api.RateLimiting;
using Epoch.Api.Validation;
using Epoch.Core.Common;
using Epoch.Core.Dtos;
using Epoch.Core.Entities;
using Epoch.Infrastructure.Security;
using Epoch.Infrastructure.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace Epoch.Api.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth").WithTags("Auth");

        group.MapPost("/signup", async (
            SignupRequest request,
            IValidator<SignupRequest> validator,
            AuthService auth,
            CancellationToken ct) =>
        {
            await RequestValidator.ValidateAsync(validator, request);
            var user = await auth.SignupAsync(request, ct);
            return Results.Ok(ApiResponse<SignupResponse>.Ok(new SignupResponse(user.Email, user.EmailVerified)));
        }).RequireRateLimiting(RateLimiterConfig.Signup);

        group.MapPost("/verify-email", async (
            VerifyEmailRequest request,
            IValidator<VerifyEmailRequest> validator,
            AuthService auth,
            IJwtTokenService jwt,
            HttpResponse response,
            CancellationToken ct) =>
        {
            await RequestValidator.ValidateAsync(validator, request);
            var tokens = await auth.VerifyEmailAsync(request, ct);
            AuthCookies.Set(response, tokens, jwt.AccessTokenMinutes);
            return Results.Ok(ApiResponse<LoginResponse>.Ok(new LoginResponse(ToUserResponse(tokens.User))));
        });

        group.MapPost("/resend-verification", async (
            ResendVerificationRequest request,
            IValidator<ResendVerificationRequest> validator,
            AuthService auth,
            CancellationToken ct) =>
        {
            await RequestValidator.ValidateAsync(validator, request);
            await auth.ResendVerificationAsync(request, ct);
            return Results.Ok(ApiResponse<MessageResponse>.Ok(new MessageResponse("If the account exists, a code was sent.")));
        }).RequireRateLimiting(RateLimiterConfig.ResendVerification);

        group.MapPost("/login", async (
            LoginRequest request,
            IValidator<LoginRequest> validator,
            AuthService auth,
            IJwtTokenService jwt,
            HttpResponse response,
            CancellationToken ct) =>
        {
            await RequestValidator.ValidateAsync(validator, request);
            var tokens = await auth.LoginAsync(request, ct);
            AuthCookies.Set(response, tokens, jwt.AccessTokenMinutes);
            return Results.Ok(ApiResponse<LoginResponse>.Ok(new LoginResponse(ToUserResponse(tokens.User))));
        }).RequireRateLimiting(RateLimiterConfig.Login);

        group.MapPost("/refresh", async (
            AuthService auth,
            IJwtTokenService jwt,
            HttpRequest httpRequest,
            HttpResponse response,
            CancellationToken ct) =>
        {
            var refresh = httpRequest.Cookies[AuthCookies.RefreshCookie];
            var tokens = await auth.RefreshAsync(refresh, ct);
            AuthCookies.Set(response, tokens, jwt.AccessTokenMinutes);
            return Results.Ok(ApiResponse<LoginResponse>.Ok(new LoginResponse(ToUserResponse(tokens.User))));
        });

        group.MapPost("/logout", async (
            AuthService auth,
            HttpRequest httpRequest,
            HttpResponse response,
            CancellationToken ct) =>
        {
            await auth.LogoutAsync(httpRequest.Cookies[AuthCookies.RefreshCookie], ct);
            AuthCookies.Clear(response);
            return Results.Ok(ApiResponse<MessageResponse>.Ok(new MessageResponse("Logged out.")));
        });

        group.MapGet("/me", async (
            AuthService auth,
            HttpContext context,
            CancellationToken ct) =>
        {
            var user = await auth.GetUserAsync(context.User.GetUserId(), ct);
            return Results.Ok(ApiResponse<AuthUserResponse>.Ok(ToUserResponse(user)));
        }).RequireAuthorization(policy => policy.AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme).RequireAuthenticatedUser());

        group.MapPost("/change-password", async (
            ChangePasswordRequest request,
            IValidator<ChangePasswordRequest> validator,
            AuthService auth,
            HttpContext context,
            HttpResponse response,
            CancellationToken ct) =>
        {
            await RequestValidator.ValidateAsync(validator, request);
            await auth.ChangePasswordAsync(context.User.GetUserId(), request, ct);
            // Sessions were invalidated; clear cookies so the client re-authenticates.
            AuthCookies.Clear(response);
            return Results.Ok(ApiResponse<MessageResponse>.Ok(new MessageResponse("Password changed.")));
        }).RequireAuthorization(policy => policy.AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme).RequireAuthenticatedUser());
    }

    private static AuthUserResponse ToUserResponse(User user) => new(
        user.Id, user.Email, user.EmailVerified,
        user.ShowOnLeaderboard, user.PreferredLanguage, user.PreferredTheme, user.TimeZone);
}

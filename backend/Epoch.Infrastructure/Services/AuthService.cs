using Epoch.Core.Common;
using Epoch.Core.Dtos;
using Epoch.Core.Entities;
using Epoch.Infrastructure.Data;
using Epoch.Infrastructure.Email;
using Epoch.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;

namespace Epoch.Infrastructure.Services;

public record AuthTokens(string AccessToken, string RefreshToken, DateTimeOffset RefreshExpiresAt, User User);

public class AuthService(
    EpochDbContext db,
    IPasswordHasher passwordHasher,
    IJwtTokenService jwt,
    IEmailSender email,
    TimeProvider clock)
{
    private const int VerificationTtlMinutes = 15;

    public async Task<User> GetUserAsync(Guid userId, CancellationToken ct)
    {
        return await db.Users.FirstOrDefaultAsync(u => u.Id == userId, ct)
            ?? throw AppException.Unauthorized();
    }

    public async Task<User> SignupAsync(SignupRequest request, CancellationToken ct)
    {
        var normalizedEmail = Normalize(request.Email);

        if (await db.Users.AnyAsync(u => u.Email == normalizedEmail, ct))
        {
            throw new AppException(ErrorCodes.EmailAlreadyExists, "An account with this email already exists.", 409);
        }

        var now = clock.GetUtcNow();
        var code = VerificationCodeGenerator.Generate();

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = normalizedEmail,
            PasswordHash = passwordHasher.Hash(request.Password),
            EmailVerified = false,
            VerificationCode = code,
            VerificationCodeExpiresAt = now.AddMinutes(VerificationTtlMinutes),
            CreatedAt = now
        };

        db.Users.Add(user);
        await db.SaveChangesAsync(ct);

        await email.SendVerificationCodeAsync(normalizedEmail, code, ct);
        return user;
    }

    public async Task<AuthTokens> VerifyEmailAsync(VerifyEmailRequest request, CancellationToken ct)
    {
        var normalizedEmail = Normalize(request.Email);
        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == normalizedEmail, ct)
            ?? throw new AppException(ErrorCodes.InvalidVerificationCode, "Invalid verification code.", 400);

        if (user.EmailVerified)
        {
            throw new AppException(ErrorCodes.AlreadyVerified, "Email is already verified.", 409);
        }

        if (user.VerificationCodeExpiresAt is null || user.VerificationCodeExpiresAt < clock.GetUtcNow())
        {
            throw new AppException(ErrorCodes.VerificationCodeExpired, "Verification code has expired.", 400);
        }

        if (user.VerificationCode is null || !TokenHasher.FixedTimeEquals(user.VerificationCode, request.Code))
        {
            throw new AppException(ErrorCodes.InvalidVerificationCode, "Invalid verification code.", 400);
        }

        user.EmailVerified = true;
        user.VerificationCode = null;
        user.VerificationCodeExpiresAt = null;
        await db.SaveChangesAsync(ct);

        return await IssueTokensAsync(user, ct);
    }

    public async Task ResendVerificationAsync(ResendVerificationRequest request, CancellationToken ct)
    {
        var normalizedEmail = Normalize(request.Email);
        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == normalizedEmail, ct);

        // Always succeed to avoid leaking which emails are registered.
        if (user is null || user.EmailVerified)
        {
            return;
        }

        var code = VerificationCodeGenerator.Generate();
        user.VerificationCode = code;
        user.VerificationCodeExpiresAt = clock.GetUtcNow().AddMinutes(VerificationTtlMinutes);
        await db.SaveChangesAsync(ct);

        await email.SendVerificationCodeAsync(normalizedEmail, code, ct);
    }

    public async Task<AuthTokens> LoginAsync(LoginRequest request, CancellationToken ct)
    {
        var normalizedEmail = Normalize(request.Email);
        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == normalizedEmail, ct);

        if (user is null || !passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            throw new AppException(ErrorCodes.InvalidCredentials, "Invalid email or password.", 401);
        }

        if (!user.EmailVerified)
        {
            throw new AppException(ErrorCodes.EmailNotVerified, "Email address is not verified.", 403);
        }

        return await IssueTokensAsync(user, ct);
    }

    public async Task<AuthTokens> RefreshAsync(string? refreshTokenPlain, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(refreshTokenPlain))
        {
            throw new AppException(ErrorCodes.InvalidToken, "Missing refresh token.", 401);
        }

        var hash = TokenHasher.Hash(refreshTokenPlain);
        var token = await db.RefreshTokens
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.TokenHash == hash, ct);

        if (token is null || token.RevokedAt is not null || token.ExpiresAt < clock.GetUtcNow() || token.User is null)
        {
            throw new AppException(ErrorCodes.InvalidToken, "Invalid or expired refresh token.", 401);
        }

        // Single-use rotation: the presented token is revoked and replaced.
        token.RevokedAt = clock.GetUtcNow();
        await db.SaveChangesAsync(ct);

        return await IssueTokensAsync(token.User, ct);
    }

    public async Task LogoutAsync(string? refreshTokenPlain, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(refreshTokenPlain))
        {
            return;
        }

        var hash = TokenHasher.Hash(refreshTokenPlain);
        var token = await db.RefreshTokens.FirstOrDefaultAsync(t => t.TokenHash == hash, ct);
        if (token is not null && token.RevokedAt is null)
        {
            token.RevokedAt = clock.GetUtcNow();
            await db.SaveChangesAsync(ct);
        }
    }

    public async Task ChangePasswordAsync(Guid userId, ChangePasswordRequest request, CancellationToken ct)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == userId, ct)
            ?? throw AppException.Unauthorized();

        if (!passwordHasher.Verify(request.CurrentPassword, user.PasswordHash))
        {
            throw new AppException(ErrorCodes.InvalidCredentials, "Current password is incorrect.", 400);
        }

        user.PasswordHash = passwordHasher.Hash(request.NewPassword);

        // Invalidate every active session on password change.
        var activeTokens = await db.RefreshTokens
            .Where(t => t.UserId == userId && t.RevokedAt == null)
            .ToListAsync(ct);
        foreach (var t in activeTokens)
        {
            t.RevokedAt = clock.GetUtcNow();
        }

        await db.SaveChangesAsync(ct);
    }

    private async Task<AuthTokens> IssueTokensAsync(User user, CancellationToken ct)
    {
        var now = clock.GetUtcNow();
        var refreshPlain = jwt.CreateRefreshToken();
        var refreshExpiry = now.AddDays(jwt.RefreshTokenDays);

        db.RefreshTokens.Add(new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = TokenHasher.Hash(refreshPlain),
            ExpiresAt = refreshExpiry,
            CreatedAt = now
        });
        await db.SaveChangesAsync(ct);

        var access = jwt.CreateAccessToken(user);
        return new AuthTokens(access, refreshPlain, refreshExpiry, user);
    }

    private static string Normalize(string email) => email.Trim().ToLowerInvariant();
}

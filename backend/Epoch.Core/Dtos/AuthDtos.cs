namespace Epoch.Core.Dtos;

public record SignupRequest(string Email, string Password);

public record VerifyEmailRequest(string Email, string Code);

public record ResendVerificationRequest(string Email);

public record LoginRequest(string Email, string Password);

public record ChangePasswordRequest(string CurrentPassword, string NewPassword);

public record AuthUserResponse(
    Guid Id,
    string Email,
    bool EmailVerified,
    bool ShowOnLeaderboard,
    string PreferredLanguage,
    string PreferredTheme,
    string TimeZone);

public record SignupResponse(string Email, bool EmailVerified);

public record LoginResponse(AuthUserResponse User);

public record MessageResponse(string Message);

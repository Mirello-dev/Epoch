namespace Epoch.Core.Common;

public static class ErrorCodes
{
    public const string ValidationFailed = "validation_failed";
    public const string EmailAlreadyExists = "email_already_exists";
    public const string InvalidCredentials = "invalid_credentials";
    public const string EmailNotVerified = "email_not_verified";
    public const string InvalidVerificationCode = "invalid_verification_code";
    public const string VerificationCodeExpired = "verification_code_expired";
    public const string AlreadyVerified = "already_verified";
    public const string InvalidToken = "invalid_token";
    public const string Unauthorized = "unauthorized";
    public const string NotFound = "not_found";
    public const string RateLimited = "rate_limited";
    public const string PasswordMismatch = "password_mismatch";
    public const string InvalidApiKey = "invalid_api_key";
    public const string InternalError = "internal_error";
}

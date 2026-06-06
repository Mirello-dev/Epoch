namespace Epoch.Core.Dtos;

public record CreateApiKeyRequest(string Name, DateTimeOffset? ExpiresAt);

public record ApiKeyResponse(
    Guid Id,
    string Name,
    DateTimeOffset CreatedAt,
    DateTimeOffset? ExpiresAt,
    DateTimeOffset? LastUsedAt);

public record CreatedApiKeyResponse(
    Guid Id,
    string Name,
    DateTimeOffset CreatedAt,
    DateTimeOffset? ExpiresAt,
    string Key);

public record UpdateProfileRequest(
    bool? ShowOnLeaderboard,
    string? PreferredLanguage,
    string? PreferredTheme,
    string? TimeZone = null);

public record DeleteAccountRequest(string Password);

public record ValidateApiKeyResponse(bool Valid, Guid? KeyId, Guid? UserId);

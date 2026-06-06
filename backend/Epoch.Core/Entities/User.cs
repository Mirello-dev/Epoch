namespace Epoch.Core.Entities;

public class User
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public bool EmailVerified { get; set; }
    public string? VerificationCode { get; set; }
    public DateTimeOffset? VerificationCodeExpiresAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public bool ShowOnLeaderboard { get; set; } = true;
    public string PreferredLanguage { get; set; } = "en";
    public string PreferredTheme { get; set; } = "system";
    public string TimeZone { get; set; } = "UTC";

    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    public ICollection<ApiKey> ApiKeys { get; set; } = new List<ApiKey>();
    public ICollection<Heartbeat> Heartbeats { get; set; } = new List<Heartbeat>();
}

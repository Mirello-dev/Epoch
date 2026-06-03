namespace Epoch.Core.Entities;

public class Heartbeat
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid ApiKeyId { get; set; }
    public DateTimeOffset Timestamp { get; set; }
    public string Ide { get; set; } = string.Empty;
    public string Os { get; set; } = string.Empty;
    public string Project { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public string File { get; set; } = string.Empty;
    public int DurationSeconds { get; set; }

    public User? User { get; set; }
}

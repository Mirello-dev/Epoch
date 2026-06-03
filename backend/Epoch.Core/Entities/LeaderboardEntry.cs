namespace Epoch.Core.Entities;

public class LeaderboardEntry
{
    public Guid UserId { get; set; }
    public long TotalSeconds { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}

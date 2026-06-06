namespace Epoch.Core.Entities;

public class HourlyStat
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public DateTimeOffset Hour { get; set; }
    public string Project { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public long TotalSeconds { get; set; }
}

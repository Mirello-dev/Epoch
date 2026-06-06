namespace Epoch.Core.Entities;

public class DailyStat
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public DateOnly Date { get; set; }
    public string Project { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public string Ide { get; set; } = string.Empty;
    public string Os { get; set; } = string.Empty;
    public long TotalSeconds { get; set; }
}

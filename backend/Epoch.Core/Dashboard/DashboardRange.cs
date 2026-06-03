namespace Epoch.Core.Dashboard;

public enum RangeGranularity
{
    Hourly,
    Daily
}

public record ResolvedRange(DateTimeOffset Start, DateTimeOffset End, RangeGranularity Granularity, string Name);

/// <summary>
/// Translates the public range tokens (today, yesterday, 7d, 90d, all) into a
/// concrete UTC window and the bucket granularity used by the line chart.
/// </summary>
public static class DashboardRange
{
    public static bool IsValid(string range) => Resolve(range, DateTimeOffset.UtcNow) is not null;

    public static ResolvedRange? Resolve(string range, DateTimeOffset now)
    {
        var todayStart = new DateTimeOffset(now.UtcDateTime.Date, TimeSpan.Zero);

        return range switch
        {
            "today" => new ResolvedRange(todayStart, todayStart.AddDays(1), RangeGranularity.Hourly, "today"),
            "yesterday" => new ResolvedRange(todayStart.AddDays(-1), todayStart, RangeGranularity.Hourly, "yesterday"),
            "7d" => new ResolvedRange(todayStart.AddDays(-6), todayStart.AddDays(1), RangeGranularity.Daily, "7d"),
            "90d" => new ResolvedRange(todayStart.AddDays(-89), todayStart.AddDays(1), RangeGranularity.Daily, "90d"),
            "all" => new ResolvedRange(DateTimeOffset.UnixEpoch, todayStart.AddDays(1), RangeGranularity.Daily, "all"),
            _ => null
        };
    }
}

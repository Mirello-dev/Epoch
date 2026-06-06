namespace Epoch.Core.Dashboard;

public enum RangeGranularity
{
    Hourly,
    Daily
}

/// <summary>
/// A resolved range. <see cref="Start"/>/<see cref="End"/> are the UTC instants
/// of the window (used to filter hourly buckets); <see cref="StartDate"/>/
/// <see cref="EndDate"/> are the user's local calendar dates (used to filter
/// daily buckets, which are keyed by local date).
/// </summary>
public record ResolvedRange(
    DateTimeOffset Start,
    DateTimeOffset End,
    DateOnly StartDate,
    DateOnly EndDate,
    RangeGranularity Granularity,
    string Name);

/// <summary>
/// Translates the public range tokens (today, yesterday, 7d, 90d, all) into a
/// concrete window and bucket granularity, anchored to the user's timezone so
/// "today" means the user's local day rather than the UTC day.
/// </summary>
public static class DashboardRange
{
    private static readonly DateOnly Epoch = DateOnly.FromDateTime(DateTimeOffset.UnixEpoch.UtcDateTime);

    public static bool IsValid(string range) => Resolve(range, DateTimeOffset.UtcNow, TimeZoneInfo.Utc) is not null;

    public static ResolvedRange? Resolve(string range, DateTimeOffset now, TimeZoneInfo tz)
    {
        var today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(now, tz).DateTime);

        (DateOnly Start, DateOnly End, RangeGranularity Granularity)? window = range switch
        {
            "today" => (today, today.AddDays(1), RangeGranularity.Hourly),
            "yesterday" => (today.AddDays(-1), today, RangeGranularity.Hourly),
            "7d" => (today.AddDays(-6), today.AddDays(1), RangeGranularity.Daily),
            "90d" => (today.AddDays(-89), today.AddDays(1), RangeGranularity.Daily),
            "all" => (Epoch, today.AddDays(1), RangeGranularity.Daily),
            _ => null
        };

        if (window is not { } w)
        {
            return null;
        }

        return new ResolvedRange(
            StartOfDayUtc(w.Start, tz),
            StartOfDayUtc(w.End, tz),
            w.Start,
            w.End,
            w.Granularity,
            range);
    }

    private static DateTimeOffset StartOfDayUtc(DateOnly date, TimeZoneInfo tz)
    {
        var localMidnight = DateTime.SpecifyKind(date.ToDateTime(TimeOnly.MinValue), DateTimeKind.Unspecified);
        return new DateTimeOffset(localMidnight, tz.GetUtcOffset(localMidnight)).ToUniversalTime();
    }
}

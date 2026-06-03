using Epoch.Core.Entities;

namespace Epoch.Core.Aggregation;

public record DailyBucketKey(Guid UserId, DateOnly Date, string Project, string Language, string Ide, string Os);

public record HourlyBucketKey(Guid UserId, DateTimeOffset Hour, string Project, string Language);

public record AggregationResult(
    IReadOnlyDictionary<DailyBucketKey, long> Daily,
    IReadOnlyDictionary<HourlyBucketKey, long> Hourly);

/// <summary>
/// Pure, side-effect-free grouping of heartbeats into daily and hourly second
/// totals. Extracted from the hosted job so the bucketing math can be unit
/// tested without a database.
/// </summary>
public static class AggregationCalculator
{
    public static AggregationResult Compute(IEnumerable<Heartbeat> heartbeats)
    {
        var daily = new Dictionary<DailyBucketKey, long>();
        var hourly = new Dictionary<HourlyBucketKey, long>();

        foreach (var hb in heartbeats)
        {
            var utc = hb.Timestamp.ToUniversalTime();
            var date = DateOnly.FromDateTime(utc.UtcDateTime);
            var hour = new DateTimeOffset(utc.Year, utc.Month, utc.Day, utc.Hour, 0, 0, TimeSpan.Zero);

            var dKey = new DailyBucketKey(hb.UserId, date, hb.Project, hb.Language, hb.Ide, hb.Os);
            daily[dKey] = daily.GetValueOrDefault(dKey) + hb.DurationSeconds;

            var hKey = new HourlyBucketKey(hb.UserId, hour, hb.Project, hb.Language);
            hourly[hKey] = hourly.GetValueOrDefault(hKey) + hb.DurationSeconds;
        }

        return new AggregationResult(daily, hourly);
    }
}

using Epoch.Core.Entities;

namespace Epoch.Core.Aggregation;

public record DailyBucketKey(Guid UserId, DateOnly Date, string Project, string Language, string Ide, string Os);

public record HourlyBucketKey(Guid UserId, DateTimeOffset Hour, string Project, string Language);

public record AggregationResult(
    IReadOnlyDictionary<DailyBucketKey, long> Daily,
    IReadOnlyDictionary<HourlyBucketKey, long> Hourly);

/// <summary>
/// Pure, side-effect-free grouping of heartbeats into daily and hourly second
/// totals.
///
/// Coding time is derived server-side from the <b>gaps between consecutive
/// heartbeats</b> of a user, never from the client-reported duration. A
/// heartbeat is treated only as a signal "I was active at time T"; the worked
/// interval is the time until the next heartbeat, capped at
/// <see cref="SessionTimeoutSeconds"/>. Gaps larger than the timeout mean the
/// user was away and contribute nothing. This makes totals bounded by real
/// wall-clock time and immune to forged durations or random timestamps.
/// </summary>
public static class AggregationCalculator
{
    /// <summary>
    /// Maximum gap between two heartbeats that still counts as continuous work.
    /// The extension pings roughly every 2 minutes while active, so 5 minutes
    /// tolerates a missed ping while treating longer silences as "away".
    /// </summary>
    public const int SessionTimeoutSeconds = 300;

    /// <summary>Wall-clock ceiling for a single hourly bucket row.</summary>
    public const int MaxHourlySeconds = 3600;

    /// <summary>Wall-clock ceiling for a single daily bucket row.</summary>
    public const int MaxDailySeconds = 86400;

    /// <param name="heartbeats">The batch of heartbeats to fold in.</param>
    /// <param name="previousByUser">
    /// The most recent already-processed heartbeat per user (timestamp at or
    /// before the aggregation watermark). Used to seed the gap calculation so
    /// intervals that straddle two aggregation runs are still measured. May be
    /// null on a cold start.
    /// </param>
    /// <param name="timeZonesByUser">
    /// The IANA timezone per user. A gap is attributed to the calendar day and
    /// hour of the user's <i>local</i> wall clock, so "today" and daily totals
    /// line up with the user's day rather than UTC. Hourly buckets are stored as
    /// the UTC instant of the local hour start. Users not present (or a null map)
    /// fall back to UTC.
    /// </param>
    /// <param name="timeoutSeconds">Session timeout; see <see cref="SessionTimeoutSeconds"/>.</param>
    public static AggregationResult Compute(
        IEnumerable<Heartbeat> heartbeats,
        IReadOnlyDictionary<Guid, Heartbeat>? previousByUser = null,
        IReadOnlyDictionary<Guid, TimeZoneInfo>? timeZonesByUser = null,
        int timeoutSeconds = SessionTimeoutSeconds)
    {
        var daily = new Dictionary<DailyBucketKey, long>();
        var hourly = new Dictionary<HourlyBucketKey, long>();

        foreach (var group in heartbeats.GroupBy(h => h.UserId))
        {
            var tz = timeZonesByUser is not null && timeZonesByUser.TryGetValue(group.Key, out var resolved)
                ? resolved
                : TimeZoneInfo.Utc;

            Heartbeat? prev = null;
            if (previousByUser is not null && previousByUser.TryGetValue(group.Key, out var seed))
            {
                prev = seed;
            }

            foreach (var curr in group.OrderBy(h => h.Timestamp))
            {
                if (prev is not null)
                {
                    var gapSeconds = (curr.Timestamp - prev.Timestamp).TotalSeconds;
                    if (gapSeconds > 0 && gapSeconds <= timeoutSeconds)
                    {
                        var seconds = (long)gapSeconds;
                        var local = TimeZoneInfo.ConvertTime(prev.Timestamp, tz);
                        var date = DateOnly.FromDateTime(local.DateTime);
                        var hour = new DateTimeOffset(local.Year, local.Month, local.Day, local.Hour, 0, 0, local.Offset)
                            .ToUniversalTime();

                        var dKey = new DailyBucketKey(prev.UserId, date, prev.Project, prev.Language, prev.Ide, prev.Os);
                        daily[dKey] = daily.GetValueOrDefault(dKey) + seconds;

                        var hKey = new HourlyBucketKey(prev.UserId, hour, prev.Project, prev.Language);
                        hourly[hKey] = hourly.GetValueOrDefault(hKey) + seconds;
                    }
                }

                prev = curr;
            }
        }

        return new AggregationResult(daily, hourly);
    }
}

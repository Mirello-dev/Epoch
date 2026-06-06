using Epoch.Core.Aggregation;
using Epoch.Core.Dashboard;
using Epoch.Core.Entities;
using Xunit;

namespace Epoch.Tests.Unit;

public class AggregationTests
{
    private static Heartbeat Hb(Guid user, DateTimeOffset ts, string project, string lang, string ide, string os, int seconds) =>
        new() { UserId = user, Timestamp = ts, Project = project, Language = lang, Ide = ide, Os = os, DurationSeconds = seconds };

    [Fact]
    public void Compute_derives_seconds_from_gaps_between_heartbeats()
    {
        var user = Guid.NewGuid();
        var t = new DateTimeOffset(2026, 1, 2, 10, 15, 0, TimeSpan.Zero);

        // Gaps of 60s and 120s; the client-reported duration (999) is ignored.
        var result = AggregationCalculator.Compute(new[]
        {
            Hb(user, t, "epoch", "C#", "Rider", "Linux", 999),
            Hb(user, t.AddSeconds(60), "epoch", "C#", "Rider", "Linux", 999),
            Hb(user, t.AddSeconds(180), "epoch", "C#", "Rider", "Linux", 999)
        });

        var key = new DailyBucketKey(user, new DateOnly(2026, 1, 2), "epoch", "C#", "Rider", "Linux");
        Assert.Equal(180, result.Daily[key]);
    }

    [Fact]
    public void Compute_ignores_gaps_longer_than_the_session_timeout()
    {
        var user = Guid.NewGuid();
        var t = new DateTimeOffset(2026, 1, 2, 10, 0, 0, TimeSpan.Zero);

        var result = AggregationCalculator.Compute(new[]
        {
            Hb(user, t, "epoch", "C#", "Rider", "Linux", 0),
            Hb(user, t.AddSeconds(120), "epoch", "C#", "Rider", "Linux", 0),
            // 600s later: the user was away, so this gap contributes nothing.
            Hb(user, t.AddSeconds(720), "epoch", "C#", "Rider", "Linux", 0)
        });

        var key = new DailyBucketKey(user, new DateOnly(2026, 1, 2), "epoch", "C#", "Rider", "Linux");
        Assert.Equal(120, result.Daily[key]);
    }

    [Fact]
    public void Compute_buckets_each_gap_by_its_earlier_heartbeat_hour()
    {
        var user = Guid.NewGuid();
        var h10 = new DateTimeOffset(2026, 1, 2, 10, 0, 0, TimeSpan.Zero);

        var result = AggregationCalculator.Compute(new[]
        {
            Hb(user, h10.AddMinutes(50), "epoch", "C#", "Rider", "Linux", 0),
            Hb(user, h10.AddMinutes(51), "epoch", "C#", "Rider", "Linux", 0),
            Hb(user, h10.AddMinutes(60), "epoch", "C#", "Rider", "Linux", 0),
            Hb(user, h10.AddMinutes(61), "epoch", "C#", "Rider", "Linux", 0)
        });

        var hour10 = new HourlyBucketKey(user, h10, "epoch", "C#");
        var hour11 = new HourlyBucketKey(user, h10.AddHours(1), "epoch", "C#");

        // 10:50->10:51 (60s) lands in hour 10; 10:51->11:00 (9min) is dropped as
        // away; 11:00->11:01 (60s) lands in hour 11.
        Assert.Equal(60, result.Hourly[hour10]);
        Assert.Equal(60, result.Hourly[hour11]);
    }

    [Fact]
    public void Compute_measures_the_gap_across_runs_using_the_seed()
    {
        var user = Guid.NewGuid();
        var t = new DateTimeOffset(2026, 1, 2, 9, 59, 0, TimeSpan.Zero);
        var seed = Hb(user, t, "epoch", "C#", "Rider", "Linux", 0);

        var result = AggregationCalculator.Compute(
            new[] { Hb(user, t.AddSeconds(60), "epoch", "C#", "Rider", "Linux", 0) },
            new Dictionary<Guid, Heartbeat> { [user] = seed });

        var key = new DailyBucketKey(user, new DateOnly(2026, 1, 2), "epoch", "C#", "Rider", "Linux");
        Assert.Equal(60, result.Daily[key]);
    }

    [Fact]
    public void Compute_normalizes_timestamps_to_utc_before_bucketing()
    {
        var user = Guid.NewGuid();
        // 00:30 at +02:00 is 22:30 the previous day in UTC; the gap is attributed
        // to the earlier heartbeat, so it lands on the previous UTC day.
        var local = new DateTimeOffset(2026, 1, 2, 0, 30, 0, TimeSpan.FromHours(2));

        var result = AggregationCalculator.Compute(new[]
        {
            Hb(user, local, "p", "l", "i", "o", 0),
            Hb(user, local.AddSeconds(60), "p", "l", "i", "o", 0)
        });

        var expectedDay = new DateOnly(2026, 1, 1);
        Assert.Contains(result.Daily.Keys, k => k.Date == expectedDay);
    }

    [Fact]
    public void Compute_buckets_by_the_users_local_timezone()
    {
        var user = Guid.NewGuid();
        var tzPlus2 = TimeZoneInfo.CreateCustomTimeZone("t+2", TimeSpan.FromHours(2), "t+2", "t+2");
        // 22:30 UTC is 00:30 the next day at +02:00, so the gap belongs to Jan 3
        // locally even though it is still Jan 2 in UTC.
        var t = new DateTimeOffset(2026, 1, 2, 22, 30, 0, TimeSpan.Zero);

        var result = AggregationCalculator.Compute(
            new[]
            {
                Hb(user, t, "p", "l", "i", "o", 0),
                Hb(user, t.AddSeconds(60), "p", "l", "i", "o", 0)
            },
            timeZonesByUser: new Dictionary<Guid, TimeZoneInfo> { [user] = tzPlus2 });

        Assert.Contains(result.Daily.Keys, k => k.Date == new DateOnly(2026, 1, 3));
        // The hourly bucket is the UTC instant of the local hour start: 00:00 at
        // +02:00 is 22:00 UTC.
        Assert.Contains(result.Hourly.Keys, k => k.Hour == new DateTimeOffset(2026, 1, 2, 22, 0, 0, TimeSpan.Zero));
    }

    [Fact]
    public void DashboardRange_today_uses_the_users_local_day()
    {
        var tzMinus5 = TimeZoneInfo.CreateCustomTimeZone("t-5", TimeSpan.FromHours(-5), "t-5", "t-5");
        // 02:00 UTC on Jan 2 is still 21:00 on Jan 1 at -05:00, so "today" is Jan 1.
        var now = new DateTimeOffset(2026, 1, 2, 2, 0, 0, TimeSpan.Zero);

        var resolved = DashboardRange.Resolve("today", now, tzMinus5)!;

        Assert.Equal(new DateOnly(2026, 1, 1), resolved.StartDate);
        Assert.Equal(new DateOnly(2026, 1, 2), resolved.EndDate);
        // Local midnight Jan 1 at -05:00 is 05:00 UTC.
        Assert.Equal(new DateTimeOffset(2026, 1, 1, 5, 0, 0, TimeSpan.Zero), resolved.Start);
    }

    [Fact]
    public void Single_heartbeat_yields_no_time()
    {
        var user = Guid.NewGuid();

        var result = AggregationCalculator.Compute(new[]
        {
            Hb(user, new DateTimeOffset(2026, 1, 2, 10, 0, 0, TimeSpan.Zero), "epoch", "C#", "Rider", "Linux", 120)
        });

        Assert.Empty(result.Daily);
        Assert.Empty(result.Hourly);
    }

    [Fact]
    public void Empty_input_yields_empty_result()
    {
        var result = AggregationCalculator.Compute(Array.Empty<Heartbeat>());
        Assert.Empty(result.Daily);
        Assert.Empty(result.Hourly);
    }

    [Theory]
    [InlineData("today", true)]
    [InlineData("yesterday", true)]
    [InlineData("7d", true)]
    [InlineData("90d", true)]
    [InlineData("all", true)]
    [InlineData("bogus", false)]
    public void DashboardRange_validates_tokens(string range, bool expected)
    {
        Assert.Equal(expected, DashboardRange.IsValid(range));
    }

    [Fact]
    public void DashboardRange_today_is_hourly_and_one_day_wide()
    {
        var now = new DateTimeOffset(2026, 1, 2, 15, 0, 0, TimeSpan.Zero);
        var resolved = DashboardRange.Resolve("today", now, TimeZoneInfo.Utc)!;

        Assert.Equal(RangeGranularity.Hourly, resolved.Granularity);
        Assert.Equal(TimeSpan.FromDays(1), resolved.End - resolved.Start);
    }

    [Fact]
    public void DashboardRange_7d_is_daily_and_seven_days_wide()
    {
        var now = new DateTimeOffset(2026, 1, 10, 0, 0, 0, TimeSpan.Zero);
        var resolved = DashboardRange.Resolve("7d", now, TimeZoneInfo.Utc)!;

        Assert.Equal(RangeGranularity.Daily, resolved.Granularity);
        Assert.Equal(TimeSpan.FromDays(7), resolved.End - resolved.Start);
    }

    [Fact]
    public void AnonymousRank_is_deterministic_and_hides_identity()
    {
        var id = Guid.NewGuid();
        var rank = AnonymousRank.ForUser(id);

        Assert.Equal(rank, AnonymousRank.ForUser(id));
        Assert.StartsWith("User #", rank);
        Assert.DoesNotContain(id.ToString(), rank);
    }
}

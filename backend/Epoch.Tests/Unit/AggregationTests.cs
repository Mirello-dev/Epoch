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
    public void Compute_sums_seconds_into_daily_buckets()
    {
        var user = Guid.NewGuid();
        var t = new DateTimeOffset(2026, 1, 2, 10, 15, 0, TimeSpan.Zero);

        var result = AggregationCalculator.Compute(new[]
        {
            Hb(user, t, "epoch", "C#", "Rider", "Linux", 60),
            Hb(user, t.AddMinutes(5), "epoch", "C#", "Rider", "Linux", 120),
            Hb(user, t.AddMinutes(10), "epoch", "TS", "VS Code", "Linux", 30)
        });

        var csharpKey = new DailyBucketKey(user, new DateOnly(2026, 1, 2), "epoch", "C#", "Rider", "Linux");
        var tsKey = new DailyBucketKey(user, new DateOnly(2026, 1, 2), "epoch", "TS", "VS Code", "Linux");

        Assert.Equal(180, result.Daily[csharpKey]);
        Assert.Equal(30, result.Daily[tsKey]);
    }

    [Fact]
    public void Compute_groups_hourly_by_project_and_language()
    {
        var user = Guid.NewGuid();
        var h10 = new DateTimeOffset(2026, 1, 2, 10, 0, 0, TimeSpan.Zero);

        var result = AggregationCalculator.Compute(new[]
        {
            Hb(user, h10.AddMinutes(5), "epoch", "C#", "Rider", "Linux", 60),
            Hb(user, h10.AddMinutes(50), "epoch", "C#", "Rider", "Linux", 60),
            Hb(user, h10.AddHours(1), "epoch", "C#", "Rider", "Linux", 90)
        });

        var hour10 = new HourlyBucketKey(user, h10, "epoch", "C#");
        var hour11 = new HourlyBucketKey(user, h10.AddHours(1), "epoch", "C#");

        Assert.Equal(120, result.Hourly[hour10]);
        Assert.Equal(90, result.Hourly[hour11]);
    }

    [Fact]
    public void Compute_normalizes_timestamps_to_utc_before_bucketing()
    {
        var user = Guid.NewGuid();
        // 00:30 at +02:00 is 22:30 the previous day in UTC.
        var local = new DateTimeOffset(2026, 1, 2, 0, 30, 0, TimeSpan.FromHours(2));

        var result = AggregationCalculator.Compute(new[] { Hb(user, local, "p", "l", "i", "o", 60) });

        var expectedDay = new DateOnly(2026, 1, 1);
        Assert.Contains(result.Daily.Keys, k => k.Date == expectedDay);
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
        var resolved = DashboardRange.Resolve("today", now)!;

        Assert.Equal(RangeGranularity.Hourly, resolved.Granularity);
        Assert.Equal(TimeSpan.FromDays(1), resolved.End - resolved.Start);
    }

    [Fact]
    public void DashboardRange_7d_is_daily_and_seven_days_wide()
    {
        var now = new DateTimeOffset(2026, 1, 10, 0, 0, 0, TimeSpan.Zero);
        var resolved = DashboardRange.Resolve("7d", now)!;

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

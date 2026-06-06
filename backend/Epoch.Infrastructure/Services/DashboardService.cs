using Epoch.Core.Common;
using Epoch.Core.Dashboard;
using Epoch.Core.Dtos;
using Epoch.Core.Entities;
using Epoch.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Epoch.Infrastructure.Services;

public class DashboardService(EpochDbContext db, TimeProvider clock)
{
    public async Task<DashboardStatsResponse> GetStatsAsync(Guid userId, string range, CancellationToken ct)
    {
        var timeZoneId = await db.Users
            .Where(u => u.Id == userId)
            .Select(u => u.TimeZone)
            .FirstOrDefaultAsync(ct);

        var resolved = DashboardRange.Resolve(range, clock.GetUtcNow(), TimeZones.Resolve(timeZoneId))
            ?? throw AppException.Validation("Unknown range.");

        var rows = await db.DailyStats
            .Where(s => s.UserId == userId && s.Date >= resolved.StartDate && s.Date < resolved.EndDate)
            .ToListAsync(ct);

        var total = rows.Sum(r => r.TotalSeconds);

        var byProject = Rank(rows, r => r.Project);
        var byLanguage = Rank(rows, r => r.Language);
        var byIde = Rank(rows, r => r.Ide);
        var byOs = Rank(rows, r => r.Os);

        var series = resolved.Granularity == RangeGranularity.Hourly
            ? await HourlySeriesAsync(userId, resolved.Start, resolved.End, ct)
            : DailySeries(rows);

        return new DashboardStatsResponse(
            resolved.Name,
            total,
            byProject.FirstOrDefault()?.Key,
            byLanguage.FirstOrDefault()?.Key,
            byIde.FirstOrDefault()?.Key,
            byProject,
            byLanguage,
            byIde,
            byOs,
            series);
    }

    public async Task<LeaderboardResponse> GetLeaderboardAsync(Guid? currentUserId, CancellationToken ct)
    {
        var entries = await db.LeaderboardCache
            .OrderByDescending(e => e.TotalSeconds)
            .Take(100)
            .ToListAsync(ct);

        var items = entries
            .Select(e => new LeaderboardItem(
                AnonymousRank.ForUser(e.UserId),
                e.TotalSeconds,
                currentUserId is not null && e.UserId == currentUserId))
            .ToList();

        return new LeaderboardResponse(items);
    }

    private static List<BreakdownItem> Rank(IEnumerable<DailyStat> rows, Func<DailyStat, string> selector) =>
        rows
            .GroupBy(selector, StringComparer.OrdinalIgnoreCase)
            .Select(g => new BreakdownItem(DominantLabel(g, selector), g.Sum(x => x.TotalSeconds)))
            .Where(i => i.TotalSeconds > 0)
            .OrderByDescending(i => i.TotalSeconds)
            .ToList();

    private static string DominantLabel(IEnumerable<DailyStat> rows, Func<DailyStat, string> selector) =>
        rows
            .GroupBy(selector, StringComparer.Ordinal)
            .OrderByDescending(c => c.Sum(x => x.TotalSeconds))
            .ThenBy(c => c.Key, StringComparer.Ordinal)
            .First().Key;

    private async Task<List<HourlySeriesPoint>> HourlySeriesAsync(
        Guid userId, DateTimeOffset start, DateTimeOffset end, CancellationToken ct)
    {
        var rows = await db.HourlyStats
            .Where(h => h.UserId == userId && h.Hour >= start && h.Hour < end)
            .ToListAsync(ct);

        return rows
            .GroupBy(h => new HourBucket(h.Hour, h.Project), HourBucket.IgnoreCase)
            .Select(g => new HourlySeriesPoint(
                g.Key.Hour,
                DominantProject(g),
                g.Sum(x => x.TotalSeconds)))
            .OrderBy(p => p.Bucket)
            .ToList();
    }

    private static List<HourlySeriesPoint> DailySeries(IEnumerable<DailyStat> rows) =>
        rows
            .GroupBy(r => new DayBucket(r.Date, r.Project), DayBucket.IgnoreCase)
            .Select(g => new HourlySeriesPoint(
                new DateTimeOffset(g.Key.Date.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero),
                DominantLabel(g, r => r.Project),
                g.Sum(x => x.TotalSeconds)))
            .OrderBy(p => p.Bucket)
            .ToList();

    private static string DominantProject(IEnumerable<HourlyStat> rows) =>
        rows
            .GroupBy(r => r.Project, StringComparer.Ordinal)
            .OrderByDescending(c => c.Sum(x => x.TotalSeconds))
            .ThenBy(c => c.Key, StringComparer.Ordinal)
            .First().Key;

    private readonly record struct HourBucket(DateTimeOffset Hour, string Project)
    {
        public static readonly IEqualityComparer<HourBucket> IgnoreCase = new Comparer();

        private sealed class Comparer : IEqualityComparer<HourBucket>
        {
            public bool Equals(HourBucket a, HourBucket b) =>
                a.Hour == b.Hour && string.Equals(a.Project, b.Project, StringComparison.OrdinalIgnoreCase);

            public int GetHashCode(HourBucket b) =>
                HashCode.Combine(b.Hour, b.Project.ToLowerInvariant());
        }
    }

    private readonly record struct DayBucket(DateOnly Date, string Project)
    {
        public static readonly IEqualityComparer<DayBucket> IgnoreCase = new Comparer();

        private sealed class Comparer : IEqualityComparer<DayBucket>
        {
            public bool Equals(DayBucket a, DayBucket b) =>
                a.Date == b.Date && string.Equals(a.Project, b.Project, StringComparison.OrdinalIgnoreCase);

            public int GetHashCode(DayBucket b) =>
                HashCode.Combine(b.Date, b.Project.ToLowerInvariant());
        }
    }
}

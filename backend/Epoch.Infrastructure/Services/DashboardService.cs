using Epoch.Core.Common;
using Epoch.Core.Dashboard;
using Epoch.Core.Dtos;
using Epoch.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Epoch.Infrastructure.Services;

public class DashboardService(EpochDbContext db, TimeProvider clock)
{
    public async Task<DashboardStatsResponse> GetStatsAsync(Guid userId, string range, CancellationToken ct)
    {
        var resolved = DashboardRange.Resolve(range, clock.GetUtcNow())
            ?? throw AppException.Validation("Unknown range.");

        var startDate = DateOnly.FromDateTime(resolved.Start.UtcDateTime);
        var endDate = DateOnly.FromDateTime(resolved.End.UtcDateTime);

        var rows = await db.DailyStats
            .Where(s => s.UserId == userId && s.Date >= startDate && s.Date < endDate)
            .ToListAsync(ct);

        var total = rows.Sum(r => r.TotalSeconds);

        var byProject = Rank(rows.GroupBy(r => r.Project));
        var byLanguage = Rank(rows.GroupBy(r => r.Language));
        var byIde = Rank(rows.GroupBy(r => r.Ide));
        var byOs = Rank(rows.GroupBy(r => r.Os));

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

    private static List<BreakdownItem> Rank(IEnumerable<IGrouping<string, Core.Entities.DailyStat>> groups) =>
        groups
            .Select(g => new BreakdownItem(g.Key, g.Sum(x => x.TotalSeconds)))
            .Where(i => i.TotalSeconds > 0)
            .OrderByDescending(i => i.TotalSeconds)
            .ToList();

    private async Task<List<HourlySeriesPoint>> HourlySeriesAsync(
        Guid userId, DateTimeOffset start, DateTimeOffset end, CancellationToken ct)
    {
        return await db.HourlyStats
            .Where(h => h.UserId == userId && h.Hour >= start && h.Hour < end)
            .OrderBy(h => h.Hour)
            .Select(h => new HourlySeriesPoint(h.Hour, h.Project, h.TotalSeconds))
            .ToListAsync(ct);
    }

    private static List<HourlySeriesPoint> DailySeries(IEnumerable<Core.Entities.DailyStat> rows) =>
        rows
            .GroupBy(r => new { r.Date, r.Project })
            .Select(g => new HourlySeriesPoint(
                new DateTimeOffset(g.Key.Date.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero),
                g.Key.Project,
                g.Sum(x => x.TotalSeconds)))
            .OrderBy(p => p.Bucket)
            .ToList();
}

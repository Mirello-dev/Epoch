using Epoch.Core.Entities;
using Epoch.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Epoch.Infrastructure.Jobs;

/// <summary>
/// Rebuilds the leaderboard cache from daily stats, including only users who
/// have opted in via show_on_leaderboard.
/// </summary>
public static class LeaderboardRunner
{
    public static async Task RunOnceAsync(EpochDbContext db, TimeProvider clock, CancellationToken ct = default)
    {
        var totals = await db.DailyStats
            .Join(db.Users.Where(u => u.ShowOnLeaderboard),
                s => s.UserId, u => u.Id, (s, u) => new { s.UserId, s.TotalSeconds })
            .GroupBy(x => x.UserId)
            .Select(g => new { UserId = g.Key, Total = g.Sum(x => x.TotalSeconds) })
            .ToListAsync(ct);

        var now = clock.GetUtcNow();

        await db.LeaderboardCache.ExecuteDeleteAsync(ct);

        db.LeaderboardCache.AddRange(totals.Select(t => new LeaderboardEntry
        {
            UserId = t.UserId,
            TotalSeconds = t.Total,
            UpdatedAt = now
        }));

        await db.SaveChangesAsync(ct);
    }
}

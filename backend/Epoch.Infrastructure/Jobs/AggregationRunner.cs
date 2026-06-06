using Epoch.Core.Aggregation;
using Epoch.Core.Common;
using Epoch.Core.Entities;
using Epoch.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Epoch.Infrastructure.Jobs;

/// <summary>
/// Performs one aggregation pass: reads heartbeats newer than the stored
/// watermark, folds them into daily and hourly totals, and advances the
/// watermark. Exposed independently of the hosted service so tests can run a
/// pass deterministically.
/// </summary>
public static class AggregationRunner
{
    public const int BatchSize = 5000;

    public static async Task<int> RunOnceAsync(EpochDbContext db, CancellationToken ct = default)
    {
        var state = await db.AggregationStates.FirstOrDefaultAsync(ct);
        if (state is null)
        {
            state = new AggregationState { Id = 1, LastProcessedTimestamp = DateTimeOffset.UnixEpoch };
            db.AggregationStates.Add(state);
            await db.SaveChangesAsync(ct);
        }

        var watermark = state.LastProcessedTimestamp;

        var batch = await db.Heartbeats
            .Where(h => h.Timestamp > watermark)
            .OrderBy(h => h.Timestamp)
            .Take(BatchSize)
            .ToListAsync(ct);

        if (batch.Count == 0)
        {
            return 0;
        }

        // Durations are derived from the gap to each user's preceding heartbeat.
        // Seed that predecessor from the rows already processed (at or before the
        // watermark) so an interval spanning two aggregation runs is not lost.
        var userIds = batch.Select(h => h.UserId).Distinct().ToList();
        var previousByUser = new Dictionary<Guid, Heartbeat>();
        foreach (var userId in userIds)
        {
            var previous = await db.Heartbeats
                .Where(h => h.UserId == userId && h.Timestamp <= watermark)
                .OrderByDescending(h => h.Timestamp)
                .FirstOrDefaultAsync(ct);

            if (previous is not null)
            {
                previousByUser[userId] = previous;
            }
        }

        // Buckets are attributed to each user's local calendar day/hour, so the
        // aggregator needs every contributing user's configured timezone.
        var timeZonesByUser = await db.Users
            .Where(u => userIds.Contains(u.Id))
            .Select(u => new { u.Id, u.TimeZone })
            .ToDictionaryAsync(u => u.Id, u => TimeZones.Resolve(u.TimeZone), ct);

        var result = AggregationCalculator.Compute(batch, previousByUser, timeZonesByUser);

        await UpsertDailyAsync(db, result, ct);
        await UpsertHourlyAsync(db, result, ct);

        state.LastProcessedTimestamp = batch.Max(h => h.Timestamp);
        await db.SaveChangesAsync(ct);

        return batch.Count;
    }

    /// <summary>
    /// Recomputes one user's entire daily and hourly timeline from scratch over
    /// their full heartbeat history, replacing the existing rows. Needed after an
    /// import: imported heartbeats usually predate the global watermark, so the
    /// incremental <see cref="RunOnceAsync"/> never sees them and their time would
    /// otherwise never enter the totals.
    ///
    /// To stay consistent with the incremental job, pending heartbeats are drained
    /// first so the watermark covers every stored heartbeat. Without that, any of
    /// this user's heartbeats newer than the watermark would be folded in again by
    /// the next job tick and double-counted on top of this fresh rebuild.
    /// </summary>
    public static async Task RebuildUserAsync(EpochDbContext db, Guid userId, CancellationToken ct = default)
    {
        int processed;
        do
        {
            processed = await RunOnceAsync(db, ct);
        }
        while (processed == BatchSize);

        var existingDaily = await db.DailyStats.Where(s => s.UserId == userId).ToListAsync(ct);
        var existingHourly = await db.HourlyStats.Where(s => s.UserId == userId).ToListAsync(ct);
        db.DailyStats.RemoveRange(existingDaily);
        db.HourlyStats.RemoveRange(existingHourly);
        await db.SaveChangesAsync(ct);

        var heartbeats = await db.Heartbeats
            .Where(h => h.UserId == userId)
            .OrderBy(h => h.Timestamp)
            .ToListAsync(ct);

        if (heartbeats.Count == 0)
        {
            return;
        }

        var timeZone = await db.Users
            .Where(u => u.Id == userId)
            .Select(u => u.TimeZone)
            .FirstOrDefaultAsync(ct);
        var timeZonesByUser = new Dictionary<Guid, TimeZoneInfo>
        {
            [userId] = TimeZones.Resolve(timeZone)
        };

        var result = AggregationCalculator.Compute(heartbeats, previousByUser: null, timeZonesByUser);

        foreach (var (key, seconds) in result.Daily)
        {
            db.DailyStats.Add(new DailyStat
            {
                Id = Guid.NewGuid(),
                UserId = key.UserId,
                Date = key.Date,
                Project = key.Project,
                Language = key.Language,
                Ide = key.Ide,
                Os = key.Os,
                TotalSeconds = Math.Min(seconds, AggregationCalculator.MaxDailySeconds)
            });
        }

        foreach (var (key, seconds) in result.Hourly)
        {
            db.HourlyStats.Add(new HourlyStat
            {
                Id = Guid.NewGuid(),
                UserId = key.UserId,
                Hour = key.Hour,
                Project = key.Project,
                Language = key.Language,
                TotalSeconds = Math.Min(seconds, AggregationCalculator.MaxHourlySeconds)
            });
        }

        await db.SaveChangesAsync(ct);
    }

    private static async Task UpsertDailyAsync(EpochDbContext db, AggregationResult result, CancellationToken ct)
    {
        foreach (var (key, seconds) in result.Daily)
        {
            var existing = await db.DailyStats.FirstOrDefaultAsync(s =>
                s.UserId == key.UserId && s.Date == key.Date && s.Project == key.Project &&
                s.Language == key.Language && s.Ide == key.Ide && s.Os == key.Os, ct);

            if (existing is null)
            {
                db.DailyStats.Add(new DailyStat
                {
                    Id = Guid.NewGuid(),
                    UserId = key.UserId,
                    Date = key.Date,
                    Project = key.Project,
                    Language = key.Language,
                    Ide = key.Ide,
                    Os = key.Os,
                    TotalSeconds = Math.Min(seconds, AggregationCalculator.MaxDailySeconds)
                });
            }
            else
            {
                existing.TotalSeconds = Math.Min(
                    existing.TotalSeconds + seconds, AggregationCalculator.MaxDailySeconds);
            }
        }
    }

    private static async Task UpsertHourlyAsync(EpochDbContext db, AggregationResult result, CancellationToken ct)
    {
        foreach (var (key, seconds) in result.Hourly)
        {
            var existing = await db.HourlyStats.FirstOrDefaultAsync(s =>
                s.UserId == key.UserId && s.Hour == key.Hour &&
                s.Project == key.Project && s.Language == key.Language, ct);

            if (existing is null)
            {
                db.HourlyStats.Add(new HourlyStat
                {
                    Id = Guid.NewGuid(),
                    UserId = key.UserId,
                    Hour = key.Hour,
                    Project = key.Project,
                    Language = key.Language,
                    TotalSeconds = Math.Min(seconds, AggregationCalculator.MaxHourlySeconds)
                });
            }
            else
            {
                existing.TotalSeconds = Math.Min(
                    existing.TotalSeconds + seconds, AggregationCalculator.MaxHourlySeconds);
            }
        }
    }
}

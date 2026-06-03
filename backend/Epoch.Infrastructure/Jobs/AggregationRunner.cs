using Epoch.Core.Aggregation;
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

        var result = AggregationCalculator.Compute(batch);

        await UpsertDailyAsync(db, result, ct);
        await UpsertHourlyAsync(db, result, ct);

        state.LastProcessedTimestamp = batch.Max(h => h.Timestamp);
        await db.SaveChangesAsync(ct);

        return batch.Count;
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
                    TotalSeconds = seconds
                });
            }
            else
            {
                existing.TotalSeconds += seconds;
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
                    TotalSeconds = seconds
                });
            }
            else
            {
                existing.TotalSeconds += seconds;
            }
        }
    }
}

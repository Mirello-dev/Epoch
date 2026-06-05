using Epoch.Core.Dtos;
using Epoch.Core.Entities;
using Epoch.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Epoch.Infrastructure.Services;

public class HeartbeatService(EpochDbContext db)
{
    public async Task IngestAsync(Guid userId, Guid apiKeyId, HeartbeatRequest request, CancellationToken ct)
    {
        var timestamp = request.Timestamp.ToUniversalTime();

        // Idempotency: an offline queue can be flushed more than once (partial
        // sync, retries). A heartbeat at the exact same instant for the same
        // user is a duplicate and is dropped so replays don't inflate totals.
        var duplicate = await db.Heartbeats
            .AnyAsync(h => h.UserId == userId && h.Timestamp == timestamp, ct);
        if (duplicate)
        {
            return;
        }

        db.Heartbeats.Add(new Heartbeat
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            ApiKeyId = apiKeyId,
            Timestamp = timestamp,
            Ide = request.Ide.Trim(),
            Os = request.Os.Trim(),
            Project = request.Project.Trim(),
            Language = request.Language.Trim(),
            File = request.File.Trim(),
            DurationSeconds = request.DurationSeconds
        });

        await db.SaveChangesAsync(ct);
    }
}

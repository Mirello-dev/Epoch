using Epoch.Core.Dtos;
using Epoch.Core.Entities;
using Epoch.Infrastructure.Data;

namespace Epoch.Infrastructure.Services;

public class HeartbeatService(EpochDbContext db)
{
    public async Task IngestAsync(Guid userId, Guid apiKeyId, HeartbeatRequest request, CancellationToken ct)
    {
        db.Heartbeats.Add(new Heartbeat
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            ApiKeyId = apiKeyId,
            Timestamp = request.Timestamp.ToUniversalTime(),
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

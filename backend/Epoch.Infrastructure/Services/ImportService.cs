using Epoch.Core.Common;
using Epoch.Core.Entities;
using Epoch.Core.Import;
using Epoch.Infrastructure.Data;
using Epoch.Infrastructure.Jobs;
using Microsoft.EntityFrameworkCore;

namespace Epoch.Infrastructure.Services;

/// <summary>
/// Drives the provider-agnostic part of an import: pick the requested provider,
/// let it parse the input into heartbeats, then normalise, deduplicate and store
/// them and rebuild the user's aggregated timeline. Providers are discovered via
/// DI, so this never references a specific one.
/// </summary>
public class ImportService(EpochDbContext db, IEnumerable<IImportProvider> providers)
{
    // Heartbeats are inserted in chunks to keep the change-tracker and round-trip
    // sizes bounded on large imports.
    private const int InsertBatchSize = 1000;

    public IReadOnlyList<ImportProviderDescriptor> ListProviders() =>
        providers
            .Select(p => p.Descriptor)
            .OrderBy(d => d.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();

    public async Task<ImportResult> ImportAsync(
        Guid userId, string providerId, ImportInput input, CancellationToken ct)
    {
        var provider = providers.FirstOrDefault(p =>
            string.Equals(p.Descriptor.Id, providerId, StringComparison.OrdinalIgnoreCase));
        if (provider is null)
        {
            throw AppException.Validation($"Unknown import provider '{providerId}'.");
        }

        var parsed = await provider.ReadAsync(input, ct);
        if (parsed.Count == 0)
        {
            return new ImportResult(0, 0, 0, ["The file contained no heartbeats."]);
        }

        var (imported, warnings) = await StoreAsync(userId, parsed, ct);

        // Imported heartbeats are historical and sit below the aggregation
        // watermark, so the incremental job will never pick them up. Recompute the
        // whole timeline for this user so the new data is reflected everywhere.
        if (imported > 0)
        {
            await AggregationRunner.RebuildUserAsync(db, userId, ct);
        }

        return new ImportResult(parsed.Count, imported, parsed.Count - imported, warnings);
    }

    private async Task<(int Imported, IReadOnlyList<string> Warnings)> StoreAsync(
        Guid userId, IReadOnlyList<ImportHeartbeat> heartbeats, CancellationToken ct)
    {
        var warnings = new List<string>();
        var invalid = 0;

        // Normalise first; drop rows that can't be stored.
        var normalised = new List<Heartbeat>(heartbeats.Count);
        foreach (var hb in heartbeats)
        {
            var timestamp = hb.Timestamp.ToUniversalTime();
            if (timestamp == default)
            {
                invalid++;
                continue;
            }

            normalised.Add(new Heartbeat
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                ApiKeyId = Guid.Empty,
                Timestamp = timestamp,
                Ide = Clamp(hb.Ide, FieldLimits.Ide),
                Os = Clamp(hb.Os, FieldLimits.Os),
                Project = Clamp(hb.Project, FieldLimits.Project),
                Language = Clamp(hb.Language, FieldLimits.Language),
                File = Clamp(hb.File, FieldLimits.File),
                DurationSeconds = Math.Clamp(hb.DurationSeconds, 0, 86400)
            });
        }

        if (invalid > 0)
        {
            warnings.Add($"{invalid} row(s) skipped: missing or invalid timestamp.");
        }

        if (normalised.Count == 0)
        {
            return (0, warnings);
        }

        // A heartbeat is identified by (user, instant); duplicates are dropped so
        // re-importing the same file is idempotent and never inflates totals. Only
        // existing heartbeats within the imported time span need checking.
        var min = normalised.Min(h => h.Timestamp);
        var max = normalised.Max(h => h.Timestamp);
        var existing = await db.Heartbeats
            .Where(h => h.UserId == userId && h.Timestamp >= min && h.Timestamp <= max)
            .Select(h => h.Timestamp)
            .ToListAsync(ct);
        var seen = new HashSet<DateTimeOffset>(existing);

        var toInsert = new List<Heartbeat>(normalised.Count);
        var duplicates = 0;
        foreach (var hb in normalised)
        {
            if (!seen.Add(hb.Timestamp))
            {
                duplicates++;
                continue;
            }

            toInsert.Add(hb);
        }

        if (duplicates > 0)
        {
            warnings.Add($"{duplicates} duplicate heartbeat(s) skipped.");
        }

        for (var i = 0; i < toInsert.Count; i += InsertBatchSize)
        {
            ct.ThrowIfCancellationRequested();
            var chunk = toInsert.GetRange(i, Math.Min(InsertBatchSize, toInsert.Count - i));
            db.Heartbeats.AddRange(chunk);
            await db.SaveChangesAsync(ct);
            // Detach so the tracker doesn't grow across batches on large imports.
            foreach (var entity in chunk)
            {
                db.Entry(entity).State = EntityState.Detached;
            }
        }

        return (toInsert.Count, warnings);
    }

    private static string Clamp(string? value, int max)
    {
        var trimmed = (value ?? string.Empty).Trim();
        return trimmed.Length <= max ? trimmed : trimmed[..max];
    }
}

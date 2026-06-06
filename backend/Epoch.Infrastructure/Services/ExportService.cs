using System.Globalization;
using System.Text;
using System.Text.Json;
using Epoch.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Epoch.Infrastructure.Services;

public class ExportService(EpochDbContext db)
{
    /// <summary>
    /// Streams the user's aggregated daily stats as a JSON array, written
    /// incrementally so large exports never materialise fully in memory.
    /// </summary>
    public async Task WriteJsonAsync(Stream output, Guid userId, CancellationToken ct)
    {
        await using var writer = new Utf8JsonWriter(output);
        writer.WriteStartArray();

        await foreach (var row in Query(userId).AsAsyncEnumerable().WithCancellation(ct))
        {
            writer.WriteStartObject();
            writer.WriteString("date", row.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            writer.WriteString("project", row.Project);
            writer.WriteString("language", row.Language);
            writer.WriteString("ide", row.Ide);
            writer.WriteString("os", row.Os);
            writer.WriteNumber("total_seconds", row.TotalSeconds);
            writer.WriteEndObject();

            if (writer.BytesPending > 16_384)
            {
                await writer.FlushAsync(ct);
            }
        }

        writer.WriteEndArray();
        await writer.FlushAsync(ct);
    }

    public async Task WriteCsvAsync(Stream output, Guid userId, CancellationToken ct)
    {
        await using var writer = new StreamWriter(output, new UTF8Encoding(false), leaveOpen: true) { NewLine = "\n" };
        await writer.WriteLineAsync("date,project,language,ide,os,total_seconds");

        await foreach (var row in Query(userId).AsAsyncEnumerable().WithCancellation(ct))
        {
            var line = string.Join(',',
                row.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                Escape(row.Project),
                Escape(row.Language),
                Escape(row.Ide),
                Escape(row.Os),
                row.TotalSeconds.ToString(CultureInfo.InvariantCulture));
            await writer.WriteLineAsync(line);
        }

        await writer.FlushAsync(ct);
    }

    /// <summary>
    /// Streams the user's raw heartbeats as a JSON array. Unlike the aggregated
    /// export this is loss-free and re-importable: the schema mirrors a heartbeat,
    /// so the Epoch import provider can reconstruct the timeline from it.
    /// </summary>
    public async Task WriteHeartbeatsJsonAsync(Stream output, Guid userId, CancellationToken ct)
    {
        await using var writer = new Utf8JsonWriter(output);
        writer.WriteStartArray();

        await foreach (var hb in HeartbeatQuery(userId).AsAsyncEnumerable().WithCancellation(ct))
        {
            writer.WriteStartObject();
            writer.WriteString("timestamp", hb.Timestamp.ToUniversalTime().ToString("o", CultureInfo.InvariantCulture));
            writer.WriteString("ide", hb.Ide);
            writer.WriteString("os", hb.Os);
            writer.WriteString("project", hb.Project);
            writer.WriteString("language", hb.Language);
            writer.WriteString("file", hb.File);
            writer.WriteNumber("duration_seconds", hb.DurationSeconds);
            writer.WriteEndObject();

            if (writer.BytesPending > 16_384)
            {
                await writer.FlushAsync(ct);
            }
        }

        writer.WriteEndArray();
        await writer.FlushAsync(ct);
    }

    public async Task WriteHeartbeatsCsvAsync(Stream output, Guid userId, CancellationToken ct)
    {
        await using var writer = new StreamWriter(output, new UTF8Encoding(false), leaveOpen: true) { NewLine = "\n" };
        await writer.WriteLineAsync("timestamp,ide,os,project,language,file,duration_seconds");

        await foreach (var hb in HeartbeatQuery(userId).AsAsyncEnumerable().WithCancellation(ct))
        {
            var line = string.Join(',',
                hb.Timestamp.ToUniversalTime().ToString("o", CultureInfo.InvariantCulture),
                Escape(hb.Ide),
                Escape(hb.Os),
                Escape(hb.Project),
                Escape(hb.Language),
                Escape(hb.File),
                hb.DurationSeconds.ToString(CultureInfo.InvariantCulture));
            await writer.WriteLineAsync(line);
        }

        await writer.FlushAsync(ct);
    }

    private IQueryable<Core.Entities.Heartbeat> HeartbeatQuery(Guid userId) =>
        db.Heartbeats
            .Where(h => h.UserId == userId)
            .OrderBy(h => h.Timestamp)
            .AsNoTracking();

    private IQueryable<Core.Entities.DailyStat> Query(Guid userId) =>
        db.DailyStats
            .Where(s => s.UserId == userId)
            .OrderBy(s => s.Date)
            .ThenBy(s => s.Project)
            .AsNoTracking();

    private const string FormulaTriggers = "=+-@\t\r";

    private static string Escape(string value)
    {
        if (value.Length > 0 && FormulaTriggers.IndexOf(value[0]) >= 0)
        {
            value = "'" + value;
        }

        if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
        {
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        return value;
    }
}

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
        await using var writer = new StreamWriter(output, new UTF8Encoding(false), leaveOpen: true);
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

    private IQueryable<Core.Entities.DailyStat> Query(Guid userId) =>
        db.DailyStats
            .Where(s => s.UserId == userId)
            .OrderBy(s => s.Date)
            .ThenBy(s => s.Project)
            .AsNoTracking();

    private static string Escape(string value)
    {
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
        {
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        return value;
    }
}

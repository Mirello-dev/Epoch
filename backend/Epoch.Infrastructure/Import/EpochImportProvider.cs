using System.Globalization;
using System.Text.Json;
using Epoch.Core.Common;
using Epoch.Core.Import;

namespace Epoch.Infrastructure.Import;

/// <summary>
/// Imports Epoch's own raw heartbeat export (the file produced by
/// <c>GET /api/export?dataset=heartbeats</c>) in either JSON or CSV form. The
/// schema mirrors a heartbeat exactly, so an export re-imported into a fresh
/// instance reproduces the same timeline.
///
/// JSON shape: an array of
/// <c>{ "timestamp", "ide", "os", "project", "language", "file", "duration_seconds" }</c>.
/// CSV shape: a header row with the same column names, comma-separated.
/// </summary>
public class EpochImportProvider : IImportProvider
{
    public ImportProviderDescriptor Descriptor { get; } = new(
        Id: "epoch",
        Name: "Epoch",
        SourceType: ImportSourceType.File,
        AcceptedFormats: ["json", "csv"]);

    public async Task<IReadOnlyList<ImportHeartbeat>> ReadAsync(ImportInput input, CancellationToken ct)
    {
        if (input.File is null)
        {
            throw AppException.Validation("No file was provided for the Epoch import.");
        }

        var format = (input.Format ?? InferFormat(input.FileName))?.ToLowerInvariant();

        return format switch
        {
            "json" => await ReadJsonAsync(input.File, ct),
            "csv" => await ReadCsvAsync(input.File, ct),
            _ => throw AppException.Validation("Unsupported file format. Upload a .json or .csv Epoch export.")
        };
    }

    private static string? InferFormat(string? fileName) =>
        string.IsNullOrEmpty(fileName) ? null : Path.GetExtension(fileName).TrimStart('.');

    private static async Task<IReadOnlyList<ImportHeartbeat>> ReadJsonAsync(Stream stream, CancellationToken ct)
    {
        List<HeartbeatRecord>? records;
        try
        {
            records = await JsonSerializer.DeserializeAsync<List<HeartbeatRecord>>(
                stream, JsonOptions, ct);
        }
        catch (JsonException ex)
        {
            throw AppException.Validation($"The file is not valid Epoch JSON: {ex.Message}");
        }

        if (records is null)
        {
            return [];
        }

        var result = new List<ImportHeartbeat>(records.Count);
        foreach (var record in records)
        {
            result.Add(new ImportHeartbeat(
                record.Timestamp,
                record.Ide ?? string.Empty,
                record.Os ?? string.Empty,
                record.Project ?? string.Empty,
                record.Language ?? string.Empty,
                record.File ?? string.Empty,
                record.DurationSeconds));
        }

        return result;
    }

    private static async Task<IReadOnlyList<ImportHeartbeat>> ReadCsvAsync(Stream stream, CancellationToken ct)
    {
        using var reader = new StreamReader(stream);
        var content = await reader.ReadToEndAsync(ct);
        var rows = CsvReader.Parse(content);

        if (rows.Count == 0)
        {
            return [];
        }

        // Map columns by header name so column order is not significant.
        var header = rows[0];
        var index = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        for (var i = 0; i < header.Count; i++)
        {
            index[header[i].Trim()] = i;
        }

        if (!index.ContainsKey("timestamp"))
        {
            throw AppException.Validation("The CSV is missing a 'timestamp' column.");
        }

        var result = new List<ImportHeartbeat>(rows.Count - 1);
        for (var r = 1; r < rows.Count; r++)
        {
            var row = rows[r];

            string Field(string name) =>
                index.TryGetValue(name, out var i) && i < row.Count ? row[i] : string.Empty;

            var rawTimestamp = Field("timestamp");
            if (string.IsNullOrWhiteSpace(rawTimestamp))
            {
                continue;
            }

            if (!DateTimeOffset.TryParse(
                    rawTimestamp, CultureInfo.InvariantCulture,
                    DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var timestamp))
            {
                throw AppException.Validation($"Row {r + 1} has an invalid timestamp: '{rawTimestamp}'.");
            }

            int.TryParse(Field("duration_seconds"), NumberStyles.Integer, CultureInfo.InvariantCulture, out var duration);

            result.Add(new ImportHeartbeat(
                timestamp,
                Field("ide"),
                Field("os"),
                Field("project"),
                Field("language"),
                Field("file"),
                duration));
        }

        return result;
    }

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    // Field names mirror the export schema exactly so an export round-trips.
    private record HeartbeatRecord(
        [property: System.Text.Json.Serialization.JsonPropertyName("timestamp")] DateTimeOffset Timestamp,
        [property: System.Text.Json.Serialization.JsonPropertyName("ide")] string? Ide,
        [property: System.Text.Json.Serialization.JsonPropertyName("os")] string? Os,
        [property: System.Text.Json.Serialization.JsonPropertyName("project")] string? Project,
        [property: System.Text.Json.Serialization.JsonPropertyName("language")] string? Language,
        [property: System.Text.Json.Serialization.JsonPropertyName("file")] string? File,
        [property: System.Text.Json.Serialization.JsonPropertyName("duration_seconds")] int DurationSeconds);
}

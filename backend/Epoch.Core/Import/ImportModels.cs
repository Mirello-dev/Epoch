namespace Epoch.Core.Import;

/// <summary>
/// How a provider obtains its data, which drives what the web UI asks the user
/// for: a file to upload, or credentials to pull from a remote API.
/// </summary>
public enum ImportSourceType
{
    File,
    Api
}

/// <summary>
/// The self-description a provider hands to the frontend so the import UI can be
/// rendered generically — no per-provider frontend code. Adding a provider is
/// therefore a backend-only change: implement <see cref="IImportProvider"/> and
/// register it, and it shows up in the UI automatically.
/// </summary>
/// <param name="Id">Stable, URL-safe slug used in the import endpoint (e.g. "epoch").</param>
/// <param name="Name">Human-readable name shown in the provider picker.</param>
/// <param name="SourceType">Whether the UI should offer a file upload or an API-key field.</param>
/// <param name="AcceptedFormats">
/// For file providers, the accepted file extensions without the dot (e.g.
/// ["json", "csv"]); empty for API providers.
/// </param>
public record ImportProviderDescriptor(
    string Id,
    string Name,
    ImportSourceType SourceType,
    IReadOnlyList<string> AcceptedFormats);

/// <summary>
/// The raw input for one import run, populated by the API endpoint from the
/// incoming request. A file provider reads <see cref="File"/>/<see cref="Format"/>;
/// an API provider reads <see cref="ApiKey"/>/<see cref="Options"/>. Providers
/// validate that the inputs they need are present.
/// </summary>
public class ImportInput
{
    /// <summary>Uploaded file content, for <see cref="ImportSourceType.File"/> providers.</summary>
    public Stream? File { get; init; }

    /// <summary>Original file name, used to infer <see cref="Format"/> when not given.</summary>
    public string? FileName { get; init; }

    /// <summary>Lower-case file format without the dot (e.g. "json", "csv").</summary>
    public string? Format { get; init; }

    /// <summary>Credential for <see cref="ImportSourceType.Api"/> providers.</summary>
    public string? ApiKey { get; init; }

    /// <summary>Optional free-form, provider-specific configuration (e.g. a date range).</summary>
    public string? Options { get; init; }
}

/// <summary>
/// Outcome of an import run, surfaced to the user. <see cref="Imported"/> plus
/// <see cref="Skipped"/> equals <see cref="Parsed"/>; skips are duplicates or
/// rows that failed validation (see <see cref="Warnings"/>).
/// </summary>
public record ImportResult(
    int Parsed,
    int Imported,
    int Skipped,
    IReadOnlyList<string> Warnings);

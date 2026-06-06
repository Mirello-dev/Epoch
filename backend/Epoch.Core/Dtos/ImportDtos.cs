namespace Epoch.Core.Dtos;

/// <summary>
/// Wire shape of an import provider for the web UI. <see cref="SourceType"/> is a
/// lower-case string ("file" or "api") so the frontend can switch on it without
/// depending on the backend enum's numeric value.
/// </summary>
public record ImportProviderDto(
    string Id,
    string Name,
    string SourceType,
    IReadOnlyList<string> AcceptedFormats);

public record ImportProvidersResponse(IReadOnlyList<ImportProviderDto> Providers);

public record ImportResultResponse(
    int Parsed,
    int Imported,
    int Skipped,
    IReadOnlyList<string> Warnings);

namespace Epoch.Core.Import;

/// <summary>
/// A single activity signal produced by an import provider, already mapped onto
/// Epoch's own heartbeat shape. Whatever a provider's native format looks like
/// (its own JSON, a CSV column layout, an API payload), its job is to translate
/// it into a stream of these so the rest of the pipeline never has to know which
/// provider the data came from.
///
/// Coding time is derived server-side from the gaps between consecutive
/// heartbeats, so a provider only needs to get the <see cref="Timestamp"/> and
/// the descriptive fields right; <see cref="DurationSeconds"/> is advisory.
/// </summary>
public record ImportHeartbeat(
    DateTimeOffset Timestamp,
    string Ide,
    string Os,
    string Project,
    string Language,
    string File,
    int DurationSeconds);

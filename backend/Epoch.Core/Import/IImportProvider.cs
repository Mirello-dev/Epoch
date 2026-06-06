namespace Epoch.Core.Import;

/// <summary>
/// A source Epoch can import coding activity from. This is the single seam you
/// implement to add a new provider: describe yourself via
/// <see cref="Descriptor"/>, and turn one <see cref="ImportInput"/> into a list
/// of <see cref="ImportHeartbeat"/>. Everything downstream — deduplication,
/// storage, and re-aggregating the user's timeline — is shared and handled by
/// the import service, so a provider stays small and focused on parsing.
///
/// Implementations are discovered through DI: register the class as an
/// <see cref="IImportProvider"/> and it is automatically listed in the API and
/// rendered in the web UI from its descriptor.
/// </summary>
public interface IImportProvider
{
    ImportProviderDescriptor Descriptor { get; }

    /// <summary>
    /// Read and normalise the input into Epoch heartbeats. Should throw
    /// <see cref="Epoch.Core.Common.AppException"/> (validation) for malformed
    /// input so the user gets a clear message. Returning an empty list is valid
    /// (nothing to import).
    /// </summary>
    Task<IReadOnlyList<ImportHeartbeat>> ReadAsync(ImportInput input, CancellationToken ct);
}

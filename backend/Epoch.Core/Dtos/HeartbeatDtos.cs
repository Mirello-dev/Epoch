using System.Text.Json.Serialization;

namespace Epoch.Core.Dtos;

public record HeartbeatRequest(
    [property: JsonPropertyName("timestamp")] DateTimeOffset Timestamp,
    [property: JsonPropertyName("ide")] string Ide,
    [property: JsonPropertyName("os")] string Os,
    [property: JsonPropertyName("project")] string Project,
    [property: JsonPropertyName("language")] string Language,
    [property: JsonPropertyName("file")] string File,
    [property: JsonPropertyName("duration_seconds")] int DurationSeconds);

public record HeartbeatAcceptedResponse(bool Accepted);

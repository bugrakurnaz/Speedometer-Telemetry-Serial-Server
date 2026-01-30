using System.Text.Json.Serialization;

namespace Ets2TelemetrySerial;

public record GameInfo(
    [property: JsonPropertyName("connected")] bool Connected,
    [property: JsonPropertyName("time")] string? Time
);
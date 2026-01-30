using System.Text.Json.Serialization;

namespace Ets2TelemetrySerial;

public record JobInfo(
    [property: JsonPropertyName("destinationCity")] string? DestinationCity
);
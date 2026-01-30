using System.Text.Json.Serialization;

namespace Ets2TelemetrySerial;

public record Ets2Data(
    [property: JsonPropertyName("game")] GameInfo? Game,
    [property: JsonPropertyName("truck")] TruckInfo? Truck,
    [property: JsonPropertyName("job")] JobInfo? Job
);
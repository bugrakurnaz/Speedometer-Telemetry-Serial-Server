using System.Text.Json.Serialization;

namespace Ets2TelemetrySerial;

public record TruckInfo(
    [property: JsonPropertyName("speed")] float Speed,
    [property: JsonPropertyName("displayedGear")] int DisplayedGear,
    [property: JsonPropertyName("engineRpm")] float EngineRpm,
    [property: JsonPropertyName("engineRpmMax")] float EngineRpmMax
);
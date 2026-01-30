using System.IO.Ports;
using System.Text;
using System.Globalization;

namespace Ets2TelemetrySerial;

public static class Utilities
{
    // Protocol: STX (0x02) + 80 bytes (4 lines x 20 chars) + ETX (0x03)
    const byte STX = 0x02;
    const byte ETX = 0x03;
    
    public static string FormatLine1_Time(Ets2Data data)
    {
        // JSON Time format: "0001-01-01T00:00:00Z"
        // In-game time often starts at year 0001 if not fully synced, but usually holds valid game time.
        if (DateTime.TryParse(data.Game?.Time, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out DateTime dt))
        {
            // Format: "Mon 14:30           "
            return dt.ToString("ddd HH:mm").PadRight(20);
        }

        return "Time: --:--".PadRight(20);
    }

    public static string FormatLine2_GearSpeed(Ets2Data data)
    {
        // Gear Logic
        int gearIdx = data.Truck?.DisplayedGear ?? 0;
        string gearStr = gearIdx switch
        {
            0 => "N",
            < 0 => $"R{Math.Abs(gearIdx)}",
            _ => $"D{gearIdx}"
        };

        // Speed Logic (ETS2 API usually returns m/s, convert to km/h)
        // 1 m/s = 3.6 km/h
        double speedKmh = (data.Truck?.Speed ?? 0);

        // Layout: "N           0 km/h"
        // Use padding to push speed to the right
        string speedStr = $"{speedKmh:0} km/h";

        // Total length logic
        int spacesNeeded = 20 - gearStr.Length - speedStr.Length;
        if (spacesNeeded < 1) spacesNeeded = 1;

        return gearStr + new string(' ', spacesNeeded) + speedStr;
    }

    public static string FormatLine3_Rpm(Ets2Data data)
    {
        // Create a progress bar
        double rpm = data.Truck?.EngineRpm ?? 0;
        double maxRpm = data.Truck?.EngineRpmMax ?? 2500; // Default fallback
        if (maxRpm <= 0) maxRpm = 2500;

        // Calculate fill (20 chars width)
        int totalChars = 20;
        double ratio = rpm / maxRpm;
        if (ratio > 1.0) ratio = 1.0;
        if (ratio < 0.0) ratio = 0.0;

        int fillCount = (int)(ratio * totalChars);

        // Character for bar (using '=' or specific LCD block characters if your LCD supports them)
        // Standard ASCII '=' is safe.
        return new string('=', fillCount).PadRight(20);
    }

    public static string FormatLine4_Job(Ets2Data data)
    {
        string city = data.Job?.DestinationCity ?? "No Job";

        // Ensure it fits in 20 chars
        if (string.IsNullOrEmpty(city)) return "Free Roam".PadRight(20);
        if (city.Length > 20) return city.Substring(0, 20);
        return city.PadRight(20);
    }

    public static void SendPacket(SerialPort port, string l1, string l2, string l3, string l4)
    {
        // Ensure all strings are exactly 20 chars just in case
        l1 = l1.PadRight(20).Substring(0, 20);
        l2 = l2.PadRight(20).Substring(0, 20);
        l3 = l3.PadRight(20).Substring(0, 20);
        l4 = l4.PadRight(20).Substring(0, 20);

        // Build payload: STX + 80 chars + ETX
        // This allows the STM32 to easily sync by waiting for STX
        List<byte> buffer = new List<byte>();
        buffer.Add(STX);
        buffer.AddRange(Encoding.ASCII.GetBytes(l1));
        buffer.AddRange(Encoding.ASCII.GetBytes(l2));
        buffer.AddRange(Encoding.ASCII.GetBytes(l3));
        buffer.AddRange(Encoding.ASCII.GetBytes(l4));
        buffer.Add(ETX);

        if (port.IsOpen)
        {
            port.Write(buffer.ToArray(), 0, buffer.Count);
        }
    }
}
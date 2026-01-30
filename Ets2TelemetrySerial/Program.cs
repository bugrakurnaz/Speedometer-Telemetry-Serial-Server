using System.IO.Ports;
using System.Text;
using System.Text.Json;
using Ets2TelemetrySerial;
using static Ets2TelemetrySerial.Utilities;

// CONFIGURATION
const string ApiUrl = "http://127.0.0.1:25555/api/ets2/telemetry";
const string PortName = "COM10";
const int BaudRate = 115200;


Console.WriteLine($"ETS2 Telemetry Bridge -> {PortName}");

using var httpClient = new HttpClient();
using var serialPort = new SerialPort(PortName, BaudRate, Parity.None, 8, StopBits.One);

// Try to open serial port
try
{
    serialPort.Open();
    Console.WriteLine("Serial Port Opened Successfully.");
}
catch (Exception ex)
{
    Console.WriteLine($"ERROR: Could not open {PortName}. {ex.Message}");
    return;
}

// Timer for 100ms loop
using var timer = new PeriodicTimer(TimeSpan.FromMilliseconds(500));

while (await timer.WaitForNextTickAsync())
{
    try
    {
        // 1. Fetch JSON
        string jsonString = await httpClient.GetStringAsync(ApiUrl);
        
        // 2. Deserialize
        var data = JsonSerializer.Deserialize<Ets2Data>(jsonString);

        if (data == null) continue;

        // 3. Prepare Lines
        string line1 = FormatLine1_Time(data);
        string line2 = FormatLine2_GearSpeed(data);
        string line3 = FormatLine3_Rpm(data);
        string line4 = FormatLine4_Job(data);

        // 4. Send to Serial (Binary packet format)
        SendPacket(serialPort, line1, line2, line3, line4);

        // Debug output to console so you can see it working
        Console.SetCursorPosition(0, 5);
        Console.WriteLine("--- SENDING TO LCD ---");
        Console.WriteLine(line1);
        Console.WriteLine(line2);
        Console.WriteLine(line3);
        Console.WriteLine(line4);
    }
    catch (HttpRequestException)
    {
        // Telemetry server likely down or game not running
        SendPacket(serialPort, "ETS2 Disconnected", "Waiting for API...", "", "");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}

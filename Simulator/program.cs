using System.Text.Json;
using SenderReceiver.Shared;
using SenderReceiver.Simulator;


string sensorConfigPath = args.Length > 0 ? args[0] : "..\\Shared\\sensorConfig.json";
string receiverConfigPath = args.Length > 1 ? args[1] : "..\\Shared\\receiverConfig.json";

if (!File.Exists(sensorConfigPath))
{
    Console.WriteLine($"ERROR: Nie znaleziono pliku {sensorConfigPath}");
    return;
}

var sensorJson = await File.ReadAllTextAsync(sensorConfigPath);
var sensorConfig = JsonSerializer.Deserialize<SensorConfig>(sensorJson,
    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

if (sensorConfig == null || sensorConfig.Sensors.Count == 0)
{
    Console.WriteLine("ERROR: Brak sensorów w konfiguracji.");
    return;
}

List<ReceiverDefinition> activeReceivers = new();

if (File.Exists(receiverConfigPath))
{
    var receiverJson = await File.ReadAllTextAsync(receiverConfigPath);
    var receiverConfig = JsonSerializer.Deserialize<ReceiverConfig>(receiverJson,
        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

    activeReceivers = receiverConfig?.Receivers
        .Where(r => r.Active)
        .ToList() ?? new();
}

Console.WriteLine($"Loaded {sensorConfig.Sensors.Count} sensors, {activeReceivers.Count} active receivers.");

using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    Console.WriteLine("\nShutting down simulators...");
    cts.Cancel();
};

var tasks = sensorConfig.Sensors.Select(sensor =>
{
    var ports = activeReceivers
        .Where(r => r.SimulatorId == sensor.Id)
        .Select(r => r.Port)
        .Distinct()
        .ToList();

    if (ports.Count == 0)
        Console.WriteLine($"[Warning] Sensor {sensor.Id} ({sensor.Type}) has no active receivers.");

    var simulator = new SensorSimulator(sensor, ports);
    return simulator.RunAsync(cts.Token);
}).ToList();

await Task.WhenAll(tasks);
Console.WriteLine("All simulators stopped.");
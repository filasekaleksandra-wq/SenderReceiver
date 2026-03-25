using System.Text.Json;
using SenderReceiver.Shared;
using SenderReceiver.Receiver;

string? filterName = args.Length > 0 ? args[0] : null;
string receiverConfigPath = args.Length > 1 ? args[1] : "..\\Shared\\receiverConfig.json";
 
if (!File.Exists(receiverConfigPath))
{
    Console.WriteLine($"ERROR: Nie znaleziono pliku {receiverConfigPath}");
    return;
}
 
var json = await File.ReadAllTextAsync(receiverConfigPath);
var config = JsonSerializer.Deserialize<ReceiverConfig>(json,
    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
 
if (config == null)
{
    Console.WriteLine("ERROR: Nie można wczytać konfiguracji odbiorników.");
    return;
}
 
var toStart = config.Receivers
    .Where(r => r.Active)
    .Where(r => filterName == null || r.Name == filterName)
    .ToList();
 
if (toStart.Count == 0)
{
    Console.WriteLine("Brak aktywnych odbiorników do uruchomienia.");
    return;
}
 
Console.WriteLine($"Starting {toStart.Count} receiver(s)...");
 
using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    Console.WriteLine("\nShutting down receivers...");
    cts.Cancel();
};
 //rownolegle uruchomienie odbiornikow
var tasks = toStart.Select(r =>
{
    var receiver = new TelegramReceiver(r);
    return receiver.RunAsync(cts.Token);
});
 
await Task.WhenAll(tasks);
Console.WriteLine("All receivers stopped.");
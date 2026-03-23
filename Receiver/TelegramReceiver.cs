using System.Net.Sockets;
using System.Text;
using SenderReceiver.Shared;

namespace SenderReceiver.Receiver;

public class TelegramReceiver
{
    private readonly ReceiverDefinition _config;

    public TelegramReceiver(ReceiverDefinition config)
    {
        _config = config;
    }

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        using var udpClient = new UdpClient(_config.Port);

        Console.WriteLine($"[Receiver '{_config.Name}'] Listening on port {_config.Port}...");

        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                udpClient.Client.ReceiveTimeout = 1000;
                var result = await udpClient.ReceiveAsync(cancellationToken);

                string raw = Encoding.UTF8.GetString(result.Buffer);

                var telegram = Telegram.Parse(raw);

                DisplayTelegram(_config.Name, telegram);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex) when (ex is SocketException or IOException)
            {
                // timeout lub brak danych — czekamy dalej
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Receiver '{_config.Name}'] Parse error: {ex.Message}");
            }
        }

        Console.WriteLine($"[Receiver '{_config.Name}'] Stopped.");
    }

    private static void DisplayTelegram(string receiverName, Telegram telegram)
    {
        ConsoleColor color = telegram.Quality switch
        {
            Quality.Alarm   => ConsoleColor.Red,
            Quality.Warning => ConsoleColor.Yellow,
            Quality.Normal  => ConsoleColor.Green,
            _               => ConsoleColor.White
        };

        string prefix = telegram.Quality switch
        {
            Quality.Alarm   => "⚠ ALARM  ",
            Quality.Warning => "! WARNING",
            Quality.Normal  => "  normal ",
            _               => "         "
        };

        lock (Console.Out)
        {
            Console.ForegroundColor = color;
            Console.WriteLine($"[{receiverName}] {prefix} | {telegram}");
            Console.ResetColor();
        }
    }
}
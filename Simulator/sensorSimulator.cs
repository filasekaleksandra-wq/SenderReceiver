using System.Net.Sockets;
using System.Text;
using SenderReceiver.Shared;

namespace SenderReceiver.Simulator;

public class SensorSimulator
{
    private readonly SensorDefinition _sensor;
    private readonly List<int> _targetPorts;
    private readonly Random _random = new();
    private readonly UdpClient _udpClient = new();

    public SensorSimulator(SensorDefinition sensor, List<int> targetPorts)
    {
        _sensor = sensor;
        _targetPorts = targetPorts;
    }

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        Console.WriteLine($"[Simulator] Sensor {_sensor.Id} ({_sensor.Type}) started. " +
                          $"Range: {_sensor.MinValue}–{_sensor.MaxValue} {_sensor.Unit}, " +
                          $"Interval: {_sensor.IntervalMs}ms");

        while (!cancellationToken.IsCancellationRequested)
        {
            double value = _random.NextDouble() * (_sensor.MaxValue - _sensor.MinValue) + _sensor.MinValue;

            Quality quality = Classifier.Classify(value, _sensor.MinValue, _sensor.MaxValue);

            var telegram = new Telegram
            {
                SensorId = _sensor.Id,
                Type     = _sensor.Type,
                Value    = value,
                Quality  = quality
            };

            string message = telegram.ToString();
            byte[] data = Encoding.UTF8.GetBytes(message);

            foreach (int port in _targetPorts)
            {
                await _udpClient.SendAsync(data, data.Length, "127.0.0.1", port);
            }

            Console.WriteLine($"[Simulator {_sensor.Id}] Sent: {message}");

            await Task.Delay(_sensor.IntervalMs, cancellationToken);
        }
    }
}
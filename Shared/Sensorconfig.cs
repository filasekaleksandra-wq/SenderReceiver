using System.Collections.Generic;
 
namespace SenderReceiver.Shared;
 
public class SensorDefinition
{
    public int Id { get; set; }
    public string Type { get; set; } = "";
    public string Unit { get; set; } = "";
    public double MinValue { get; set; }
    public double MaxValue { get; set; }
    public int IntervalMs { get; set; }
}
 
// Wrapper
public class SensorConfig
{
    public List<SensorDefinition> Sensors { get; set; } = new();
}
 
public class ReceiverDefinition
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int SimulatorId { get; set; }
    public int Port { get; set; }
    public bool Active { get; set; }
}
 
// Wrapper
public class ReceiverConfig
{
    public List<ReceiverDefinition> Receivers { get; set; } = new();
}
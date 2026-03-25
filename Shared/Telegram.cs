namespace SenderReceiver.Shared;
public enum Quality
{
    Normal,
    Warning,
    Alarm
}
 
public class Telegram
{
    public int SensorId { get; set; }
    public string Type { get; set; } = "";
    public double Value { get; set; }
    public Quality Quality { get; set; }

    public override string ToString()
    {
        return $"$FIX, {SensorId}, {Type}, {Value.ToString("F1", System.Globalization.CultureInfo.InvariantCulture)}, {Quality}*";
    }

    public static Telegram Parse(string raw)
{
    var cleaned = raw.Replace("$FIX,", "").Replace("*", "").Trim();
    var parts = cleaned.Split(',');

    return new Telegram
    {
        SensorId = int.Parse(parts[0].Trim()),
        Type     = parts[1].Trim(),
        Value    = double.Parse(parts[2].Trim(), System.Globalization.CultureInfo.InvariantCulture),
        Quality  = Enum.Parse<Quality>(parts[3].Trim())
    };
}
}
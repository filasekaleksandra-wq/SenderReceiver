using SenderReceiver.Shared;

namespace SenderReceiver.Simulator;

public static class Classifier
{
    public static Quality Classify(double value, double min, double max)
    {
        double range = max - min;

        double alarmLowEnd      = min + range * 0.10;
        double warningLowEnd    = min + range * 0.25;
        double warningHighStart = min + range * 0.75;
        double alarmHighStart   = min + range * 0.90;

        if (value < alarmLowEnd || value > alarmHighStart)
            return Quality.Alarm;

        if (value < warningLowEnd || value > warningHighStart)
            return Quality.Warning;

        return Quality.Normal;
    }
}
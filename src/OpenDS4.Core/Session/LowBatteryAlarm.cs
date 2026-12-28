using OpenDS4.Core.Controllers;

namespace OpenDS4.Core.Session;

/// <summary>Decides when to warn: once below 20%, and once more at each lower step. The cable resets it.</summary>
public sealed class LowBatteryAlarm
{
    private const int ThresholdPercent = 20;

    private int _nextWarningBelow = ThresholdPercent;

    public static bool IsLow(BatteryStatus battery) => battery is { IsCableConnected: false, Percent: < ThresholdPercent };

    public bool ShouldWarn(BatteryStatus battery)
    {
        if (battery.IsCableConnected)
        {
            Reset();
            return false;
        }

        if (battery.Percent >= _nextWarningBelow)
            return false;

        _nextWarningBelow = battery.Percent;
        return true;
    }

    public void Reset() => _nextWarningBelow = ThresholdPercent;
}

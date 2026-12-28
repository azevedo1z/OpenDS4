namespace OpenDS4.Core.Controllers;

public enum ChargeState
{
    OnBattery,
    Charging,
    Full,
    Unknown
}

public readonly record struct BatteryStatus(int Percent, ChargeState Charge)
{
    private const int LevelMask = 0x0F;
    private const int CableFlag = 0x10;
    private const int HighestLevelOnBattery = 8;
    private const int HighestLevelCharging = 10;
    private const int FullOnCable = 11;

    // Level 0 is not empty yet, because the controller is still on.
    private const int LowestPercent = 5;

    public bool IsCableConnected => Charge != ChargeState.OnBattery;

    /// <summary>
    /// On battery, a controller that was just fully charged reports level 8, so 8 is 100%, as in DS4Windows.
    /// On the cable, each level is a 10% band shown by its middle, as in the Linux driver written by Sony
    /// (hid-playstation.c), and levels above 11 are charging errors.
    /// </summary>
    public static BatteryStatus FromStatusByte(byte status)
    {
        int level = status & LevelMask;
        bool cable = (status & CableFlag) != 0;
        if (!cable)
            return new(Math.Clamp(level * 100 / HighestLevelOnBattery, LowestPercent, 100), ChargeState.OnBattery);

        return level switch
        {
            <= HighestLevelCharging => new(Math.Min((level * 10) + 5, 100), ChargeState.Charging),
            FullOnCable => new(100, ChargeState.Full),
            _ => new(0, ChargeState.Unknown)
        };
    }
}

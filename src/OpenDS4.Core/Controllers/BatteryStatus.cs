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
    private const int HighestLevel = 10;
    private const int FullOnCable = 11;

    public bool IsCableConnected => Charge != ChargeState.OnBattery;

    /// <summary>
    /// Each level is a 10% band shown by its middle, as in the Linux driver written by Sony
    /// (hid-playstation.c). Levels above 11 on the cable are charging errors.
    /// </summary>
    public static BatteryStatus FromStatusByte(byte status)
    {
        int level = status & LevelMask;
        bool cable = (status & CableFlag) != 0;
        if (!cable)
            return new(PercentOf(level), ChargeState.OnBattery);

        return level switch
        {
            <= HighestLevel => new(PercentOf(level), ChargeState.Charging),
            FullOnCable => new(100, ChargeState.Full),
            _ => new(0, ChargeState.Unknown)
        };
    }

    private static int PercentOf(int level) => Math.Min((level * 10) + 5, 100);
}

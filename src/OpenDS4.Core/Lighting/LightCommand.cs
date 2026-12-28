namespace OpenDS4.Core.Lighting;

/// <summary>Times in steps of 10 ms. The controller blinks by itself, so the app sends one command.</summary>
public readonly record struct BlinkPattern(byte On, byte Off)
{
    public static readonly BlinkPattern Steady = new(0, 0);
    public static readonly BlinkPattern Warning = new(30, 70);
}

public readonly record struct LightCommand(LightColor Color, BlinkPattern Blink)
{
    public static readonly LightCommand LowBattery = new(LightColor.WarningRed, BlinkPattern.Warning);

    public static LightCommand Steady(LightColor color) => new(color, BlinkPattern.Steady);
}

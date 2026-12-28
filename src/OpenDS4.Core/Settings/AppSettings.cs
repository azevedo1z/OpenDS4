using OpenDS4.Core.Lighting;

namespace OpenDS4.Core.Settings;

public enum ThemePreference
{
    System,
    Light,
    Dark
}

public sealed record AppSettings
{
    public const int FullBrightness = 100;

    public LightColor Color { get; init; } = LightPreset.All[0].Color;

    public int Brightness
    {
        get;
        init => field = Math.Clamp(value, 0, FullBrightness);
    }
    = FullBrightness;

    public bool IsLightOn { get; init; } = true;

    public ThemePreference Theme { get; init; } = ThemePreference.System;

    public bool WarnsLowBattery { get; init; } = true;

    public bool AnnouncesConnections { get; init; } = true;

    public bool HomeButtonOpensApp { get; init; } = true;

    public LightColor VisibleColor() => IsLightOn ? Color.Dim(Brightness) : LightColor.Black;
}

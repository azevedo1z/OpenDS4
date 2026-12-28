namespace OpenDS4.Core.Lighting;

public enum LightPresetName
{
    Cyan,
    Blue,
    Purple,
    Pink,
    Red,
    Orange,
    Green,
    White
}

/// <summary>
/// Colors for the light of the controller. All but white leave one channel dark: softer tones that look good
/// on a screen, such as #FF2D2D for red, come out pale on the light.
/// </summary>
public sealed record LightPreset(LightPresetName Name, LightColor Color)
{
    public static readonly IReadOnlyList<LightPreset> All =
    [
        new(LightPresetName.Cyan, new(0x00, 0xFF, 0xEE)),
        new(LightPresetName.Blue, new(0x00, 0x40, 0xFF)),
        new(LightPresetName.Purple, new(0x80, 0x00, 0xFF)),
        new(LightPresetName.Pink, new(0xFF, 0x00, 0x80)),
        new(LightPresetName.Red, new(0xFF, 0x00, 0x00)),
        new(LightPresetName.Orange, new(0xFF, 0x50, 0x00)),
        new(LightPresetName.Green, new(0x00, 0xFF, 0x00)),
        new(LightPresetName.White, new(0xFF, 0xFF, 0xFF))
    ];
}

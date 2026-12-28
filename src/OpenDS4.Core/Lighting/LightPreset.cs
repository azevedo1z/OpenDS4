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

public sealed record LightPreset(LightPresetName Name, LightColor Color)
{
    public static readonly IReadOnlyList<LightPreset> All =
    [
        new(LightPresetName.Cyan, new(0x00, 0xFF, 0xEE)),
        new(LightPresetName.Blue, new(0x1E, 0x6B, 0xFF)),
        new(LightPresetName.Purple, new(0x8B, 0x3D, 0xFF)),
        new(LightPresetName.Pink, new(0xFF, 0x3D, 0xA5)),
        new(LightPresetName.Red, new(0xFF, 0x2D, 0x2D)),
        new(LightPresetName.Orange, new(0xFF, 0x8A, 0x1E)),
        new(LightPresetName.Green, new(0x2B, 0xE3, 0x6B)),
        new(LightPresetName.White, new(0xFF, 0xFF, 0xFF))
    ];
}

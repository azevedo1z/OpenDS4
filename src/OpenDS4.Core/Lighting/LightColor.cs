using System.Globalization;

namespace OpenDS4.Core.Lighting;

public readonly record struct LightColor(byte Red, byte Green, byte Blue)
{
    public static readonly LightColor Black = new(0, 0, 0);
    public static readonly LightColor WarningRed = new(255, 0, 0);

    private const int HueSectors = 6;

    /// <summary>Position on the color wheel, from 0 to 1. Grays have no hue and return 0.</summary>
    public double Hue
    {
        get
        {
            int max = Math.Max(Red, Math.Max(Green, Blue));
            int min = Math.Min(Red, Math.Min(Green, Blue));
            if (max == min)
                return 0;

            double range = max - min;
            double sector = max == Red ? (Green - Blue) / range
                : max == Green ? 2 + ((Blue - Red) / range)
                : 4 + ((Red - Green) / range);
            return (sector + HueSectors) % HueSectors / HueSectors;
        }
    }

    public static LightColor FromHue(double hue)
    {
        double position = Math.Clamp(hue, 0, 1) * HueSectors;
        return new(
            ToByte(Math.Abs(position - 3) - 1),
            ToByte(2 - Math.Abs(position - 2)),
            ToByte(2 - Math.Abs(position - 4)));
    }

    public static bool TryParse(string? hex, out LightColor color)
    {
        color = default;
        var digits = hex.AsSpan().TrimStart('#');
        if (digits.Length != 6 || !int.TryParse(digits, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out int value))
            return false;

        color = new((byte)(value >> 16), (byte)(value >> 8), (byte)value);
        return true;
    }

    /// <summary>The controller has no brightness setting, so a dimmer light is a darker color.</summary>
    public LightColor Dim(int brightnessPercent)
    {
        int percent = Math.Clamp(brightnessPercent, 0, 100);
        return new(Scale(Red), Scale(Green), Scale(Blue));

        byte Scale(byte value) => (byte)(((value * percent) + 50) / 100);
    }

    public override string ToString() => $"#{Red:X2}{Green:X2}{Blue:X2}";

    private static byte ToByte(double fraction) => (byte)Math.Round(Math.Clamp(fraction, 0, 1) * 255);
}

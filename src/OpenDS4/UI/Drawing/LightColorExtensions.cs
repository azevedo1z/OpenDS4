using OpenDS4.Core.Lighting;

namespace OpenDS4.UI.Drawing;

internal static class LightColorExtensions
{
    public static Color ToDrawingColor(this LightColor color) => Color.FromArgb(color.Red, color.Green, color.Blue);
}

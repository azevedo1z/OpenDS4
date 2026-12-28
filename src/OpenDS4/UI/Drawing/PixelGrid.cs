namespace OpenDS4.UI.Drawing;

/// <summary>Moves edges onto whole screen pixels, because an edge between two pixels looks blurry.</summary>
internal static class PixelGrid
{
    public static RectangleF AlignToPixels(this Graphics graphics, RectangleF area)
    {
        var transform = graphics.TransformElements;
        float scale = transform.M11;
        return new(
            (MathF.Round((area.Left * scale) + transform.M31) - transform.M31) / scale,
            (MathF.Round((area.Top * scale) + transform.M32) - transform.M32) / scale,
            AlignLength(area.Width, scale),
            AlignLength(area.Height, scale));
    }

    public static float AlignToPixels(this Graphics graphics, float length) => AlignLength(length, graphics.TransformElements.M11);

    /// <summary>Never less than one pixel, so a thin line does not disappear.</summary>
    private static float AlignLength(float length, float scale) => MathF.Max(1, MathF.Round(length * scale)) / scale;
}

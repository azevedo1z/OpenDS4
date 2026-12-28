namespace OpenDS4.UI.Drawing;

/// <summary>
/// Text placed by its baseline, in design units. Windows draws it at the real pixel size and on whole pixels,
/// as in other apps, because text that is scaled as a picture looks blurry.
/// </summary>
internal static class Typeface
{
    private const TextFormatFlags Format = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;

    private static readonly Dictionary<(TextWeight Weight, int PixelSize), Font> Fonts = [];

    public static void DrawText(this Graphics graphics, string text, float x, float baseline, TextStyle style)
    {
        float left = style.Align switch
        {
            TextAlign.Center => x - (graphics.MeasureText(text, style) / 2),
            TextAlign.Right => x - graphics.MeasureText(text, style),
            _ => x
        };
        var transform = graphics.TransformElements;
        var font = GetFont(style, transform.M11);
        var position = Point.Round(new PointF(
            (left * transform.M11) + transform.M31,
            (baseline * transform.M22) + transform.M32 - AscentOf(font)));
        TextRenderer.DrawText(graphics, text, font, position, style.Color, Format);
    }

    public static float MeasureText(this Graphics graphics, string text, TextStyle style)
    {
        float scale = graphics.TransformElements.M11;
        return TextRenderer.MeasureText(graphics, text, GetFont(style, scale), Size.Empty, Format).Width / scale;
    }

    private static float AscentOf(Font font) =>
        font.Size * font.FontFamily.GetCellAscent(font.Style) / font.FontFamily.GetEmHeight(font.Style);

    private static Font GetFont(TextStyle style, float scale)
    {
        var key = (style.Weight, PixelSize: (int)MathF.Round(style.Size * scale, MidpointRounding.AwayFromZero));
        if (!Fonts.TryGetValue(key, out var font))
        {
            string family = style.Weight == TextWeight.SemiBold ? "Segoe UI Semibold" : "Segoe UI";
            Fonts[key] = font = new(family, key.PixelSize, FontStyle.Regular, GraphicsUnit.Pixel);
        }

        return font;
    }
}

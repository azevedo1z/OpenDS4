namespace OpenDS4.UI.Drawing;

/// <summary>Text placed by its baseline, in design units, so it scales with the drawing.</summary>
internal static class Typeface
{
    private static readonly Dictionary<(TextWeight Weight, float Size), Font> Fonts = [];

    public static void DrawText(this Graphics graphics, string text, float x, float baseline, TextStyle style)
    {
        float left = style.Align switch
        {
            TextAlign.Center => x - (graphics.MeasureText(text, style) / 2),
            TextAlign.Right => x - graphics.MeasureText(text, style),
            _ => x
        };
        var font = GetFont(style);
        using var brush = new SolidBrush(style.Color);
        graphics.DrawString(text, font, brush, left, baseline - AscentOf(font), StringFormat.GenericTypographic);
    }

    public static float MeasureText(this Graphics graphics, string text, TextStyle style) =>
        graphics.MeasureString(text, GetFont(style), PointF.Empty, StringFormat.GenericTypographic).Width;

    private static float AscentOf(Font font) =>
        font.Size * font.FontFamily.GetCellAscent(font.Style) / font.FontFamily.GetEmHeight(font.Style);

    private static Font GetFont(TextStyle style)
    {
        var key = (style.Weight, style.Size);
        if (!Fonts.TryGetValue(key, out var font))
        {
            string family = style.Weight == TextWeight.SemiBold ? "Segoe UI Semibold" : "Segoe UI";
            Fonts[key] = font = new(family, style.Size, FontStyle.Regular, GraphicsUnit.Pixel);
        }

        return font;
    }
}

using System.Drawing.Drawing2D;

namespace OpenDS4.UI.Drawing;

/// <summary>The controller drawing: a full one for the window and a silhouette for small places.</summary>
internal static class ControllerArt
{
    private const int GlowLayers = 24;
    private const float StrongestGlowLayer = 15;

    // The outline is centered on (0, 0) and about 426 units wide.
    private static readonly PointF[] Outline =
    [
        new(-95, -78), new(-125, -92), new(-165, -88), new(-180, -62),
        new(-205, -15), new(-225, 70), new(-208, 112),
        new(-196, 138), new(-160, 134), new(-142, 104),
        new(-128, 80), new(-118, 58), new(-98, 50),
        new(-33, 50), new(33, 50), new(98, 50),
        new(118, 58), new(128, 80), new(142, 104),
        new(160, 134), new(196, 138), new(208, 112),
        new(225, 70), new(205, -15), new(180, -62),
        new(165, -88), new(125, -92), new(95, -78)
    ];

    private static readonly PointF[] FaceButtons = [new(130, -45), new(156, -19), new(130, 7), new(104, -19)];

    public static void DrawSilhouette(this Graphics graphics, PointF center, float scale, Color color)
    {
        var state = graphics.MoveTo(center, scale);
        using var body = Body();
        using var brush = new SolidBrush(color);
        graphics.FillPath(brush, body);
        graphics.Restore(state);
    }

    /// <param name="graphics">Where to draw.</param>
    /// <param name="center">Center of the outline.</param>
    /// <param name="scale">Size, where 1 is 426 units wide.</param>
    /// <param name="palette">Colors of the body.</param>
    /// <param name="light">Color of the light bar, or null for no light.</param>
    public static void DrawController(this Graphics graphics, PointF center, float scale, Palette palette, Color? light)
    {
        var state = graphics.MoveTo(center, scale);
        if (light is { } glow)
            DrawGlow(graphics, glow);
        DrawBody(graphics, palette);
        graphics.FillRounded(light ?? palette.Track, new(-52, -89, 104, 9), 4);
        DrawTouchpad(graphics, palette);
        DrawButtons(graphics, palette);
        DrawStick(graphics, palette, -64);
        DrawStick(graphics, palette, 64);
        graphics.Restore(state);
    }

    private static GraphicsState MoveTo(this Graphics graphics, PointF center, float scale)
    {
        var state = graphics.Save();
        graphics.TranslateTransform(center.X, center.Y);
        graphics.ScaleTransform(scale, scale);
        return state;
    }

    // GDI+ has no blur, so the glow is a stack of nearly transparent shapes. The sine makes both ends of the fade soft.
    private static void DrawGlow(Graphics graphics, Color light)
    {
        for (int i = 0; i < GlowLayers; i++)
        {
            float spread = i * 1.3f;
            var layer = Color.FromArgb((int)(StrongestGlowLayer * MathF.Sin(MathF.PI * i / GlowLayers)), light);
            graphics.FillRounded(layer, new(-68 - spread, -94 - spread, 136 + (spread * 2), 8 + (spread * 2)), 4 + spread);
        }
    }

    private static void DrawBody(Graphics graphics, Palette palette)
    {
        using var body = Body();
        using var brush = new SolidBrush(palette.ArtBody);
        using var pen = new Pen(palette.ArtEdge, 2);
        graphics.FillPath(brush, body);
        graphics.DrawPath(pen, body);
    }

    private static void DrawTouchpad(Graphics graphics, Palette palette)
    {
        var touchpad = new RectangleF(-60, -74, 120, 58);
        graphics.FillRounded(palette.ArtInner, touchpad, 9);
        graphics.DrawRounded(palette.ArtEdge, touchpad, 9);
    }

    private static void DrawButtons(Graphics graphics, Palette palette)
    {
        graphics.FillRounded(palette.ArtPart, new(-141, -50, 22, 62), 5);
        graphics.FillRounded(palette.ArtPart, new(-161, -30, 62, 22), 5);
        foreach (var center in FaceButtons)
            graphics.FillCircle(palette.ArtPart, center, 11.5f);
    }

    private static void DrawStick(Graphics graphics, Palette palette, float x)
    {
        var center = new PointF(x, 17);
        graphics.FillCircle(palette.ArtPart, center, 24);
        graphics.DrawCircle(palette.ArtEdge, center, 24, 2);
        graphics.FillCircle(palette.ArtInner, center, 16);
    }

    private static GraphicsPath Body()
    {
        var path = new GraphicsPath();
        path.AddBeziers(Outline);
        path.CloseFigure();
        return path;
    }
}

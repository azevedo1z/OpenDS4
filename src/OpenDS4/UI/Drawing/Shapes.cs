using System.Drawing.Drawing2D;

namespace OpenDS4.UI.Drawing;

/// <summary>The shapes and icons of the app, drawn as vectors so they stay sharp on any screen.</summary>
internal static class Shapes
{
    private const float IconStroke = 1.8f;
    private const float SwatchSize = 16;
    private const float SwatchRadius = 4;

    // Keeps white visible on a light background.
    private static readonly Color SwatchEdge = Color.FromArgb(96, Color.Gray);

    public static void UseHighQuality(this Graphics graphics)
    {
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
    }

    public static void FillRounded(this Graphics graphics, Color color, RectangleF area, float radius)
    {
        using var path = RoundedRectangle(graphics.AlignToPixels(area), radius);
        using var brush = new SolidBrush(color);
        graphics.FillPath(brush, path);
    }

    /// <summary>Draws a border just inside the area.</summary>
    public static void DrawRounded(this Graphics graphics, Color color, RectangleF area, float radius, float stroke = 1)
    {
        float width = graphics.AlignToPixels(stroke);
        using var path = RoundedRectangle(RectangleF.Inflate(graphics.AlignToPixels(area), -width / 2, -width / 2), radius - (width / 2));
        using var pen = new Pen(color, width);
        graphics.DrawPath(pen, path);
    }

    public static void FillCircle(this Graphics graphics, Color color, PointF center, float radius)
    {
        using var brush = new SolidBrush(color);
        graphics.FillEllipse(brush, Around(center, radius));
    }

    public static void DrawCircle(this Graphics graphics, Color color, PointF center, float radius, float stroke = 1)
    {
        using var pen = new Pen(color, stroke);
        graphics.DrawEllipse(pen, Around(center, radius));
    }

    public static void DrawLines(this Graphics graphics, Color color, float stroke, params PointF[] points)
    {
        using var pen = RoundPen(color, stroke);
        graphics.DrawLines(pen, points);
    }

    public static void DrawBattery(this Graphics graphics, RectangleF area, int percent, Color fill, Color frame)
    {
        const float Inset = 3;
        graphics.DrawRounded(frame, area, area.Height * 0.28f, 1.6f);
        graphics.FillRounded(frame, new(area.Right + 1.5f, area.Top + (area.Height * 0.3f), 2.6f, area.Height * 0.4f), 1.3f);
        float width = (area.Width - (Inset * 2)) * percent / 100;
        if (width > 0)
            graphics.FillRounded(fill, new(area.Left + Inset, area.Top + Inset, width, area.Height - (Inset * 2)), area.Height * 0.14f);
    }

    public static void DrawBolt(this Graphics graphics, PointF topLeft, Color color)
    {
        PointF[] points = [new(6, 0), new(0, 9), new(4, 9), new(3, 16), new(10, 6), new(5.5f, 6)];
        using var brush = new SolidBrush(color);
        graphics.FillPolygon(brush, Array.ConvertAll(points, point => new PointF(topLeft.X + point.X, topLeft.Y + point.Y)));
    }

    public static void DrawSun(this Graphics graphics, PointF center, Color color) => graphics.DrawSun(center, color, 1);

    public static void DrawSun(this Graphics graphics, PointF center, Color color, float scale)
    {
        const int Rays = 8;
        graphics.FillCircle(color, center, 3.6f * scale);
        for (int i = 0; i < Rays; i++)
            graphics.FillCircle(color, OnCircle(center, 7.4f * scale, i * 360f / Rays), 1.05f * scale);
    }

    public static void DrawPower(this Graphics graphics, PointF center, Color color)
    {
        using var pen = RoundPen(color, IconStroke);
        graphics.DrawArc(pen, Around(center, 6.5f), -45, 270);
        graphics.DrawLine(pen, center.X, center.Y - 8, center.X, center.Y - 1);
    }

    public static void DrawGear(this Graphics graphics, PointF center, Color color)
    {
        const int Teeth = 8;
        graphics.DrawCircle(color, center, 4, 2);
        using var pen = new Pen(color, 2.4f);
        for (int i = 0; i < Teeth; i++)
            graphics.DrawLine(pen, OnCircle(center, 4.6f, i * 360f / Teeth), OnCircle(center, 7, i * 360f / Teeth));
    }

    public static void DrawBackArrow(this Graphics graphics, PointF center, Color color)
    {
        graphics.DrawLines(color, 1.7f, new(center.X + 6, center.Y), new(center.X - 6, center.Y));
        graphics.DrawLines(color, 1.7f, new(center.X - 1, center.Y - 5), new(center.X - 6, center.Y), new(center.X - 1, center.Y + 5));
    }

    public static void DrawMinimize(this Graphics graphics, PointF center, Color color) =>
        graphics.FillRounded(color, new(center.X - 5, center.Y, 10, 1), 0);

    public static void DrawCross(this Graphics graphics, PointF center, Color color)
    {
        graphics.DrawLines(color, 1.2f, new(center.X - 5, center.Y - 5), new(center.X + 5, center.Y + 5));
        graphics.DrawLines(color, 1.2f, new(center.X + 5, center.Y - 5), new(center.X - 5, center.Y + 5));
    }

    public static void DrawPlus(this Graphics graphics, PointF center, Color color)
    {
        graphics.DrawLines(color, 1.6f, new(center.X - 5, center.Y), new(center.X + 5, center.Y));
        graphics.DrawLines(color, 1.6f, new(center.X, center.Y - 5), new(center.X, center.Y + 5));
    }

    /// <summary>A small square that shows a color.</summary>
    public static void DrawSwatch(this Graphics graphics, PointF center, Color color)
    {
        var area = Around(center, SwatchSize / 2);
        graphics.FillRounded(color, area, SwatchRadius);
        graphics.DrawRounded(SwatchEdge, area, SwatchRadius);
    }

    /// <summary>A crossed out square, for no color.</summary>
    public static void DrawEmptySwatch(this Graphics graphics, PointF center, Color color)
    {
        graphics.DrawRounded(color, Around(center, SwatchSize / 2), SwatchRadius);
        graphics.DrawLines(color, 1.4f, new(center.X - 4, center.Y + 4), new(center.X + 4, center.Y - 4));
    }

    public static void DrawExternalLink(this Graphics graphics, PointF center, Color color)
    {
        graphics.DrawLines(
            color,
            1.6f,
            new(center.X - 2, center.Y - 6),
            new(center.X - 9, center.Y - 6),
            new(center.X - 9, center.Y + 8),
            new(center.X + 5, center.Y + 8),
            new(center.X + 5, center.Y + 2));
        graphics.DrawLines(color, 1.6f, new(center.X + 1, center.Y - 8), new(center.X + 9, center.Y - 8), new(center.X + 9, center.Y));
        graphics.DrawLines(color, 1.6f, new(center.X + 9, center.Y - 8), new(center.X - 1, center.Y + 2));
    }

    public static GraphicsPath RoundedRectangle(RectangleF area, float radius)
    {
        var path = new GraphicsPath();
        float corner = Math.Min(radius * 2, Math.Min(area.Width, area.Height));
        if (corner <= 0)
        {
            path.AddRectangle(area);
            return path;
        }

        path.AddArc(area.Left, area.Top, corner, corner, 180, 90);
        path.AddArc(area.Right - corner, area.Top, corner, corner, 270, 90);
        path.AddArc(area.Right - corner, area.Bottom - corner, corner, corner, 0, 90);
        path.AddArc(area.Left, area.Bottom - corner, corner, corner, 90, 90);
        path.CloseFigure();
        return path;
    }

    private static Pen RoundPen(Color color, float stroke) =>
        new(color, stroke) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };

    private static RectangleF Around(PointF center, float radius) => new(center.X - radius, center.Y - radius, radius * 2, radius * 2);

    private static PointF OnCircle(PointF center, float radius, float degrees)
    {
        var (sine, cosine) = MathF.SinCos(degrees * MathF.PI / 180);
        return new(center.X + (radius * cosine), center.Y + (radius * sine));
    }
}

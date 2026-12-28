using System.Drawing.Drawing2D;
using OpenDS4.Core.Lighting;
using OpenDS4.UI.Drawing;

namespace OpenDS4.UI.Controls;

internal sealed class HueSlider(string caption, Action<double> changed) : SliderBar(caption, changed)
{
    private const int HueStops = 7;
    private const float BarHeight = 12;
    private const float ThumbRadius = 9;
    private const float SideMargin = 13;

    protected override RectangleF Track => new(SideMargin, (Area.Height - BarHeight) / 2, Area.Width - (SideMargin * 2), BarHeight);

    protected override double StepSize => 1 / 36.0;

    protected override void Draw(Graphics graphics)
    {
        using (var bar = Shapes.RoundedRectangle(Track, BarHeight / 2))
        using (var hues = new LinearGradientBrush(RectangleF.Inflate(Track, 1, 0), Color.Red, Color.Red, LinearGradientMode.Horizontal))
        {
            hues.InterpolationColors = Hues();
            graphics.FillPath(hues, bar);
        }

        var thumb = new PointF(ThumbX, Area.Height / 2);
        graphics.FillCircle(LightColor.FromHue(Value).ToDrawingColor(), thumb, ThumbRadius);
        graphics.DrawCircle(Palette.Text, thumb, ThumbRadius, 2.5f);
    }

    private static ColorBlend Hues()
    {
        var blend = new ColorBlend(HueStops);
        for (int i = 0; i < HueStops; i++)
        {
            blend.Positions[i] = i / (HueStops - 1f);
            blend.Colors[i] = LightColor.FromHue(blend.Positions[i]).ToDrawingColor();
        }

        return blend;
    }
}

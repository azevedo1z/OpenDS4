using OpenDS4.UI.Drawing;

namespace OpenDS4.UI.Controls;

internal sealed class BrightnessSlider(string caption, Action<double> changed) : SliderBar(caption, changed)
{
    private const float LineHeight = 4;
    private const float ThumbRadius = 9;
    private const float ThumbDotRadius = 5;
    private const float SpaceBefore = 36;
    private const float SpaceAfter = 94;

    protected override RectangleF Track => new(SpaceBefore, (Area.Height - LineHeight) / 2, Area.Width - SpaceBefore - SpaceAfter, LineHeight);

    protected override double StepSize => 0.05;

    protected override void Draw(Graphics graphics)
    {
        float middle = Area.Height / 2;
        graphics.DrawSun(new(Track.Left - 24, middle), Palette.MutedText, 0.7f);
        graphics.DrawSun(new(Track.Right + 26, middle), Palette.MutedText, 1.05f);
        graphics.DrawText($"{Value * 100:F0}%", Track.Right + 74, middle + 5, new(12.5f, Palette.MutedText) { Align = TextAlign.Right });

        graphics.FillRounded(Palette.Track, Track, LineHeight / 2);
        graphics.FillRounded(Palette.Accent, Track with { Width = ThumbX - Track.Left }, LineHeight / 2);
        var thumb = new PointF(ThumbX, middle);
        graphics.FillCircle(Palette.Card, thumb, ThumbRadius);
        graphics.DrawCircle(Palette.Line, thumb, ThumbRadius);
        graphics.FillCircle(Palette.Accent, thumb, ThumbDotRadius);
    }
}

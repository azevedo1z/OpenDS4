using OpenDS4.UI.Drawing;

namespace OpenDS4.UI.Controls;

/// <summary>A circle that picks one color.</summary>
internal sealed class SwatchButton(string caption, Color swatch, Action activated) : CheckableButton(caption, AccessibleRole.RadioButton, activated)
{
    private const float Radius = 14;
    private const float RingRadius = 17.5f;

    private PointF Center => new(Area.Width / 2, Area.Height / 2);

    protected override void Draw(Graphics graphics)
    {
        graphics.FillCircle(Ink(swatch), Center, Radius);
        graphics.DrawCircle(Ink(Palette.Line), Center, Radius);
        if (IsChecked)
            graphics.DrawCircle(Ink(Palette.Text), Center, RingRadius, 2);
    }

    protected override void DrawFocus(Graphics graphics, Color color, float stroke) => graphics.DrawCircle(color, Center, RingRadius, stroke);
}

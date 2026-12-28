using OpenDS4.UI.Drawing;

namespace OpenDS4.UI.Controls;

/// <summary>One option of a <see cref="ChoiceRow"/>.</summary>
internal sealed class SegmentButton(string caption, Action activated) : CheckableButton(caption, AccessibleRole.RadioButton, activated)
{
    private const float Radius = 4;

    protected override Color Background => Palette.Well;

    protected override void Draw(Graphics graphics)
    {
        if (IsChecked || IsHovered)
            graphics.FillRounded(IsChecked ? Palette.Accent : Palette.Hover, Area, Radius);

        var style = new TextStyle(12.5f, IsChecked ? Palette.OnAccent : Palette.Text)
        {
            Weight = IsChecked ? TextWeight.SemiBold : TextWeight.Regular,
            Align = TextAlign.Center
        };
        graphics.DrawText(Caption, Area.Width / 2, (Area.Height / 2) + 5, style);
    }

    // The accent color would not show on top of itself.
    protected override void DrawFocus(Graphics graphics, Color color, float stroke) =>
        graphics.DrawRounded(IsChecked ? Palette.Text : color, RectangleF.Inflate(Area, -stroke / 2, -stroke / 2), Radius, stroke);
}

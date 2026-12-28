using OpenDS4.UI.Drawing;

namespace OpenDS4.UI.Controls;

/// <summary>A settings row with a switch.</summary>
internal sealed class ToggleRow(string caption, CardPosition position, Action activated)
    : CheckableButton(caption, AccessibleRole.CheckButton, activated)
{
    private static readonly SizeF SwitchSize = new(40, 20);

    protected override void Draw(Graphics graphics)
    {
        const float RightMargin = 16;
        const float KnobRadius = 6;
        float end = SwitchSize.Height / 2;
        var switchArea = new RectangleF(new(Area.Width - RightMargin - SwitchSize.Width, (Area.Height - SwitchSize.Height) / 2), SwitchSize);

        graphics.DrawCardRow(Area, position, Caption, Palette);
        if (IsChecked)
            graphics.FillRounded(Palette.Accent, switchArea, end);
        else
            graphics.DrawRounded(Palette.Track, switchArea, end, 1.5f);
        var knob = new PointF(IsChecked ? switchArea.Right - end : switchArea.Left + end, Area.Height / 2);
        graphics.FillCircle(IsChecked ? Palette.OnAccent : Palette.Track, knob, KnobRadius);
    }
}

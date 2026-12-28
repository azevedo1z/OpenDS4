using OpenDS4.UI.Drawing;

namespace OpenDS4.UI.Controls;

/// <summary>A round button with an icon and a caption. It stays marked while the controls that it opened are visible.</summary>
internal sealed class RoundButton(string caption, DrawIcon icon, Action activated) : CheckableButton(caption, AccessibleRole.PushButton, activated)
{
    private const float Radius = 21;
    private const float FocusRadius = 27;
    private const float CenterY = 29;
    private const float CaptionBaseline = 69;

    protected override AccessibleStates AccessibleState => IsChecked ? AccessibleStates.Expanded : AccessibleStates.None;

    private PointF Center => new(Area.Width / 2, CenterY);

    protected override void Draw(Graphics graphics)
    {
        graphics.FillCircle(Ink((IsHovered && IsUsable) || IsChecked ? Palette.Hover : Palette.Card), Center, Radius);
        graphics.DrawCircle(Ink(IsChecked ? Palette.Text : Palette.Line), Center, Radius, IsChecked ? 2 : 1);
        icon(graphics, Center, Ink(Palette.Text));

        var style = new TextStyle(12, Ink(IsChecked ? Palette.Text : Palette.MutedText))
        {
            Weight = IsChecked ? TextWeight.SemiBold : TextWeight.Regular,
            Align = TextAlign.Center
        };
        graphics.DrawText(Caption, Center.X, CaptionBaseline, style);
    }

    protected override void DrawFocus(Graphics graphics, Color color, float stroke) => graphics.DrawCircle(color, Center, FocusRadius, stroke);
}

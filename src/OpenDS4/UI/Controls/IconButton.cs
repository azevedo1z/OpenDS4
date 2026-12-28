using OpenDS4.UI.Drawing;

namespace OpenDS4.UI.Controls;

internal delegate void DrawIcon(Graphics graphics, PointF center, Color color);

/// <summary>A small button with only an icon, used in the title bar and to go back.</summary>
internal sealed class IconButton(string caption, DrawIcon icon, Action activated) : DrawnButton(caption, AccessibleRole.PushButton, activated)
{
    private const float Radius = 5;

    public bool HasFrame { get; init; }

    protected override void Draw(Graphics graphics)
    {
        var frame = RectangleF.Inflate(Area, -0.5f, -0.5f);
        if (IsHovered || HasFrame)
            graphics.FillRounded(IsHovered ? Palette.Hover : Palette.Card, frame, Radius);
        if (HasFrame)
            graphics.DrawRounded(Palette.Line, frame, Radius);
        icon(graphics, new(Area.Width / 2, Area.Height / 2), Ink(Palette.Text));
    }
}

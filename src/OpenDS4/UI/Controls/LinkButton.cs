using OpenDS4.UI.Drawing;

namespace OpenDS4.UI.Controls;

/// <summary>A link that opens in the browser.</summary>
internal sealed class LinkButton(string caption, Action activated) : DrawnButton(caption, AccessibleRole.Link, activated)
{
    protected override void Draw(Graphics graphics)
    {
        if (IsHovered)
            graphics.FillRounded(Palette.Hover, Area, 5);
        graphics.DrawText(Caption, 16, (Area.Height / 2) + 5, new(13.5f, Palette.Accent) { Weight = TextWeight.SemiBold });
        graphics.DrawExternalLink(new(Area.Width - 30, Area.Height / 2), Palette.Accent);
    }
}

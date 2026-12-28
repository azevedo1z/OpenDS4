using OpenDS4.UI.Drawing;

namespace OpenDS4.UI.Controls;

internal sealed class TitleBar : DrawnPanel
{
    protected override void Draw(Graphics graphics)
    {
        float middle = Area.Height / 2;
        graphics.DrawSilhouette(new(24, middle), 0.046f, Palette.Text);
        graphics.DrawText("OpenDS4", 42, middle + 5, new(12.5f, Palette.Text));
    }
}

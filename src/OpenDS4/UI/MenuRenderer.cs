using OpenDS4.UI.Drawing;

namespace OpenDS4.UI;

/// <summary>Draws the background of the tray menu and gives its colors to the items, which draw themselves.</summary>
internal sealed class MenuRenderer(Palette palette) : ToolStripRenderer
{
    public Palette Palette => palette;

    protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e) => e.Graphics.Clear(palette.Panel);

    protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
    {
        using var brush = new SolidBrush(palette.Line);
        e.Graphics.FillRectangle(brush, 0, e.Item.Height / 2, e.Item.Width, 1);
    }
}

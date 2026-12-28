using OpenDS4.UI.Drawing;

namespace OpenDS4.UI;

/// <summary>Draws the tray menu in the colors of the app.</summary>
internal sealed class MenuRenderer(Palette palette) : ToolStripProfessionalRenderer(new MenuColors(palette))
{
    protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
    {
        e.TextColor = e.Item.Enabled ? palette.Text : palette.Track;
        base.OnRenderItemText(e);
    }

    protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
    {
        e.ArrowColor = palette.MutedText;
        base.OnRenderArrow(e);
    }

    protected override void OnRenderItemImage(ToolStripItemImageRenderEventArgs e)
    {
        if (e.Image is not null)
            e.Graphics.DrawImage(e.Image, e.ImageRectangle);
    }

    /// <summary>Marks a color with a ring around it, and an item without a color with a check.</summary>
    protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
    {
        var area = e.ImageRectangle;
        if (e.Item.Image is not null)
        {
            e.Graphics.UseHighQuality();
            e.Graphics.DrawRounded(palette.Text, RectangleF.Inflate(area, 1.5f, 1.5f), 5, 2);
            return;
        }

        float unit = area.Width / 16f;
        var middle = new PointF(area.Left + (area.Width / 2f), area.Top + (area.Height / 2f));
        e.Graphics.UseHighQuality();
        e.Graphics.DrawLines(
            palette.Text, 1.8f * unit, middle + new SizeF(-5 * unit, 0), middle + new SizeF(-1.5f * unit, 3.5f * unit), middle + new SizeF(5 * unit, -4 * unit));
    }

    private sealed class MenuColors(Palette palette) : ProfessionalColorTable
    {
        public override Color ToolStripDropDownBackground => palette.Panel;

        public override Color MenuBorder => palette.Line;

        public override Color MenuItemBorder => palette.Hover;

        public override Color MenuItemSelected => palette.Hover;

        public override Color MenuItemSelectedGradientBegin => palette.Hover;

        public override Color MenuItemSelectedGradientEnd => palette.Hover;

        public override Color MenuItemPressedGradientBegin => palette.Hover;

        public override Color MenuItemPressedGradientMiddle => palette.Hover;

        public override Color MenuItemPressedGradientEnd => palette.Hover;

        public override Color ImageMarginGradientBegin => palette.Panel;

        public override Color ImageMarginGradientMiddle => palette.Panel;

        public override Color ImageMarginGradientEnd => palette.Panel;

        public override Color SeparatorDark => palette.Line;

        public override Color SeparatorLight => palette.Panel;
    }
}

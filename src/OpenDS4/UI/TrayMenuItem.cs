using OpenDS4.UI.Controls;
using OpenDS4.UI.Drawing;

namespace OpenDS4.UI;

/// <summary>A menu item that draws itself in design units, so the menu looks like the window.</summary>
internal sealed class TrayMenuItem(string text, Size designSize, DrawIcon? icon, Action? chosen = null)
    : ToolStripMenuItem(text, null, (_, _) => chosen?.Invoke())
{
    private const float IconCenter = 24;
    private const float TextStart = 44;
    private const float TextStartWithoutIcon = 20;
    private const float RightMargin = 16;
    private const float ArrowSpace = 14;
    private const float DetailIconSpace = 24;
    private const float FontSize = 13.5f;

    /// <summary>Short text at the right end, such as the current value.</summary>
    public string Detail
    {
        get;
        set
        {
            field = value;
            AccessibleName = $"{Text} {value}";
            Invalidate();
        }
    }
    = "";

    /// <summary>Drawn before the detail.</summary>
    public DrawIcon? DetailIcon { get; init; }

    public bool IsTitle { get; init; }

    protected override Padding DefaultMargin => Padding.Empty;

    protected override Padding DefaultPadding => Padding.Empty;

    private float DesignScale => (Owner?.DeviceDpi ?? DrawnControl.DesignDpi) / DrawnControl.DesignDpi;

    public override Size GetPreferredSize(Size constrainingSize) => Size.Round((SizeF)designSize * DesignScale);

    protected override void OnPaint(PaintEventArgs e)
    {
        if (Owner?.Renderer is not MenuRenderer { Palette: var palette })
            return;

        var graphics = e.Graphics;
        var state = graphics.Save();
        graphics.ScaleTransform(DesignScale, DesignScale);
        graphics.UseHighQuality();
        var area = new RectangleF(0, 0, Width / DesignScale, Height / DesignScale);
        var ink = Enabled ? palette.Text : palette.Fade(palette.Text);
        if (Enabled && (Selected || Pressed))
            graphics.FillRounded(palette.Hover, RectangleF.Inflate(area, -5, -1), 5);

        DrawTitle(graphics, area, ink);
        DrawRightEnd(graphics, area, ink, palette.MutedText);
        graphics.Restore(state);
    }

    private static float BaselineOf(RectangleF area) => (area.Height / 2) + 5;

    private void DrawTitle(Graphics graphics, RectangleF area, Color ink)
    {
        icon?.Invoke(graphics, new(IconCenter, area.Height / 2), ink);
        var style = new TextStyle(FontSize, ink) { Weight = IsTitle ? TextWeight.SemiBold : TextWeight.Regular };
        graphics.DrawText(Text!, icon is null ? TextStartWithoutIcon : TextStart, BaselineOf(area), style);
    }

    private void DrawRightEnd(Graphics graphics, RectangleF area, Color ink, Color mutedInk)
    {
        float right = area.Width - RightMargin;
        float middle = area.Height / 2;
        if (Checked)
            graphics.DrawLines(ink, 1.8f, new(right - 11, middle), new(right - 7, middle + 4), new(right, middle - 4));

        if (HasDropDownItems)
        {
            graphics.DrawLines(mutedInk, 1.6f, new(right - 4, middle - 4), new(right, middle), new(right - 4, middle + 4));
            right -= ArrowSpace;
        }

        var style = new TextStyle(FontSize - 1, mutedInk) { Align = Drawing.TextAlign.Right };
        graphics.DrawText(Detail, right, BaselineOf(area), style);
        DetailIcon?.Invoke(graphics, new(right - graphics.MeasureText(Detail, style) - DetailIconSpace, middle), mutedInk);
    }
}

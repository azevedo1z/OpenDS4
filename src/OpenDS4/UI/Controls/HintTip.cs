using OpenDS4.UI.Drawing;

namespace OpenDS4.UI.Controls;

/// <summary>A tooltip in the colors of the app.</summary>
internal sealed class HintTip : ToolTip
{
    private const int VisibleMilliseconds = 4000;
    private const float SideMargin = 10;
    private const float Height = 28;
    private const float FontSize = 12.5f;

    public HintTip()
    {
        OwnerDraw = true;
        Popup += (_, e) => e.ToolTipSize = Measure(e.AssociatedControl!);
        Draw += (_, e) => Paint(e);
    }

    /// <summary>Shows the hint at once, for who moves with the keyboard or the controller and has no mouse over the control.</summary>
    public void ShowNow(Control control) => Show(GetToolTip(control), control, 0, control.Height, VisibleMilliseconds);

    private static float ScaleOf(Control control) => control.DeviceDpi / DrawnControl.DesignDpi;

    private Size Measure(Control control)
    {
        float scale = ScaleOf(control);
        using var graphics = control.CreateGraphics();
        graphics.ScaleTransform(scale, scale);
        float width = graphics.MeasureText(GetToolTip(control)!, new(FontSize, Color.Empty)) + (SideMargin * 2);
        return Size.Ceiling(new SizeF(width, Height) * scale);
    }

    private static void Paint(DrawToolTipEventArgs e)
    {
        var control = e.AssociatedControl!;
        if (control.TopLevelControl is not IThemedWindow { Palette: var palette })
            return;

        float scale = ScaleOf(control);
        e.Graphics.ScaleTransform(scale, scale);
        e.Graphics.UseHighQuality();
        e.Graphics.Clear(palette.Card);
        e.Graphics.DrawRounded(palette.Track, new(0, 0, e.Bounds.Width / scale, e.Bounds.Height / scale), 0);
        e.Graphics.DrawText(e.ToolTipText!, SideMargin, (Height / 2) + 4.5f, new(FontSize, palette.Text));
    }
}

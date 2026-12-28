using OpenDS4.UI.Drawing;

namespace OpenDS4.UI.Controls;

/// <summary>A drawn control that takes the focus and reacts to the mouse over it.</summary>
internal abstract class FocusableControl : DrawnControl
{
    private const float FocusStroke = 2.5f;

    protected FocusableControl(string caption, AccessibleRole role)
    {
        Caption = caption;
        AccessibleName = caption;
        AccessibleRole = role;
        Cursor = Cursors.Hand;
        SetStyle(ControlStyles.Selectable, true);
        SetStyle(ControlStyles.StandardDoubleClick, false);
    }

    /// <summary>The visible text. Controls that show only an icon still give it to screen readers.</summary>
    protected string Caption { get; }

    protected bool IsHovered { get; private set; }

    /// <summary>False when the control does nothing right now, so it looks weaker.</summary>
    protected virtual bool IsUsable => Enabled;

    protected override void Render(Graphics graphics)
    {
        base.Render(graphics);
        if (Focused && Window is { ShowsFocus: true })
            DrawFocus(graphics, Palette.Accent, FocusStroke);
    }

    protected virtual void DrawFocus(Graphics graphics, Color color, float stroke) =>
        graphics.DrawRounded(color, RectangleF.Inflate(Area, -stroke, -stroke), 6, stroke);

    /// <summary>The color to draw with, which is weaker while the control is not usable.</summary>
    protected Color Ink(Color color) => IsUsable ? color : Palette.Fade(color);

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        Window?.HideFocus();
        Focus();
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        SetHovered(true);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        SetHovered(false);
    }

    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);
        Invalidate();
    }

    protected override void OnGotFocus(EventArgs e)
    {
        base.OnGotFocus(e);
        Invalidate();
    }

    protected override void OnLostFocus(EventArgs e)
    {
        base.OnLostFocus(e);
        Invalidate();
    }

    private void SetHovered(bool isHovered)
    {
        IsHovered = isHovered;
        Invalidate();
    }
}

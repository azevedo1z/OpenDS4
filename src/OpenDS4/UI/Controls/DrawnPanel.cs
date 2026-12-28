namespace OpenDS4.UI.Controls;

/// <summary>A drawn control that only holds others. It lets the mouse through to the window, so dragging it moves the window.</summary>
internal abstract class DrawnPanel : DrawnControl
{
    protected override void WndProc(ref Message m)
    {
        if (m.Msg == HitTest.Message)
            m.Result = HitTest.Transparent;
        else
            base.WndProc(ref m);
    }
}

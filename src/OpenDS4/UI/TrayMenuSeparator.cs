using OpenDS4.UI.Controls;

namespace OpenDS4.UI;

internal sealed class TrayMenuSeparator : ToolStripSeparator
{
    private const int DesignHeight = 11;

    protected override Padding DefaultMargin => Padding.Empty;

    public override Size GetPreferredSize(Size constrainingSize) =>
        new(Width, (int)(DesignHeight * (Owner?.DeviceDpi ?? DrawnControl.DesignDpi) / DrawnControl.DesignDpi));
}

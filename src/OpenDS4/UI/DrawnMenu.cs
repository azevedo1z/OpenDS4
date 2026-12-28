using OpenDS4.Platform;

namespace OpenDS4.UI;

/// <summary>A menu, or a menu inside it, as wide as its items ask for.</summary>
internal class DrawnMenu : ContextMenuStrip
{
    private const int EdgePadding = 5;

    public DrawnMenu()
    {
        ShowImageMargin = false;
        ShowCheckMargin = false;
        Padding = new(0, EdgePadding, 0, EdgePadding);
    }

    /// <summary>Windows Forms measures only the text of each item, but these items draw more than text.</summary>
    public override Size GetPreferredSize(Size proposedSize) => base.GetPreferredSize(proposedSize) with
    {
        Width = Items.OfType<TrayMenuItem>().Select(item => item.GetPreferredSize(Size.Empty).Width).DefaultIfEmpty().Max()
    };

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        Desktop.RoundCorners(this);
    }
}

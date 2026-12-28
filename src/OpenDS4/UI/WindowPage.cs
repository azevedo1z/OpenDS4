using OpenDS4.UI.Controls;

namespace OpenDS4.UI;

/// <summary>The content of the main window under the title bar.</summary>
internal abstract class WindowPage : DrawnPanel
{
    public const int DesignWidth = 440;

    protected WindowPage(int designHeight) => DesignBounds = new(0, 0, DesignWidth, designHeight);

    public event Action? HeightChanged;

    /// <summary>Shows the current settings and controller.</summary>
    public abstract void ShowState();

    /// <summary>Handles "back" inside the page. Returns false when there is nothing to go back from.</summary>
    public virtual bool GoBack() => false;

    protected void ChangeHeight(int height)
    {
        if (DesignBounds.Height == height)
            return;

        DesignBounds = DesignBounds with { Height = height };
        HeightChanged?.Invoke();
    }
}

using OpenDS4.UI.Drawing;

namespace OpenDS4.UI.Controls;

/// <summary>What the controls need from the window that holds them.</summary>
internal interface IThemedWindow
{
    Palette Palette { get; }

    /// <summary>True after the keyboard or the controller moved the focus, until the mouse is used.</summary>
    bool ShowsFocus { get; }

    void HideFocus();
}

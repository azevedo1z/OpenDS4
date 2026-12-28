using OpenDS4.Core.Session;
using OpenDS4.UI.Drawing;

namespace OpenDS4.UI;

internal sealed class TrayIcon : IDisposable
{
    private readonly NotifyIcon _icon;
    private (ControllerStatus? Controller, Palette Taskbar)? _shown;

    public TrayIcon(ContextMenuStrip menu)
    {
        _icon = new() { ContextMenuStrip = menu };
        _icon.MouseClick += OnMouseClick;
    }

    public event Action? Clicked;

    public void Show(ControllerStatus? controller, Palette taskbar)
    {
        if (_shown == (controller, taskbar))
            return;

        _shown = (controller, taskbar);
        var previous = _icon.Icon;
        _icon.Icon = TrayIconImage.Create(controller, taskbar);
        _icon.Text = ControllerText.Summary(controller);
        _icon.Visible = true;
        previous?.Dispose();
    }

    public void Dispose()
    {
        _icon.Visible = false;
        _icon.Icon?.Dispose();
        _icon.Dispose();
    }

    private void OnMouseClick(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
            Clicked?.Invoke();
    }
}

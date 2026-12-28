using OpenDS4.Core.Navigation;
using OpenDS4.Core.Session;
using OpenDS4.Localization;
using OpenDS4.Platform;
using OpenDS4.UI.Controls;
using OpenDS4.UI.Drawing;

namespace OpenDS4.UI;

/// <summary>The only window. It is created when it opens and disposed when it closes, so it costs nothing in between.</summary>
internal sealed class MainWindow : Form, IThemedWindow
{
    private const int TitleBarHeight = 40;
    private const int MinimizeBoxStyle = 0x00020000;
    private const int PopupStyle = unchecked((int)0x80000000);
    private static readonly Size TitleButtonSize = new(40, 32);

    // Shared by every window and never disposed: Windows can ask for it until the last moment of a closing window.
    private static readonly Icon? AppIcon = Icon.ExtractIcon(Environment.ProcessPath!, id: 0, SystemInformation.IconSize.Width);

    private readonly AppSession _session;
    private readonly TitleBar _titleBar;
    private readonly IconButton _settingsButton;
    private readonly ControllerPage _controllerPage;
    private readonly SettingsPage _settingsPage;
    private WindowPage _page;

    public MainWindow(AppSession session, WindowsStartup startup, Palette palette)
    {
        _session = session;
        _controllerPage = new(session);
        _settingsPage = new(session, startup, GoBack) { Visible = false };
        _page = _controllerPage;
        _settingsButton = TitleButton(Strings.Settings, Shapes.DrawGear, () => Show(_settingsPage), centerFromRight: 112);
        _titleBar = new() { DesignBounds = new(0, 0, WindowPage.DesignWidth, TitleBarHeight) };
        _titleBar.Controls.AddRange(
        [
            _settingsButton,
            TitleButton(Strings.Minimize, Shapes.DrawMinimize, () => WindowState = FormWindowState.Minimized, centerFromRight: 67),
            TitleButton(Strings.Close, Shapes.DrawCross, Close, centerFromRight: 23)
        ]);

        Text = "OpenDS4";
        Icon = AppIcon;
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterScreen;
        AutoScaleMode = AutoScaleMode.None;
        Palette = palette;
        Controls.AddRange([_titleBar, PlaceUnderTitleBar(_controllerPage), PlaceUnderTitleBar(_settingsPage)]);

        session.Changed += ShowState;
        ShowState();
        ApplyLayout();
    }

    public Palette Palette
    {
        get;
        set
        {
            field = value;
            BackColor = value.Panel;
            Invalidate(invalidateChildren: true);
        }
    }

    public bool ShowsFocus { get; private set; }

    protected override CreateParams CreateParams
    {
        get
        {
            // The first style lets the taskbar minimize a window with no border. Without the second,
            // Windows creates it with a title bar, whose height stays in the window after the bar is gone.
            var parameters = base.CreateParams;
            parameters.Style |= MinimizeBoxStyle | PopupStyle;
            return parameters;
        }
    }

    public void HideFocus()
    {
        ShowsFocus = false;
        ActiveControl?.Invalidate();
    }

    public void ShowColors()
    {
        Show(_controllerPage);
        _controllerPage.OpenColors();
    }

    /// <summary>The one path that the keyboard and the controller share.</summary>
    public void Navigate(NavigationAction action)
    {
        // The first direction only shows where the focus is.
        bool canMove = ShowsFocus;
        ShowFocus();
        switch (action)
        {
            case NavigationAction.Select:
                (ActiveControl as DrawnButton)?.Activate();
                break;
            case NavigationAction.Back:
                GoBack();
                break;
            case NavigationAction.Left when ActiveControl is SliderBar slider:
                slider.Step(-1);
                break;
            case NavigationAction.Right when ActiveControl is SliderBar slider:
                slider.Step(1);
                break;
            case NavigationAction.Up or NavigationAction.Down or NavigationAction.Left or NavigationAction.Right when canMove:
                MoveFocus(action);
                break;
        }
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        Desktop.RoundCorners(this);
        ApplyLayout();
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        FocusFirstControl();
    }

    /// <summary>
    /// Tells Windows the size for a monitor with another scale before it moves the window there. Without it, the window
    /// changes size after the move, can end up mostly on the previous monitor, and jumps between the two scales.
    /// </summary>
    protected override bool OnGetDpiScaledSize(int deviceDpiOld, int deviceDpiNew, ref Size desiredSize)
    {
        desiredSize = SizeAt(ScaleOf(deviceDpiNew));
        return true;
    }

    protected override void OnDpiChanged(DpiChangedEventArgs e)
    {
        base.OnDpiChanged(e);
        ApplyLayout();
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        var action = keyData switch
        {
            Keys.Up => NavigationAction.Up,
            Keys.Down => NavigationAction.Down,
            Keys.Left => NavigationAction.Left,
            Keys.Right => NavigationAction.Right,
            Keys.Enter or Keys.Space => NavigationAction.Select,
            Keys.Escape => NavigationAction.Back,
            _ => NavigationAction.None
        };
        if (action != NavigationAction.None)
        {
            Navigate(action);
            return true;
        }

        if ((keyData & Keys.KeyCode) == Keys.Tab)
            ShowFocus();
        return base.ProcessCmdKey(ref msg, keyData);
    }

    /// <summary>The empty parts of the window work as a title bar, so any of them drags it.</summary>
    protected override void WndProc(ref Message m)
    {
        base.WndProc(ref m);
        if (m.Msg == HitTest.Message && m.Result == HitTest.Client)
            m.Result = HitTest.Caption;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _session.Changed -= ShowState;
        base.Dispose(disposing);
    }

    private static IconButton TitleButton(string name, DrawIcon icon, Action activated, int centerFromRight) => new(name, icon, activated)
    {
        DesignBounds = new(
            new(WindowPage.DesignWidth - centerFromRight - (TitleButtonSize.Width / 2), (TitleBarHeight - TitleButtonSize.Height) / 2), TitleButtonSize)
    };

    private static IEnumerable<FocusableControl> UsableControls(Control parent) => parent.Controls.Cast<Control>()
        .Where(control => control is { Visible: true, Enabled: true })
        .SelectMany(control => control is FocusableControl focusable ? [focusable] : UsableControls(control));

    private static float ScaleOf(int dpi) => dpi / DrawnControl.DesignDpi;

    private static Rectangle ScreenArea(Control control) => control.RectangleToScreen(control.ClientRectangle);

    private WindowPage PlaceUnderTitleBar(WindowPage page)
    {
        page.DesignBounds = page.DesignBounds with { Y = TitleBarHeight };
        page.HeightChanged += ApplyLayout;
        return page;
    }

    private void Show(WindowPage page)
    {
        if (_page == page)
            return;

        _page.Visible = false;
        _page = page;
        _page.Visible = true;
        _settingsButton.Visible = page == _controllerPage;
        ShowState();
        ApplyLayout();
        FocusFirstControl();
    }

    private void GoBack()
    {
        if (_page.GoBack())
            return;

        if (_page == _settingsPage)
            Show(_controllerPage);
        else
            Close();
    }

    private void ShowState() => _page.ShowState();

    private void ApplyLayout()
    {
        float scale = ScaleOf(DeviceDpi);
        _titleBar.ApplyScale(scale);
        _page.ApplyScale(scale);
        ClientSize = SizeAt(scale);
        Invalidate(invalidateChildren: true);
    }

    private Size SizeAt(float scale) =>
        Size.Round(new SizeF(WindowPage.DesignWidth * scale, (TitleBarHeight + _page.DesignBounds.Height) * scale));

    private void ShowFocus()
    {
        ShowsFocus = true;
        ActiveControl?.Invalidate();
    }

    private void FocusFirstControl() => UsableControls(_page).Append(_settingsButton).First().Focus();

    private void MoveFocus(NavigationAction direction)
    {
        var controls = UsableControls(this).ToArray();
        var from = ActiveControl is FocusableControl active ? ScreenArea(active) : ScreenArea(this);
        int next = SpatialNavigation.FindNext(from, Array.ConvertAll(controls, ScreenArea), direction);
        if (next != SpatialNavigation.NotFound)
            controls[next].Focus();
    }
}

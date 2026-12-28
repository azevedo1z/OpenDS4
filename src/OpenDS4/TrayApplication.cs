using OpenDS4.Core.Navigation;
using OpenDS4.Core.Session;
using OpenDS4.Core.Settings;
using OpenDS4.Devices;
using OpenDS4.Platform;
using OpenDS4.UI;
using OpenDS4.UI.Drawing;

namespace OpenDS4;

/// <summary>Connects the parts of the app: the controllers, the session, the tray icon, the window and the messages.</summary>
internal sealed class TrayApplication : ApplicationContext
{
    private static readonly TimeSpan BatteryCheckInterval = TimeSpan.FromMinutes(5);

    private readonly AppSession _session;
    private readonly ControllerWatcher _watcher;
    private readonly InputListener _listener;
    private readonly WindowsStartup _startup = new(Environment.ProcessPath!);
    private readonly WindowsTheme _windowsTheme = new();
    private readonly TrayMenu _menu;
    private readonly TrayIcon _icon;
    private readonly System.Windows.Forms.Timer _batteryTimer = new() { Interval = (int)BatteryCheckInterval.TotalMilliseconds };
    private Palette _palette;
    private MainWindow? _window;
    private WindowPin? _windowPin;
    private NoticePopup? _popup;

    public TrayApplication(SettingsStore store, SynchronizationContext context)
    {
        _session = new(store, TimeProvider.System);
        _menu = new(_session);
        _icon = new(_menu);
        _palette = ChoosePalette();
        _menu.ApplyTheme(_palette);
        _watcher = new(context);
        _listener = new(context);

        _session.Changed += ShowState;
        _session.NoticeRaised += ShowNotice;
        _session.Changed += ApplyTheme;
        _windowsTheme.Changed += ApplyTheme;
        _windowsTheme.Changed += ShowTrayIcon;
        _batteryTimer.Tick += (_, _) => CheckController();
        _icon.Clicked += OpenWindow;
        _menu.Opening += (_, _) => PrepareMenu();
        _menu.WindowRequested += OpenWindow;
        _menu.ColorsRequested += OpenColors;
        _menu.ExitRequested += ExitThread;
        _watcher.Arrived += path => _session.AddAsync(new HidController(path)).Forget();
        _watcher.Removed += path => _session.RemoveAsync(path).Forget();
        _listener.ActionRead += Handle;

        ShowState();
        _watcher.Start();
    }

    public void OpenWindow()
    {
        var window = _window ?? CreateWindow();
        if (window.WindowState == FormWindowState.Minimized)
            window.WindowState = FormWindowState.Normal;
        window.Show();
        window.Activate();
        _session.ReapplyLightAsync().Forget();
        CheckController();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _watcher.Dispose();
            _listener.Dispose();
            _windowsTheme.Dispose();
            _batteryTimer.Dispose();
            _popup?.Dispose();
            _window?.Dispose();
            _icon.Dispose();
            _menu.Dispose();
            _session.Dispose();
        }

        base.Dispose(disposing);
    }

    private MainWindow CreateWindow()
    {
        _window = new(_session, _startup, _palette);
        _windowPin = new(_window);
        _window.FormClosed += (_, _) => ForgetWindow();
        return _window;
    }

    private void ForgetWindow()
    {
        _windowPin?.Dispose();
        _windowPin = null;
        _window = null;
        ListenToButtons();
    }

    private void OpenColors()
    {
        OpenWindow();
        _window?.ShowColors();
    }

    private void ShowState()
    {
        ShowTrayIcon();
        if (_menu.Visible)
            _menu.ShowState();
        _batteryTimer.Enabled = _session.Controller is not null;
        ListenToButtons();
    }

    private void ShowTrayIcon() => _icon.Show(_session.Controller, _windowsTheme.IsTaskbarLight ? Palette.Light : Palette.Dark);

    private void PrepareMenu()
    {
        _menu.ShowState();
        _session.RefreshBatteryAsync().Forget();
    }

    private Palette ChoosePalette() => _session.Settings.Theme switch
    {
        ThemePreference.Light => Palette.Light,
        ThemePreference.Dark => Palette.Dark,
        _ => _windowsTheme.IsAppLight ? Palette.Light : Palette.Dark
    };

    private void ApplyTheme()
    {
        var palette = ChoosePalette();
        if (palette == _palette)
            return;

        _palette = palette;
        _menu.ApplyTheme(palette);
        if (_window is { } window)
            window.Palette = palette;
    }

    private void ShowNotice(Notice notice)
    {
        _popup?.Close();
        _popup = new(notice, _palette);
        _popup.Show();
    }

    private void CheckController()
    {
        ListenToButtons();
        _session.RefreshBatteryAsync().Forget();
    }

    /// <summary>Reads the buttons only while something can react to them.</summary>
    private void ListenToButtons()
    {
        bool isWindowOpen = _window is not null;
        _listener.IsResponsive = isWindowOpen;
        _listener.Listen(isWindowOpen || _session.Settings.HomeButtonOpensApp ? _session.Device : null);
    }

    private void Handle(NavigationAction action)
    {
        if (action == NavigationAction.OpenApp)
            OpenFromController();
        else if (_windowPin is { IsWindowInFront: true })
            _window?.Navigate(action);
    }

    private void OpenFromController()
    {
        if (!_session.Settings.HomeButtonOpensApp || Desktop.HasFullScreenApp)
            return;

        OpenWindow();
        _windowPin?.BringToFront();
    }
}

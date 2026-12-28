namespace OpenDS4.Platform;

/// <summary>
/// Brings a window to the front from a controller button. Windows can refuse that to an app in the background,
/// so the window then stays on top until the user changes to another one.
/// </summary>
internal sealed class WindowPin : IDisposable
{
    private const int CheckMilliseconds = 500;

    private readonly Form _window;
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = CheckMilliseconds };
    private nint _coveredWindow;

    public WindowPin(Form window)
    {
        _window = window;
        _timer.Tick += (_, _) => ReleaseWhenDone();
    }

    /// <summary>True when what the user does is meant for the window.</summary>
    public bool IsWindowInFront => Desktop.WindowInFront == _window.Handle || (IsPinned && Desktop.WindowInFront == _coveredWindow);

    private bool IsPinned => _timer.Enabled;

    public void BringToFront()
    {
        _coveredWindow = Desktop.WindowInFront;
        _window.TopMost = true;
        _window.Activate();
        _timer.Start();
        ReleaseWhenDone();
    }

    public void Dispose() => _timer.Dispose();

    private void ReleaseWhenDone()
    {
        if (Desktop.WindowInFront == _coveredWindow && _coveredWindow != _window.Handle)
            return;

        _timer.Stop();
        _window.TopMost = false;
    }
}

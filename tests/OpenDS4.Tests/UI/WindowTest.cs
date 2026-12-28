using System.Globalization;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.Time.Testing;
using OpenDS4.Core.Controllers;
using OpenDS4.Core.Session;
using OpenDS4.Core.Settings;
using OpenDS4.Platform;
using OpenDS4.Tests.Session;
using OpenDS4.UI;
using OpenDS4.UI.Drawing;

namespace OpenDS4.Tests.UI;

/// <summary>Opens the real window outside the screen, with a fake controller, on the kind of thread that Windows Forms needs.</summary>
internal sealed class WindowTest
{
    /// <summary>The app draws from one thread, so its window tests never run at the same time.</summary>
    public const string Collection = "Windows";

    // Not visible, and still nearest to the primary monitor, so the window opens at one scale and keeps it.
    private static readonly Point AbovePrimaryMonitor = new(100, -30000);

    private WindowTest(AppSession session, FakeController controller, MainWindow window)
    {
        Session = session;
        Controller = controller;
        Window = window;
    }

    public AppSession Session { get; }

    public FakeController Controller { get; }

    public MainWindow Window { get; }

    public string? FocusedControl => Window.ActiveControl?.AccessibleName;

    public static void Run(Action<WindowTest> test) => Run(new FakeController(), test);

    public static void Run(FakeController controller, Action<WindowTest> test)
    {
        Exception? failure = null;
        var thread = new Thread(() => failure = Record.Exception(() => RunOnThisThread(controller, test)));
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        if (failure is not null)
            throw new InvalidOperationException("The window test failed.", failure);
    }

    /// <summary>Finds a visible control by the name that screen readers announce.</summary>
    public Control? Find(string name) => VisibleControls(Window).FirstOrDefault(control => control.AccessibleName == name);

    // Must run before the first window of the process exists.
    [ModuleInitializer]
    internal static void PrepareWindowsForms()
    {
        Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException, threadScope: false);
    }

    private static void RunOnThisThread(FakeController controller, Action<WindowTest> test)
    {
        CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("en");
        string folder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        using var session = Connect(controller, new SettingsStore(Path.Combine(folder, "settings.json")));
        using var window = new MainWindow(session, new WindowsStartup("OpenDS4.exe", $@"Software\OpenDS4.Tests\{Guid.NewGuid()}"), Palette.Dark)
        {
            StartPosition = FormStartPosition.Manual,
            Location = AbovePrimaryMonitor,
            ShowInTaskbar = false
        };
        window.Show();
        Application.DoEvents();
        test(new(session, controller, window));
    }

    private static AppSession Connect(FakeController controller, SettingsStore store)
    {
        var time = new FakeTimeProvider();
        var session = new AppSession(store, time);
        var connecting = session.AddAsync(controller);
        foreach (var delay in AppSession.ConnectionDelays)
            time.Advance(delay);
        connecting.GetAwaiter().GetResult();
        return session;
    }

    private static IEnumerable<Control> VisibleControls(Control parent) =>
        parent.Controls.Cast<Control>().Where(control => control.Visible).SelectMany(control => VisibleControls(control).Prepend(control));
}

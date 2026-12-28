using OpenDS4.Core.Diagnostics;
using OpenDS4.Core.Settings;
using OpenDS4.Platform;

namespace OpenDS4;

internal static class Program
{
    /// <summary>Starts the app without its window, which is what Windows does at sign-in.</summary>
    public const string TrayArgument = "--tray";

    private static readonly string DataFolder =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "OpenDS4");

    [STAThread]
    private static void Main(string[] arguments)
    {
        using var instance = new SingleInstance("OpenDS4");
        if (!instance.IsFirst)
        {
            instance.AskFirstToOpen();
            return;
        }

        ApplicationConfiguration.Initialize();
        using var context = new WindowsFormsSynchronizationContext();
        SynchronizationContext.SetSynchronizationContext(context);
        var store = new SettingsStore(Path.Combine(DataFolder, "settings.json"));
        var log = new ErrorLog(Path.Combine(DataFolder, "errors.log"), TimeProvider.System);
        using var application = new TrayApplication(store, log, context);
        instance.WhenAskedToOpen(context, application.OpenWindow);
        if (!arguments.Contains(TrayArgument))
            application.OpenWindow();
        Application.Run(application);
    }
}

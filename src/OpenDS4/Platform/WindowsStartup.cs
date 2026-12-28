using Microsoft.Win32;

namespace OpenDS4.Platform;

/// <summary>Starts the app with Windows. The registry holds the state, so it stays right when another tool changes it.</summary>
internal sealed class WindowsStartup(string executablePath, string keyPath = WindowsStartup.RunKey)
{
    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string ValueName = "OpenDS4";

    private readonly string _command = $"\"{executablePath}\" {Program.TrayArgument}";

    /// <summary>False when Windows starts another copy of the app. Turning it on replaces that copy.</summary>
    public bool IsEnabled
    {
        get
        {
            using var key = Registry.CurrentUser.OpenSubKey(keyPath);
            return string.Equals(key?.GetValue(ValueName) as string, _command, StringComparison.OrdinalIgnoreCase);
        }

        set
        {
            using var key = Registry.CurrentUser.CreateSubKey(keyPath);
            if (value)
                key.SetValue(ValueName, _command);
            else
                key.DeleteValue(ValueName, throwOnMissingValue: false);
        }
    }
}

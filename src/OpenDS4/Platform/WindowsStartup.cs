using Microsoft.Win32;

namespace OpenDS4.Platform;

/// <summary>Starts the app with Windows. The registry holds the state, so it stays right when another tool changes it.</summary>
internal sealed class WindowsStartup(string executablePath, string keyPath = WindowsStartup.RunKey)
{
    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string ValueName = "OpenDS4";

    public bool IsEnabled
    {
        get
        {
            using var key = Registry.CurrentUser.OpenSubKey(keyPath);
            return key?.GetValue(ValueName) is string;
        }

        set
        {
            using var key = Registry.CurrentUser.CreateSubKey(keyPath);
            if (value)
                key.SetValue(ValueName, $"\"{executablePath}\" {Program.TrayArgument}");
            else
                key.DeleteValue(ValueName, throwOnMissingValue: false);
        }
    }
}

using Microsoft.Win32;

namespace OpenDS4.Platform;

/// <summary>The light and dark choices of Windows. Apps and the taskbar have separate ones.</summary>
internal sealed class WindowsTheme : IDisposable
{
    private const string KeyPath = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";

    public WindowsTheme()
    {
        ReadChoices();
        SystemEvents.UserPreferenceChanged += OnPreferenceChanged;
    }

    public event Action? Changed;

    public bool IsAppLight { get; private set; }

    public bool IsTaskbarLight { get; private set; }

    public void Dispose() => SystemEvents.UserPreferenceChanged -= OnPreferenceChanged;

    private static bool IsLight(string valueName) => Registry.GetValue(KeyPath, valueName, 1) is not 0;

    private void ReadChoices()
    {
        IsAppLight = IsLight("AppsUseLightTheme");
        IsTaskbarLight = IsLight("SystemUsesLightTheme");
    }

    private void OnPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
    {
        if (e.Category != UserPreferenceCategory.General)
            return;

        ReadChoices();
        Changed?.Invoke();
    }
}

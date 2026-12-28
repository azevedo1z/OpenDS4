using System.Runtime.InteropServices;

namespace OpenDS4.Native;

/// <summary>Windows and desktop functions from user32, shell32 and dwmapi.</summary>
internal static partial class Shell
{
    public const int AnyProcess = -1;
    public const int DwmCornerPreference = 33;
    public const int DwmRoundCorners = 2;

    // Results of SHQueryUserNotificationState that mean "something covers the whole screen".
    public const int FullScreenApp = 2;
    public const int FullScreenGame = 3;
    public const int PresentationMode = 4;

    /// <summary>The INPUT structure of 64-bit Windows. With every byte at zero, it is a mouse event that moves nothing.</summary>
    [StructLayout(LayoutKind.Sequential, Size = 40)]
    public readonly struct MouseInput;

    [LibraryImport("user32.dll")]
    public static partial uint SendInput(int count, in MouseInput input, int size);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool AllowSetForegroundWindow(int processId);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool DestroyIcon(nint icon);

    [LibraryImport("shell32.dll", EntryPoint = "SHQueryUserNotificationState")]
    public static partial int QueryUserNotificationState(out int state);

    [LibraryImport("dwmapi.dll", EntryPoint = "DwmSetWindowAttribute")]
    public static partial int SetWindowAttribute(nint window, int attribute, in int value, int size);
}

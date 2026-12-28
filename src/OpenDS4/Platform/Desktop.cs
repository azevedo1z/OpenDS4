using System.Diagnostics;
using OpenDS4.Native;

namespace OpenDS4.Platform;

/// <summary>What the app asks from the Windows desktop.</summary>
internal static class Desktop
{
    public static nint WindowInFront => Shell.GetForegroundWindow();

    public static bool HasFullScreenApp =>
        Shell.QueryUserNotificationState(out int state) == 0
        && state is Shell.FullScreenApp or Shell.FullScreenGame or Shell.PresentationMode;

    public static void OpenInBrowser(string address) => Process.Start(new ProcessStartInfo(address) { UseShellExecute = true })?.Dispose();

    /// <summary>Windows 10 ignores this and keeps square corners.</summary>
    public static void RoundCorners(IWin32Window window) =>
        _ = Shell.SetWindowAttribute(window.Handle, Shell.DwmCornerPreference, Shell.DwmRoundCorners, sizeof(int));

    /// <summary>The icon owns its handle. The one that GDI+ creates has no owner, so it is destroyed here.</summary>
    public static Icon ToIcon(Bitmap image)
    {
        nint handle = image.GetHicon();
        try
        {
            using var borrowed = Icon.FromHandle(handle);
            return (Icon)borrowed.Clone();
        }
        finally
        {
            Shell.DestroyIcon(handle);
        }
    }
}

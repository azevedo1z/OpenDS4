using OpenDS4.Core.Session;
using OpenDS4.Platform;
using OpenDS4.UI.Drawing;

namespace OpenDS4.UI;

/// <summary>The tray icon: the controller with a battery bar under it, dimmed while nothing is connected.</summary>
internal static class TrayIconImage
{
    private const float DesignSize = 16;

    public static Icon Create(ControllerStatus? controller, Palette taskbar)
    {
        var size = SystemInformation.SmallIconSize;
        using var image = new Bitmap(size.Width, size.Height);
        using (var graphics = Graphics.FromImage(image))
        {
            graphics.ScaleTransform(size.Width / DesignSize, size.Height / DesignSize);
            Draw(graphics, controller, taskbar);
        }

        return Desktop.ToIcon(image);
    }

    /// <summary>Draws the icon on a 16 by 16 grid.</summary>
    private static void Draw(Graphics graphics, ControllerStatus? controller, Palette taskbar)
    {
        var track = new RectangleF(1, 12.6f, 14, 2.4f);
        float radius = track.Height / 2;
        graphics.UseHighQuality();
        graphics.DrawSilhouette(new(8, 5.2f), 0.036f, controller is null ? taskbar.Track : taskbar.Text);
        graphics.FillRounded(taskbar.Line, track, radius);
        if (controller?.Battery is { } battery)
        {
            var color = LowBatteryAlarm.IsLow(battery) ? taskbar.Danger : taskbar.Good;
            graphics.FillRounded(color, track with { Width = track.Width * battery.Percent / 100 }, radius);
        }
    }
}

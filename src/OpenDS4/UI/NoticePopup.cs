using OpenDS4.Core.Session;
using OpenDS4.Platform;
using OpenDS4.UI.Controls;
using OpenDS4.UI.Drawing;

namespace OpenDS4.UI;

/// <summary>A short message over other windows, including borderless games. It never takes the focus or a click.</summary>
internal sealed class NoticePopup : Form
{
    private const int AlwaysOnTop = 0x00000008;
    private const int TransparentToMouse = 0x00000020;
    private const int ToolWindow = 0x00000080;
    private const int NeverActive = 0x08000000;
    private const int VisibleMilliseconds = 4000;
    private const int ScreenMargin = 20;
    private static readonly Size DesignSize = new(270, 68);

    private readonly Notice _notice;
    private readonly Palette _palette;
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = VisibleMilliseconds };

    public NoticePopup(Notice notice, Palette palette)
    {
        _notice = notice;
        _palette = palette;
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        AutoScaleMode = AutoScaleMode.None;
        ShowInTaskbar = false;
        DoubleBuffered = true;

        // Windows passes clicks through only for layered windows, and an opacity under 1 makes a layered one.
        Opacity = 0.98;
        _timer.Tick += (_, _) => Close();
    }

    protected override bool ShowWithoutActivation => true;

    protected override CreateParams CreateParams
    {
        get
        {
            // Not with the TopMost property: with it, Windows Forms moves the focus from the window of the app to the message.
            var parameters = base.CreateParams;
            parameters.ExStyle |= AlwaysOnTop | TransparentToMouse | ToolWindow | NeverActive;
            return parameters;
        }
    }

    private float DesignScale => DeviceDpi / DrawnControl.DesignDpi;

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        var screen = Screen.PrimaryScreen!.WorkingArea;
        int margin = (int)(ScreenMargin * DesignScale);
        var size = Size.Round((SizeF)DesignSize * DesignScale);
        Bounds = new(new(screen.Right - margin - size.Width, screen.Bottom - margin - size.Height), size);
        Desktop.RoundCorners(this);
        _timer.Start();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.ScaleTransform(DesignScale, DesignScale);
        Draw(e.Graphics);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _timer.Dispose();
        base.Dispose(disposing);
    }

    private void Draw(Graphics graphics)
    {
        var (title, text) = ControllerText.Message(_notice);
        bool isLow = _notice.Kind == NoticeKind.LowBattery;
        graphics.UseHighQuality();
        graphics.Clear(_palette.Panel);
        graphics.DrawSilhouette(new(38, 30), 0.085f, _palette.Text);
        if (_notice.Battery is { } battery)
            DrawLevel(graphics, battery.Percent, isLow ? _palette.Danger : _palette.Good);
        graphics.DrawText(title, 74, 30, new(14, _palette.Text) { Weight = TextWeight.SemiBold });
        graphics.DrawText(text, 74, 49, new(12.5f, _palette.MutedText));
    }

    private void DrawLevel(Graphics graphics, int percent, Color color)
    {
        var track = new RectangleF(20, 48, 36, 5);
        float radius = track.Height / 2;
        graphics.FillRounded(_palette.Line, track, radius);
        graphics.FillRounded(color, track with { Width = track.Width * percent / 100 }, radius);
    }
}

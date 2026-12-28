using OpenDS4.Core.Controllers;
using OpenDS4.Core.Lighting;
using OpenDS4.Core.Session;
using OpenDS4.Localization;
using OpenDS4.UI.Controls;
using OpenDS4.UI.Drawing;

namespace OpenDS4.UI;

/// <summary>The controller, its battery and three buttons. The color and brightness controls open under the battery.</summary>
internal sealed class ControllerPage : WindowPage
{
    private const int ClosedHeight = 374;
    private const int ColorHeight = 450;
    private const int BrightnessHeight = 422;
    private const int ButtonsFromBottom = 91;
    private const int DrawerTop = 286;
    private const int SwatchSize = 40;
    private const float Middle = DesignWidth / 2f;
    private static readonly Size ButtonSize = new(96, 76);

    private readonly AppSession _session;
    private readonly RoundButton _colorButton;
    private readonly RoundButton _brightnessButton;
    private readonly RoundButton _turnOffButton;
    private readonly SwatchButton[] _swatches;
    private readonly HueSlider _hue;
    private readonly BrightnessSlider _brightness;
    private readonly HintTip _hint = new();
    private Drawer _openDrawer = Drawer.None;

    public ControllerPage(AppSession session)
        : base(ClosedHeight)
    {
        _session = session;
        _colorButton = new(Strings.Color, DrawChosenColor, () => Toggle(Drawer.Color));
        _brightnessButton = new(Strings.Brightness, Shapes.DrawSun, () => Toggle(Drawer.Brightness));
        _turnOffButton = new(Strings.TurnOff, Shapes.DrawPower, () => session.TurnOffAsync().Forget());
        _swatches = [.. LightPreset.All.Select(CreateSwatch)];
        _hue = new(Strings.Hue, hue => session.SetColorAsync(LightColor.FromHue(hue)).Forget())
        {
            DesignBounds = new(50, DrawerTop + 44, DesignWidth - 100, 26)
        };
        _brightness = new(Strings.Brightness, value => session.SetBrightnessAsync((int)Math.Round(value * 100)).Forget())
        {
            DesignBounds = new(62, DrawerTop + 7, 360, 26)
        };
        Controls.AddRange([.. _swatches, _hue, _brightness, _colorButton, _brightnessButton, _turnOffButton]);
        _turnOffButton.Refused += () => _hint.ShowNow(_turnOffButton);
        ArrangeDrawer();
    }

    private enum Drawer
    {
        None,
        Color,
        Brightness
    }

    public override void ShowState()
    {
        var settings = _session.Settings;
        foreach (var (swatch, preset) in _swatches.Zip(LightPreset.All))
            swatch.IsChecked = settings.IsLightOn && settings.Color == preset.Color;
        _brightness.Value = settings.IsLightOn ? settings.Brightness / 100.0 : 0;

        // Both ends of the hue bar are red, so the thumb moves only when the color came from somewhere else.
        if (LightColor.FromHue(_hue.Value) != settings.Color)
            _hue.Value = settings.Color.Hue;

        bool isConnected = _session.Controller is not null;
        _colorButton.Enabled = isConnected;
        _brightnessButton.Enabled = isConnected;
        _turnOffButton.Enabled = isConnected;
        ShowWhyItCannotTurnOff(_session.Controller is { CanTurnOff: false } ? Strings.CableKeepsControllerOn : null);
        if (!isConnected)
            Open(Drawer.None);
        Invalidate(invalidateChildren: true);
    }

    public override bool GoBack()
    {
        if (_openDrawer == Drawer.None)
            return false;

        (_openDrawer == Drawer.Color ? _colorButton : _brightnessButton).Focus();
        Open(Drawer.None);
        return true;
    }

    public void OpenColors()
    {
        if (_colorButton.Enabled)
            Open(Drawer.Color);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _hint.Dispose();
        base.Dispose(disposing);
    }

    protected override void Draw(Graphics graphics)
    {
        graphics.DrawController(new(Middle, 106), 0.8f, Palette, ShownLight());
        DrawHeadline(graphics);
        graphics.DrawText(
            ControllerText.Detail(_session.Controller), Middle, 270, new(12.5f, Palette.MutedText) { Align = TextAlign.Center });
    }

    private void ShowWhyItCannotTurnOff(string? reason)
    {
        if (_turnOffButton.BlockedReason == reason)
            return;

        _turnOffButton.BlockedReason = reason;
        _hint.SetToolTip(_turnOffButton, reason);
    }

    private SwatchButton CreateSwatch(LightPreset preset, int index)
    {
        int left = (DesignWidth - (SwatchSize * LightPreset.All.Count)) / 2;
        return new(ControllerText.NameOf(preset.Name), preset.Color.ToDrawingColor(), () => _session.SetColorAsync(preset.Color).Forget())
        {
            DesignBounds = new(left + (index * SwatchSize), DrawerTop, SwatchSize, SwatchSize)
        };
    }

    // The drawing ignores the brightness, because a dim light would look like a broken drawing.
    private Color? ShownLight()
    {
        if (_session.Controller is not { } controller)
            return null;
        if (controller.Battery is { } battery && LowBatteryAlarm.IsLow(battery))
            return LightColor.WarningRed.ToDrawingColor();

        return _session.Settings.VisibleColor() == LightColor.Black ? null : _session.Settings.Color.ToDrawingColor();
    }

    /// <summary>Draws the battery icon and the percentage side by side, centered together.</summary>
    private void DrawHeadline(Graphics graphics)
    {
        const float Baseline = 248;
        const float IconTop = Baseline - 16;
        const float TextStart = 44;
        const float BoltStart = 6;
        const float BoltWidth = 10;

        var battery = _session.Controller?.Battery;
        bool isLow = battery is { } reading && LowBatteryAlarm.IsLow(reading);
        bool isCharging = battery is { Charge: ChargeState.Charging };
        string text = ControllerText.Headline(_session.Controller);
        var style = new TextStyle(battery is null ? 18 : 24, isLow ? Palette.Danger : Palette.Text) { Weight = TextWeight.SemiBold };
        float width = TextStart + graphics.MeasureText(text, style);
        float left = Middle - ((width + (isCharging ? BoltStart + BoltWidth : 0)) / 2);

        graphics.DrawBattery(
            new(left, IconTop, 30, 15), battery?.Percent ?? 0, isLow ? Palette.Danger : Palette.Good, battery is null ? Palette.Track : Palette.MutedText);
        graphics.DrawText(text, left + TextStart, Baseline, style);
        if (isCharging)
            graphics.DrawBolt(new(left + width + BoltStart, IconTop), Palette.Good);
    }

    private void DrawChosenColor(Graphics graphics, PointF center, Color ink)
    {
        const float Radius = 9;
        var color = _session.Settings.Color.ToDrawingColor();
        graphics.FillCircle(_colorButton.Enabled ? color : Palette.Fade(color), center, Radius);
        if (!_session.Settings.IsLightOn)
            graphics.DrawLines(ink, 2, new(center.X - Radius, center.Y + Radius), new(center.X + Radius, center.Y - Radius));
    }

    private void Toggle(Drawer drawer) => Open(_openDrawer == drawer ? Drawer.None : drawer);

    private void Open(Drawer drawer)
    {
        if (_openDrawer == drawer)
            return;

        _openDrawer = drawer;
        ArrangeDrawer();
    }

    private void ArrangeDrawer()
    {
        foreach (var swatch in _swatches)
            swatch.Visible = _openDrawer == Drawer.Color;
        _hue.Visible = _openDrawer == Drawer.Color;
        _brightness.Visible = _openDrawer == Drawer.Brightness;
        _colorButton.IsChecked = _openDrawer == Drawer.Color;
        _brightnessButton.IsChecked = _openDrawer == Drawer.Brightness;

        int height = _openDrawer switch
        {
            Drawer.Color => ColorHeight,
            Drawer.Brightness => BrightnessHeight,
            _ => ClosedHeight
        };
        ArrangeButtons(height - ButtonsFromBottom);
        ChangeHeight(height);
    }

    private void ArrangeButtons(int top)
    {
        RoundButton[] buttons = [_colorButton, _brightnessButton, _turnOffButton];
        int left = (DesignWidth - (ButtonSize.Width * buttons.Length)) / 2;
        for (int i = 0; i < buttons.Length; i++)
            buttons[i].DesignBounds = new(new(left + (i * ButtonSize.Width), top), ButtonSize);
    }
}

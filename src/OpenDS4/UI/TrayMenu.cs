using OpenDS4.Core.Lighting;
using OpenDS4.Core.Session;
using OpenDS4.Localization;
using OpenDS4.UI.Drawing;

namespace OpenDS4.UI;

/// <summary>The right-click menu: the battery, quick light choices, turn off and exit.</summary>
internal sealed class TrayMenu : DrawnMenu
{
    private static readonly Size ItemSize = new(250, 36);
    private static readonly Size ColorItemSize = new(190, 32);
    private static readonly Size BrightnessItemSize = new(120, 32);
    private static readonly int[] BrightnessSteps = [100, 75, 50, 25, 10];

    private readonly AppSession _session;
    private readonly DrawnMenu _colors = new();
    private readonly DrawnMenu _brightnessSteps = new();
    private readonly TrayMenuItem _controller;
    private readonly TrayMenuItem _color;
    private readonly TrayMenuItem _lightOff;
    private readonly TrayMenuItem _brightness;
    private readonly TrayMenuItem _turnOff;

    public TrayMenu(AppSession session)
    {
        _session = session;
        _controller = new(ControllerText.ControllerName, ItemSize, DrawController, () => WindowRequested?.Invoke())
        {
            IsTitle = true,
            DetailIcon = DrawBattery
        };
        _color = new(Strings.LightColor, ItemSize, DrawChosenColor) { DropDown = _colors };
        _brightness = new(Strings.Brightness, ItemSize, Shapes.DrawSun) { DropDown = _brightnessSteps };
        _turnOff = new(Strings.TurnOffController, ItemSize, Shapes.DrawPower, () => session.TurnOffAsync().Forget());
        _lightOff = new(Strings.LightOff, ColorItemSize, Shapes.DrawEmptySwatch, () => session.SwitchLightOffAsync().Forget());

        var customColor = new TrayMenuItem(Strings.CustomColor, ColorItemSize, Shapes.DrawPlus, () => ColorsRequested?.Invoke());
        var exit = new TrayMenuItem(Strings.Exit, ItemSize, Shapes.DrawCross, () => ExitRequested?.Invoke());
        _colors.Items.AddRange([.. LightPreset.All.Select(CreatePresetItem), new TrayMenuSeparator(), _lightOff, customColor]);
        _brightnessSteps.Items.AddRange([.. BrightnessSteps.Select(CreateBrightnessItem)]);
        Items.AddRange([_controller, new TrayMenuSeparator(), _color, _brightness, _turnOff, new TrayMenuSeparator(), exit]);
    }

    public event Action? WindowRequested;

    public event Action? ColorsRequested;

    public event Action? ExitRequested;

    public void ApplyTheme(Palette palette)
    {
        var renderer = new MenuRenderer(palette);
        foreach (var menu in new[] { this, _colors, _brightnessSteps })
            menu.Renderer = renderer;
    }

    public void ShowState()
    {
        var settings = _session.Settings;
        var controller = _session.Controller;
        _controller.Detail = controller is null ? Strings.NoController : ControllerText.Headline(controller);
        _brightness.Detail = $"{(settings.IsLightOn ? settings.Brightness : 0)}%";
        _color.Enabled = controller is not null;
        _brightness.Enabled = controller is not null;
        _turnOff.Enabled = controller is { CanTurnOff: true };
        _turnOff.Detail = controller is { CanTurnOff: false } ? Strings.OnCable : "";

        foreach (var item in _colors.Items.OfType<TrayMenuItem>())
            item.Checked = settings.IsLightOn && item.Tag is LightColor color && color == settings.Color;
        _lightOff.Checked = !settings.IsLightOn;
        foreach (var item in _brightnessSteps.Items.OfType<TrayMenuItem>())
            item.Checked = settings.IsLightOn && item.Tag is int percent && percent == settings.Brightness;
        Invalidate();
    }

    private static void DrawController(Graphics graphics, PointF center, Color ink) => graphics.DrawSilhouette(center with { Y = center.Y - 1 }, 0.05f, ink);

    private TrayMenuItem CreatePresetItem(LightPreset preset)
    {
        var swatch = preset.Color.ToDrawingColor();
        return new(
            ControllerText.NameOf(preset.Name),
            ColorItemSize,
            (graphics, center, _) => graphics.DrawSwatch(center, swatch),
            () => _session.SetColorAsync(preset.Color).Forget())
        {
            Tag = preset.Color
        };
    }

    private TrayMenuItem CreateBrightnessItem(int percent) =>
        new($"{percent}%", BrightnessItemSize, icon: null, () => _session.SetBrightnessAsync(percent).Forget()) { Tag = percent };

    private void DrawChosenColor(Graphics graphics, PointF center, Color ink)
    {
        if (_session.Settings.IsLightOn)
            graphics.DrawSwatch(center, _session.Settings.Color.ToDrawingColor());
        else
            graphics.DrawEmptySwatch(center, ink);
    }

    private void DrawBattery(Graphics graphics, PointF center, Color ink)
    {
        if (_session.Controller?.Battery is not { } battery || Renderer is not MenuRenderer { Palette: var palette })
            return;

        var area = new RectangleF(center.X - 13, center.Y - 6.5f, 26, 13);
        graphics.DrawBattery(area, battery.Percent, LowBatteryAlarm.IsLow(battery) ? palette.Danger : palette.Good, ink);
    }
}

using OpenDS4.Core.Lighting;
using OpenDS4.Core.Session;
using OpenDS4.Localization;
using OpenDS4.Platform;
using OpenDS4.UI.Drawing;

namespace OpenDS4.UI;

/// <summary>The right-click menu: the battery, quick light choices, turn off and exit.</summary>
internal sealed class TrayMenu : ContextMenuStrip
{
    private const int SwatchSize = 16;

    // Keeps white visible on a light menu.
    private static readonly Color SwatchEdge = Color.FromArgb(96, Color.Gray);
    private static readonly Padding ItemPadding = new(0, 4, 0, 4);
    private static readonly int[] BrightnessSteps = [100, 75, 50, 25, 10];

    private readonly AppSession _session;
    private readonly ToolStripMenuItem _controller = new(ControllerText.ControllerName);
    private readonly ToolStripMenuItem _color = new(Strings.LightColor);
    private readonly ToolStripMenuItem _lightOff = new(Strings.LightOff);
    private readonly ToolStripMenuItem _brightness = new();
    private readonly ToolStripMenuItem _turnOff = new(Strings.TurnOffController);

    public TrayMenu(AppSession session)
    {
        _session = session;
        Font = new("Segoe UI", 9.75f);
        _controller.Font = new(Font, FontStyle.Bold);
        _controller.Click += (_, _) => WindowRequested?.Invoke();
        _lightOff.Click += (_, _) => session.SwitchLightOffAsync().Forget();
        _turnOff.Click += (_, _) => session.TurnOffAsync().Forget();

        var customColor = new ToolStripMenuItem(Strings.CustomColor, null, (_, _) => ColorsRequested?.Invoke());
        var exit = new ToolStripMenuItem(Strings.Exit, null, (_, _) => ExitRequested?.Invoke());
        _color.DropDownItems.AddRange([.. LightPreset.All.Select(CreatePresetItem), _lightOff, customColor]);
        _brightness.DropDownItems.AddRange([.. BrightnessSteps.Select(CreateBrightnessItem)]);
        Items.AddRange([_controller, new ToolStripSeparator(), _color, _brightness, _turnOff, new ToolStripSeparator(), exit]);
        foreach (var menu in new[] { this, _color.DropDown, _brightness.DropDown })
            Prepare(menu);
    }

    public event Action? WindowRequested;

    public event Action? ColorsRequested;

    public event Action? ExitRequested;

    public void ApplyTheme(Palette palette) => Renderer = new MenuRenderer(palette);

    public void ShowState()
    {
        var settings = _session.Settings;
        var controller = _session.Controller;
        _controller.ShortcutKeyDisplayString = ControllerText.Headline(controller);
        _brightness.Text = ControllerText.Format(Strings.BrightnessPercent, settings.IsLightOn ? settings.Brightness : 0);
        _color.Enabled = controller is not null;
        _brightness.Enabled = controller is not null;
        _turnOff.Enabled = controller is { CanTurnOff: true };

        foreach (var item in _color.DropDownItems.OfType<ToolStripMenuItem>())
            item.Checked = settings.IsLightOn && item.Tag is LightColor color && color == settings.Color;
        _lightOff.Checked = !settings.IsLightOn;
        foreach (var item in _brightness.DropDownItems.OfType<ToolStripMenuItem>())
            item.Checked = settings.IsLightOn && item.Tag is int percent && percent == settings.Brightness;
    }

    private static void Prepare(ToolStripDropDown menu)
    {
        menu.HandleCreated += (_, _) => Desktop.RoundCorners(menu);
        foreach (var item in menu.Items.OfType<ToolStripMenuItem>())
            item.Padding = ItemPadding;
    }

    private static Bitmap CreateSwatch(LightColor color)
    {
        var image = new Bitmap(SwatchSize, SwatchSize);
        using var graphics = Graphics.FromImage(image);
        graphics.UseHighQuality();
        var area = new RectangleF(1, 1, SwatchSize - 2, SwatchSize - 2);
        graphics.FillRounded(color.ToDrawingColor(), area, 4);
        graphics.DrawRounded(SwatchEdge, area, 4);
        return image;
    }

    private ToolStripMenuItem CreatePresetItem(LightPreset preset) => new(
        ControllerText.NameOf(preset.Name), CreateSwatch(preset.Color), (_, _) => _session.SetColorAsync(preset.Color).Forget())
    {
        Tag = preset.Color
    };

    private ToolStripMenuItem CreateBrightnessItem(int percent) => new($"{percent}%", null, (_, _) => _session.SetBrightnessAsync(percent).Forget())
    {
        Tag = percent
    };
}

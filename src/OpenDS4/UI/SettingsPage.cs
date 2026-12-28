using OpenDS4.Core.Session;
using OpenDS4.Core.Settings;
using OpenDS4.Localization;
using OpenDS4.Platform;
using OpenDS4.UI.Controls;
using OpenDS4.UI.Drawing;

namespace OpenDS4.UI;

internal sealed class SettingsPage : WindowPage
{
    private const string RepositoryUrl = "https://github.com/azevedo1z/OpenDS4";
    private const int PageHeight = 434;
    private const int RowMargin = 16;
    private const int AppCardTop = 82;
    private const int ControllerCardTop = 212;
    private const int LinkTop = 370;
    private static readonly Size RowSize = new(DesignWidth - (RowMargin * 2), 46);
    private static readonly ThemePreference[] Themes = Enum.GetValues<ThemePreference>();
    private static readonly string Version = typeof(SettingsPage).Assembly.GetName().Version!.ToString(fieldCount: 3);

    private readonly AppSession _session;
    private readonly WindowsStartup _startup;
    private readonly ChoiceRow _theme;
    private readonly ToggleRow _startWithWindows;
    private readonly ToggleRow _lowBattery;
    private readonly ToggleRow _connections;
    private readonly ToggleRow _homeButton;

    public SettingsPage(AppSession session, WindowsStartup startup, Action goBack)
        : base(PageHeight)
    {
        _session = session;
        _startup = startup;
        _theme = new(Strings.Theme, CardPosition.First, RowArea(AppCardTop, 0), [.. Themes.Select(NameOf)], index => ChooseTheme(Themes[index]));
        _startWithWindows = new(Strings.StartWithWindows, CardPosition.Last, ToggleStartup) { DesignBounds = RowArea(AppCardTop, 1) };
        _lowBattery = new(Strings.LowBatteryWarning, CardPosition.First, ToggleLowBattery) { DesignBounds = RowArea(ControllerCardTop, 0) };
        _connections = new(Strings.ConnectionMessages, CardPosition.Middle, ToggleConnections) { DesignBounds = RowArea(ControllerCardTop, 1) };
        _homeButton = new(Strings.HomeButtonOpensApp, CardPosition.Last, ToggleHomeButton) { DesignBounds = RowArea(ControllerCardTop, 2) };
        var back = new IconButton(Strings.Back, Shapes.DrawBackArrow, goBack) { HasFrame = true, DesignBounds = new(RowMargin, 8, 34, 34) };
        var link = new LinkButton(Strings.ViewOnGitHub, () => Desktop.OpenInBrowser(RepositoryUrl))
        {
            DesignBounds = new(RowMargin, LinkTop, RowSize.Width, 36)
        };
        Controls.AddRange([back, _theme, _startWithWindows, _lowBattery, _connections, _homeButton, link]);
    }

    public override void ShowState()
    {
        var settings = _session.Settings;
        _theme.Choose(Array.IndexOf(Themes, settings.Theme));
        _startWithWindows.IsChecked = _startup.IsEnabled;
        _lowBattery.IsChecked = settings.WarnsLowBattery;
        _connections.IsChecked = settings.AnnouncesConnections;
        _homeButton.IsChecked = settings.HomeButtonOpensApp;
    }

    protected override void Draw(Graphics graphics)
    {
        var groupTitle = new TextStyle(12.5f, Palette.MutedText) { Weight = TextWeight.SemiBold };
        graphics.DrawText(Strings.Settings, 62, 31, new(17, Palette.Text) { Weight = TextWeight.SemiBold });
        graphics.DrawText(Strings.App, 18, AppCardTop - 10, groupTitle);
        graphics.DrawText(Strings.Controller, 18, ControllerCardTop - 10, groupTitle);
        graphics.DrawText($"OpenDS4 {Version}", 32, LinkTop + 50, new(11.5f, Palette.MutedText));
    }

    private static string NameOf(ThemePreference theme) => theme switch
    {
        ThemePreference.Light => Strings.ThemeLight,
        ThemePreference.Dark => Strings.ThemeDark,
        _ => Strings.ThemeSystem
    };

    private static Rectangle RowArea(int cardTop, int index) => new(new(RowMargin, cardTop + (index * RowSize.Height)), RowSize);

    private void ChooseTheme(ThemePreference theme) => _session.ChangeSettings(settings => settings with { Theme = theme });

    private void ToggleLowBattery() => _session.ChangeSettings(settings => settings with { WarnsLowBattery = !settings.WarnsLowBattery });

    private void ToggleConnections() =>
        _session.ChangeSettings(settings => settings with { AnnouncesConnections = !settings.AnnouncesConnections });

    private void ToggleHomeButton() => _session.ChangeSettings(settings => settings with { HomeButtonOpensApp = !settings.HomeButtonOpensApp });

    private void ToggleStartup()
    {
        _startup.IsEnabled = !_startup.IsEnabled;
        ShowState();
    }
}

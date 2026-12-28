using OpenDS4.Core.Controllers;
using OpenDS4.Core.Navigation;
using OpenDS4.Core.Settings;
using OpenDS4.Tests.Session;
using OpenDS4.UI.Controls;

namespace OpenDS4.Tests.UI;

/// <summary>What the keyboard and the controller can do in the window.</summary>
[Collection(WindowTest.Collection)]
public class MainWindowTests
{
    [Fact]
    public void Shows_the_focus_first_and_moves_it_next() => WindowTest.Run(test =>
    {
        test.Window.Navigate(NavigationAction.Right);
        Assert.Equal("Color", test.FocusedControl);

        test.Window.Navigate(NavigationAction.Right);
        Assert.Equal("Brightness", test.FocusedControl);
    });

    [Fact]
    public void Opens_the_colors_and_picks_one() => WindowTest.Run(test =>
    {
        Navigate(test, NavigationAction.Select, NavigationAction.Up, NavigationAction.Up, NavigationAction.Left, NavigationAction.Select);

        Assert.Equal(test.FocusedControl, Assert.Single(CheckedSwatches(test)).AccessibleName);
        Assert.NotEqual("Cyan", test.FocusedControl);
        Assert.Equal(test.Session.Settings.Color, test.Controller.SentLights[^1].Color);
    });

    [Fact]
    public void Walks_through_every_preset_in_both_directions() => WindowTest.Run(test =>
    {
        string[] presets = ["Cyan", "Blue", "Purple", "Pink", "Red", "Orange", "Green", "White"];
        Navigate(test, NavigationAction.Select, NavigationAction.Up, NavigationAction.Up);
        while (test.FocusedControl != presets[0])
            test.Window.Navigate(NavigationAction.Left);

        Assert.Equal(presets[1..], presets[1..].Select(_ => FocusAfter(test, NavigationAction.Right)));
        Assert.Equal(presets[..^1].Reverse(), presets[..^1].Select(_ => FocusAfter(test, NavigationAction.Left)));
    });

    [Fact]
    public void Changes_the_brightness_in_steps() => WindowTest.Run(test =>
    {
        Navigate(test, NavigationAction.Right, NavigationAction.Right, NavigationAction.Select, NavigationAction.Up);
        Assert.IsType<BrightnessSlider>(test.Window.ActiveControl);

        Navigate(test, NavigationAction.Left, NavigationAction.Left);

        Assert.Equal(90, test.Session.Settings.Brightness);
    });

    [Fact]
    public void Goes_back_one_level_at_a_time() => WindowTest.Run(test =>
    {
        Navigate(test, NavigationAction.Select);
        Assert.NotNull(test.Find("Hue"));

        Navigate(test, NavigationAction.Back);
        Assert.Null(test.Find("Hue"));
        Assert.False(test.Window.IsDisposed);

        Navigate(test, NavigationAction.Back);
        Assert.True(test.Window.IsDisposed);
    });

    [Fact]
    public void Reaches_the_settings_and_returns() => WindowTest.Run(test =>
    {
        Navigate(test, NavigationAction.Right, NavigationAction.Right, NavigationAction.Up, NavigationAction.Select);
        Assert.Equal("Back", test.FocusedControl);

        Navigate(test, NavigationAction.Back);
        Assert.Equal("Color", test.FocusedControl);
    });

    [Theory]
    [InlineData("System", ThemePreference.System)]
    [InlineData("Light", ThemePreference.Light)]
    [InlineData("Dark", ThemePreference.Dark)]
    public void Chooses_the_theme_that_the_button_names(string name, ThemePreference expected) => WindowTest.Run(test =>
    {
        ((DrawnButton)test.Find("Settings")!).Activate();

        ((DrawnButton)test.Find(name)!).Activate();

        Assert.Equal(expected, test.Session.Settings.Theme);
        Assert.True(((SegmentButton)test.Find(name)!).IsChecked);
    });

    [Fact]
    public void Changes_every_setting_without_the_mouse() => WindowTest.Run(test =>
    {
        ((DrawnButton)test.Find("Settings")!).Activate();

        Navigate(test, NavigationAction.Down, NavigationAction.Down, NavigationAction.Right, NavigationAction.Select);
        foreach (string name in new[] { "Low battery warning", "Connection messages", "PS button opens OpenDS4" })
        {
            while (test.FocusedControl != name)
                test.Window.Navigate(NavigationAction.Down);
            test.Window.Navigate(NavigationAction.Select);
        }

        var expected = new AppSettings { WarnsLowBattery = false, AnnouncesConnections = false, HomeButtonOpensApp = false };
        Assert.NotEqual(ThemePreference.System, test.Session.Settings.Theme);
        Assert.Equal(expected, test.Session.Settings with { Theme = ThemePreference.System });
    });

    [Fact]
    public void Explains_why_a_controller_on_the_cable_cannot_turn_off() => WindowTest.Run(
        new FakeController(connection: ConnectionType.Usb) { Battery = new(55, ChargeState.Charging) },
        test =>
        {
            var turnOff = (DrawnButton)test.Find("Turn off")!;
            bool wasRefused = false;
            turnOff.Refused += () => wasRefused = true;

            turnOff.Activate();

            Assert.True(wasRefused);
            Assert.False(test.Controller.WasTurnedOff);
            Assert.Equal("The USB cable keeps the controller on. Unplug it first.", turnOff.BlockedReason);
        });

    [Fact]
    public void Disables_the_controls_when_the_controller_leaves() => WindowTest.Run(test =>
    {
        Navigate(test, NavigationAction.Select);

        test.Session.RemoveAsync(test.Controller.Id).GetAwaiter().GetResult();

        Assert.Null(test.Find("Hue"));
        Assert.All(new[] { "Color", "Brightness", "Turn off" }, name => Assert.False(test.Find(name)!.Enabled));
    });

    private static void Navigate(WindowTest test, params NavigationAction[] actions) => Array.ForEach(actions, test.Window.Navigate);

    private static string? FocusAfter(WindowTest test, NavigationAction action)
    {
        test.Window.Navigate(action);
        return test.FocusedControl;
    }

    private static IEnumerable<SwatchButton> CheckedSwatches(WindowTest test) =>
        test.Find("Cyan")!.Parent!.Controls.OfType<SwatchButton>().Where(swatch => swatch.IsChecked);
}

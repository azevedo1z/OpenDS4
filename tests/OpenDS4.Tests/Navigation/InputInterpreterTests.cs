using OpenDS4.Core.Controllers;
using OpenDS4.Core.Navigation;

namespace OpenDS4.Tests.Navigation;

public class InputInterpreterTests
{
    private readonly InputInterpreter _interpreter = new();

    public InputInterpreterTests() => Read(ControllerButtons.None, atMilliseconds: 0);

    [Theory]
    [InlineData(ControllerButtons.Up, NavigationAction.Up)]
    [InlineData(ControllerButtons.Left, NavigationAction.Left)]
    [InlineData(ControllerButtons.Cross, NavigationAction.Select)]
    [InlineData(ControllerButtons.Circle, NavigationAction.Back)]
    public void Acts_once_per_press(ControllerButtons button, NavigationAction expected)
    {
        Assert.Equal(expected, Read(button, atMilliseconds: 10));
        Assert.Equal(NavigationAction.None, Read(button, atMilliseconds: 20));
    }

    [Fact]
    public void Repeats_a_held_direction()
    {
        Read(ControllerButtons.Right, atMilliseconds: 10);

        Assert.Equal(NavigationAction.None, Read(ControllerButtons.Right, atMilliseconds: 400));
        Assert.Equal(NavigationAction.Right, Read(ControllerButtons.Right, atMilliseconds: 410));
        Assert.Equal(NavigationAction.None, Read(ControllerButtons.Right, atMilliseconds: 490));
        Assert.Equal(NavigationAction.Right, Read(ControllerButtons.Right, atMilliseconds: 500));
    }

    [Fact]
    public void Opens_the_app_when_a_short_home_press_ends()
    {
        Assert.Equal(NavigationAction.None, Read(ControllerButtons.Home, atMilliseconds: 10));
        Assert.Equal(NavigationAction.OpenApp, Read(ControllerButtons.None, atMilliseconds: 200));
    }

    [Fact]
    public void Ignores_a_long_home_press()
    {
        Read(ControllerButtons.Home, atMilliseconds: 10);

        Assert.Equal(NavigationAction.None, Read(ControllerButtons.None, atMilliseconds: 1500));
    }

    [Fact]
    public void Ignores_the_home_press_that_turned_the_controller_on()
    {
        var interpreter = new InputInterpreter();

        Assert.Equal(NavigationAction.None, interpreter.Read(ControllerButtons.Home, TimeSpan.Zero));
        Assert.Equal(NavigationAction.None, interpreter.Read(ControllerButtons.None, TimeSpan.FromMilliseconds(100)));
    }

    private NavigationAction Read(ControllerButtons buttons, int atMilliseconds) =>
        _interpreter.Read(buttons, TimeSpan.FromMilliseconds(atMilliseconds));
}

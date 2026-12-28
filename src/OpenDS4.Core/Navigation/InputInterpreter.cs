using OpenDS4.Core.Controllers;

namespace OpenDS4.Core.Navigation;

/// <summary>Turns the stream of controller reports into actions: one per press, repeated while a direction is held.</summary>
public sealed class InputInterpreter
{
    private static readonly TimeSpan RepeatDelay = TimeSpan.FromMilliseconds(400);
    private static readonly TimeSpan RepeatInterval = TimeSpan.FromMilliseconds(90);

    // Holding the PS button longer is how the controller itself turns off.
    private static readonly TimeSpan LongestHomePress = TimeSpan.FromSeconds(1);

    private static readonly (ControllerButtons Button, NavigationAction Action)[] Directions =
    [
        (ControllerButtons.Up, NavigationAction.Up),
        (ControllerButtons.Down, NavigationAction.Down),
        (ControllerButtons.Left, NavigationAction.Left),
        (ControllerButtons.Right, NavigationAction.Right)
    ];

    // Starts as if everything were held, so a press that began earlier, such as the one that turned
    // the controller on, does nothing until it is released.
    private ControllerButtons _previous = (ControllerButtons)~0;
    private TimeSpan _homePressedAt = TimeSpan.MinValue;
    private TimeSpan _nextRepeat = TimeSpan.MaxValue;

    public NavigationAction Read(ControllerButtons buttons, TimeSpan now)
    {
        var pressed = buttons & ~_previous;
        var released = _previous & ~buttons;
        _previous = buttons;

        if (pressed.HasFlag(ControllerButtons.Home))
            _homePressedAt = now;
        if (released.HasFlag(ControllerButtons.Home) && WasShortHomePress(now))
            return NavigationAction.OpenApp;
        if (pressed.HasFlag(ControllerButtons.Cross))
            return NavigationAction.Select;
        if (pressed.HasFlag(ControllerButtons.Circle))
            return NavigationAction.Back;
        return ReadDirection(buttons, pressed, now);
    }

    private bool WasShortHomePress(TimeSpan now)
    {
        var pressedAt = _homePressedAt;
        _homePressedAt = TimeSpan.MinValue;
        return pressedAt != TimeSpan.MinValue && now - pressedAt <= LongestHomePress;
    }

    private NavigationAction ReadDirection(ControllerButtons buttons, ControllerButtons pressed, TimeSpan now)
    {
        foreach (var (button, action) in Directions)
        {
            if (!buttons.HasFlag(button))
                continue;

            if (pressed.HasFlag(button))
            {
                _nextRepeat = now + RepeatDelay;
                return action;
            }

            if (now < _nextRepeat)
                return NavigationAction.None;

            _nextRepeat = now + RepeatInterval;
            return action;
        }

        _nextRepeat = TimeSpan.MaxValue;
        return NavigationAction.None;
    }
}

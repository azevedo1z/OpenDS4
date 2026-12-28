namespace OpenDS4.Core.Controllers;

[Flags]
public enum ControllerButtons
{
    None = 0,
    Up = 1,
    Down = 2,
    Left = 4,
    Right = 8,
    Cross = 16,
    Circle = 32,
    Home = 64
}

/// <summary>The parts of an input report that OpenDS4 uses. The layout and its sources are in docs/protocol.md.</summary>
public readonly record struct ControllerInput(ControllerButtons Buttons, BatteryStatus Battery)
{
    public const byte UsbReportId = 0x01;
    public const byte BluetoothReportId = 0x11;

    private const int UsbStateOffset = 1;
    private const int BluetoothStateOffset = 3;
    private const int LeftStickX = 0;
    private const int LeftStickY = 1;
    private const int DpadAndFaceButtons = 4;
    private const int HomeButton = 6;
    private const int BatteryByte = 29;
    private const int StateLength = BatteryByte + 1;

    private const int DpadMask = 0x0F;
    private const int CrossMask = 0x20;
    private const int CircleMask = 0x40;
    private const int HomeMask = 0x01;

    // The stick rests near 128. Past these values it counts as a direction.
    private const byte StickLow = 64;
    private const byte StickHigh = 192;

    // The D-pad is one number that turns clockwise from up. 8 means released.
    private static readonly ControllerButtons[] DpadDirections =
    [
        ControllerButtons.Up,
        ControllerButtons.Up | ControllerButtons.Right,
        ControllerButtons.Right,
        ControllerButtons.Down | ControllerButtons.Right,
        ControllerButtons.Down,
        ControllerButtons.Down | ControllerButtons.Left,
        ControllerButtons.Left,
        ControllerButtons.Up | ControllerButtons.Left
    ];

    /// <summary>
    /// Fails for the short Bluetooth report that a controller sends before its first command: it has no battery level.
    /// </summary>
    public static bool TryParse(ReadOnlySpan<byte> report, ConnectionType connection, out ControllerInput input)
    {
        input = default;
        var (id, offset) = connection == ConnectionType.Bluetooth
            ? (BluetoothReportId, BluetoothStateOffset)
            : (UsbReportId, UsbStateOffset);
        if (report.Length < offset + StateLength || report[0] != id)
            return false;

        var state = report[offset..];
        input = new(ReadButtons(state), BatteryStatus.FromStatusByte(state[BatteryByte]));
        return true;
    }

    private static ControllerButtons ReadButtons(ReadOnlySpan<byte> state)
    {
        int dpad = state[DpadAndFaceButtons] & DpadMask;
        var buttons = dpad < DpadDirections.Length ? DpadDirections[dpad] : ReadStick(state[LeftStickX], state[LeftStickY]);
        if ((state[DpadAndFaceButtons] & CrossMask) != 0)
            buttons |= ControllerButtons.Cross;
        if ((state[DpadAndFaceButtons] & CircleMask) != 0)
            buttons |= ControllerButtons.Circle;
        if ((state[HomeButton] & HomeMask) != 0)
            buttons |= ControllerButtons.Home;
        return buttons;
    }

    private static ControllerButtons ReadStick(byte x, byte y)
    {
        var horizontal = x switch
        {
            < StickLow => ControllerButtons.Left,
            > StickHigh => ControllerButtons.Right,
            _ => ControllerButtons.None
        };
        var vertical = y switch
        {
            < StickLow => ControllerButtons.Up,
            > StickHigh => ControllerButtons.Down,
            _ => ControllerButtons.None
        };
        return horizontal | vertical;
    }
}

using OpenDS4.Core.Controllers;

namespace OpenDS4.Tests.Controllers;

public class ControllerInputTests
{
    [Fact]
    public void Reads_a_report_captured_from_a_real_controller()
    {
        var report = new byte[547];
        Convert.FromHexString("11C0007B85837F0800E000008A34130500FEFF0100EDFF171FED06000000000008000000008000").CopyTo(report, 0);

        Assert.True(ControllerInput.TryParse(report, ConnectionType.Bluetooth, out var input));
        Assert.Equal(ControllerButtons.None, input.Buttons);
        Assert.Equal(new BatteryStatus(100, ChargeState.OnBattery), input.Battery);
    }

    [Theory]
    [InlineData(0x08, 0x00, ControllerButtons.None)]
    [InlineData(0x00, 0x00, ControllerButtons.Up)]
    [InlineData(0x03, 0x00, ControllerButtons.Down | ControllerButtons.Right)]
    [InlineData(0x06, 0x00, ControllerButtons.Left)]
    [InlineData(0x28, 0x00, ControllerButtons.Cross)]
    [InlineData(0x48, 0x00, ControllerButtons.Circle)]
    [InlineData(0x08, 0x01, ControllerButtons.Home)]
    [InlineData(0x22, 0x01, ControllerButtons.Right | ControllerButtons.Cross | ControllerButtons.Home)]
    public void Reads_the_buttons(byte dpadAndFace, byte home, ControllerButtons expected)
    {
        var report = UsbReport(dpadAndFace: dpadAndFace, home: home);

        Assert.True(ControllerInput.TryParse(report, ConnectionType.Usb, out var input));
        Assert.Equal(expected, input.Buttons);
    }

    [Theory]
    [InlineData(128, 128, ControllerButtons.None)]
    [InlineData(100, 160, ControllerButtons.None)]
    [InlineData(0, 128, ControllerButtons.Left)]
    [InlineData(255, 128, ControllerButtons.Right)]
    [InlineData(128, 0, ControllerButtons.Up)]
    [InlineData(128, 255, ControllerButtons.Down)]
    public void Reads_the_left_stick_as_directions(byte x, byte y, ControllerButtons expected)
    {
        Assert.True(ControllerInput.TryParse(UsbReport(stickX: x, stickY: y), ConnectionType.Usb, out var input));
        Assert.Equal(expected, input.Buttons);
    }

    [Fact]
    public void Rejects_the_short_bluetooth_report_without_battery_level() =>
        Assert.False(ControllerInput.TryParse(UsbReport(), ConnectionType.Bluetooth, out _));

    [Fact]
    public void Rejects_a_truncated_report() =>
        Assert.False(ControllerInput.TryParse(UsbReport().AsSpan(0, 10), ConnectionType.Usb, out _));

    private static byte[] UsbReport(byte stickX = 128, byte stickY = 128, byte dpadAndFace = 0x08, byte home = 0)
    {
        var report = new byte[64];
        report[0] = ControllerInput.UsbReportId;
        report[1] = stickX;
        report[2] = stickY;
        report[5] = dpadAndFace;
        report[7] = home;
        return report;
    }
}

using OpenDS4.Core.Controllers;
using OpenDS4.Core.Lighting;

namespace OpenDS4.Tests.Controllers;

public class LightReportTests
{
    private static readonly LightColor Cyan = new(0x00, 0xFF, 0xEE);

    [Fact]
    public void Builds_the_bluetooth_report()
    {
        var report = LightReport.Build(ConnectionType.Bluetooth, new(Cyan, new BlinkPattern(30, 70)));

        Assert.Equal(78, report.Length);
        Assert.Equal([0x11, 0xC4, 0x00, 0x06, 0x00, 0x00, 0x00, 0x00, 0x00, 0xFF, 0xEE, 30, 70], report[..13]);
        Assert.All(report[13..74], value => Assert.Equal(0, value));
    }

    [Fact]
    public void Builds_the_usb_report()
    {
        var report = LightReport.Build(ConnectionType.Usb, LightCommand.Steady(Cyan));

        Assert.Equal(32, report.Length);
        Assert.Equal([0x05, 0x06, 0x00, 0x00, 0x00, 0x00, 0x00, 0xFF, 0xEE, 0, 0], report[..11]);
    }

    [Theory]
    [InlineData("#FFFFFF", "9BFFFF")]
    [InlineData("#808080", "4E8080")]
    [InlineData("#FF0000", "FF0000")]
    [InlineData("#FF5000", "FF5000")]
    [InlineData("#000000", "000000")]
    public void Sends_less_red_only_in_white(string chosen, string sent)
    {
        Assert.True(LightColor.TryParse(chosen, out var color));

        var report = LightReport.Build(ConnectionType.Usb, LightCommand.Steady(color));

        Assert.Equal(sent, Convert.ToHexString(report[6..9]));
    }

    [Fact]
    public void Calculates_the_checksum_that_a_real_controller_accepted()
    {
        var content = Convert.FromHexString("11C000070000000000FFEE" + new string('0', 126));

        Assert.Equal(0x0FB808A0u, BluetoothChecksum.OfOutputReport(content));
    }
}

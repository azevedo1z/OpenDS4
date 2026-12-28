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

    [Fact]
    public void Calculates_the_checksum_that_a_real_controller_accepted()
    {
        var content = Convert.FromHexString("11C000070000000000FFEE" + new string('0', 126));

        Assert.Equal(0x0FB808A0u, BluetoothChecksum.OfOutputReport(content));
    }
}

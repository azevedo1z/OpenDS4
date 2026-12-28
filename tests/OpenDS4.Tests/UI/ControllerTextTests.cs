using System.Globalization;
using OpenDS4.Core.Controllers;
using OpenDS4.Core.Session;
using OpenDS4.UI;

namespace OpenDS4.Tests.UI;

public class ControllerTextTests
{
    public ControllerTextTests() => CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("en");

    [Theory]
    [InlineData(85, ChargeState.OnBattery, "85%", "Bluetooth, on battery")]
    [InlineData(15, ChargeState.OnBattery, "15%", "Bluetooth, low battery")]
    [InlineData(55, ChargeState.Charging, "55%", "Bluetooth, charging")]
    [InlineData(100, ChargeState.Full, "100%", "Bluetooth, fully charged")]
    [InlineData(0, ChargeState.Unknown, "--%", "Bluetooth, not charging")]
    public void Describes_the_battery(int percent, ChargeState charge, string headline, string detail)
    {
        var controller = new ControllerStatus(ConnectionType.Bluetooth, new BatteryStatus(percent, charge));

        Assert.Equal(headline, ControllerText.Headline(controller));
        Assert.Equal(detail, ControllerText.Detail(controller));
    }

    [Fact]
    public void Describes_a_controller_before_the_first_reading()
    {
        var controller = new ControllerStatus(ConnectionType.Usb);

        Assert.Equal("--%", ControllerText.Headline(controller));
        Assert.Equal("USB", ControllerText.Detail(controller));
    }

    [Fact]
    public void Says_when_another_app_holds_the_controller() =>
        Assert.Equal("In use by another app", ControllerText.Detail(new(ConnectionType.Usb, IsAvailable: false)));

    [Fact]
    public void Says_how_to_connect() => Assert.Equal("Press the PS button to connect", ControllerText.Detail(null));

    [Fact]
    public void Summarizes_for_the_tray() =>
        Assert.Equal("DualShock 4: 85%, USB", ControllerText.Summary(new(ConnectionType.Usb, new BatteryStatus(85, ChargeState.Charging))));
}

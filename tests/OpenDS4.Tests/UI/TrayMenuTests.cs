using OpenDS4.Core.Controllers;
using OpenDS4.Tests.Session;
using OpenDS4.UI;

namespace OpenDS4.Tests.UI;

[Collection(WindowTest.Collection)]
public class TrayMenuTests
{
    [Fact]
    public void Is_wide_enough_for_its_items() => WindowTest.Run(test =>
    {
        using var menu = new TrayMenu(test.Session);

        int widest = menu.Items.OfType<TrayMenuItem>().Max(item => item.GetPreferredSize(Size.Empty).Width);

        Assert.Equal(widest, menu.GetPreferredSize(Size.Empty).Width);
    });

    [Theory]
    [InlineData(ConnectionType.Bluetooth, ChargeState.OnBattery, true, "")]
    [InlineData(ConnectionType.Usb, ChargeState.Charging, false, "On cable")]
    public void Says_why_the_controller_cannot_turn_off(ConnectionType connection, ChargeState charge, bool canTurnOff, string detail) =>
        WindowTest.Run(new FakeController(connection: connection) { Battery = new(55, charge) }, test =>
        {
            using var menu = new TrayMenu(test.Session);

            menu.ShowState();

            var turnOff = menu.Items.OfType<TrayMenuItem>().Single(item => item.Text == "Turn off controller");
            Assert.Equal(canTurnOff, turnOff.Enabled);
            Assert.Equal(detail, turnOff.Detail);
        });
}

using OpenDS4.Core.Controllers;

namespace OpenDS4.Tests.Controllers;

public class BatteryStatusTests
{
    [Theory]
    [InlineData(0x00, 5, ChargeState.OnBattery)]
    [InlineData(0x01, 12, ChargeState.OnBattery)]
    [InlineData(0x04, 50, ChargeState.OnBattery)]
    [InlineData(0x08, 100, ChargeState.OnBattery)]
    [InlineData(0x0A, 100, ChargeState.OnBattery)]
    [InlineData(0x15, 55, ChargeState.Charging)]
    [InlineData(0x1A, 100, ChargeState.Charging)]
    [InlineData(0x1B, 100, ChargeState.Full)]
    [InlineData(0x1E, 0, ChargeState.Unknown)]
    [InlineData(0xE6, 75, ChargeState.OnBattery)]
    public void Reads_the_status_byte(byte status, int percent, ChargeState power) =>
        Assert.Equal(new BatteryStatus(percent, power), BatteryStatus.FromStatusByte(status));
}

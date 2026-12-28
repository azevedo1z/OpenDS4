using OpenDS4.Core.Controllers;
using OpenDS4.Core.Diagnostics;
using OpenDS4.Core.Lighting;
using OpenDS4.Devices;

namespace OpenDS4.Tests.Devices;

/// <summary>What happens without a controller. With one, only a person can tell whether the light changed.</summary>
public sealed class HidControllerTests : IDisposable
{
    private const string MissingDevice = @"\\?\hid#vid_054c&pid_05c4#missing";

    private readonly string _logPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.log");
    private readonly HidController _controller;

    public HidControllerTests() => _controller = new(MissingDevice, new ErrorLog(_logPath, TimeProvider.System));

    public void Dispose() => File.Delete(_logPath);

    [Fact]
    public async Task Gives_no_result_when_the_controller_is_gone()
    {
        Assert.False(await _controller.SendLightAsync(LightCommand.LowBattery));
        Assert.Null(await _controller.ReadBatteryAsync());
        Assert.Null(await _controller.ReadAddressAsync());
    }

    [Fact]
    public async Task Leaves_the_reason_in_the_log()
    {
        await _controller.ReadBatteryAsync();

        string line = Assert.Single(await File.ReadAllLinesAsync(_logPath, TestContext.Current.CancellationToken));
        Assert.Contains($"{ConnectionType.Usb}: could not read the battery: ", line, StringComparison.Ordinal);
        Assert.Matches(@"\(0x8007[0-9A-F]{4}\)$", line);
        Assert.DoesNotContain("missing", line, StringComparison.Ordinal);
    }
}

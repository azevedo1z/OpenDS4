using OpenDS4.Core.Controllers;
using OpenDS4.Core.Lighting;

namespace OpenDS4.Tests.Session;

internal sealed class FakeController(string id = "first", ConnectionType connection = ConnectionType.Bluetooth) : IControllerDevice
{
    public string Id => id;

    public ConnectionType Connection => connection;

    public ulong? Address { get; init; }

    public BatteryStatus? Battery { get; set; } = new(85, ChargeState.OnBattery);

    public bool AcceptsCommands { get; set; } = true;

    public List<LightCommand> SentLights { get; } = [];

    public bool WasTurnedOff { get; private set; }

    /// <summary>When set, a command takes until this task ends.</summary>
    public Task SendingTime { get; set; } = Task.CompletedTask;

    public Task<ulong?> ReadAddressAsync() => Task.FromResult(Address);

    public async Task<bool> SendLightAsync(LightCommand command)
    {
        SentLights.Add(command);
        await SendingTime;
        return AcceptsCommands;
    }

    public Task<BatteryStatus?> ReadBatteryAsync() => Task.FromResult(Battery);

    public Task TurnOffAsync()
    {
        WasTurnedOff = true;
        return Task.CompletedTask;
    }
}

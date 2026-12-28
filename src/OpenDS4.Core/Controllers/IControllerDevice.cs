using OpenDS4.Core.Lighting;

namespace OpenDS4.Core.Controllers;

/// <summary>A connected controller. Losing the controller is a normal event, so no member throws for it.</summary>
public interface IControllerDevice
{
    string Id { get; }

    ConnectionType Connection { get; }

    /// <summary>The Bluetooth address, which is the same on the cable. Returns null when the controller did not give it.</summary>
    Task<ulong?> ReadAddressAsync();

    /// <summary>Returns false when the controller is gone or another app has exclusive access to it.</summary>
    Task<bool> SendLightAsync(LightCommand command);

    /// <summary>Returns null when the controller did not report a battery level.</summary>
    Task<BatteryStatus?> ReadBatteryAsync();

    /// <summary>Ends the Bluetooth connection, which turns the controller off.</summary>
    Task TurnOffAsync();
}

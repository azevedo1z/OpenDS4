using OpenDS4.Core.Controllers;

namespace OpenDS4.Core.Session;

/// <param name="Connection">How the controller is connected.</param>
/// <param name="Battery">Null until the first reading.</param>
/// <param name="IsAvailable">False when another app has exclusive access to the controller.</param>
public sealed record ControllerStatus(ConnectionType Connection, BatteryStatus? Battery = null, bool IsAvailable = true)
{
    /// <summary>A cable keeps the controller on, so only a controller on battery can be turned off.</summary>
    public bool CanTurnOff => Connection == ConnectionType.Bluetooth && Battery is not { IsCableConnected: true };
}

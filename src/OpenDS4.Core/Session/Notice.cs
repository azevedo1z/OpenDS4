using OpenDS4.Core.Controllers;

namespace OpenDS4.Core.Session;

public enum NoticeKind
{
    Connected,
    Disconnected,
    LowBattery
}

/// <summary>Something worth a short message on the screen.</summary>
public sealed record Notice(NoticeKind Kind, ConnectionType Connection, BatteryStatus? Battery);

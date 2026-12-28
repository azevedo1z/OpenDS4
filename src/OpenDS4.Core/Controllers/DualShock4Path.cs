namespace OpenDS4.Core.Controllers;

/// <summary>Recognizes a DualShock 4 by the path Windows gives to its HID interface.</summary>
public static class DualShock4Path
{
    private const string SonyVendorId = "054C";
    private const string BluetoothHidService = "{00001124-";
    private static readonly string[] ProductIds = ["05C4", "09CC"];

    public static bool IsDualShock4(string path) =>
        path.Contains(SonyVendorId, StringComparison.OrdinalIgnoreCase) && ProductIds.Any(id => HasProductId(path, id));

    public static ConnectionType ConnectionOf(string path) =>
        path.Contains(BluetoothHidService, StringComparison.OrdinalIgnoreCase) ? ConnectionType.Bluetooth : ConnectionType.Usb;

    // Bluetooth paths separate the product with "&", USB paths with "_".
    private static bool HasProductId(string path, string id) =>
        path.Contains($"PID&{id}", StringComparison.OrdinalIgnoreCase) || path.Contains($"PID_{id}", StringComparison.OrdinalIgnoreCase);
}

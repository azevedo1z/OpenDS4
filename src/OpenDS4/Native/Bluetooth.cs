using System.Runtime.InteropServices;

namespace OpenDS4.Native;

internal static partial class Bluetooth
{
    /// <summary>IOCTL_BTH_DISCONNECT_DEVICE</summary>
    public const uint DisconnectDevice = 0x41000C;

    [LibraryImport("bthprops.cpl", EntryPoint = "BluetoothFindFirstRadio", SetLastError = true)]
    public static partial nint FindFirstRadio(in int parametersSize, out nint radio);

    [LibraryImport("bthprops.cpl", EntryPoint = "BluetoothFindNextRadio", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool FindNextRadio(nint search, out nint radio);

    [LibraryImport("bthprops.cpl", EntryPoint = "BluetoothFindRadioClose")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool CloseSearch(nint search);
}

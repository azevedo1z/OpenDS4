using Microsoft.Win32.SafeHandles;
using OpenDS4.Native;

namespace OpenDS4.Devices;

internal static class BluetoothRadio
{
    /// <summary>Asks each Bluetooth adapter to drop the device, until one of them had it.</summary>
    public static void Disconnect(ulong address)
    {
        nint search = Bluetooth.FindFirstRadio(sizeof(int), out nint radio);
        if (search == 0)
            return;

        try
        {
            do
            {
                using var handle = new SafeFileHandle(radio, ownsHandle: true);
                if (Kernel32.DeviceIoControl(handle, Bluetooth.DisconnectDevice, address, sizeof(ulong), 0, 0, out _, 0))
                    return;
            }
            while (Bluetooth.FindNextRadio(search, out radio));
        }
        finally
        {
            Bluetooth.CloseSearch(search);
        }
    }
}

using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace OpenDS4.Native;

internal static partial class Kernel32
{
    public const uint GenericRead = 0x80000000;
    public const uint GenericWrite = 0x40000000;
    public const uint ShareReadWrite = 3;
    public const uint OpenExisting = 3;
    public const uint Overlapped = 0x40000000;

    [LibraryImport("kernel32.dll", EntryPoint = "CreateFileW", StringMarshalling = StringMarshalling.Utf16, SetLastError = true)]
    public static partial SafeFileHandle CreateFile(string path, uint access, uint share, nint security, uint creation, uint flags, nint template);

    [LibraryImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool DeviceIoControl(
        SafeFileHandle device, uint code, in ulong input, int inputLength, nint output, int outputLength, out int returned, nint overlapped);
}

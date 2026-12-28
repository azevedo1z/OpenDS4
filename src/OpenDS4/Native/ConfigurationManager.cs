using System.Runtime.InteropServices;

namespace OpenDS4.Native;

internal static partial class ConfigurationManager
{
    public const int Success = 0;
    public const int InterfaceArrival = 0;
    public const int InterfaceRemoval = 1;

    /// <summary>Position of the device path in the event data of an interface notification.</summary>
    public const int EventPathOffset = 24;

    // Filter type 0 means "device interface". The union in the Windows structure makes it 416 bytes long.
    [StructLayout(LayoutKind.Explicit, Size = 416)]
    public struct NotifyFilter
    {
        [FieldOffset(0)]
        public int Size;

        [FieldOffset(16)]
        public Guid InterfaceClass;
    }

    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    public delegate int NotifyCallback(nint registration, nint context, int action, nint eventData, int eventDataSize);

    [LibraryImport("cfgmgr32.dll", EntryPoint = "CM_Register_Notification")]
    public static partial int RegisterNotification(in NotifyFilter filter, nint context, nint callback, out nint registration);

    [LibraryImport("cfgmgr32.dll", EntryPoint = "CM_Unregister_Notification")]
    public static partial int UnregisterNotification(nint registration);

    [LibraryImport("cfgmgr32.dll", EntryPoint = "CM_Get_Device_Interface_List_SizeW")]
    public static partial int GetInterfaceListSize(out int length, in Guid interfaceClass, nint deviceId, uint flags);

    [LibraryImport("cfgmgr32.dll", EntryPoint = "CM_Get_Device_Interface_ListW")]
    public static partial int GetInterfaceList(in Guid interfaceClass, nint deviceId, Span<ushort> buffer, int length, uint flags);
}

using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace OpenDS4.Native;

internal static partial class Hid
{
    [StructLayout(LayoutKind.Explicit, Size = 64)]
    public struct Capabilities
    {
        [FieldOffset(4)]
        public ushort InputReportLength;

        [FieldOffset(6)]
        public ushort OutputReportLength;

        [FieldOffset(8)]
        public ushort FeatureReportLength;
    }

    [LibraryImport("hid.dll", EntryPoint = "HidD_GetHidGuid")]
    public static partial void GetHidGuid(out Guid guid);

    [LibraryImport("hid.dll", EntryPoint = "HidD_SetOutputReport", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool SetOutputReport(SafeFileHandle device, ReadOnlySpan<byte> report, int length);

    [LibraryImport("hid.dll", EntryPoint = "HidD_GetFeature", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool GetFeature(SafeFileHandle device, Span<byte> report, int length);

    [LibraryImport("hid.dll", EntryPoint = "HidD_SetNumInputBuffers", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool SetNumInputBuffers(SafeFileHandle device, int count);

    [LibraryImport("hid.dll", EntryPoint = "HidD_GetSerialNumberString", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool GetSerialNumberString(SafeFileHandle device, Span<ushort> buffer, int lengthInBytes);

    [LibraryImport("hid.dll", EntryPoint = "HidD_GetPreparsedData", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool GetPreparsedData(SafeFileHandle device, out nint preparsedData);

    [LibraryImport("hid.dll", EntryPoint = "HidD_FreePreparsedData")]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool FreePreparsedData(nint preparsedData);

    [LibraryImport("hid.dll", EntryPoint = "HidP_GetCaps")]
    public static partial int GetCapabilities(nint preparsedData, out Capabilities capabilities);
}

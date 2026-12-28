using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
using OpenDS4.Native;

namespace OpenDS4.Devices;

/// <summary>An open HID interface. Call the synchronous members before <see cref="OpenStream"/>.</summary>
internal sealed class HidDevice : IDisposable
{
    private const int LongestSerialNumber = 127;

    private readonly SafeFileHandle _handle;
    private readonly Hid.Capabilities _capabilities;

    private HidDevice(SafeFileHandle handle, Hid.Capabilities capabilities)
    {
        _handle = handle;
        _capabilities = capabilities;
    }

    public int InputReportLength => _capabilities.InputReportLength;

    public int OutputReportLength => _capabilities.OutputReportLength;

    /// <summary>Returns null when the device is gone or another app has exclusive access to it.</summary>
    public static HidDevice? TryOpen(string path)
    {
        var handle = Kernel32.CreateFile(
            path, Kernel32.GenericRead | Kernel32.GenericWrite, Kernel32.ShareReadWrite, 0, Kernel32.OpenExisting, Kernel32.Overlapped, 0);
        if (!handle.IsInvalid && TryReadCapabilities(handle, out var capabilities))
            return new(handle, capabilities);

        handle.Dispose();
        return null;
    }

    /// <summary>Recognizes the errors of a device that was turned off, unplugged or does not answer.</summary>
    public static bool IsGone(Exception error) => error is IOException or UnauthorizedAccessException or OperationCanceledException;

    public bool SetOutputReport(ReadOnlySpan<byte> report) => Hid.SetOutputReport(_handle, report, report.Length);

    /// <summary>How many reports Windows keeps until the app reads them.</summary>
    public void KeepReports(int count) => Hid.SetNumInputBuffers(_handle, count);

    public string? ReadSerialNumber()
    {
        Span<char> buffer = stackalloc char[LongestSerialNumber];
        return Hid.GetSerialNumberString(_handle, MemoryMarshal.Cast<char, ushort>(buffer), buffer.Length * sizeof(char))
            ? new string(buffer[..Math.Max(0, buffer.IndexOf('\0'))])
            : null;
    }

    public FileStream OpenStream(FileAccess access) => new(_handle, access, bufferSize: 0, isAsync: true);

    public void Dispose() => _handle.Dispose();

    private static bool TryReadCapabilities(SafeFileHandle handle, out Hid.Capabilities capabilities)
    {
        capabilities = default;
        if (!Hid.GetPreparsedData(handle, out nint preparsedData))
            return false;

        _ = Hid.GetCapabilities(preparsedData, out capabilities);
        Hid.FreePreparsedData(preparsedData);
        return true;
    }
}

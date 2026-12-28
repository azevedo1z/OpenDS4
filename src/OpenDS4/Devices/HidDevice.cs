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

    /// <summary>Opens the device for operations that can time out. Fails when it is gone or another app has exclusive access.</summary>
    public static HidDevice Open(string path) => Open(path, Kernel32.Overlapped);

    /// <summary>Opens the device for one thread that waits for its reports. Fails in the same cases as <see cref="Open(string)"/>.</summary>
    public static HidDevice OpenForWaiting(string path) => Open(path, flags: 0);

    /// <summary>Recognizes the errors of a device that was turned off, unplugged or does not answer.</summary>
    public static bool IsGone(Exception error) => error is IOException or UnauthorizedAccessException or OperationCanceledException;

    public bool SetOutputReport(ReadOnlySpan<byte> report) => Hid.SetOutputReport(_handle, report, report.Length);

    /// <summary>How many reports Windows keeps until the app reads them.</summary>
    public void KeepReports(int count) => Hid.SetNumInputBuffers(_handle, count);

    public byte[] ReadFeatureReport(byte id)
    {
        var report = new byte[Math.Max(1, (int)_capabilities.FeatureReportLength)];
        report[0] = id;
        return Hid.GetFeature(_handle, report, report.Length) ? report : throw LastError();
    }

    public string ReadSerialNumber()
    {
        Span<char> buffer = stackalloc char[LongestSerialNumber];
        return Hid.GetSerialNumberString(_handle, MemoryMarshal.Cast<char, ushort>(buffer), buffer.Length * sizeof(char))
            ? new string(buffer[..Math.Max(0, buffer.IndexOf('\0'))])
            : throw LastError();
    }

    public FileStream OpenStream(FileAccess access) => new(_handle, access, bufferSize: 0, _handle.IsAsync);

    public void Dispose() => _handle.Dispose();

    private static HidDevice Open(string path, uint flags)
    {
        var handle = Kernel32.CreateFile(
            path, Kernel32.GenericRead | Kernel32.GenericWrite, Kernel32.ShareReadWrite, 0, Kernel32.OpenExisting, flags, 0);
        if (!handle.IsInvalid && TryReadCapabilities(handle, out var capabilities))
            return new(handle, capabilities);

        var error = LastError();
        handle.Dispose();
        throw error;
    }

    private static IOException LastError()
    {
        const int WindowsError = unchecked((int)0x80070000);
        int code = Marshal.GetLastPInvokeError();
        return new(Marshal.GetPInvokeErrorMessage(code), WindowsError | code);
    }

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

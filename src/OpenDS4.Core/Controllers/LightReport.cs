using System.Buffers.Binary;
using OpenDS4.Core.Lighting;

namespace OpenDS4.Core.Controllers;

/// <summary>
/// Builds the output report that sets the light. It leaves the vibration motors alone.
/// The layout and its sources are in docs/protocol.md.
/// </summary>
public static class LightReport
{
    private const int UsbLength = 32;
    private const int UsbLightOffset = 1;
    private const int BluetoothLength = 78;
    private const int BluetoothLightOffset = 3;
    private const int ChecksumLength = 4;

    private const byte UsbId = 0x05;
    private const byte BluetoothId = 0x11;
    private const byte HidDataWithChecksum = 0xC0;

    // The interval in milliseconds between Bluetooth input reports, which every command sets.
    // 4 ms matches USB. The value 0 makes the controller send reports as fast as it can.
    private const byte ReportInterval = 4;

    private const byte SetColorAndBlink = 0x06;
    private const int ColorOffset = 5;

    // White needs less red than green and blue: at the same level, the light looks salmon.
    // This value was chosen by eye on a real controller.
    private const int RedInWhite = 155;

    public static byte[] Build(ConnectionType connection, LightCommand command) =>
        connection == ConnectionType.Bluetooth ? ForBluetooth(command) : ForUsb(command);

    private static byte[] ForUsb(LightCommand command)
    {
        var report = new byte[UsbLength];
        report[0] = UsbId;
        WriteLight(report.AsSpan(UsbLightOffset), command);
        return report;
    }

    private static byte[] ForBluetooth(LightCommand command)
    {
        var report = new byte[BluetoothLength];
        report[0] = BluetoothId;
        report[1] = HidDataWithChecksum | ReportInterval;
        WriteLight(report.AsSpan(BluetoothLightOffset), command);

        var content = report.AsSpan(0, BluetoothLength - ChecksumLength);
        BinaryPrimitives.WriteUInt32LittleEndian(report.AsSpan(content.Length), BluetoothChecksum.OfOutputReport(content));
        return report;
    }

    private static void WriteLight(Span<byte> payload, LightCommand command)
    {
        payload[0] = SetColorAndBlink;
        var light = payload[ColorOffset..];
        light[0] = BalanceRed(command.Color);
        light[1] = command.Color.Green;
        light[2] = command.Color.Blue;
        light[3] = command.Blink.On;
        light[4] = command.Blink.Off;
    }

    /// <summary>Takes red only from the white part of a color, so strong colors do not change.</summary>
    private static byte BalanceRed(LightColor color)
    {
        int white = Math.Min(color.Red, Math.Min(color.Green, color.Blue));
        return (byte)(color.Red - (white * (byte.MaxValue - RedInWhite) / byte.MaxValue));
    }
}

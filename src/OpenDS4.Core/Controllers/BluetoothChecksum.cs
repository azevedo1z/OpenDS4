namespace OpenDS4.Core.Controllers;

/// <summary>CRC-32 that the controller requires at the end of a Bluetooth output report.</summary>
internal static class BluetoothChecksum
{
    // The checksum also covers the Bluetooth header byte, which Windows adds after this app.
    private const byte OutputReportHeader = 0xA2;
    private const uint ReversedPolynomial = 0xEDB88320;

    public static uint OfOutputReport(ReadOnlySpan<byte> content)
    {
        uint checksum = Add(uint.MaxValue, OutputReportHeader);
        foreach (byte value in content)
            checksum = Add(checksum, value);
        return ~checksum;
    }

    private static uint Add(uint checksum, byte value)
    {
        checksum ^= value;
        for (int bit = 0; bit < 8; bit++)
            checksum = (checksum & 1) != 0 ? (checksum >> 1) ^ ReversedPolynomial : checksum >> 1;
        return checksum;
    }
}

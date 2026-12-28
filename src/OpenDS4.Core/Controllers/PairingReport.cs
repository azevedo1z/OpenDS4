using System.Buffers.Binary;

namespace OpenDS4.Core.Controllers;

/// <summary>
/// The feature report that gives the Bluetooth address of a controller on the cable.
/// The layout and its sources are in docs/protocol.md.
/// </summary>
public static class PairingReport
{
    public const byte Id = 0x12;

    private const int AddressOffset = 1;
    private const int AddressLength = 6;

    /// <summary>Returns null when the report has no address.</summary>
    public static ulong? ReadAddress(ReadOnlySpan<byte> report)
    {
        if (report.Length < AddressOffset + AddressLength || report[0] != Id)
            return null;

        Span<byte> number = stackalloc byte[sizeof(ulong)];
        number.Clear();
        report.Slice(AddressOffset, AddressLength).CopyTo(number);
        ulong address = BinaryPrimitives.ReadUInt64LittleEndian(number);
        return address == 0 ? null : address;
    }
}

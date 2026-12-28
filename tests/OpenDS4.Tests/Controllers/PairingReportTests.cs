using OpenDS4.Core.Controllers;

namespace OpenDS4.Tests.Controllers;

public class PairingReportTests
{
    [Fact]
    public void Reads_the_address_from_its_last_byte_to_its_first() =>
        Assert.Equal(0x010203040506ul, PairingReport.ReadAddress([0x12, 0x06, 0x05, 0x04, 0x03, 0x02, 0x01, 0x08, 0x25]));

    [Theory]
    [InlineData("")]
    [InlineData("120605040302")]
    [InlineData("12000000000000")]
    [InlineData("02060504030201")]
    public void Finds_no_address_in_other_reports(string report) =>
        Assert.Null(PairingReport.ReadAddress(Convert.FromHexString(report)));
}

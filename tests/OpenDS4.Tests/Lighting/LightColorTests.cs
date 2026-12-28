using OpenDS4.Core.Lighting;

namespace OpenDS4.Tests.Lighting;

public class LightColorTests
{
    [Theory]
    [InlineData("#00FFEE", 0x00, 0xFF, 0xEE)]
    [InlineData("00ffee", 0x00, 0xFF, 0xEE)]
    [InlineData("#123456", 0x12, 0x34, 0x56)]
    public void Parses_a_hex_code(string hex, byte red, byte green, byte blue)
    {
        Assert.True(LightColor.TryParse(hex, out var color));
        Assert.Equal(new LightColor(red, green, blue), color);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("cyan")]
    [InlineData("#12345")]
    [InlineData("-12345")]
    public void Rejects_anything_else(string? hex) => Assert.False(LightColor.TryParse(hex, out _));

    [Fact]
    public void Prints_the_hex_code() => Assert.Equal("#00FFEE", new LightColor(0x00, 0xFF, 0xEE).ToString());

    [Theory]
    [InlineData(100, 200, 100, 50)]
    [InlineData(50, 100, 50, 25)]
    [InlineData(0, 0, 0, 0)]
    [InlineData(150, 200, 100, 50)]
    public void Dims_by_scaling_the_color(int brightness, byte red, byte green, byte blue) =>
        Assert.Equal(new LightColor(red, green, blue), new LightColor(200, 100, 50).Dim(brightness));

    [Theory]
    [InlineData(0.0, "#FF0000")]
    [InlineData(1 / 6.0, "#FFFF00")]
    [InlineData(2 / 6.0, "#00FF00")]
    [InlineData(3 / 6.0, "#00FFFF")]
    [InlineData(4 / 6.0, "#0000FF")]
    [InlineData(5 / 6.0, "#FF00FF")]
    public void Converts_between_hue_and_color(double hue, string hex)
    {
        Assert.Equal(hex, LightColor.FromHue(hue).ToString());
        Assert.Equal(hue, LightColor.FromHue(hue).Hue, precision: 3);
    }

    [Fact]
    public void Gives_gray_a_hue_of_zero() => Assert.Equal(0, new LightColor(255, 255, 255).Hue);
}

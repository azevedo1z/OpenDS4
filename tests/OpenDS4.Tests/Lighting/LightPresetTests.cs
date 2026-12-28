using OpenDS4.Core.Lighting;

namespace OpenDS4.Tests.Lighting;

public class LightPresetTests
{
    public static TheoryData<LightPreset> Colorful => [.. LightPreset.All.Where(preset => preset.Name != LightPresetName.White)];

    [Theory]
    [MemberData(nameof(Colorful))]
    public void Keeps_the_color_strong_on_the_light(LightPreset preset)
    {
        var (red, green, blue) = preset.Color;

        Assert.Equal(0, Math.Min(red, Math.Min(green, blue)));
        Assert.Equal(255, Math.Max(red, Math.Max(green, blue)));
    }
}

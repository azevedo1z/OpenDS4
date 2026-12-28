using OpenDS4.Core.Lighting;
using OpenDS4.Core.Settings;

namespace OpenDS4.Tests.Settings;

public sealed class SettingsStoreTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());

    private string SettingsPath => Path.Combine(_folder, "settings.json");

    public void Dispose()
    {
        if (Directory.Exists(_folder))
            Directory.Delete(_folder, recursive: true);
    }

    [Fact]
    public void Starts_with_cyan_at_full_brightness()
    {
        var settings = new SettingsStore(SettingsPath).Load();

        Assert.Equal("#00FFEE", settings.VisibleColor().ToString());
        Assert.Equal(new AppSettings(), settings);
    }

    [Fact]
    public void Loads_what_it_saved()
    {
        var saved = new AppSettings
        {
            Color = new LightColor(1, 2, 3),
            Brightness = 40,
            IsLightOn = false,
            Theme = ThemePreference.Dark,
            WarnsLowBattery = false,
            AnnouncesConnections = false,
            HomeButtonOpensApp = false
        };
        new SettingsStore(SettingsPath).Save(saved);

        Assert.Equal(saved, new SettingsStore(SettingsPath).Load());
    }

    [Theory]
    [InlineData("")]
    [InlineData("not json")]
    [InlineData("""{ "color": "cyan" }""")]
    [InlineData("""{ "theme": "Neon" }""")]
    public void Falls_back_to_the_defaults_when_the_file_is_damaged(string content)
    {
        Directory.CreateDirectory(_folder);
        File.WriteAllText(SettingsPath, content);

        Assert.Equal(new AppSettings(), new SettingsStore(SettingsPath).Load());
    }

    [Fact]
    public void Limits_a_brightness_edited_by_hand()
    {
        Directory.CreateDirectory(_folder);
        File.WriteAllText(SettingsPath, """{ "brightness": 900 }""");

        Assert.Equal(100, new SettingsStore(SettingsPath).Load().Brightness);
    }
}

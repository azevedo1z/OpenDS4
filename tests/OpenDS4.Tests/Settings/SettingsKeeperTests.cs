using Microsoft.Extensions.Time.Testing;
using OpenDS4.Core.Settings;

namespace OpenDS4.Tests.Settings;

public sealed class SettingsKeeperTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
    private readonly SettingsStore _store;
    private readonly FakeTimeProvider _time = new();
    private readonly SettingsKeeper _keeper;

    public SettingsKeeperTests()
    {
        _store = new(Path.Combine(_folder, "settings.json"));
        _keeper = new(_store, _time);
    }

    public void Dispose()
    {
        _keeper.Dispose();
        if (Directory.Exists(_folder))
            Directory.Delete(_folder, recursive: true);
    }

    [Fact]
    public void Saves_shortly_after_a_change()
    {
        _keeper.Change(settings => settings with { Theme = ThemePreference.Dark });
        Assert.Equal(ThemePreference.System, _store.Load().Theme);

        _time.Advance(SettingsKeeper.SaveDelay);

        Assert.Equal(ThemePreference.Dark, _store.Load().Theme);
    }

    [Fact]
    public void Saves_a_pending_change_when_it_closes()
    {
        _keeper.Change(settings => settings with { Theme = ThemePreference.Light });

        _keeper.Dispose();

        Assert.Equal(ThemePreference.Light, _store.Load().Theme);
    }

    [Fact]
    public void Tells_whether_something_changed()
    {
        Assert.True(_keeper.Change(settings => settings with { Brightness = 50 }));
        Assert.False(_keeper.Change(settings => settings with { Brightness = 50 }));
    }

    [Fact]
    public void Writes_no_file_without_a_change()
    {
        _keeper.Dispose();

        Assert.False(Directory.Exists(_folder));
    }
}

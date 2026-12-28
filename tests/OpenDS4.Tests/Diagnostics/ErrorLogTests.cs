using Microsoft.Extensions.Time.Testing;
using OpenDS4.Core.Diagnostics;

namespace OpenDS4.Tests.Diagnostics;

public sealed class ErrorLogTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
    private readonly FakeTimeProvider _time = new(new(2026, 1, 2, 3, 4, 5, TimeSpan.Zero));
    private readonly string _path;
    private readonly ErrorLog _log;

    public ErrorLogTests()
    {
        _path = Path.Combine(_folder, "errors.log");
        _log = new(_path, _time);
    }

    public void Dispose()
    {
        if (Directory.Exists(_folder))
            Directory.Delete(_folder, recursive: true);
    }

    [Fact]
    public void Writes_nothing_until_something_fails() => Assert.False(Directory.Exists(_folder));

    [Fact]
    public void Writes_when_it_happened()
    {
        _log.Write("first");
        _log.Write("second");

        Assert.Equal(["2026-01-02 03:04:05 first", "2026-01-02 03:04:05 second"], File.ReadAllLines(_path));
    }

    [Fact]
    public void Writes_a_repeated_error_once_per_interval()
    {
        _log.Write("same");
        _log.Write("same");
        Assert.Single(File.ReadAllLines(_path));

        _time.Advance(ErrorLog.RepeatInterval);
        _log.Write("same");

        Assert.Equal(2, File.ReadAllLines(_path).Length);
    }

    [Fact]
    public void Starts_a_new_file_when_the_current_one_is_full()
    {
        Directory.CreateDirectory(_folder);
        File.WriteAllBytes(_path, new byte[ErrorLog.LargestFile]);

        _log.Write("new");

        Assert.Single(File.ReadAllLines(_path));
        Assert.Equal(ErrorLog.LargestFile, new FileInfo(_log.OlderPath).Length);
    }

    [Fact]
    public void Lets_the_app_go_on_when_the_file_cannot_be_written()
    {
        Directory.CreateDirectory(_path);

        Assert.Null(Record.Exception(() => _log.Write("anything")));
    }
}

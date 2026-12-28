using Microsoft.Win32;
using OpenDS4.Platform;

namespace OpenDS4.Tests.Platform;

public sealed class WindowsStartupTests : IDisposable
{
    private readonly string _keyPath = $@"Software\OpenDS4.Tests.{Guid.NewGuid()}";
    private readonly WindowsStartup _startup;

    public WindowsStartupTests() => _startup = new(@"C:\Program Files\OpenDS4.exe", _keyPath);

    public void Dispose() => Registry.CurrentUser.DeleteSubKeyTree(_keyPath, throwOnMissingSubKey: false);

    [Fact]
    public void Is_off_until_it_is_turned_on() => Assert.False(_startup.IsEnabled);

    [Fact]
    public void Starts_the_app_in_the_tray()
    {
        _startup.IsEnabled = true;

        using var key = Registry.CurrentUser.OpenSubKey(_keyPath);
        Assert.Equal(@"""C:\Program Files\OpenDS4.exe"" --tray", key?.GetValue("OpenDS4"));
        Assert.True(_startup.IsEnabled);
    }

    [Fact]
    public void Is_off_while_windows_starts_another_copy()
    {
        var anotherCopy = new WindowsStartup(@"C:\Downloads\OpenDS4.exe", _keyPath) { IsEnabled = true };

        Assert.False(_startup.IsEnabled);

        _startup.IsEnabled = true;

        Assert.True(_startup.IsEnabled);
        Assert.False(anotherCopy.IsEnabled);
    }

    [Fact]
    public void Can_be_turned_off_again()
    {
        _startup.IsEnabled = true;

        _startup.IsEnabled = false;

        Assert.False(_startup.IsEnabled);
    }
}

using System.Runtime.InteropServices;

namespace OpenDS4.Tests.UI;

/// <summary>Moving the window to a monitor with another scale.</summary>
[Collection(WindowTest.Collection)]
public partial class MainWindowScaleTests
{
    private const int DpiChangedMessage = 0x02E0;
    private const int GetDpiScaledSizeMessage = 0x02E4;

    [Fact]
    public void Opens_with_no_space_left_over() => WindowTest.Run(test =>
        Assert.Equal(test.Window.ClientSize.Height, test.Window.Controls.Cast<Control>().Where(control => control.Visible).Max(control => control.Bottom)));

    /// <summary>Windows needs the new size before the move. Otherwise the window can jump between the monitors.</summary>
    [Theory]
    [InlineData(96)]
    [InlineData(144)]
    public void Tells_windows_its_size_on_the_other_monitor(int dpi) => WindowTest.Run(test =>
    {
        int[] size = [0, 0];

        Assert.NotEqual(0, SendMessage(test.Window.Handle, GetDpiScaledSizeMessage, dpi, size));

        float scale = dpi / 96f;
        Assert.Equal([(int)(440 * scale), (int)(414 * scale)], size);
    });

    [Theory]
    [InlineData(96)]
    [InlineData(144)]
    [InlineData(192)]
    public void Scales_the_layout_to_the_new_monitor(int dpi) => WindowTest.Run(test =>
    {
        ChangeDpi(test.Window, dpi);

        float scale = dpi / 96f;
        Assert.Equal(new Size((int)(440 * scale), (int)(414 * scale)), test.Window.ClientSize);
        Assert.Equal(new Size((int)(96 * scale), (int)(76 * scale)), test.Find("Brightness")!.Size);
    });

    [Fact]
    public void Keeps_a_usable_icon() => WindowTest.Run(test =>
    {
        ChangeDpi(test.Window, 144);

        Assert.NotEqual(0, test.Window.Icon!.Handle);
    });

    [Fact]
    public void Survives_a_change_while_it_closes() => WindowTest.Run(test =>
    {
        test.Window.HandleDestroyed += (_, _) => ChangeDpi(test.Window, 144);

        test.Window.Close();

        Assert.True(test.Window.IsDisposed);
    });

    [Fact]
    public void Leaves_the_icon_usable_for_the_next_window()
    {
        WindowTest.Run(test => test.Window.Close());

        WindowTest.Run(test => Assert.NotEqual(0, test.Window.Icon!.Handle));
    }

    private static void ChangeDpi(Form window, int dpi)
    {
        int[] suggestedArea = [window.Left, window.Top, window.Right, window.Bottom];
        SendMessage(window.Handle, DpiChangedMessage, (dpi << 16) | dpi, suggestedArea);
    }

    [LibraryImport("user32.dll", EntryPoint = "SendMessageW")]
    private static partial nint SendMessage(nint window, int message, nint wParam, [In, Out] int[] lParam);
}

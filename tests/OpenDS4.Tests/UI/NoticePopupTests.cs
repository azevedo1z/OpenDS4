using OpenDS4.Core.Controllers;
using OpenDS4.Core.Session;
using OpenDS4.UI;
using OpenDS4.UI.Drawing;

namespace OpenDS4.Tests.UI;

[Collection(WindowTest.Collection)]
public class NoticePopupTests
{
    [Fact]
    public void Leaves_the_focus_in_the_window() => WindowTest.Run(test =>
    {
        test.Window.Activate();
        Assert.True(test.Window.ContainsFocus);
        using var popup = new NoticePopup(new(NoticeKind.Connected, ConnectionType.Bluetooth, Battery: null), Palette.Dark) { Opacity = 0 };

        popup.Show();
        Application.DoEvents();

        Assert.True(popup.Visible);
        Assert.True(test.Window.ContainsFocus);
    });
}

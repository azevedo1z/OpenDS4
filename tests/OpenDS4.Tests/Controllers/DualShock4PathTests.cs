using OpenDS4.Core.Controllers;

namespace OpenDS4.Tests.Controllers;

public class DualShock4PathTests
{
    private const string BluetoothPath = @"\\?\HID#{00001124-0000-1000-8000-00805f9b34fb}_VID&0002054c_PID&05c4#8&1&0&0000#{4d1e55b2}";
    private const string UsbPath = @"\\?\HID#VID_054C&PID_09CC&MI_03#7&1&0&0000#{4d1e55b2}";
    private const string MousePath = @"\\?\HID#VID_046D&PID_C08B#7&1&0&0000#{4d1e55b2}";

    [Theory]
    [InlineData(BluetoothPath, true)]
    [InlineData(UsbPath, true)]
    [InlineData(MousePath, false)]
    public void Recognizes_a_dualshock_4(string path, bool expected) => Assert.Equal(expected, DualShock4Path.IsDualShock4(path));

    [Theory]
    [InlineData(BluetoothPath, ConnectionType.Bluetooth)]
    [InlineData(UsbPath, ConnectionType.Usb)]
    public void Recognizes_the_connection(string path, ConnectionType expected) => Assert.Equal(expected, DualShock4Path.ConnectionOf(path));
}

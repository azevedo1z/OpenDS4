using System.Globalization;
using OpenDS4.Core.Controllers;
using OpenDS4.Core.Diagnostics;
using OpenDS4.Core.Lighting;

namespace OpenDS4.Devices;

/// <summary>A DualShock 4. It opens the device for each operation, so nothing stays open while the app waits.</summary>
internal sealed class HidController(string path, ErrorLog log) : IControllerDevice
{
    private static readonly TimeSpan OperationTimeout = TimeSpan.FromMilliseconds(1500);

    public string Id => path;

    public ConnectionType Connection { get; } = DualShock4Path.ConnectionOf(path);

    public Task<ulong?> ReadAddressAsync() => UseDeviceAsync("read the address", device => Task.FromResult<ulong?>(ReadAddress(device)));

    public Task<bool> SendLightAsync(LightCommand command) => UseDeviceAsync("change the light", async device =>
    {
        // Both ways are used because only the combination was confirmed to light the controller. One is enough to call it sent.
        var report = LightReport.Build(Connection, command);
        bool wasSentAsControl = device.SetOutputReport(report);
        try
        {
            await WriteAsync(device, report);
        }
        catch (Exception error) when (wasSentAsControl && HidDevice.IsGone(error))
        {
            log.WriteFailure(Connection, "send the light as data", error);
        }

        return true;
    });

    public Task<BatteryStatus?> ReadBatteryAsync() => UseDeviceAsync<BatteryStatus?>("read the battery", async device => await ReadBatteryAsync(device));

    public Task TurnOffAsync() => UseDeviceAsync("turn off", device =>
    {
        BluetoothRadio.Disconnect(ReadAddress(device));
        return Task.FromResult(true);
    });

    private static async Task WriteAsync(HidDevice device, byte[] report)
    {
        // Windows rejects a write shorter than the length that the device declares.
        Array.Resize(ref report, Math.Max(report.Length, device.OutputReportLength));
        using var timeout = new CancellationTokenSource(OperationTimeout);
        await using var stream = device.OpenStream(FileAccess.Write);
        await stream.WriteAsync(report, timeout.Token);
    }

    private ulong ReadAddress(HidDevice device)
    {
        // Over Bluetooth, the serial number of the controller is its Bluetooth address.
        ulong? address = Connection == ConnectionType.Usb
            ? PairingReport.ReadAddress(device.ReadFeatureReport(PairingReport.Id))
            : ulong.TryParse(device.ReadSerialNumber(), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out ulong serial) ? serial : null;
        return address ?? throw new IOException("The controller gave no Bluetooth address.");
    }

    private async Task<BatteryStatus> ReadBatteryAsync(HidDevice device)
    {
        var report = new byte[device.InputReportLength];
        using var timeout = new CancellationTokenSource(OperationTimeout);
        await using var stream = device.OpenStream(FileAccess.Read);
        while (true)
        {
            int length = await stream.ReadAsync(report, timeout.Token);
            if (ControllerInput.TryParse(report.AsSpan(0, length), Connection, out var input))
                return input.Battery;
        }
    }

    /// <summary>Losing the controller is a normal event, so a failure goes to the log and gives the default value.</summary>
    private Task<T?> UseDeviceAsync<T>(string operation, Func<HidDevice, Task<T>> use) => Task.Run(async () =>
    {
        try
        {
            using var device = HidDevice.Open(path);
            return await use(device);
        }
        catch (Exception error) when (HidDevice.IsGone(error))
        {
            log.WriteFailure(Connection, operation, error);
            return default;
        }
    });
}

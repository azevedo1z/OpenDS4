using System.Globalization;
using OpenDS4.Core.Controllers;
using OpenDS4.Core.Lighting;

namespace OpenDS4.Devices;

/// <summary>A DualShock 4. It opens the device for each operation, so nothing stays open while the app waits.</summary>
internal sealed class HidController(string path) : IControllerDevice
{
    private static readonly TimeSpan OperationTimeout = TimeSpan.FromMilliseconds(1500);

    public string Id => path;

    public ConnectionType Connection { get; } = DualShock4Path.ConnectionOf(path);

    public Task<ulong?> ReadAddressAsync() => Task.Run(ReadAddress);

    public Task<bool> SendLightAsync(LightCommand command) => Task.Run(async () =>
    {
        using var device = HidDevice.TryOpen(path);
        if (device is null)
            return false;

        // Both ways are used because only the combination was confirmed to light the controller.
        var report = LightReport.Build(Connection, command);
        bool wasSentAsControl = device.SetOutputReport(report);
        bool wasSentAsData = await TryWriteAsync(device, report);
        return wasSentAsControl || wasSentAsData;
    });

    public Task<BatteryStatus?> ReadBatteryAsync() => Task.Run(async () =>
    {
        using var device = HidDevice.TryOpen(path);
        return device is null ? null : await TryReadBatteryAsync(device);
    });

    public Task TurnOffAsync() => Task.Run(() =>
    {
        if (ReadAddress() is { } address)
            BluetoothRadio.Disconnect(address);
    });

    private static async Task<bool> TryWriteAsync(HidDevice device, byte[] report)
    {
        // Windows rejects a write shorter than the length that the device declares.
        Array.Resize(ref report, Math.Max(report.Length, device.OutputReportLength));
        using var timeout = new CancellationTokenSource(OperationTimeout);
        try
        {
            await using var stream = device.OpenStream(FileAccess.Write);
            await stream.WriteAsync(report, timeout.Token);
            return true;
        }
        catch (Exception error) when (HidDevice.IsGone(error))
        {
            return false;
        }
    }

    private ulong? ReadAddress()
    {
        using var device = HidDevice.TryOpen(path);
        if (Connection == ConnectionType.Usb)
            return PairingReport.ReadAddress(device?.ReadFeatureReport(PairingReport.Id));

        // Over Bluetooth, the serial number of the controller is its Bluetooth address.
        return ulong.TryParse(device?.ReadSerialNumber(), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out ulong address)
            ? address
            : null;
    }

    private async Task<BatteryStatus?> TryReadBatteryAsync(HidDevice device)
    {
        var report = new byte[device.InputReportLength];
        using var timeout = new CancellationTokenSource(OperationTimeout);
        try
        {
            await using var stream = device.OpenStream(FileAccess.Read);
            while (true)
            {
                int length = await stream.ReadAsync(report, timeout.Token);
                if (ControllerInput.TryParse(report.AsSpan(0, length), Connection, out var input))
                    return input.Battery;
            }
        }
        catch (Exception error) when (HidDevice.IsGone(error))
        {
            return null;
        }
    }
}

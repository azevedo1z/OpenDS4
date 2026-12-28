using System.Diagnostics;
using OpenDS4.Core.Controllers;
using OpenDS4.Core.Navigation;

namespace OpenDS4.Devices;

/// <summary>
/// Listens to the buttons. The controller sends about 235 reports per second, so Windows collects them
/// and the listener wakes up only a few times per second to read them together.
/// </summary>
internal sealed class InputListener(SynchronizationContext context) : IDisposable
{
    private const int ReportsPerRead = 128;
    private static readonly TimeSpan IdleInterval = TimeSpan.FromMilliseconds(100);
    private static readonly TimeSpan ResponsiveInterval = TimeSpan.FromMilliseconds(30);

    private CancellationTokenSource? _listening;
    private IControllerDevice? _device;
    private volatile bool _isResponsive;

    /// <summary>Arrives on the context given to the constructor.</summary>
    public event Action<NavigationAction>? ActionRead;

    /// <summary>Reads more often, for a window that answers to the controller.</summary>
    public bool IsResponsive
    {
        get => _isResponsive;
        set => _isResponsive = value;
    }

    /// <summary>Listens to this controller and stops listening to any other. Null only stops.</summary>
    public void Listen(IControllerDevice? device)
    {
        if (device == _device)
            return;

        Stop();
        if (device is null)
            return;

        _device = device;
        _listening = new CancellationTokenSource();
        var cancellation = _listening.Token;
        Task.Run(() => ListenAsync(device, cancellation), CancellationToken.None);
    }

    public void Dispose() => Stop();

    private void Stop()
    {
        _listening?.Cancel();
        _listening?.Dispose();
        _listening = null;
        _device = null;
    }

    private async Task ListenAsync(IControllerDevice controller, CancellationToken cancellation)
    {
        try
        {
            using var device = HidDevice.TryOpen(controller.Id);
            if (device is not null)
                await ReadActionsAsync(device, controller.Connection, cancellation);
        }
        catch (Exception error) when (HidDevice.IsGone(error))
        {
            // The controller left or the app stopped listening. Both end this loop.
        }

        // Lets the next call to Listen try again.
        if (!cancellation.IsCancellationRequested)
            context.Post(_ => StopListeningTo(controller), null);
    }

    private async Task ReadActionsAsync(HidDevice device, ConnectionType connection, CancellationToken cancellation)
    {
        device.KeepReports(ReportsPerRead);
        int reportLength = device.InputReportLength;
        var buffer = new byte[reportLength * ReportsPerRead];
        var interpreter = new InputInterpreter();
        long start = Stopwatch.GetTimestamp();

        await using var stream = device.OpenStream(FileAccess.Read);
        while (true)
        {
            int length = await stream.ReadAsync(buffer, cancellation);
            var now = Stopwatch.GetElapsedTime(start);
            for (int offset = 0; offset + reportLength <= length; offset += reportLength)
            {
                if (ControllerInput.TryParse(buffer.AsSpan(offset, reportLength), connection, out var input))
                    Publish(interpreter.Read(input.Buttons, now));
            }

            await Task.Delay(_isResponsive ? ResponsiveInterval : IdleInterval, cancellation);
        }
    }

    private void Publish(NavigationAction action)
    {
        if (action != NavigationAction.None)
            context.Post(_ => ActionRead?.Invoke(action), null);
    }

    private void StopListeningTo(IControllerDevice controller)
    {
        if (_device == controller)
            Stop();
    }
}

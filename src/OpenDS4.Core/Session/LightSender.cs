using OpenDS4.Core.Controllers;
using OpenDS4.Core.Lighting;

namespace OpenDS4.Core.Session;

/// <summary>Sends only the newest light: dragging a slider makes changes faster than the controller accepts them.</summary>
internal sealed class LightSender(IControllerDevice device)
{
    private LightCommand? _pending;
    private Task<bool> _sending = Task.FromResult(true);

    /// <summary>Ends when the controller has the newest light, and tells whether it accepted it.</summary>
    public Task<bool> SendAsync(LightCommand command)
    {
        _pending = command;
        if (_sending.IsCompleted)
            _sending = SendPendingAsync();
        return _sending;
    }

    private async Task<bool> SendPendingAsync()
    {
        bool wasAccepted = false;
        while (_pending is { } next)
        {
            _pending = null;
            wasAccepted = await device.SendLightAsync(next);
        }

        return wasAccepted;
    }
}

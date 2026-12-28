using OpenDS4.Core.Controllers;
using OpenDS4.Core.Lighting;
using OpenDS4.Core.Settings;

namespace OpenDS4.Core.Session;

/// <summary>
/// What the app is doing: the settings, the controller in use and its light. The first controller to connect is used until it leaves,
/// through its cable while it has one.
/// Not thread safe: call every member from the same synchronization context.
/// </summary>
public sealed class AppSession(SettingsStore store, TimeProvider time) : IDisposable
{
    public static readonly TimeSpan WarningDuration = TimeSpan.FromSeconds(10);

    // A controller that is still finishing its connection can ignore the first command.
    public static readonly IReadOnlyList<TimeSpan> ConnectionDelays = [TimeSpan.FromMilliseconds(500), TimeSpan.FromMilliseconds(1500)];

    private readonly SettingsKeeper _settings = new(store, time);
    private readonly List<IControllerDevice> _devices = [];
    private readonly LowBatteryAlarm _alarm = new();
    private LightSender? _light;
    private CancellationTokenSource? _warning;

    /// <summary>The settings or the controller changed.</summary>
    public event Action? Changed;

    public event Action<Notice>? NoticeRaised;

    public AppSettings Settings => _settings.Current;

    /// <summary>Null when no controller is connected.</summary>
    public ControllerStatus? Controller { get; private set; }

    /// <summary>The controller in use.</summary>
    public IControllerDevice? Device => _devices.FirstOrDefault();

    public async Task AddAsync(IControllerDevice device)
    {
        if (_devices.Exists(known => IsSame(known, device.Id)))
            return;

        _devices.Add(device);
        if (Device == device)
            await UseAsync(device);
        else if (device.Connection == ConnectionType.Usb)
            await PreferCableAsync(device);
    }

    public async Task RemoveAsync(string deviceId)
    {
        bool wasInUse = Device is { } current && IsSame(current, deviceId);
        _devices.RemoveAll(device => IsSame(device, deviceId));
        if (!wasInUse)
            return;

        EndWarning();
        _alarm.Reset();
        _light = null;
        var lost = Controller;
        UpdateController(null);

        if (Device is { } next)
            await UseAsync(next);
        else if (lost is not null)
            AnnounceConnection(new(NoticeKind.Disconnected, lost.Connection, lost.Battery));
    }

    public Task SetColorAsync(LightColor color) => ChangeLightAsync(settings => settings with
    {
        Color = color,
        IsLightOn = true,
        Brightness = settings.Brightness == 0 ? AppSettings.FullBrightness : settings.Brightness
    });

    public Task SetBrightnessAsync(int percent) => ChangeLightAsync(settings => settings with { Brightness = percent, IsLightOn = true });

    public Task SwitchLightOffAsync() => ChangeLightAsync(settings => settings with { IsLightOn = false });

    /// <summary>Brings the saved light back after a game or Steam changed it. A low battery warning goes on.</summary>
    public Task ReapplyLightAsync() => _warning is null ? SendSavedLightAsync() : Task.CompletedTask;

    public async Task RefreshBatteryAsync()
    {
        if (Device is not { } device)
            return;

        var battery = await device.ReadBatteryAsync();
        if (Device != device || Controller is not { } controller)
            return;

        // A failed reading shows no level, because the last one may be hours old.
        UpdateController(controller with { Battery = battery });
        if (battery is { } reading && Settings.WarnsLowBattery && _alarm.ShouldWarn(reading))
            StartWarning(new(NoticeKind.LowBattery, device.Connection, reading));
    }

    public Task TurnOffAsync() => Controller is { CanTurnOff: true } && Device is { } device ? device.TurnOffAsync() : Task.CompletedTask;

    public void ChangeSettings(Func<AppSettings, AppSettings> change)
    {
        if (_settings.Change(change))
            Changed?.Invoke();
    }

    public void Dispose()
    {
        EndWarning();
        _settings.Dispose();
    }

    private static bool IsSame(IControllerDevice device, string id) => string.Equals(device.Id, id, StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// A controller that gets a cable stays connected over Bluetooth too, and turns its light off.
    /// The cable takes its place, and Bluetooth stays next in line for when the cable is unplugged.
    /// </summary>
    private async Task PreferCableAsync(IControllerDevice cable)
    {
        if (Device is not { Connection: ConnectionType.Bluetooth } wireless
            || await cable.ReadAddressAsync() is not { } address
            || await wireless.ReadAddressAsync() != address)
            return;

        // Either of them may have left during the reading.
        if (Device != wireless || !_devices.Remove(cable))
            return;

        _devices.Insert(0, cable);
        EndWarning();
        await UseAsync(cable);
    }

    private async Task UseAsync(IControllerDevice device)
    {
        _light = new(device);
        UpdateController(new(device.Connection));
        foreach (var delay in ConnectionDelays)
        {
            await Task.Delay(delay, time);
            if (Device != device)
                return;

            await SendSavedLightAsync();
        }

        await RefreshBatteryAsync();
        bool isWarning = _warning is not null;
        if (Device == device && Controller is { } controller && !isWarning)
            AnnounceConnection(new(NoticeKind.Connected, controller.Connection, controller.Battery));
    }

    private void AnnounceConnection(Notice notice)
    {
        if (Settings.AnnouncesConnections)
            NoticeRaised?.Invoke(notice);
    }

    private Task ChangeLightAsync(Func<AppSettings, AppSettings> change)
    {
        ChangeSettings(change);
        EndWarning();
        return SendSavedLightAsync();
    }

    private Task SendSavedLightAsync() => SendLightAsync(LightCommand.Steady(Settings.VisibleColor()));

    private async Task SendLightAsync(LightCommand command)
    {
        if (_light is not { } light)
            return;

        bool wasAccepted = await light.SendAsync(command);
        if (_light == light && Controller is { } controller)
            UpdateController(controller with { IsAvailable = wasAccepted });
    }

    private void UpdateController(ControllerStatus? status)
    {
        if (status == Controller)
            return;

        Controller = status;
        Changed?.Invoke();
    }

    private void StartWarning(Notice notice)
    {
        EndWarning();
        _warning = new();
        NoticeRaised?.Invoke(notice);
        _ = BlinkAsync(_warning.Token);
    }

    private async Task BlinkAsync(CancellationToken cancellation)
    {
        await SendLightAsync(LightCommand.LowBattery);
        await Task.Delay(WarningDuration, time, cancellation)
            .ConfigureAwait(ConfigureAwaitOptions.ContinueOnCapturedContext | ConfigureAwaitOptions.SuppressThrowing);
        if (cancellation.IsCancellationRequested)
            return;

        EndWarning();
        await SendSavedLightAsync();
    }

    private void EndWarning()
    {
        _warning?.Cancel();
        _warning?.Dispose();
        _warning = null;
    }
}

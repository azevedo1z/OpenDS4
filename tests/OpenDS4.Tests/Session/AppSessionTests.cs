using Microsoft.Extensions.Time.Testing;
using OpenDS4.Core.Controllers;
using OpenDS4.Core.Lighting;
using OpenDS4.Core.Session;
using OpenDS4.Core.Settings;

namespace OpenDS4.Tests.Session;

public sealed class AppSessionTests : IDisposable
{
    private static readonly LightCommand Cyan = LightCommand.Steady(new(0x00, 0xFF, 0xEE));
    private static readonly LightCommand Green = LightCommand.Steady(new(0, 200, 0));

    private readonly string _folder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
    private readonly SettingsStore _store;
    private readonly FakeTimeProvider _time = new();
    private readonly List<Notice> _notices = [];
    private readonly AppSession _session;

    public AppSessionTests()
    {
        _store = new(Path.Combine(_folder, "settings.json"));
        _session = new(_store, _time);
        _session.NoticeRaised += _notices.Add;
    }

    public void Dispose()
    {
        _session.Dispose();
        if (Directory.Exists(_folder))
            Directory.Delete(_folder, recursive: true);
    }

    [Fact]
    public async Task Applies_the_saved_light_twice_when_a_controller_connects()
    {
        var controller = new FakeController();

        await ConnectAsync(controller);

        Assert.Equal([Cyan, Cyan], controller.SentLights);
        Assert.Equal(new ControllerStatus(ConnectionType.Bluetooth, controller.Battery), _session.Controller);
        Assert.Equal([new(NoticeKind.Connected, ConnectionType.Bluetooth, controller.Battery)], _notices);
    }

    [Fact]
    public async Task Uses_the_second_controller_only_after_the_first_leaves()
    {
        var first = new FakeController("first");
        var second = new FakeController("second", ConnectionType.Usb);
        await ConnectAsync(first);
        await _session.AddAsync(second);
        Assert.Empty(second.SentLights);

        await AdvancePastConnectionAsync(_session.RemoveAsync("FIRST"));

        Assert.Equal(ConnectionType.Usb, _session.Controller?.Connection);
        Assert.Equal([Cyan, Cyan], second.SentLights);
    }

    [Fact]
    public async Task Moves_to_the_cable_when_the_controller_in_use_gets_one()
    {
        await ConnectAsync(new FakeController("wireless") { Address = 1 });

        var cable = await ConnectAsync(new FakeController("cable", ConnectionType.Usb) { Address = 1 });

        Assert.Equal(ConnectionType.Usb, _session.Controller?.Connection);
        Assert.Equal([Cyan, Cyan], cable.SentLights);
        Assert.Equal(new(NoticeKind.Connected, ConnectionType.Usb, cable.Battery), _notices[^1]);
    }

    [Fact]
    public async Task Moves_back_to_bluetooth_when_the_cable_is_unplugged()
    {
        var wireless = await ConnectAsync(new FakeController("wireless") { Address = 1 });
        await ConnectAsync(new FakeController("cable", ConnectionType.Usb) { Address = 1 });
        wireless.SentLights.Clear();

        await AdvancePastConnectionAsync(_session.RemoveAsync("cable"));

        Assert.Equal(ConnectionType.Bluetooth, _session.Controller?.Connection);
        Assert.Equal([Cyan, Cyan], wireless.SentLights);
        Assert.DoesNotContain(_notices, notice => notice.Kind == NoticeKind.Disconnected);
    }

    [Theory]
    [InlineData(2ul)]
    [InlineData(null)]
    public async Task Ignores_the_cable_of_another_controller(ulong? address)
    {
        await ConnectAsync(new FakeController("wireless") { Address = 1 });

        var cable = await ConnectAsync(new FakeController("cable", ConnectionType.Usb) { Address = address });

        Assert.Equal(ConnectionType.Bluetooth, _session.Controller?.Connection);
        Assert.Empty(cable.SentLights);
    }

    [Fact]
    public async Task Stops_the_low_battery_warning_when_the_cable_arrives()
    {
        var wireless = await ConnectAsync(new FakeController("wireless") { Address = 1, Battery = new(12, ChargeState.OnBattery) });
        Assert.Equal(LightCommand.LowBattery, wireless.SentLights[^1]);
        int sent = wireless.SentLights.Count;

        var cable = await ConnectAsync(new FakeController("cable", ConnectionType.Usb) { Address = 1, Battery = new(15, ChargeState.Charging) });
        _time.Advance(AppSession.WarningDuration);

        Assert.Equal([Cyan, Cyan], cable.SentLights);
        Assert.Equal(sent, wireless.SentLights.Count);
    }

    [Fact]
    public async Task Announces_a_lost_controller()
    {
        await ConnectAsync(new FakeController());

        await _session.RemoveAsync("first");

        Assert.Null(_session.Controller);
        Assert.Equal(NoticeKind.Disconnected, _notices[^1].Kind);
    }

    [Fact]
    public async Task Says_nothing_about_connections_when_the_setting_is_off()
    {
        _session.ChangeSettings(settings => settings with { AnnouncesConnections = false });

        await ConnectAsync(new FakeController());
        await _session.RemoveAsync("first");

        Assert.Empty(_notices);
    }

    [Fact]
    public async Task Dims_the_color_by_the_brightness()
    {
        var controller = await ConnectAsync(new FakeController());

        await _session.SetColorAsync(new(200, 100, 0));
        await _session.SetBrightnessAsync(50);

        Assert.Equal(LightCommand.Steady(new(100, 50, 0)), controller.SentLights[^1]);
    }

    [Fact]
    public async Task Turns_the_light_back_on_when_a_color_is_chosen()
    {
        var controller = await ConnectAsync(new FakeController());
        await _session.SwitchLightOffAsync();
        Assert.Equal(LightCommand.Steady(LightColor.Black), controller.SentLights[^1]);

        await _session.SetColorAsync(Green.Color);

        Assert.Equal(Green, controller.SentLights[^1]);
    }

    [Fact]
    public async Task Leaves_zero_brightness_when_a_color_is_chosen()
    {
        var controller = await ConnectAsync(new FakeController());
        await _session.SetBrightnessAsync(0);

        await _session.SetColorAsync(Green.Color);

        Assert.Equal(Green, controller.SentLights[^1]);
    }

    [Fact]
    public async Task Skips_the_colors_in_between_while_a_command_is_being_sent()
    {
        var controller = await ConnectAsync(new FakeController());
        controller.SentLights.Clear();
        var sending = new TaskCompletionSource();
        controller.SendingTime = sending.Task;

        Task[] changes = [_session.SetColorAsync(new(1, 0, 0)), _session.SetColorAsync(new(2, 0, 0)), _session.SetColorAsync(new(3, 0, 0))];
        sending.SetResult();
        await Task.WhenAll(changes);

        Assert.Equal([1, 3], controller.SentLights.Select(light => (int)light.Color.Red));
    }

    [Fact]
    public async Task Blinks_for_ten_seconds_when_the_battery_gets_low()
    {
        var controller = await ConnectAsync(new FakeController());
        controller.Battery = new(15, ChargeState.OnBattery);

        await _session.RefreshBatteryAsync();
        Assert.Equal(LightCommand.LowBattery, controller.SentLights[^1]);
        Assert.Equal(NoticeKind.LowBattery, _notices[^1].Kind);

        _time.Advance(AppSession.WarningDuration);
        Assert.Equal(Cyan, controller.SentLights[^1]);
    }

    [Fact]
    public async Task Warns_again_only_at_a_lower_step()
    {
        var controller = await ConnectAsync(new FakeController());

        foreach (int percent in new[] { 15, 15, 5, 5 })
        {
            controller.Battery = new(percent, ChargeState.OnBattery);
            await _session.RefreshBatteryAsync();
            _time.Advance(AppSession.WarningDuration);
        }

        Assert.Equal(2, _notices.Count(notice => notice.Kind == NoticeKind.LowBattery));
    }

    [Fact]
    public async Task Does_not_warn_when_the_setting_is_off()
    {
        var controller = await ConnectAsync(new FakeController());
        _session.ChangeSettings(settings => settings with { WarnsLowBattery = false });
        controller.Battery = new(5, ChargeState.OnBattery);

        await _session.RefreshBatteryAsync();

        Assert.DoesNotContain(LightCommand.LowBattery, controller.SentLights);
    }

    [Fact]
    public async Task Keeps_blinking_when_the_window_opens()
    {
        var controller = await ConnectAsync(new FakeController());
        controller.Battery = new(15, ChargeState.OnBattery);
        await _session.RefreshBatteryAsync();

        await _session.ReapplyLightAsync();

        Assert.Equal(LightCommand.LowBattery, controller.SentLights[^1]);
    }

    [Fact]
    public async Task Stops_blinking_when_a_color_is_chosen()
    {
        var controller = await ConnectAsync(new FakeController());
        controller.Battery = new(15, ChargeState.OnBattery);
        await _session.RefreshBatteryAsync();

        await _session.SetColorAsync(Green.Color);
        int sent = controller.SentLights.Count;
        _time.Advance(AppSession.WarningDuration);

        Assert.Equal(Green, controller.SentLights[^1]);
        Assert.Equal(sent, controller.SentLights.Count);
    }

    [Fact]
    public async Task Shows_no_level_when_a_reading_fails()
    {
        var controller = await ConnectAsync(new FakeController());
        controller.Battery = null;

        await _session.RefreshBatteryAsync();

        Assert.Equal(new ControllerStatus(ConnectionType.Bluetooth), _session.Controller);
    }

    [Fact]
    public async Task Reports_a_controller_held_by_another_app()
    {
        await ConnectAsync(new FakeController { AcceptsCommands = false });

        Assert.False(_session.Controller?.IsAvailable);
    }

    [Theory]
    [InlineData(ConnectionType.Bluetooth, ChargeState.OnBattery, true)]
    [InlineData(ConnectionType.Bluetooth, ChargeState.Charging, false)]
    [InlineData(ConnectionType.Usb, ChargeState.Charging, false)]
    public async Task Turns_off_only_a_controller_on_battery(ConnectionType connection, ChargeState power, bool expected)
    {
        var controller = await ConnectAsync(new FakeController(connection: connection) { Battery = new(55, power) });

        await _session.TurnOffAsync();

        Assert.Equal(expected, controller.WasTurnedOff);
    }

    private async Task<FakeController> ConnectAsync(FakeController controller)
    {
        await AdvancePastConnectionAsync(_session.AddAsync(controller));
        return controller;
    }

    private async Task AdvancePastConnectionAsync(Task connecting)
    {
        foreach (var delay in AppSession.ConnectionDelays)
            _time.Advance(delay);
        await connecting;
    }
}

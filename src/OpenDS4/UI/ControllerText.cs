using System.Globalization;
using OpenDS4.Core.Controllers;
using OpenDS4.Core.Lighting;
using OpenDS4.Core.Session;
using OpenDS4.Localization;

namespace OpenDS4.UI;

/// <summary>How the app words the state of the controller.</summary>
internal static class ControllerText
{
    public const string ControllerName = "DualShock 4";

    public static string Headline(ControllerStatus? controller) => controller switch
    {
        null => Strings.NoController,
        { Battery: { Charge: not ChargeState.Unknown } battery } => $"{battery.Percent}%",
        _ => "--%"
    };

    public static string Detail(ControllerStatus? controller)
    {
        if (controller is null)
            return Strings.PressHomeToConnect;
        if (!controller.IsAvailable)
            return Strings.InUseByAnotherApp;

        string connection = NameOf(controller.Connection);
        return controller.Battery is { } battery ? Format(DetailFormat(battery), connection) : connection;
    }

    public static string Summary(ControllerStatus? controller) => controller is null
        ? $"OpenDS4: {Strings.NoController}"
        : $"{ControllerName}: {Describe(controller.Connection, controller.Battery)}";

    public static (string Title, string Text) Message(Notice notice) => notice.Kind switch
    {
        NoticeKind.LowBattery => (Format(Strings.BatteryLow, notice.Battery?.Percent ?? 0), Strings.ChargeSoon),
        NoticeKind.Connected => (Strings.ControllerConnected, Describe(notice.Connection, notice.Battery)),
        _ => (Strings.ControllerDisconnected, NameOf(notice.Connection))
    };

    public static string NameOf(LightPresetName preset) => preset switch
    {
        LightPresetName.Cyan => Strings.Cyan,
        LightPresetName.Blue => Strings.Blue,
        LightPresetName.Purple => Strings.Purple,
        LightPresetName.Pink => Strings.Pink,
        LightPresetName.Red => Strings.Red,
        LightPresetName.Orange => Strings.Orange,
        LightPresetName.Green => Strings.Green,
        _ => Strings.White
    };

    public static string Format(string format, params object[] values) => string.Format(CultureInfo.CurrentCulture, format, values);

    private static string Describe(ConnectionType connection, BatteryStatus? battery) => battery is { } reading
        ? Format(Strings.PercentAndConnection, reading.Percent, NameOf(connection))
        : NameOf(connection);

    private static string DetailFormat(BatteryStatus battery) => battery.Charge switch
    {
        ChargeState.Charging => Strings.Charging,
        ChargeState.Full => Strings.FullyCharged,
        ChargeState.Unknown => Strings.ChargingError,
        _ => LowBatteryAlarm.IsLow(battery) ? Strings.LowBattery : Strings.OnBattery
    };

    private static string NameOf(ConnectionType connection) => connection == ConnectionType.Bluetooth ? Strings.Bluetooth : Strings.Usb;
}

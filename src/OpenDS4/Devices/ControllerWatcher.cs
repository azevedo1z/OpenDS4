using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using OpenDS4.Core.Controllers;
using OpenDS4.Native;

namespace OpenDS4.Devices;

/// <summary>Reports controllers as Windows announces them, with no timer. The events arrive on the given context.</summary>
internal sealed class ControllerWatcher : IDisposable
{
    private readonly SynchronizationContext _context;

    // Windows keeps calling this delegate, so it must live as long as the registration.
    private readonly ConfigurationManager.NotifyCallback _callback;
    private nint _registration;

    public ControllerWatcher(SynchronizationContext context)
    {
        _context = context;
        _callback = OnDeviceChange;
    }

    public event Action<string>? Arrived;

    public event Action<string>? Removed;

    /// <summary>Watches first and lists second, so a controller that connects in between is not missed.</summary>
    public void Start()
    {
        Hid.GetHidGuid(out var hidClass);
        var filter = new ConfigurationManager.NotifyFilter { Size = Unsafe.SizeOf<ConfigurationManager.NotifyFilter>(), InterfaceClass = hidClass };
        int result = ConfigurationManager.RegisterNotification(filter, 0, Marshal.GetFunctionPointerForDelegate(_callback), out _registration);
        if (result != ConfigurationManager.Success)
            throw new InvalidOperationException($"Windows refused to announce device changes (error {result}).");

        foreach (string path in ListInterfaces(hidClass).Where(DualShock4Path.IsDualShock4))
            Arrived?.Invoke(path);
    }

    public void Dispose()
    {
        if (_registration == 0)
            return;

        _ = ConfigurationManager.UnregisterNotification(_registration);
        _registration = 0;
    }

    private static string[] ListInterfaces(Guid interfaceClass)
    {
        if (ConfigurationManager.GetInterfaceListSize(out int length, interfaceClass, 0, 0) != ConfigurationManager.Success)
            return [];

        var buffer = new char[length];
        var characters = MemoryMarshal.Cast<char, ushort>(buffer.AsSpan());
        return ConfigurationManager.GetInterfaceList(interfaceClass, 0, characters, length, 0) == ConfigurationManager.Success
            ? new string(buffer).Split('\0', StringSplitOptions.RemoveEmptyEntries)
            : [];
    }

    private int OnDeviceChange(nint registration, nint context, int action, nint eventData, int eventDataSize)
    {
        if (action is not (ConfigurationManager.InterfaceArrival or ConfigurationManager.InterfaceRemoval))
            return ConfigurationManager.Success;

        string? path = Marshal.PtrToStringUni(eventData + ConfigurationManager.EventPathOffset);
        if (path is null || !DualShock4Path.IsDualShock4(path))
            return ConfigurationManager.Success;

        bool isArrival = action == ConfigurationManager.InterfaceArrival;
        _context.Post(_ => (isArrival ? Arrived : Removed)?.Invoke(path), null);
        return ConfigurationManager.Success;
    }
}

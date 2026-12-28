using OpenDS4.Native;

namespace OpenDS4.Platform;

/// <summary>Keeps one copy of the app running. A second one asks the first to open its window.</summary>
internal sealed class SingleInstance : IDisposable
{
    private readonly EventWaitHandle _openRequest;
    private RegisteredWaitHandle? _wait;

    public SingleInstance(string appName)
    {
        _openRequest = new(initialState: false, EventResetMode.AutoReset, $@"Local\{appName}.OpenWindow", out bool isNew);
        IsFirst = isNew;
    }

    public bool IsFirst { get; }

    public void AskFirstToOpen()
    {
        // Windows lets only the app in front show a window over the others. This passes that right on.
        Shell.AllowSetForegroundWindow(Shell.AnyProcess);
        _openRequest.Set();
    }

    public void WhenAskedToOpen(SynchronizationContext context, Action open) =>
        _wait = ThreadPool.RegisterWaitForSingleObject(
            _openRequest, (_, _) => context.Post(_ => open(), null), null, Timeout.Infinite, executeOnlyOnce: false);

    public void Dispose()
    {
        _wait?.Unregister(null);
        _openRequest.Dispose();
    }
}

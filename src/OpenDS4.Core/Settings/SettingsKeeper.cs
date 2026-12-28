namespace OpenDS4.Core.Settings;

/// <summary>Holds the settings in use and saves them shortly after the last change, so dragging a slider writes the file once.</summary>
public sealed class SettingsKeeper : IDisposable
{
    public static readonly TimeSpan SaveDelay = TimeSpan.FromMilliseconds(500);

    private readonly SettingsStore _store;
    private readonly ITimer _timer;
    private AppSettings _saved;

    public SettingsKeeper(SettingsStore store, TimeProvider time)
    {
        _store = store;
        Current = _saved = store.Load();
        _timer = time.CreateTimer(_ => Save(), null, Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);
    }

    public AppSettings Current { get; private set; }

    /// <summary>Returns false when the change leaves the settings as they were.</summary>
    public bool Change(Func<AppSettings, AppSettings> change)
    {
        var changed = change(Current);
        if (changed == Current)
            return false;

        Current = changed;
        _timer.Change(SaveDelay, Timeout.InfiniteTimeSpan);
        return true;
    }

    public void Dispose()
    {
        _timer.Dispose();
        Save();
    }

    private void Save()
    {
        var settings = Current;
        if (settings == _saved)
            return;

        try
        {
            _store.Save(settings);
            _saved = settings;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            // The next change or the end of the app tries again.
        }
    }
}

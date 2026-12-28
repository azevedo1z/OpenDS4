using System.Globalization;

namespace OpenDS4.Core.Diagnostics;

/// <summary>
/// Writes the errors that the app survives to a small text file, so there is something to read when a feature does not work.
/// Safe to use from any thread.
/// </summary>
public sealed class ErrorLog(string path, TimeProvider time)
{
    public const int LargestFile = 64 * 1024;

    /// <summary>An error that repeats within this time is written once, because a slider sends many commands per second.</summary>
    public static readonly TimeSpan RepeatInterval = TimeSpan.FromMinutes(1);

    private readonly Lock _lock = new();
    private string? _lastMessage;
    private long _lastWrite;

    /// <summary>The older errors, kept until the file fills up again.</summary>
    public string OlderPath { get; } = path + ".old";

    public void Write(string message)
    {
        lock (_lock)
        {
            if (message == _lastMessage && time.GetElapsedTime(_lastWrite) < RepeatInterval)
                return;

            _lastMessage = message;
            _lastWrite = time.GetTimestamp();
            try
            {
                Append(string.Create(CultureInfo.InvariantCulture, $"{time.GetLocalNow():yyyy-MM-dd HH:mm:ss} {message}\n"));
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            {
                // The app works the same without its log.
            }
        }
    }

    private void Append(string line)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        if (new FileInfo(path) is { Exists: true, Length: >= LargestFile })
            File.Move(path, OlderPath, overwrite: true);
        File.AppendAllText(path, line);
    }
}

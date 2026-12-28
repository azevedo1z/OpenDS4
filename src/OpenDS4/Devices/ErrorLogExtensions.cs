using OpenDS4.Core.Controllers;
using OpenDS4.Core.Diagnostics;

namespace OpenDS4.Devices;

internal static class ErrorLogExtensions
{
    /// <summary>The code matters more than the text, which Windows writes in the language of the user.</summary>
    public static void WriteFailure(this ErrorLog log, ConnectionType connection, string operation, Exception error)
    {
        string reason = error is OperationCanceledException ? "no answer in time" : $"{error.Message} (0x{error.HResult:X8})";
        log.Write($"{connection}: could not {operation}: {reason}");
    }
}

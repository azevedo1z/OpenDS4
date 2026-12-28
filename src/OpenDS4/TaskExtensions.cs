namespace OpenDS4;

internal static class TaskExtensions
{
    /// <summary>Runs a task that nobody waits for. An unexpected error still reaches the app instead of being lost.</summary>
    public static async void Forget(this Task task) => await task;
}

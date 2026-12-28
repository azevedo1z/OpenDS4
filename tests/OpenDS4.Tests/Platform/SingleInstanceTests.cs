using OpenDS4.Platform;

namespace OpenDS4.Tests.Platform;

public class SingleInstanceTests
{
    [Fact]
    public async Task The_second_copy_asks_the_first_to_open()
    {
        string appName = Guid.NewGuid().ToString();
        var opened = new TaskCompletionSource();
        using var first = new SingleInstance(appName);
        first.WhenAskedToOpen(new SynchronizationContext(), opened.SetResult);

        using var second = new SingleInstance(appName);
        second.AskFirstToOpen();

        Assert.True(first.IsFirst);
        Assert.False(second.IsFirst);
        await opened.Task.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken);
    }
}

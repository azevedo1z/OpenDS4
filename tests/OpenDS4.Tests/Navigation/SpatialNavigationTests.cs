using System.Drawing;
using OpenDS4.Core.Navigation;

namespace OpenDS4.Tests.Navigation;

public class SpatialNavigationTests
{
    // A row of three buttons above a wide slider, with a small button at the top right.
    private static readonly Rectangle[] Layout =
    [
        new(100, 100, 40, 40),
        new(200, 100, 40, 40),
        new(300, 100, 40, 40),
        new(100, 200, 240, 20),
        new(330, 10, 30, 30)
    ];

    [Theory]
    [InlineData(0, NavigationAction.Right, 1)]
    [InlineData(1, NavigationAction.Right, 2)]
    [InlineData(2, NavigationAction.Left, 1)]
    [InlineData(0, NavigationAction.Down, 3)]
    [InlineData(2, NavigationAction.Down, 3)]
    [InlineData(3, NavigationAction.Up, 1)]
    [InlineData(2, NavigationAction.Up, 4)]
    [InlineData(4, NavigationAction.Down, 2)]
    [InlineData(3, NavigationAction.Down, SpatialNavigation.NotFound)]
    [InlineData(2, NavigationAction.Right, SpatialNavigation.NotFound)]
    [InlineData(0, NavigationAction.Left, SpatialNavigation.NotFound)]
    public void Moves_to_the_control_in_that_direction(int from, NavigationAction direction, int expected) =>
        Assert.Equal(expected, SpatialNavigation.FindNext(Layout[from], Layout, direction));

    [Fact]
    public void Goes_down_to_the_next_row_even_when_it_is_off_to_the_side()
    {
        var backButton = new Rectangle(0, 0, 30, 30);
        Rectangle[] rows = [new(0, 100, 400, 40), new(300, 50, 60, 40)];

        Assert.Equal(1, SpatialNavigation.FindNext(backButton, rows, NavigationAction.Down));
    }
}

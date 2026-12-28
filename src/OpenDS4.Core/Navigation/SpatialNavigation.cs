using System.Drawing;

namespace OpenDS4.Core.Navigation;

/// <summary>
/// Finds the control that a direction leads to, by position on the screen.
/// Up and down go to the next row, even when it is off to the side. Left and right never leave the row.
/// </summary>
public static class SpatialNavigation
{
    public const int NotFound = -1;

    private const double PenaltyForLeavingColumn = 0.1;
    private const double TieBreaker = 0.1;

    public static int FindNext(Rectangle from, IReadOnlyList<Rectangle> candidates, NavigationAction direction)
    {
        int best = NotFound;
        double bestDistance = double.MaxValue;
        for (int i = 0; i < candidates.Count; i++)
        {
            double distance = Distance(from, candidates[i], direction);
            if (distance >= bestDistance)
                continue;

            best = i;
            bestDistance = distance;
        }

        return best;
    }

    private static double Distance(Rectangle from, Rectangle to, NavigationAction direction)
    {
        double right = CenterX(to) - CenterX(from);
        double down = CenterY(to) - CenterY(from);
        bool isSameRow = Gap(from.Top, from.Bottom, to.Top, to.Bottom) == 0;
        double ahead = direction switch
        {
            NavigationAction.Up => -down,
            NavigationAction.Down => down,
            NavigationAction.Left => isSameRow ? -right : 0,
            NavigationAction.Right => isSameRow ? right : 0,
            _ => throw new ArgumentOutOfRangeException(nameof(direction), direction, "Only the four directions lead somewhere.")
        };
        if (ahead <= 0)
            return double.MaxValue;

        double columnGap = Gap(from.Left, from.Right, to.Left, to.Right);
        double offset = direction is NavigationAction.Up or NavigationAction.Down ? right : down;
        return ahead + (columnGap * PenaltyForLeavingColumn) + (Math.Abs(offset) * TieBreaker);
    }

    /// <summary>Space between two ranges, or 0 when they overlap.</summary>
    private static double Gap(int start, int end, int otherStart, int otherEnd) => Math.Max(0, Math.Max(otherStart - end, start - otherEnd));

    private static double CenterX(Rectangle area) => area.Left + (area.Width / 2.0);

    private static double CenterY(Rectangle area) => area.Top + (area.Height / 2.0);
}

using OpenDS4.UI.Drawing;

namespace OpenDS4.UI.Controls;

/// <summary>Where a row is in its card, which decides the corners it rounds.</summary>
internal enum CardPosition
{
    First,
    Middle,
    Last
}

/// <summary>The background and title that all settings rows share.</summary>
internal static class CardRow
{
    private const float Radius = 6;

    public static void DrawCardRow(this Graphics graphics, RectangleF area, CardPosition position, string title, Palette palette)
    {
        // The card is drawn past the row on the sides where it continues, and the row cuts the rest.
        float above = position == CardPosition.First ? 0 : Radius * 2;
        float below = position == CardPosition.Last ? 0 : Radius * 2;
        var card = new RectangleF(0.5f, 0.5f - above, area.Width - 1, area.Height - 1 + above + below);
        graphics.FillRounded(palette.Card, card, Radius);
        graphics.DrawRounded(palette.Line, card, Radius);
        if (position != CardPosition.First)
            graphics.DrawLines(palette.Line, 1, new(0.5f, 0.5f), new(area.Width - 0.5f, 0.5f));
        graphics.DrawText(title, 16, (area.Height / 2) + 5, new(13.5f, palette.Text));
    }
}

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
        var card = new RectangleF(0, -above, area.Width, area.Height + above + below);
        graphics.FillRounded(palette.Card, card, Radius);
        graphics.DrawRounded(palette.Line, card, Radius);
        if (position != CardPosition.First)
            graphics.FillRounded(palette.Line, new(0, 0, area.Width, 1), 0);
        graphics.DrawText(title, 16, (area.Height / 2) + 5, new(13.5f, palette.Text));
    }
}

using OpenDS4.UI.Drawing;

namespace OpenDS4.UI.Controls;

/// <summary>A settings row where one of a few options is chosen.</summary>
internal sealed class ChoiceRow : DrawnPanel
{
    private const int SegmentWidth = 70;
    private const int WellHeight = 30;
    private const int WellPadding = 3;
    private const int RightMargin = 16;

    private readonly string _title;
    private readonly CardPosition _position;
    private readonly Rectangle _well;
    private readonly SegmentButton[] _segments;

    public ChoiceRow(string title, CardPosition position, Rectangle designBounds, IReadOnlyCollection<string> options, Action<int> chosen)
    {
        _title = title;
        _position = position;
        DesignBounds = designBounds;
        AccessibleName = title;
        AccessibleRole = AccessibleRole.Grouping;

        int width = SegmentWidth * options.Count;
        _well = new(designBounds.Width - RightMargin - width, (designBounds.Height - WellHeight) / 2, width, WellHeight);
        _segments = [.. options.Select((option, index) => new SegmentButton(option, () => chosen(index)) { DesignBounds = SegmentArea(index) })];
        Controls.AddRange(_segments);
    }

    public void Choose(int index)
    {
        for (int i = 0; i < _segments.Length; i++)
            _segments[i].IsChecked = i == index;
    }

    protected override void Draw(Graphics graphics)
    {
        const float Radius = 6;
        graphics.DrawCardRow(Area, _position, _title, Palette);
        graphics.FillRounded(Palette.Well, _well, Radius);
        graphics.DrawRounded(Palette.Line, _well, Radius);
    }

    private Rectangle SegmentArea(int index)
    {
        var segment = new Rectangle(_well.Left + (index * SegmentWidth), _well.Top, SegmentWidth, WellHeight);
        return Rectangle.Inflate(segment, -WellPadding, -WellPadding);
    }
}

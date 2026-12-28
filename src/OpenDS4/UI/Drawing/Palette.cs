namespace OpenDS4.UI.Drawing;

/// <summary>The colors of one theme.</summary>
internal sealed record Palette
{
    public static readonly Palette Dark = new()
    {
        Panel = Rgb(0x202428),
        Card = Rgb(0x2B3036),
        Line = Rgb(0x3A4048),
        Text = Rgb(0xFFFFFF),
        MutedText = Rgb(0xB4BCC6),
        Accent = Rgb(0x4CC2FF),
        OnAccent = Rgb(0x06222F),
        Track = Rgb(0x59616B),
        Hover = Rgb(0x363C44),
        Danger = Rgb(0xFF6B6B),
        Good = Rgb(0x5FD38A),
        Well = Rgb(0x15181B),
        ArtBody = Rgb(0x343B43),
        ArtPart = Rgb(0x1E2226),
        ArtInner = Rgb(0x2C3238),
        ArtEdge = Rgb(0x4B545E)
    };

    public static readonly Palette Light = new()
    {
        Panel = Rgb(0xF7F8FA),
        Card = Rgb(0xFFFFFF),
        Line = Rgb(0xD9DEE4),
        Text = Rgb(0x1A1D21),
        MutedText = Rgb(0x565E68),
        Accent = Rgb(0x0067C0),
        OnAccent = Rgb(0xFFFFFF),
        Track = Rgb(0x8A939D),
        Hover = Rgb(0xECEFF2),
        Danger = Rgb(0xC42B1C),
        Good = Rgb(0x0F7B3F),
        Well = Rgb(0xE9ECF0),
        ArtBody = Rgb(0xCDD4DB),
        ArtPart = Rgb(0x7C8690),
        ArtInner = Rgb(0xA3ACB5),
        ArtEdge = Rgb(0xA9B2BB)
    };

    public required Color Panel { get; init; }

    public required Color Card { get; init; }

    public required Color Line { get; init; }

    public required Color Text { get; init; }

    public required Color MutedText { get; init; }

    public required Color Accent { get; init; }

    public required Color OnAccent { get; init; }

    public required Color Track { get; init; }

    public required Color Hover { get; init; }

    public required Color Danger { get; init; }

    public required Color Good { get; init; }

    /// <summary>Background of something set into a card.</summary>
    public required Color Well { get; init; }

    public required Color ArtBody { get; init; }

    public required Color ArtPart { get; init; }

    public required Color ArtInner { get; init; }

    public required Color ArtEdge { get; init; }

    /// <summary>The color as it looks on a disabled control.</summary>
    public Color Fade(Color color)
    {
        const float Strength = 0.35f;
        return Color.FromArgb(Mix(color.R, Panel.R), Mix(color.G, Panel.G), Mix(color.B, Panel.B));

        static int Mix(byte front, byte back) => (int)((front * Strength) + (back * (1 - Strength)));
    }

    private static Color Rgb(int value) => Color.FromArgb(value >> 16, (value >> 8) & 0xFF, value & 0xFF);
}

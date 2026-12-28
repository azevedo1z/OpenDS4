namespace OpenDS4.UI.Drawing;

internal enum TextAlign
{
    Left,
    Center,
    Right
}

internal enum TextWeight
{
    Regular,
    SemiBold
}

/// <param name="Size">Height of the letters in design units.</param>
/// <param name="Color">Color of the letters.</param>
internal readonly record struct TextStyle(float Size, Color Color)
{
    public TextWeight Weight { get; init; } = TextWeight.Regular;

    public TextAlign Align { get; init; } = TextAlign.Left;
}

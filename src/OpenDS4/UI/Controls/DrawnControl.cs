using OpenDS4.UI.Drawing;

namespace OpenDS4.UI.Controls;

/// <summary>A control that draws itself in design units: pixels at 100% scale.</summary>
internal abstract class DrawnControl : Control
{
    public const float DesignDpi = 96;

    protected DrawnControl()
    {
        SetStyle(
            ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.Opaque, true);
    }

    /// <summary>Position and size in design units.</summary>
    public Rectangle DesignBounds { get; set; }

    protected Palette Palette => Window?.Palette ?? Palette.Dark;

    protected virtual Color Background => Palette.Panel;

    /// <summary>The own area in design units, starting at (0, 0).</summary>
    protected RectangleF Area => new(0, 0, DesignBounds.Width, DesignBounds.Height);

    /// <summary>Screen pixels per design unit.</summary>
    protected float DesignScale { get; private set; } = 1;

    protected IThemedWindow? Window => TopLevelControl as IThemedWindow;

    /// <summary>Moves this control and the ones inside it to their places at this scale.</summary>
    public void ApplyScale(float scale)
    {
        DesignScale = scale;
        Bounds = new(Scaled(DesignBounds.X), Scaled(DesignBounds.Y), Scaled(DesignBounds.Width), Scaled(DesignBounds.Height));
        foreach (var child in Controls.OfType<DrawnControl>())
            child.ApplyScale(scale);

        int Scaled(int value) => (int)MathF.Round(value * scale);
    }

    /// <summary>Draws the control in design units.</summary>
    protected virtual void Render(Graphics graphics)
    {
        graphics.UseHighQuality();
        using (var brush = new SolidBrush(Background))
            graphics.FillRectangle(brush, Area);
        Draw(graphics);
    }

    protected abstract void Draw(Graphics graphics);

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.ScaleTransform(DesignScale, DesignScale);
        Render(e.Graphics);
    }
}

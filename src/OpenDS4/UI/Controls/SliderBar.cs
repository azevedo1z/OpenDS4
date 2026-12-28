namespace OpenDS4.UI.Controls;

/// <summary>A bar with a thumb that is dragged, or moved in steps with the keyboard or the controller.</summary>
internal abstract class SliderBar(string caption, Action<double> changed) : FocusableControl(caption, AccessibleRole.Slider)
{
    /// <summary>From 0 to 1.</summary>
    public double Value
    {
        get;
        set
        {
            double limited = Math.Clamp(value, 0, 1);
            if (field == limited)
                return;

            field = limited;
            Invalidate();
        }
    }

    /// <summary>The line that the thumb travels on.</summary>
    protected abstract RectangleF Track { get; }

    protected abstract double StepSize { get; }

    protected float ThumbX => Track.Left + (float)(Track.Width * Value);

    /// <param name="direction">1 to the right, -1 to the left.</param>
    public void Step(int direction) => ChangeTo(Value + (StepSize * direction));

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        FollowMouse(e);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        FollowMouse(e);
    }

    protected override AccessibleObject CreateAccessibilityInstance() => new SliderAccessibleObject(this);

    private void FollowMouse(MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
            ChangeTo(((e.X / DesignScale) - Track.Left) / Track.Width);
    }

    private void ChangeTo(double value)
    {
        double previous = Value;
        Value = value;
        if (Value != previous)
            changed(Value);
    }

    private sealed class SliderAccessibleObject(SliderBar slider) : ControlAccessibleObject(slider)
    {
        public override string Value => $"{slider.Value:P0}";
    }
}

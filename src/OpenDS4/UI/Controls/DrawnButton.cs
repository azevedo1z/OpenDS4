namespace OpenDS4.UI.Controls;

/// <summary>A drawn control that acts when it is clicked, or selected with the keyboard or the controller.</summary>
internal abstract class DrawnButton(string caption, AccessibleRole role, Action activated) : FocusableControl(caption, role)
{
    /// <summary>The button was used while <see cref="BlockedReason"/> is set.</summary>
    public event Action? Refused;

    /// <summary>
    /// Why the button does nothing right now, or null when it works. A disabled button gets no mouse and no focus,
    /// so it could not show the reason.
    /// </summary>
    public string? BlockedReason
    {
        get;
        set
        {
            if (field == value)
                return;

            field = value;
            AccessibleDescription = value;
            Invalidate();
        }
    }

    protected override bool IsUsable => base.IsUsable && BlockedReason is null;

    /// <summary>What screen readers say besides the name, such as "checked".</summary>
    protected virtual AccessibleStates AccessibleState => AccessibleStates.None;

    public void Activate()
    {
        if (IsUsable)
            activated();
        else if (Enabled)
            Refused?.Invoke();
    }

    protected override void OnClick(EventArgs e)
    {
        base.OnClick(e);
        Activate();
    }

    protected override AccessibleObject CreateAccessibilityInstance() => new ButtonAccessibleObject(this);

    private sealed class ButtonAccessibleObject(DrawnButton button) : ControlAccessibleObject(button)
    {
        public override AccessibleStates State =>
            base.State | button.AccessibleState | (button.IsUsable ? AccessibleStates.None : AccessibleStates.Unavailable);

        public override void DoDefaultAction() => button.Activate();
    }
}

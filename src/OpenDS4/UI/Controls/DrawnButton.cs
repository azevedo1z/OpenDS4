namespace OpenDS4.UI.Controls;

/// <summary>A drawn control that acts when it is clicked, or selected with the keyboard or the controller.</summary>
internal abstract class DrawnButton(string caption, AccessibleRole role, Action activated) : FocusableControl(caption, role)
{
    /// <summary>What screen readers say besides the name, such as "checked".</summary>
    protected virtual AccessibleStates AccessibleState => AccessibleStates.None;

    public void Activate()
    {
        if (Enabled)
            activated();
    }

    protected override void OnClick(EventArgs e)
    {
        base.OnClick(e);
        Activate();
    }

    protected override AccessibleObject CreateAccessibilityInstance() => new ButtonAccessibleObject(this);

    private sealed class ButtonAccessibleObject(DrawnButton button) : ControlAccessibleObject(button)
    {
        public override AccessibleStates State => base.State | button.AccessibleState;

        public override void DoDefaultAction() => button.Activate();
    }
}

namespace OpenDS4.UI.Controls;

/// <summary>A button that shows whether its option is on.</summary>
internal abstract class CheckableButton(string caption, AccessibleRole role, Action activated) : DrawnButton(caption, role, activated)
{
    public bool IsChecked
    {
        get;
        set
        {
            if (field == value)
                return;

            field = value;
            Invalidate();
        }
    }

    protected override AccessibleStates AccessibleState => IsChecked ? AccessibleStates.Checked : AccessibleStates.None;
}

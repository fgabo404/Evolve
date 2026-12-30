// Tracks transient sidebar editing, dropdowns and scrolling independently of native OpenTK events.
// Owns no world configuration or generation progress; shared layout supplies all hit bounds.
using Evolve.Definitions.WorldGeneration;

namespace Evolve.Game;

internal sealed class LaboratoryUiState
{
    private Evolve.Engine.WorldGeneration.Layers.Elevation.ElevationData? inspectedElevation;
    private int? inspectedCell;
    private ElevationCellInspection? elevationInspection;
    public bool TechnicalDetailsExpanded { get; private set; }

    // Expansion is transient UI state. New publications or leaving final Elevation restore the collapsed default.
    public ElevationCellInspection? InspectElevation(LaboratorySession session)
    {
        if (!ElevationCellInspection.IsAvailable(session))
        {
            inspectedElevation = null; inspectedCell = null; elevationInspection = null; TechnicalDetailsExpanded = false;
            return null;
        }
        if (!ReferenceEquals(inspectedElevation, session.Elevation)) TechnicalDetailsExpanded = false;
        if (!ReferenceEquals(inspectedElevation, session.Elevation) || inspectedCell != session.SelectedCell)
        {
            elevationInspection = ElevationCellInspection.Create(session);
            inspectedElevation = session.Elevation; inspectedCell = session.SelectedCell;
        }
        return elevationInspection;
    }

    public void ToggleTechnicalDetails() { if (elevationInspection is not null) TechnicalDetailsExpanded = !TechnicalDetailsExpanded; }
    public bool EditingSeed { get; set; }
    public LaboratoryAction? Dropdown { get; private set; }
    public double Scroll { get; private set; }
    public int HighlightedOption { get; private set; }
    public int FirstOption { get; private set; }
    public int OptionCount => Dropdown switch
    {
        LaboratoryAction.Size => Enum.GetValues<MapSize>().Length,
        LaboratoryAction.WorldType => Enum.GetValues<WorldType>().Length,
        LaboratoryAction.View => LaboratorySession.ViewOptionCount,
        _ => 0
    };

    public void Toggle(LaboratoryAction action)
    {
        if (action is not (LaboratoryAction.Size or LaboratoryAction.WorldType or LaboratoryAction.View))
            throw new ArgumentOutOfRangeException(nameof(action));
        Dropdown = Dropdown == action ? null : action;
        HighlightedOption = 0;
        FirstOption = 0;
        EditingSeed = false;
    }

    public void CloseTransient() { Dropdown = null; EditingSeed = false; HighlightedOption = 0; FirstOption = 0; }
    public void Reset() { CloseTransient(); Scroll = 0; TechnicalDetailsExpanded = false; }
    public void MoveOption(int direction, LaboratoryLayout? layout = null)
    {
        if (OptionCount > 0) HighlightedOption = (HighlightedOption + direction % OptionCount + OptionCount) % OptionCount;
        if (layout is not null) EnsureVisible(layout);
    }

    public void EnsureVisible(LaboratoryLayout layout)
    {
        int visible = layout.VisibleOptions(OptionCount);
        if (HighlightedOption < FirstOption) FirstOption = HighlightedOption;
        if (HighlightedOption >= FirstOption + visible) FirstOption = HighlightedOption - visible + 1;
        FirstOption = Math.Clamp(FirstOption, 0, Math.Max(0, OptionCount - visible));
    }
    public void ScrollOptions(int direction, LaboratoryLayout layout)
    {
        int visible = layout.VisibleOptions(OptionCount);
        FirstOption = Math.Clamp(FirstOption + direction, 0, Math.Max(0, OptionCount - visible));
        HighlightedOption = Math.Clamp(HighlightedOption, FirstOption, Math.Min(OptionCount - 1, FirstOption + visible - 1));
    }
    public void HoverOption(int index)
    {
        if (index >= 0 && index < OptionCount) HighlightedOption = index;
    }
    public void ScrollBy(double pixels, LaboratoryLayout layout)
    {
        Scroll = Math.Clamp(layout.Scroll + pixels, 0, layout.MaximumScroll);
        CloseTransient();
    }

    public LaboratoryHit? HitTest(LaboratoryLayout layout, double x, double y) =>
        layout.HitTest(x, y, Dropdown, OptionCount, FirstOption);
}

// Synchronizes the real Laboratory layout and camera without refitting an unchanged published Grid.
// EvolveWindow and headless checks use this same controller for view transitions, reopening and resize.
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;

namespace Evolve.Game;

internal sealed class LaboratoryViewport
{
    private HexGridData? cameraGrid;
    public GridCamera Camera { get; } = new();

    public LaboratoryLayout Synchronize(LaboratorySession session, int width, int height, double scroll, double scale, LaboratoryUiState? ui = null)
    {
        session.RefreshPublishedData();
        var inspection = ui?.InspectElevation(session);
        var layout = new LaboratoryLayout(width, height, scroll, scale,
            session.SelectedView == GenerationStage.Tectonics,
            session.ShowingContinentalBase || session.SelectedView == GenerationStage.Landmasses, session.Landmass is not null, session.ShowingRelief,
            inspection is not null, ui?.TechnicalDetailsExpanded == true ? inspection?.TechnicalText : null);
        Camera.SetViewport(layout.Viewport);
        // Only a changed Grid identity warrants new spatial bounds and the initial fit.
        if (!ReferenceEquals(cameraGrid, session.Grid))
        {
            cameraGrid = session.Grid;
            if (cameraGrid is not null)
                Camera.SetBounds(GridVisualGeometry.Bounds(cameraGrid), GridVisualGeometry.PeriodWidth(cameraGrid));
        }
        return layout;
    }
}

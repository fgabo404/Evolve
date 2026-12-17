// Verifies the actual Laboratory session/viewport calibration flow without native graphics.
// Synthetic Landmass belongs only to the fixture; production publishes no provisional Elevation result.
using Evolve.Game;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Elevation;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

internal static class LaboratoryReliefChecks
{
    private static void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
    internal static void Lifecycle()
    {
        foreach (var type in new[] { WorldType.Pangea, WorldType.Continents, WorldType.Archipelagos })
        foreach (var size in Enum.GetValues<MapSize>())
        {
            var fixture = new LaboratoryLandmassChecks.FixtureLayer();
            var session = new LaboratorySession([new HexGridLayer(), new TectonicPlatesLayer(), fixture]);
            session.SetWorldType(type); session.SetSize(size); session.SetSeedText("17"); session.Open();
            Require(!session.SelectViewOption(13) && session.CreateSession() && session.RunNextStage() && session.RunNextStage() && session.RunNextStage(), "Calibration prerequisite gating failed.");
            var viewport = new LaboratoryViewport(); var layout = viewport.Synchronize(session, 1280, 720, 0, 1);
            session.SelectViewOption(12); var sharedBase = session.ContinentalBase; session.Select(0);
            var prior = Enumerable.Range(0, 3).Select(i => session.Context!.GetLayerData((GenerationStage)i)).ToArray();
            var request = session.Context!.Request; var grid = session.Grid; var tectonics = session.Tectonics; var landmass = session.Landmass;
            foreach (bool navigated in new[] { false, true })
            {
                if (navigated) { viewport.Camera.Pan(120, 45); viewport.Camera.Zoom(2, 600, 300); }
                var position = (viewport.Camera.CenterX, viewport.Camera.CenterY, viewport.Camera.Scale);
                foreach (var variant in Enum.GetValues<TectonicReliefVariant>())
                {
                    Require(session.SelectReliefVariant(variant), "Experimental variant rejected.");
                    foreach (int view in new[] { 13, 14, 15, 16, 12, 0, 1, 9, 13 })
                    {
                        Require(session.SelectViewOption(view), "Retained/calibration view unavailable.");
                        viewport.Synchronize(session, 1280, 720, 0, 1);
                        Require(position == (viewport.Camera.CenterX, viewport.Camera.CenterY, viewport.Camera.Scale) && session.SelectedCell == 0, "Actual viewport reset on calibration switch.");
                    }
                    var data = session.Relief!; var sample = data.GetSample(0);
                    Require(sample.ContinentalBase == sharedBase!.GetSample(0).Final && sample.PlateId == tectonics!.GetPlateId(0), "Inspector replaced Base or plate identity.");
                    if (variant == TectonicReliefVariant.Baseline) for (int cell = 0; cell < grid!.CellCount; cell++) Require(data.GetHeights(cell).Difference == 0, "BASELINE self difference nonzero.");
                    Require(ReferenceEquals(sharedBase, session.ContinentalBase) && session.DescribeSelection().Contains("PROVISIONAL"), "Shared Base or actual inspection missing.");
                    session.ReturnToMenu(); session.Open(); viewport.Synchronize(session, 1280, 720, 0, 1);
                    Require(ReferenceEquals(data, session.Relief) && position == (viewport.Camera.CenterX, viewport.Camera.CenterY, viewport.Camera.Scale), "Reopening rebuilt calibration.");
                    string cached = session.DescribeSelection();
                    for (int frame = 0; frame < 100; frame++) Require(ReferenceEquals(cached, session.DescribeSelection()), "Stable inspection was reformatted.");
                }
            }
            Require(fixture.Calls == 1 && ReferenceEquals(request, session.Context.Request) && ReferenceEquals(grid, session.Grid) && ReferenceEquals(tectonics, session.Tectonics) && ReferenceEquals(landmass, session.Landmass), "Calibration regenerated upstream data.");
            for (int stage = 0; stage < 3; stage++) Require(ReferenceEquals(prior[stage], session.Context.GetLayerData((GenerationStage)stage)), "Calibration replaced a publication.");
            Require(!session.CanAdvance && session.Context.GetLayerData(GenerationStage.Elevation) is null, "Provisional result escaped into CORE.");
            var runner = (WorldGenerationOrchestrator)typeof(LaboratorySession).GetField("orchestrator", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.GetValue(session)!;
            runner.RebuildFrom(session.Context, GenerationStage.Landmasses); viewport.Synchronize(session, 1280, 720, 0, 1);
            Require(session.Relief is null && !session.ShowingRelief && session.ContinentalBase is null, "Invalidated relief retained.");
            Require(session.RunNextStage() && session.SelectViewOption(16), "Relief did not recover from rebuild.");
            session.ClearSession(); viewport.Synchronize(session, 1280, 720, 0, 1); Require(session.Relief is null, "Cleared relief retained.");
        }
    }
    internal static void Scales()
    {
        Require(LaboratorySession.ViewOptionCount == 17 && TectonicReliefDisplay.Signed(-30, 30) != TectonicReliefDisplay.Signed(30, 30), "Fixed divergent scales collapsed.");
        Require(TectonicReliefDisplay.HeightColor(99) == TectonicReliefDisplay.HeightColor(120), "Display saturation changed numeric scale.");
        foreach (var view in Enum.GetValues<TectonicReliefView>()) Require(TectonicReliefDisplay.Color(view, 0, 0, 0) == ElevationVisualGeometry.Ocean, "Ocean identity changed.");
        Require(TectonicReliefDisplay.BoundaryColor(TectonicInteractionKind.Convergent) != TectonicReliefDisplay.BoundaryColor(TectonicInteractionKind.Divergent), "Alignment types indistinguishable.");
        foreach (double scale in new[] { 1d, 2d, 3d })
        {
            var layout = new LaboratoryLayout(1280, 720, 0, scale);
            if (layout.Control(LaboratoryAction.ReliefProfile).Y >= layout.SidebarClip.Y + layout.SidebarClip.Height)
                layout = new LaboratoryLayout(1280, 720, 180 * scale, scale);
            var profile = layout.Control(LaboratoryAction.ReliefProfile); var view = layout.Control(LaboratoryAction.View);
            Require(profile.Y >= view.Y + view.Height && layout.HitTest(profile.X + 1, profile.Y + 1)?.Action == LaboratoryAction.ReliefProfile, "Experimental selector drawing/hit bounds differ.");
        }
        var ui = new LaboratoryUiState(); ui.Toggle(LaboratoryAction.ReliefProfile); Require(ui.OptionCount == 3, "Wrong calibration dropdown.");
    }
}

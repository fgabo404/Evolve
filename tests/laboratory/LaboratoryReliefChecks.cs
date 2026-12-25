// Verifies consolidated BALANCED diagnostics through the actual Laboratory session and viewport without native graphics.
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
                foreach (int repeat in new[] { 0, 1 })
                {
                    foreach (int view in new[] { 13, 14, 15, 16, 17, 12, 0, 1, 9, 13 })
                    {
                        Require(session.SelectViewOption(view), "Retained/calibration view unavailable.");
                        viewport.Synchronize(session, 1280, 720, 0, 1);
                        Require(position == (viewport.Camera.CenterX, viewport.Camera.CenterY, viewport.Camera.Scale) && session.SelectedCell == 0, "Actual viewport reset on calibration switch.");
                    }
                    var data = session.Relief!;
                    Require(session.SelectViewOption(17), "Mantle alignment is unavailable.");
                    foreach (var profile in Enum.GetValues<MantleAdjustmentVariant>())
                    {
                        session.SelectMantleVariant(profile);
                        viewport.Synchronize(session, 1280, 720, 0, 1);
                        Require(ReferenceEquals(data, session.Relief) && (viewport.Camera.CenterX, viewport.Camera.CenterY, viewport.Camera.Scale) == position &&
                            session.SelectedCell == 0 && session.DescribeSelection().Contains("DELTA BASELINE"), "Mantle profile changed camera, inputs or inspection.");
                    }
                    session.SelectViewOption(13); var sample = data.GetSample(0);
                    Require(sample.ContinentalBase == sharedBase!.GetSample(0).Final && sample.PlateId == tectonics!.GetPlateId(0), "Inspector replaced Base or plate identity.");
                    Require(data.Variant == TectonicReliefVariant.Balanced, "Live relief is not selected BALANCED.");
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
            Require(session.RunNextStage() && session.SelectViewOption(15), "Relief did not recover from rebuild.");
            session.ClearSession(); viewport.Synchronize(session, 1280, 720, 0, 1); Require(session.Relief is null, "Cleared relief retained.");
        }
    }
    internal static void Scales()
    {
        Require(LaboratorySession.ViewOptionCount == 18 && TectonicReliefDisplay.Signed(-60, 60) != TectonicReliefDisplay.Signed(60, 60), "Fixed relief scale collapsed.");
        Require(TectonicReliefDisplay.HeightColor(99) == TectonicReliefDisplay.HeightColor(120), "Display saturation changed numeric scale.");
        foreach (var view in Enum.GetValues<TectonicReliefView>()) Require(TectonicReliefDisplay.Color(view, 0, 0) == ElevationVisualGeometry.Ocean, "Ocean identity changed.");
        Require(TectonicReliefDisplay.BoundaryColor(TectonicInteractionKind.Convergent) != TectonicReliefDisplay.BoundaryColor(TectonicInteractionKind.Divergent), "Alignment types indistinguishable.");
        Require(!Enum.GetNames<LaboratoryAction>().Contains("ReliefProfile") && !Enum.GetNames<TectonicReliefView>().Contains("Difference") &&
            typeof(LaboratorySession).GetMethod("SelectReliefVariant") is null && typeof(TectonicReliefDiagnostics).GetMethod("WithVariant") is null,
            "Experimental alternative APIs/controls remain public.");
        var layout = new LaboratoryLayout(1280, 720);
        var profile = layout.Control(LaboratoryAction.MantleProfile);
        var create = layout.Control(LaboratoryAction.Create);
        var fit = layout.Control(LaboratoryAction.Fit);
        Require(profile.Y + profile.Height < create.Y && create.Y + create.Height < fit.Y &&
            fit.Y == layout.Control(LaboratoryAction.Configure).Y &&
            layout.HitTest(fit.X + 2, fit.Y + 2)?.Action == LaboratoryAction.Fit,
            "Mantle profile and adjacent controls overlap or cannot be hit.");
        var empty = new LaboratorySession(); Require(!empty.SelectViewOption(18), "Removed difference view selectable.");
    }
}

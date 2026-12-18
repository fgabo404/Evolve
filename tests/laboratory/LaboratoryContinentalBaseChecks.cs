// Exercises consolidated Laboratory diagnostics through the same viewport controller used by EvolveWindow.
// Protects private profile switching, immutable publications, fixed colors and allocation-free stable inspection.
using Evolve.Game;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;
using Evolve.Engine.WorldGeneration.Layers.Elevation;

internal static class LaboratoryContinentalBaseChecks
{
    private static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }

    internal static void ProfilesAndLifecycle()
    {
        foreach (var type in new[] { WorldType.Pangea, WorldType.Continents, WorldType.Archipelagos })
        foreach (var size in Enum.GetValues<MapSize>())
        {
            var fixture = new LaboratoryLandmassChecks.FixtureLayer();
            var session = new LaboratorySession([new HexGridLayer(), new TectonicPlatesLayer(), fixture]);
            var viewport = new LaboratoryViewport();
            viewport.Synchronize(session, 1280, 720, 0, 1);
            Require(!session.SelectViewOption(LaboratorySession.DiagnosticOptionStart), "Diagnostics existed without Landmass.");
            session.SetWorldType(type); session.SetSize(size); session.SetSeedText("17"); session.Open();
            Require(session.CreateSession() && session.RunNextStage() && session.RunNextStage() && session.RunNextStage(), "Prerequisites failed.");
            var context = session.Context!; var request = context.Request;
            var grid = session.Grid!; var tectonics = session.Tectonics!; var landmass = session.Landmass!;
            var prior = Enum.GetValues<GenerationStage>().Take(3).Select(context.GetLayerData).ToArray();
            session.Select(0);
            viewport.Synchronize(session, 1280, 720, 0, 1);
            // This controller is the actual EvolveWindow synchronization path, not a disconnected camera fixture.
            var camera = viewport.Camera;
            foreach (bool navigated in new[] { false, true })
            {
                if (navigated) { camera.Pan(120, 45); camera.Zoom(2, 500, 300); }
                double x = camera.CenterX, y = camera.CenterY, scale = camera.Scale;
                foreach (int view in new[] { 12, 0, 1, 9, 10, 11, 12 })
                {
                    Require(session.SelectViewOption(view), "Retained view unavailable.");
                    viewport.Synchronize(session, 1280, 720, 0, 1);
                    Require(camera.CenterX == x && camera.CenterY == y && camera.Scale == scale && session.SelectedCell == 0,
                        "Actual viewport synchronization reset camera/zoom/selection on view change.");
                }
                session.ReturnToMenu(); session.Open(); viewport.Synchronize(session, 1280, 720, 0, 1);
                Require(camera.CenterX == x && camera.CenterY == y && camera.Scale == scale && session.ShowingContinentalBase,
                    "Actual viewport synchronization changed the camera on reopening.");
            }
            var first = session.ContinentalBase!;
            Require(first.Variant == ContinentalBaseVariant.Balanced && session.DescribeSelection().Contains("FINAL:"), "Productive diagnostic inspection missing.");
            for (int repeat = 0; repeat < 5; repeat++)
            {
                session.SelectViewOption(12); viewport.Synchronize(session, 1280, 720, 0, 1);
                Require(ReferenceEquals(first, session.ContinentalBase), "Repeated base selection recalculated diagnostics.");
            }
            Require(ReferenceEquals(request, context.Request) && ReferenceEquals(grid, session.Grid) &&
                ReferenceEquals(tectonics, session.Tectonics) && ReferenceEquals(landmass, session.Landmass) && fixture.Calls == 1,
                "View transitions regenerated or replaced upstream inputs.");
            for (int stage = 0; stage < 3; stage++) Require(ReferenceEquals(prior[stage], context.GetLayerData((GenerationStage)stage)), "Publication replaced.");
            Require(!session.IsImplemented(GenerationStage.Elevation) && !session.CanAdvance && context.GetLayerData(GenerationStage.Elevation) is null,
                "Partial Elevation was enabled/published.");
            _ = session.DescribeSelection();
            for (int warm = 0; warm < 2000; warm++) { session.RefreshPublishedData(); _ = session.DescribeSelection(); _ = first.GetSample(0); }
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int frame = 0; frame < 1000; frame++) { session.RefreshPublishedData(); _ = session.DescribeSelection(); _ = first.GetSample(0); }
            Require(GC.GetAllocatedBytesForCurrentThread() == before, "Stable diagnostic sampling/inspection allocated.");
            var runner = (WorldGenerationOrchestrator)typeof(LaboratorySession).GetField("orchestrator",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.GetValue(session)!;
            runner.RebuildFrom(context, GenerationStage.Landmasses); viewport.Synchronize(session, 1280, 720, 0, 1);
            Require(session.ContinentalBase is null && !session.ShowingContinentalBase && session.Grid == grid && session.Tectonics == tectonics,
                "Rebuild retained stale diagnostics or discarded prerequisites.");
            Require(session.RunNextStage() && session.SelectViewOption(12), "Diagnostics did not recover after rebuild.");
            session.ClearSession(); viewport.Synchronize(session, 1280, 720, 0, 1);
            Require(session.ContinentalBase is null && !session.ShowingContinentalBase, "Invalid diagnostics retained.");
            Console.WriteLine($"B5 {type}/{size}: automatic BALANCED, real viewport transitions, preserved publications; 0 stable diagnostic bytes.");
        }
    }

    internal static void ColorsAndClamping()
    {
        var sample = new ContinentalBaseSample(0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 1, 1, 0);
        Require(sample.ClampCategory == -1 && (sample with { Raw = .999 }).ClampCategory == -2 &&
            (sample with { Raw = 40 }).ClampCategory == 1 && (sample with { Raw = 40.001 }).ClampCategory == 2,
            "Exact endpoints confused with clipping.");
        Require(ContinentalBaseDisplay.Color(sample, ContinentalBaseView.Clamping) !=
            ContinentalBaseDisplay.Color(sample with { Raw = .999 }, ContinentalBaseView.Clamping), "Clamping colors ambiguous.");
        Require(ContinentalBaseDisplay.Color(sample, ContinentalBaseView.Difference) !=
            ContinentalBaseDisplay.Color(sample with { Difference = -2 }, ContinentalBaseView.Difference), "Neutral delta ambiguous.");
        foreach (var view in Enum.GetValues<ContinentalBaseView>())
            Require(ContinentalBaseDisplay.Color(sample with { LandmassId = 0 }, view) == LandmassVisualGeometry.Ocean, "Ocean palette changed.");
        Require(ContinentalBaseDisplay.Color(sample with { Final = 1 }, ContinentalBaseView.Base) !=
            ContinentalBaseDisplay.Color(sample with { Final = 40 }, ContinentalBaseView.Base), "Base scale endpoints collapsed.");
        Require(ContinentalBaseDisplay.Color(sample with { Primary = -1 }, ContinentalBaseView.Primary) ==
            ContinentalBaseDisplay.Color(sample with { Secondary = -1 }, ContinentalBaseView.Secondary), "Field scales differ.");
        Require(ContinentalBaseDisplay.Color(sample with { Difference = 10 }, ContinentalBaseView.Difference) ==
            ContinentalBaseDisplay.Color(sample with { Difference = 100 }, ContinentalBaseView.Difference), "Fixed delta display saturation changed.");
        var ui = new LaboratoryUiState(); ui.Toggle(LaboratoryAction.View);
        Require(ui.OptionCount == 16 && LaboratorySession.ViewOptionName(12) == "CONTINENTAL BASE", "Consolidated view selector changed.");
        var session = new LaboratorySession();
        foreach (int removed in Enumerable.Range(13, 5)) Require(!session.CanSelectViewOption(removed) && !session.SelectViewOption(removed), "Unavailable view remains selectable.");
        Require(!Enum.GetNames<LaboratoryAction>().Contains("BaseProfile") &&
            typeof(LaboratorySession).GetMethod("SelectBaseVariant") is null, "Experimental profile control remains live.");
    }
}

// Exercises real Laboratory diagnostic selection with test-only Landmass and real Grid/Tectonics inputs.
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
            Require(!session.SelectBaseVariant(ContinentalBaseVariant.Balanced), "Diagnostics existed without Landmass.");
            session.SetWorldType(type); session.SetSize(size); session.SetSeedText("17"); session.Open();
            Require(session.CreateSession() && session.RunNextStage() && session.RunNextStage() && session.RunNextStage(), "Prerequisites failed.");
            var context = session.Context!; var request = context.Request;
            var grid = session.Grid!; var tectonics = session.Tectonics!; var landmass = session.Landmass!;
            var prior = Enum.GetValues<GenerationStage>().Take(3).Select(context.GetLayerData).ToArray();
            session.Select(0);
            var camera = new GridCamera(); camera.SetViewport(new(300, 0, 900, 700));
            camera.SetBounds(GridVisualGeometry.Bounds(grid), GridVisualGeometry.PeriodWidth(grid));
            camera.Pan(120, 0); camera.Zoom(1, 500, 300);
            double x = camera.CenterX, y = camera.CenterY, scale = camera.Scale;
            foreach (var variant in Enum.GetValues<ContinentalBaseVariant>())
            {
                Require(session.SelectBaseVariant(variant), "Profile unavailable.");
                var first = session.ContinentalBase!;
                double expected = first.GetSample(0).Final;
                Require(session.SelectBaseVariant(variant) && ReferenceEquals(first, session.ContinentalBase), "Repeated selection recalculated diagnostics.");
                foreach (var view in Enum.GetValues<ContinentalBaseView>())
                {
                    Require(session.SelectViewOption(LaboratorySession.DiagnosticOptionStart + (int)view), "Diagnostic view unavailable.");
                    Require(ReferenceEquals(first, session.ContinentalBase) && session.SelectedCell == 0, "View change replaced data/selection.");
                    _ = ContinentalBaseDisplay.Color(first.GetSample(0), view);
                }
                Require(session.DescribeSelection().Contains("DELTA BASELINE:"), "Diagnostic inspection missing.");
                session.SelectBaseVariant(ContinentalBaseVariant.Baseline); session.SelectBaseVariant(variant);
                Require(session.ContinentalBase!.GetSample(0).Final == expected, "Profile replay changed.");
                Require(ReferenceEquals(request, context.Request) && ReferenceEquals(grid, session.Grid) &&
                    ReferenceEquals(tectonics, session.Tectonics) && ReferenceEquals(landmass, session.Landmass) && fixture.Calls == 1,
                    "Profile switching regenerated or replaced upstream inputs.");
                for (int stage = 0; stage < 3; stage++) Require(ReferenceEquals(prior[stage], context.GetLayerData((GenerationStage)stage)), "Publication replaced.");
            }
            Require(camera.CenterX == x && camera.CenterY == y && camera.Scale == scale, "Camera changed.");
            Require(!session.IsImplemented(GenerationStage.Elevation) && !session.CanAdvance && context.GetLayerData(GenerationStage.Elevation) is null,
                "Partial Elevation was enabled/published.");
            session.ReturnToMenu(); session.Open(); Require(session.ShowingContinentalBase, "Reopening lost diagnostics.");
            _ = session.DescribeSelection();
            for (int warm = 0; warm < 2000; warm++) { session.RefreshPublishedData(); _ = session.DescribeSelection(); _ = session.ContinentalBase!.GetSample(0); }
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int frame = 0; frame < 1000; frame++) { session.RefreshPublishedData(); _ = session.DescribeSelection(); _ = session.ContinentalBase!.GetSample(0); }
            Require(GC.GetAllocatedBytesForCurrentThread() == before, "Stable diagnostic sampling/inspection allocated.");
            var runner = (WorldGenerationOrchestrator)typeof(LaboratorySession).GetField("orchestrator",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.GetValue(session)!;
            runner.RebuildFrom(context, GenerationStage.Landmasses); session.RefreshPublishedData();
            Require(session.ContinentalBase is null && !session.ShowingContinentalBase && session.Grid == grid && session.Tectonics == tectonics,
                "Rebuild retained stale diagnostics or discarded prerequisites.");
            Require(session.RunNextStage() && session.SelectBaseVariant(ContinentalBaseVariant.Regional), "Diagnostics did not recover after rebuild.");
            session.ClearSession(); Require(session.ContinentalBase is null && !session.ShowingContinentalBase, "Invalid diagnostics retained.");
            Console.WriteLine($"B4 {type}/{size}: three profiles, six views, preserved publications; 0 stable diagnostic bytes.");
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
        var ui = new LaboratoryUiState(); ui.Toggle(LaboratoryAction.BaseProfile);
        Require(ui.OptionCount == 3, "Profile dropdown count changed.");
        ui.MoveOption(-1); Require(ui.HighlightedOption == 2, "Profile navigation failed.");
    }
}

// Verifies synthetic Landmass fixture views and real Pangea/Continents capabilities through Laboratory and WG-CORE.
// Synthetic executors exist only in this test assembly and are never registered by the normal game.
using System.Globalization;
using System.Numerics;
using System.Reflection;
using Evolve.Game;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

internal static class LaboratoryLandmassChecks
{
    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    // A simple four-band fixture provides two land and two ocean components on all approved sizes.
    // This is calibration test input, not a proposed production geographic algorithm.
    public static LayerData<int> Fixture(HexGridData grid) => LandmassData.CreateCandidate(grid,
        Enumerable.Range(0, grid.CellCount).Select(cell =>
        {
            int row = grid.GetOffset(cell).Row;
            return row < grid.Rows / 4 ? 1 : row < grid.Rows / 2 ? -1 : row < grid.Rows * 3 / 4 ? 2 : -2;
        }));

    public sealed class FixtureLayer : IWorldGenerationLayer
    {
        public GenerationStage Stage => GenerationStage.Landmasses;
        public int Calls { get; private set; }
        public int Mode { get; set; }
        public LayerExecutionResult Execute(GenerationLayerInputs inputs)
        {
            Calls++;
            if (Mode == 1) return LayerExecutionResult.Failed("Test-only Landmass failure.");
            if (Mode == 2) return LayerExecutionResult.Success(new LayerData<int>(Stage, [1]));
            var grid = ((LayerData<HexGridDescriptor>)inputs.GetLayerData(GenerationStage.Grid))[0].ToGridData();
            return LayerExecutionResult.Success(Fixture(grid));
        }
    }

    // The GPU diagnostic can reuse this exact test-only executor by reflection; no source is copied into Game.
    public static IWorldGenerationLayer CreateLayer() => new FixtureLayer();
    private static LaboratorySession Session(MapSize size, out FixtureLayer layer)
    {
        layer = new FixtureLayer();
        var session = new LaboratorySession([new HexGridLayer(), new TectonicPlatesLayer(), layer]);
        session.Open(); session.SetSize(size);
        Require(session.CreateSession() && session.RunNextStage() && session.RunNextStage(), "Real Grid/Tectonics failed.");
        Require(!session.CanSelectViewOption(9), "Landmass view appeared before publication.");
        Require(session.RunNextStage(), "Synthetic test publication failed.");
        return session;
    }

    internal static void Views()
    {
        foreach (var size in Enum.GetValues<MapSize>())
        {
            var session = Session(size, out var layer);
            var context = session.Context!; var grid = session.Grid!; var data = session.Landmass!;
            var publication = context.GetLayerData(GenerationStage.Landmasses);
            var tectonics = session.Tectonics!; var mesh = TectonicVisualGeometry.Build(grid, tectonics);
            Require(data.LandmassCount == 2 && data.OceanCount == 2 && LaboratorySession.DiagnosticOptionStart == 12, "Fixture or selector mismatch.");
            session.Select(0); var camera = new GridCamera(); camera.SetViewport(new(300, 12, 900, 700));
            camera.SetBounds(GridVisualGeometry.Bounds(grid)); camera.Zoom(2, 700, 300); camera.Pan(17, -11);
            var before = (camera.CenterX, camera.CenterY, camera.Scale, camera.Viewport);
            foreach (var view in Enum.GetValues<LandmassView>())
            {
                Require(session.SelectViewOption(9 + (int)view) && session.CanSelectViewOption(9 + (int)view) &&
                    session.ViewName == LandmassVisualGeometry.Name(view), "Landmass selector failed.");
                var colors = LandmassVisualGeometry.Colors(data, view, tectonics, mesh.Starts);
                int[] cursor = mesh.Starts.ToArray();
                for (int cell = 0; cell < grid.CellCount; cell++)
                {
                    var expected = view switch
                    {
                        LandmassView.LandAndOcean => data.IsLand(cell) ? LandmassVisualGeometry.Land : LandmassVisualGeometry.Ocean,
                        LandmassView.Components => data.IsLand(cell) ? LandmassVisualGeometry.ComponentColor(data.GetLandmassId(cell)) : LandmassVisualGeometry.Ocean,
                        _ => data.IsCoastal(cell) ? LandmassVisualGeometry.Coast : data.IsLand(cell) ? LandmassVisualGeometry.Land : LandmassVisualGeometry.Ocean
                    };
                    uint packed = (uint)(expected.X * 255) | (uint)(expected.Y * 255) << 8 | (uint)(expected.Z * 255) << 16 | 0xFF000000u;
                    byte owner = tectonics.GetPlateId(cell);
                    for (int vertex = 0; vertex < 18; vertex++)
                        Require(colors[cursor[owner] + vertex] == packed, "Color does not match actual cell/component/coast.");
                    cursor[owner] += 18;
                }
                Require(colors.SequenceEqual(LandmassVisualGeometry.Colors(data, view, tectonics, mesh.Starts)), "Color replay differs.");
                Require(ReferenceEquals(publication, context.GetLayerData(GenerationStage.Landmasses)) && layer.Calls == 1 &&
                    ReferenceEquals(grid, session.Grid) && session.SelectedCell == 0 && (camera.CenterX, camera.CenterY, camera.Scale, camera.Viewport) == before,
                    "Changing views regenerated data or changed inspection/camera.");
            }
            Require(LandmassVisualGeometry.ComponentColor(1) != LandmassVisualGeometry.ComponentColor(2), "Components have indistinguishable test colors.");
            Require(session.SelectViewOption(1) && session.SelectViewOption(0) && session.SelectViewOption(11), "Previous views lost.");
            session.ReturnToMenu(); session.OpenFromMenu(MainMenuButton.Laboratory);
            Require(session.LandmassView == LandmassView.Coasts && ReferenceEquals(data, session.Landmass), "Navigation replaced the view.");
            Console.WriteLine($"WG-02-B SYNTHETIC {size}: all cells/three color modes, shared triangle order and stable publication passed.");
        }
    }

    internal static void StatisticsAndSelection()
    {
        var session = Session(MapSize.Small, out _); var grid = session.Grid!; var data = session.Landmass!;
        string summary = LandmassVisualGeometry.Statistics(data);
        Require(LegacyBitmapFont.Rows('#').Length == 7 && LegacyBitmapFont.Rows('%').Length == 7,
            "Identifiers or percentages have no bitmap glyph.");
        Require(summary.Contains($"HEXAGONOS: {data.CellCount}") && summary.Contains($"TERRESTRES: {data.LandCellCount}") &&
            summary.Contains($"OCEANICOS: {data.OceanCellCount}") && summary.Contains("MASAS TERRESTRES: 2") && summary.Contains("COMP. OCEANICOS: 2") &&
            summary.Contains("TIERRA: 50.00%") && summary.Contains("OCEANO: 50.00%") && LandmassVisualGeometry.LandFraction(data) == .5, "Statistics/bar differ from LandmassData.");
        foreach (int cell in new[] { 0, grid.GetCellId(new(0, grid.Rows / 4)), grid.GetCellId(new(0, grid.Rows / 2)), grid.CellCount - 1 })
        {
            session.Select(cell); string text = session.DescribeSelection();
            Require(text.Contains($"CELLID: {cell}") && text.Contains("PLATEID:") && text.Contains("POTENCIAL:"), "Previous Grid/Tectonics information lost.");
            string kind = data.IsLand(cell) ? $"MASA TERRESTRE #{data.GetLandmassId(cell)}" : $"OCEANO #{data.GetOceanId(cell)}";
            Require(text.Contains(kind) && text.Contains("TIPO: " + (data.IsLand(cell) ? "TIERRA" : "OCEANO")) &&
                text.Contains("COSTERO: " + (data.IsCoastal(cell) ? "SI" : "NO")), "Selection identifiers or coast mismatch.");
            Require(!text.Contains("ELEVACION") && !text.Contains("PROFUNDIDAD"), "Future elevation invented.");
            var previous = CultureInfo.CurrentCulture;
            try { CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("es-ES"); Require(text == session.DescribeSelection() && summary == LandmassVisualGeometry.Statistics(data), "Locale changed values."); }
            finally { CultureInfo.CurrentCulture = previous; }
        }
        foreach (int sign in new[] { 1, -1 })
        {
            var extreme = LandmassData.FromLayerData(LandmassData.CreateCandidate(grid, Enumerable.Repeat(sign, grid.CellCount)), grid);
            Require(LandmassVisualGeometry.LandFraction(extreme) == (sign > 0 ? 1d : 0d), "Coverage extreme is not proportional.");
        }
        foreach (var dimensions in new[] { (400, 300, 1), (800, 600, 2), (2560, 1440, 2) })
        {
            var layout = new LaboratoryLayout(dimensions.Item1, dimensions.Item2, double.MaxValue, dimensions.Item3, false, true, true);
            var card = layout.Card(layout.StatisticsY, layout.StatisticsHeight);
            Require(layout.StatisticsHeight > 0 && card.Y + card.Height <= layout.SidebarClip.Y + layout.SidebarClip.Height &&
                card.Y + card.Height < layout.Control(LaboratoryAction.Back).Y, "Stats cannot scroll above pinned navigation.");
        }
    }

    internal static void Lifecycle()
    {
        var session = Session(MapSize.Small, out var fixture); var old = session.Landmass!; var grid = session.Grid;
        session.Select(0); session.SelectViewOption(11);
        var runner = (WorldGenerationOrchestrator)typeof(LaboratorySession).GetField("orchestrator", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(session)!;
        runner.RebuildFrom(session.Context!, GenerationStage.Landmasses); session.RefreshPublishedData();
        Require(session.Landmass is null && !session.CanSelectViewOption(11) && session.SelectedView == GenerationStage.Tectonics &&
            ReferenceEquals(grid, session.Grid) && session.SelectedCell == 0, "Landmass rebuild retained stale data or changed Grid selection.");
        fixture.Mode = 1;
        Require(!session.RunNextStage() && session.Landmass is null && session.Context!.GetLayerData(GenerationStage.Landmasses) is null, "Failure published data.");
        fixture.Mode = 0;
        Require(session.RunNextStage() && session.Landmass is not null && !ReferenceEquals(old, session.Landmass) && old.IsLand(0), "Retry/history failed.");
        runner.RebuildFrom(session.Context!, GenerationStage.Tectonics); session.RefreshPublishedData();
        Require(session.Landmass is null && session.Tectonics is null && session.SelectedView == GenerationStage.Grid, "Tectonic rebuild kept dependent views.");
        Require(session.RunNextStage() && session.RunNextStage(), "Rebuild replay failed.");
        runner.RebuildFrom(session.Context!, GenerationStage.Grid); session.RefreshPublishedData();
        Require(session.Landmass is null && session.Grid is null && session.SelectedCell is null, "Grid rebuild kept dependent caches.");
        Require(session.RunNextStage() && session.RunNextStage(), "Grid replay failed.");
        fixture.Mode = 2;
        Require(!session.RunNextStage() && session.Landmass is null && !session.CanSelectViewOption(9), "Malformed published fixture became available.");
        session.SetWorldType(WorldType.Continents);
        Require(session.Context is null && session.Landmass is null && session.LandmassView == LandmassView.LandAndOcean, "Configuration retained previous result.");
    }

    // Presentation failure must neither claim success nor replace CORE's completed state with a second progress source.
    internal static void InvalidPublicationDiagnostic()
    {
        var fixture = new FixtureLayer { Mode = 2 };
        var session = new LaboratorySession([new HexGridLayer(), new TectonicPlatesLayer(), fixture]);
        Require(session.CreateSession() && session.RunNextStage() && session.RunNextStage(), "Real prerequisites failed.");
        session.Select(0);
        var context = session.Context!;
        var grid = context.GetLayerData(GenerationStage.Grid);
        var tectonics = context.GetLayerData(GenerationStage.Tectonics);
        Require(!session.RunNextStage(), "RunNextStage ignored failed SelectView.");
        Require(session.Notice == "RESULTADO LANDMASS INVALIDO." && session.Landmass is null &&
            session.SelectedView == GenerationStage.Tectonics && session.SelectedCell == 0 && !session.CanSelectViewOption(9),
            "Specific invalid-publication diagnostic or predecessor inspection was lost.");
        var published = context.GetLayerData(GenerationStage.Landmasses);
        Require(published is not null && context.GetProgress().GetStatus(GenerationStage.Landmasses) == GenerationStageStatus.Completed &&
            context.GetProgress().GetFailure(GenerationStage.Landmasses) is null &&
            context.GetProgress().GetStatus(GenerationStage.Elevation) == GenerationStageStatus.Pending && fixture.Calls == 1,
            "UI mutated CORE state, executed another stage or regenerated data.");
        session.RefreshPublishedData();
        Require(!session.SelectView(GenerationStage.Landmasses) && session.Notice == "RESULTADO LANDMASS INVALIDO." &&
            ReferenceEquals(published, context.GetLayerData(GenerationStage.Landmasses)) &&
            ReferenceEquals(grid, context.GetLayerData(GenerationStage.Grid)) && ReferenceEquals(tectonics, context.GetLayerData(GenerationStage.Tectonics)),
            "Inspection changed publication ownership or overwrote its diagnostic.");
    }

    internal static void ProductionCapabilities()
    {
        foreach (var type in Enum.GetValues<WorldType>())
        {
            var session = new LaboratorySession(); session.SetWorldType(type);
            Require(session.CreateSession() && session.RunNextStage() && session.RunNextStage(), "Production setup failed.");
            if (type is WorldType.Pangea or WorldType.Continents or WorldType.Archipelagos)
            {
                Require(session.IsImplemented(GenerationStage.Landmasses) && session.CanAdvance && session.RunNextStage() &&
                    session.Landmass is not null && session.Landmass.LandCoveragePercentage >= (type == WorldType.Archipelagos ? 35 : 40) &&
                    session.CanSelectViewOption(9) && session.CanSelectViewOption(10) && session.CanSelectViewOption(11) &&
                    session.CanAdvance && session.Context!.GetLayerData(GenerationStage.Elevation) is null, "Real Landmass capability or publication failed.");
                var published = session.Context!.GetLayerData(GenerationStage.Landmasses);
                for (int view = 9; view < 12; view++) Require(session.SelectViewOption(view), "Real Landmass view unavailable.");
                Require(ReferenceEquals(published, session.Context.GetLayerData(GenerationStage.Landmasses)), "View switch regenerated Landmass.");
                session.SetWorldType(WorldType.RealEarth);
                Require(!session.IsImplemented(GenerationStage.Landmasses) && session.Landmass is null, "Changed WorldType retained capability/publication.");
                continue;
            }
            Require(!session.IsImplemented(GenerationStage.Landmasses) && !session.CanAdvance && !session.RunNextStage() &&
                session.Landmass is null && session.Context!.GetLayerData(GenerationStage.Landmasses) is null &&
                !session.CanSelectViewOption(9) && !session.CanSelectViewOption(10) && !session.CanSelectViewOption(11), "Normal game published synthetic Landmass.");
        }
    }
}

// Checks actual revision-3 coastal views, selected values and publication-gated capabilities without OpenGL.
// A test-only adapter calls the restricted real revision-2 producer to check historical capability gating.
using Evolve.Game;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

internal static class LaboratoryCoastalChecks
{
    private static void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
    private sealed class LegacyCapability : IWorldGenerationLayer
    {
        public GenerationStage Stage => GenerationStage.Elevation;
        public LayerExecutionResult Execute(GenerationLayerInputs inputs)
        {
            var grid = ((LayerData<HexGridDescriptor>)inputs.GetLayerData(GenerationStage.Grid))[0].ToGridData();
            var tectonics = TectonicData.FromLayerData(inputs.GetLayerData(GenerationStage.Tectonics), grid);
            var landmass = LandmassData.FromLayerData(inputs.GetLayerData(GenerationStage.Landmasses), grid);
            var producer = typeof(Evolve.Engine.WorldGeneration.Layers.Elevation.ElevationGenerator)
                .GetMethod("GenerateMountainHistorical", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic)!;
            var candidate = (LayerData<byte>)producer.Invoke(null, [inputs.Request, grid, tectonics, landmass])!;
            return LayerExecutionResult.Success(candidate);
        }
    }

    internal static void Views()
    {
        foreach (var type in new[] { WorldType.Pangea, WorldType.Continents, WorldType.Archipelagos })
        {
            var session = new LaboratorySession(); session.SetWorldType(type); session.SetSeedText("0");
            Require(!session.CanSelectViewOption(LaboratorySession.CoastalTransitionOption), "Coastal view appeared before publication.");
            Require(session.CreateSession(), "Session failed.");
            for (int i = 0; i < 4; i++) Require(session.RunNextStage(), "Real coastal execution failed.");
            var data = session.Terrain!.CoastalTransition; var publication = (LayerData<byte>)session.Context!.GetLayerData(GenerationStage.Elevation)!;
            var bytes = publication.ToArray();
            int cell = Enumerable.Range(0, session.Grid!.CellCount).First(id => data.GetAdjustment(id) < 0);
            session.Select(cell);
            Require(session.SelectViewOption(LaboratorySession.CoastalTransitionOption) && session.ViewName == "COASTAL TRANSITION" &&
                !ElevationCellLabels.IsVisible(session), "Coastal availability/name or label isolation failed.");
            var sample = data.GetSample(cell); string text = session.DescribeSelection();
            Require(text.Contains("ALTURA PREVIA AL AJUSTE COSTERO: " + ElevationVisualGeometry.FormatHeight(sample.Previous)) &&
                text.Contains("AJUSTE COSTERO C: " + ElevationVisualGeometry.FormatHeight(sample.Adjustment)) &&
                text.Contains("ALTURA FINAL ENTERA: " + session.Elevation!.GetElevation(cell)), "Coastal inspector fabricated or omitted values.");
            int[] starts = new int[14], counts = new int[14];
            for (int id = 0; id < session.Grid.CellCount; id++) counts[session.Tectonics!.GetPlateId(id)] += 18;
            for (int plate = 1; plate < 14; plate++) starts[plate] = starts[plate - 1] + counts[plate - 1];
            uint[] colors = TectonicReliefDisplay.Colors(session.Relief!, TectonicReliefView.CoastalTransition, session.Tectonics!, starts, session.Terrain, session.Elevation);
            var cursor = starts.ToArray();
            for (int id = 0; id < session.Grid.CellCount; id++)
            {
                uint expected = TectonicReliefDisplay.Pack(session.Elevation!.IsOcean(id) ? ElevationVisualGeometry.Ocean : TectonicReliefDisplay.Signed(data.GetAdjustment(id), 60));
                for (int vertex = 0; vertex < 18; vertex++) Require(colors[cursor[session.Tectonics!.GetPlateId(id)]++] == expected, "Coastal mesh color differs from real C.");
            }
            Require(session.SelectViewOption(LaboratorySession.FinalElevationOption), "Final view unavailable.");
            var inspection = new LaboratoryUiState().InspectElevation(session)!;
            Require(inspection.Composition.Count == 6 && inspection.Composition[5].Value == ElevationCellInspection.SignedHeight(sample.Adjustment) &&
                inspection.PreviousHeightText == ElevationVisualGeometry.FormatHeight(sample.Previous), "Approved final inspector omits coastal values.");
            Require(ReferenceEquals(publication, session.Context.GetLayerData(GenerationStage.Elevation)) && bytes.SequenceEqual(publication), "View selection regenerated or mutated payload.");
        }
        var legacy = new LaboratorySession([new HexGridLayer(), new TectonicPlatesLayer(), new LandmassLayer(), new LegacyCapability()]);
        legacy.SetSeedText("0"); Require(legacy.CreateSession(), "Legacy capability fixture failed.");
        for (int i = 0; i < 4; i++) Require(legacy.RunNextStage(), "Legacy capability execution failed.");
        Require(legacy.CanSelectViewOption(LaboratorySession.ExceptionalMountainsOption) && !legacy.CanSelectViewOption(LaboratorySession.CoastalTransitionOption), "Historical revision-2 view invents coastal data.");
    }
}

// Checks actual immutable Grid, complete frozen Tectonics and Landmass prerequisites for Elevation.
// Executes B/T/M/D plus provisional localized P as one candidate; CORE alone controls lifecycle/publication.
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

namespace Evolve.Engine.WorldGeneration.Layers.Elevation;

public sealed class ElevationLayer : IWorldGenerationLayer
{
    private readonly bool historical;
    public ElevationLayer() { }
    // Restricted compatibility execution used only by the friend regression assembly.
    internal ElevationLayer(bool historical) => this.historical = historical;
    public GenerationStage Stage => GenerationStage.Elevation;

    public LayerExecutionResult Execute(GenerationLayerInputs inputs)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        if (inputs.Stage != Stage) throw new ArgumentException("Elevation requires Elevation inputs.", nameof(inputs));
        if (inputs.Request.Settings.WorldType == WorldType.RealEarth) return LayerExecutionResult.Failed("Elevation RealEarth is not implemented.");
        string phase = "Grid";
        try
        {
            if (inputs.GetLayerData(GenerationStage.Grid) is not LayerData<HexGridDescriptor> descriptors ||
                descriptors.Count != 1 || descriptors[0].Size != inputs.Request.Settings.MapSize)
                return LayerExecutionResult.Failed("Elevation Grid prerequisite requires one matching descriptor.");
            var grid = descriptors[0].ToGridData();
            phase = "Tectonics";
            var tectonics = TectonicData.FromLayerData(inputs.GetLayerData(GenerationStage.Tectonics), grid);
            if (!tectonics.HasMotion || !tectonics.HasBoundaries || !tectonics.HasInfluence || !tectonics.HasMantle)
                return LayerExecutionResult.Failed("Elevation Tectonics prerequisite requires regions, motion, boundaries, Influence and Mantle.");
            phase = "Landmass";
            var landmass = LandmassData.FromLayerData(inputs.GetLayerData(GenerationStage.Landmasses), grid);
            phase = "generation";
            return LayerExecutionResult.Success(historical ? ElevationGenerator.GenerateHistorical(inputs.Request, grid, tectonics, landmass) : ElevationGenerator.Generate(inputs.Request, grid, tectonics, landmass));
        }
        catch (Exception exception) when (exception is ArgumentException or OverflowException or NotSupportedException)
        {
            return LayerExecutionResult.Failed($"Elevation {phase} prerequisite failed: {exception.Message}");
        }
    }
}

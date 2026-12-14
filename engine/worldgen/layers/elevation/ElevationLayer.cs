// Checks actual immutable Grid, complete frozen Tectonics and Landmass prerequisites for Elevation.
// Keeps execution unavailable until an authorized complete generator exists; CORE alone controls lifecycle/publication.
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

namespace Evolve.Engine.WorldGeneration.Layers.Elevation;

public sealed class ElevationLayer : IWorldGenerationLayer
{
    public GenerationStage Stage => GenerationStage.Elevation;

    public LayerExecutionResult Execute(GenerationLayerInputs inputs)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        if (inputs.Stage != Stage) throw new ArgumentException("Elevation requires Elevation inputs.", nameof(inputs));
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
            _ = LandmassData.FromLayerData(inputs.GetLayerData(GenerationStage.Landmasses), grid);
        }
        catch (Exception exception) when (exception is ArgumentException or OverflowException)
        {
            return LayerExecutionResult.Failed($"Elevation {phase} prerequisite failed: {exception.Message}");
        }
        // No placeholder candidate or random draw is allowed while the four contributions remain unimplemented.
        return LayerExecutionResult.Failed(inputs.Request.Settings.WorldType == WorldType.RealEarth
            ? "Elevation RealEarth is not implemented."
            : "Elevation generation is unavailable until the complete authorized algorithm is implemented.");
    }
}

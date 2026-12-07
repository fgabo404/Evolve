// Validates Landmasses prerequisites and selects an authorized generator using the existing WorldType contract.
// Returns only checked candidates; WG-CORE owns publication and all lifecycle changes.
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

namespace Evolve.Engine.WorldGeneration.Layers.Landmass;

public sealed class LandmassLayer : IWorldGenerationLayer
{
    public GenerationStage Stage => GenerationStage.Landmasses;

    // The orchestrator supplies completed immutable inputs and its isolated deterministic Random stream.
    // Unimplemented world types fail explicitly without consuming the deterministic stream.
    public LayerExecutionResult Execute(GenerationLayerInputs inputs)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        if (inputs.Stage != Stage)
            throw new ArgumentException("Landmasses execution requires Landmasses inputs.", nameof(inputs));
        if (inputs.GetLayerData(GenerationStage.Grid) is not LayerData<HexGridDescriptor> descriptors ||
            descriptors.Count != 1 || descriptors[0].Size != inputs.Request.Settings.MapSize)
            return LayerExecutionResult.Failed("Landmass Grid prerequisite failed: expected one matching Grid descriptor.");
        HexGridData grid;
        TectonicData tectonics;
        try
        {
            grid = descriptors[0].ToGridData();
            tectonics = TectonicData.FromLayerData(inputs.GetLayerData(GenerationStage.Tectonics), grid);
            // Structural reading proves region validity; Landmass additionally requires the complete dynamics set.
            // Legacy codecs remain supported by Tectonics itself, but insufficient results cannot feed this layer.
            if (tectonics.CellCount != grid.CellCount || tectonics.PlateCount <= 0 || !tectonics.HasMotion ||
                !tectonics.HasBoundaries || !tectonics.HasInfluence || !tectonics.HasMantle)
                return LayerExecutionResult.Failed("Landmass requires valid tectonic regions, motion, boundaries, Influence and Mantle.");
        }
        catch (ArgumentException exception)
        {
            return LayerExecutionResult.Failed($"Landmass prerequisite validation failed: {exception.Message}");
        }
        // Authorized generators return candidates only. Bounded failures use the existing CORE lifecycle.
        return inputs.Request.Settings.WorldType switch
        {
            WorldType.Pangea => LayerExecutionResult.Success(new PangeaGenerator().Generate(grid, tectonics, inputs.Random)),
            WorldType.Continents => LayerExecutionResult.Success(new ContinentsGenerator().Generate(grid, tectonics, inputs.Random)),
            WorldType.Archipelagos => LayerExecutionResult.Success(new ArchipelagosGenerator().Generate(grid, tectonics, inputs.Random)),
            WorldType.RealEarth => LayerExecutionResult.Failed("Landmass RealEarth generator is not implemented."),
            _ => LayerExecutionResult.Failed("Unsupported Landmass world type.")
        };
    }
}

// Validates Landmasses prerequisites and selects the future generator using the existing WorldType contract.
// Produces explicit unavailable failures until real generators exist; WG-CORE owns all lifecycle changes.
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

namespace Evolve.Engine.WorldGeneration.Layers.Landmass;

public sealed class LandmassLayer : IWorldGenerationLayer
{
    public GenerationStage Stage => GenerationStage.Landmasses;

    // The orchestrator supplies completed immutable inputs and its isolated deterministic Random stream.
    // No stream values are consumed until a real world-type generator is separately authorized.
    public LayerExecutionResult Execute(GenerationLayerInputs inputs)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        if (inputs.Stage != Stage)
            throw new ArgumentException("Landmasses execution requires Landmasses inputs.", nameof(inputs));
        if (inputs.GetLayerData(GenerationStage.Grid) is not LayerData<HexGridDescriptor> descriptors ||
            descriptors.Count != 1 || descriptors[0].Size != inputs.Request.Settings.MapSize)
            return LayerExecutionResult.Failed("Landmass Grid prerequisite failed: expected one matching Grid descriptor.");
        try
        {
            var grid = descriptors[0].ToGridData();
            var tectonics = TectonicData.FromLayerData(inputs.GetLayerData(GenerationStage.Tectonics), grid);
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
        // Each future branch will invoke its own generator with these inputs and return its checked candidate.
        return inputs.Request.Settings.WorldType switch
        {
            WorldType.Pangea => LayerExecutionResult.Failed("Landmass Pangea generator is not implemented."),
            WorldType.Continents => LayerExecutionResult.Failed("Landmass Continents generator is not implemented."),
            WorldType.Archipelagos => LayerExecutionResult.Failed("Landmass Archipelagos generator is not implemented."),
            WorldType.RealEarth => LayerExecutionResult.Failed("Landmass RealEarth generator is not implemented."),
            _ => LayerExecutionResult.Failed("Unsupported Landmass world type.")
        };
    }
}

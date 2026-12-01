// Executes frozen R, M, Influence and Mantle as one private attempt after validating the completed Grid.
// Returns one immutable candidate and leaves publication, progress, retries and invalidation to WG-CORE.
using Evolve.Engine.WorldGeneration.Layers.Grid;

namespace Evolve.Engine.WorldGeneration.Layers.Tectonics;

public sealed class TectonicPlatesLayer : IWorldGenerationLayer
{
    private readonly Action<string>? checkpoint;
    public TectonicPlatesLayer() { }
    // Internal observation supports failure injection and simultaneous-memory evidence without exposing buffers.
    internal TectonicPlatesLayer(Action<string> checkpoint) => this.checkpoint = checkpoint;
    public GenerationStage Stage => GenerationStage.Tectonics;

    public LayerExecutionResult Execute(GenerationLayerInputs inputs)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        if (inputs.Stage != Stage) throw new ArgumentException("Tectonics execution requires Tectonics inputs.", nameof(inputs));
        if (inputs.GetLayerData(GenerationStage.Grid) is not LayerData<HexGridDescriptor> gridData ||
            gridData.Count != 1 || gridData[0].Size != inputs.Request.Settings.MapSize)
            return LayerExecutionResult.Failed("Tectonics requires one Grid descriptor matching the request.");
        var grid = gridData[0].ToGridData();
        // Preserve the three reserved substreams and R's consumption exactly.
        ulong partitionSeed = inputs.Random.NextUInt64(), noiseSeed = inputs.Random.NextUInt64();
        ulong motionSeed = inputs.Random.NextUInt64();
        var profile = TectonicGenerationProfile.Approved;
        checkpoint?.Invoke("BeforePartition");
        var draft = TectonicPartitionGenerator.Generate(grid, new(partitionSeed), new(noiseSeed), profile);
        checkpoint?.Invoke("Partition");
        try
        {
            var motions = PlateMotionGenerator.Generate(new(motionSeed));
            checkpoint?.Invoke("Motion");
            var boundaries = PlateBoundaryBuilder.Build(grid, draft.Owners, motions);
            checkpoint?.Invoke("Boundaries");
            var sources = TectonicInfluenceSources.FromBoundaries(grid, boundaries);
            checkpoint?.Invoke("Sources");
            var distances = TectonicBoundaryDistances.Build(sources);
            checkpoint?.Invoke("Distances");
            var influence = TectonicInfluenceFields.Build(sources, TectonicInfluenceProfile.Resolve(grid));
            influence.Validate(sources, distances);
            checkpoint?.Invoke("Influence");
            var mantle = MantleHistoricalProfile.Build(grid, inputs.Request, influence);
            checkpoint?.Invoke("Mantle");
            var candidate = TectonicData.CreateCandidate(grid, draft with { Motions = motions, Boundaries = boundaries }, profile,
                distances, influence, mantle, checkpoint);
            checkpoint?.Invoke("BeforeSuccess");
            return LayerExecutionResult.Success(candidate);
        }
        catch (ArgumentException exception) { return LayerExecutionResult.Failed($"Invalid tectonic partition: {exception.Message}"); }
    }
}

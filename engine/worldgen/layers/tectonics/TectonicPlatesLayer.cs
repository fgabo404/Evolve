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
            return LayerExecutionResult.Failed("Tectonics Grid prerequisite failed: expected one matching Grid descriptor.");
        string phase = "Grid prerequisite";
        try
        {
            var grid = gridData[0].ToGridData();
            // Preserve the three reserved substreams and every numerical operation in the original order.
            ulong partitionSeed = inputs.Random.NextUInt64(), noiseSeed = inputs.Random.NextUInt64();
            ulong motionSeed = inputs.Random.NextUInt64();
            var profile = TectonicGenerationProfile.Approved;
            Observe("BeforePartition");
            var draft = TectonicPartitionGenerator.Generate(grid, new(partitionSeed), new(noiseSeed), profile);
            Observe("Partition");
            var motions = PlateMotionGenerator.Generate(new(motionSeed));
            Observe("Motion");
            var boundaries = PlateBoundaryBuilder.Build(grid, draft.Owners, motions);
            Observe("Boundaries");
            var sources = TectonicInfluenceSources.FromBoundaries(grid, boundaries);
            Observe("Sources");
            var distances = TectonicBoundaryDistances.Build(sources);
            Observe("Distances");
            var influence = TectonicInfluenceFields.Build(sources, TectonicInfluenceProfile.Resolve(grid));
            influence.Validate(sources, distances);
            Observe("Influence");
            var mantle = MantleHistoricalProfile.Build(grid, inputs.Request, influence);
            Observe("Mantle");
            var candidate = TectonicData.CreateCandidate(grid, draft with { Motions = motions, Boundaries = boundaries }, profile,
                distances, influence, mantle, Observe);
            Observe("BeforeSuccess");
            return LayerExecutionResult.Success(candidate);
        }
        catch (ArgumentException exception) { return LayerExecutionResult.Failed($"Invalid tectonic {phase}: {exception.Message}"); }
        catch (Exception exception)
        { throw new InvalidOperationException($"Tectonic {phase} failed ({exception.GetType().Name}): {exception.Message}", exception); }

        // Diagnostic phase names are not another progress source. CORE still owns the single stage state.
        void Observe(string step)
        {
            var labels = PhaseLabels(step); phase = labels.Current;
            checkpoint?.Invoke(step); phase = labels.Next;
        }
    }

    private static (string Current, string Next) PhaseLabels(string step) => step switch
    {
        "BeforePartition" => ("R partition", "R partition"), "Partition" => ("R partition", "M motion"),
        "Motion" => ("M motion", "M boundaries"), "Boundaries" => ("M boundaries", "Influence sources"),
        "Sources" => ("Influence sources", "Influence distances"), "Distances" => ("Influence distances", "Influence propagation"),
        "Influence" => ("Influence propagation", "Mantle generation"), "Mantle" => ("Mantle generation", "encoding"),
        "Encoded" => ("encoding", "R/M validation"), "ValidatedLegacy" => ("R/M validation", "profile validation"),
        "ValidatedProfile" => ("profile validation", "Influence sources validation"),
        "ValidationSources" => ("Influence sources validation", "Influence distances validation"),
        "ValidationDistances" => ("Influence distances validation", "Influence field validation"),
        "ValidationInfluence" => ("Influence field validation", "Mantle potential validation"),
        "ValidationPotential" => ("Mantle potential validation", "Mantle flow validation"),
        "ValidationMantle" => ("Mantle flow validation", "Mantle field comparison"),
        "ValidatedDraft" => ("complete candidate validation", "immutable copy"),
        "ImmutableCopy" => ("immutable copy", "completion"), "BeforeSuccess" => ("completion", "completion"),
        _ => throw new ArgumentOutOfRangeException(nameof(step))
    };
}

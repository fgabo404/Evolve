// Exposes immutable localized mountain uplift and recovery diagnostics over the unchanged B/T/M/D cohort.
// Delegates selection/envelopes to the internal builder; normal queries never mutate or publish generation state.
using Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;
namespace Evolve.Engine.WorldGeneration.Layers.Elevation;

public readonly record struct ExceptionalSummit(int CellId, int Rank, int TargetHeight,
    double PreviousHeight, double PreviousSaddle, double PreviousProminence, double FinalSaddle, double FinalProminence,
    byte PublishedHeight = 0, byte PublishedSaddle = 0, byte PublishedProminence = 0, int PlateauCells = 1,
    int HighMountainCells = 0, int RecoveryLevel = 0, double EnvelopeScale = 1);
public readonly record struct MountainRecovery(int Rank, int Level, int CandidatesTried, bool Accepted, string Reason);

public sealed class ExceptionalMountainSystems
{
    public const int ConceptualMetersPerUnit = 40;
    public const byte HighMountainThreshold = 60;
    public const string AlgorithmRevision = "exceptional-mountains-fix01";
    private readonly TerrainDetail detail;
    private readonly int cellCount;
    private readonly Dictionary<int, double> adjustments;
    public IReadOnlyList<ExceptionalSummit> Summits { get; }
    public IReadOnlyList<MountainRecovery> Recovery { get; }
    public int RequestedSummitCount { get; }
    public int ReductionCount => RequestedSummitCount - Summits.Count;
    public int AffectedCellCount => adjustments.Count;

    internal ExceptionalMountainSystems(GenerationRequest request, HexGridData grid, TectonicData tectonics,
        LandmassData landmass, TerrainDetail detail, TectonicRelief relief)
        : this(request, grid, tectonics, landmass, detail, relief, out _) { }

    // The producer consumes this already sampled temporary buffer; the diagnostic facade does not retain it.
    internal ExceptionalMountainSystems(GenerationRequest request, HexGridData grid, TectonicData tectonics,
        LandmassData landmass, TerrainDetail detail, TectonicRelief relief, out double[] previous)
        : this(request, grid, tectonics, landmass, detail, relief, out previous, out _, out _) { }

    // C can borrow these already computed workspaces within the same private construction only.
    internal ExceptionalMountainSystems(GenerationRequest request, HexGridData grid, TectonicData tectonics,
        LandmassData landmass, TerrainDetail detail, TectonicRelief relief, out double[] previous,
        out double[] roughness, out double[] compression)
    {
        this.detail = detail; cellCount = grid.CellCount;
        var heights = new double[cellCount]; previous = heights; roughness = new double[cellCount]; compression = new double[cellCount];
        detail.SampleAll(heights, roughness);
        for (int cell = 0; cell < cellCount; cell++)
        {
            compression[cell] = tectonics.GetInfluence(cell).Compression;
            if ((heights[cell] > 0) != landmass.IsLand(cell)) throw new ArgumentException("Mountain inputs disagree with Landmass.");
        }
        var result = ExceptionalMountainBuilder.Build(request, grid, heights, roughness, compression, cell =>
        {
            var guide = relief.Geometry.GetGuide(cell, 0);
            return guide.BoundaryIndex < 0 ? null : relief.Geometry.GetBoundary(guide.BoundaryIndex).Normal;
        });
        adjustments = result.Adjustments; Summits = Array.AsReadOnly(result.Summits);
        Recovery = Array.AsReadOnly(result.Recovery); RequestedSummitCount = result.Requested;
    }
    public double GetAdjustment(int cell)
    {
        if ((uint)cell >= (uint)cellCount) throw new ArgumentOutOfRangeException(nameof(cell));
        return adjustments.GetValueOrDefault(cell);
    }
    public double GetPreviousHeight(int cell) => detail.GetSample(cell).Provisional;
    public double GetAdjustedHeight(int cell) => GetPreviousHeight(cell) + GetAdjustment(cell);
}

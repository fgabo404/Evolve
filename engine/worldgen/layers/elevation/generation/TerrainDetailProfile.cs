// Defines immutable provisional E1 amplitudes and separated spatial scales for the shared Terrain Detail kernel.
// Frequencies count fundamental periods across Grid's horizontal physical period, without per-world normalization.
using Evolve.Definitions.WorldGeneration;

namespace Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;

internal sealed class TerrainDetailProfile
{
    public WorldType WorldType { get; }
    public double RegionalAmplitude { get; }
    public double IntermediateAmplitude { get; }
    public double LocalAmplitude { get; }
    public int RegionalFrequency { get; }
    public int IntermediateFrequency { get; }
    public int LocalFrequency { get; }
    public double MaximumAbsoluteDetail => RegionalAmplitude + IntermediateAmplitude + LocalAmplitude;

    private TerrainDetailProfile(WorldType type, double regional, double intermediate, double local, int first, int second, int third) =>
        (WorldType, RegionalAmplitude, IntermediateAmplitude, LocalAmplitude, RegionalFrequency, IntermediateFrequency, LocalFrequency) =
        (type, regional, intermediate, local, first, second, third);

    private static readonly TerrainDetailProfile Pangea = new(WorldType.Pangea, 5, 3, 1, 2, 4, 8);
    private static readonly TerrainDetailProfile Continents = new(WorldType.Continents, 4.5, 3.5, 1.5, 2, 5, 9);
    private static readonly TerrainDetailProfile Archipelagos = new(WorldType.Archipelagos, 3.5, 4, 1.5, 3, 6, 10);

    // E1 has one provisional profile per supported type, with no comparative selector or adaptive global statistics.
    public static TerrainDetailProfile ForWorldType(WorldType type) => type switch
    {
        WorldType.Pangea => Pangea,
        WorldType.Continents => Continents,
        WorldType.Archipelagos => Archipelagos,
        WorldType.RealEarth => throw new NotSupportedException("Terrain Detail for RealEarth is unavailable."),
        _ => throw new ArgumentOutOfRangeException(nameof(type))
    };
}

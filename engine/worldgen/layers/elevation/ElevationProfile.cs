// Centralizes provisional B2 coefficients for the shared regional Continental Base algorithm.
// Immutable world-type profiles are not frozen terrain policy or limits on future tectonic contributions.
using Evolve.Definitions.WorldGeneration;

namespace Evolve.Engine.WorldGeneration.Layers.Elevation;

internal sealed class ElevationProfile
{
    public const double MinimumBaseHeight = 1;
    public const double MaximumBaseHeight = 40;
    public WorldType WorldType { get; }
    public double InitialLevel { get; }
    public double CoastalAmplitude { get; }
    public double CoastalDecayScale { get; }
    public double ComponentAmplitude { get; }
    public double ComponentScale { get; }
    public int PrimaryFrequency { get; }
    public int SecondaryFrequency { get; }
    public double PrimaryAmplitude { get; }
    public double SecondaryAmplitude { get; }

    private static readonly ElevationProfile Pangea = new(WorldType.Pangea, 18, 3, .035, 3, .18, 2, 5, 18, 7);
    private static readonly ElevationProfile Continents = new(WorldType.Continents, 17, 4.5, .030, 3, .12, 3, 8, 17, 7);
    private static readonly ElevationProfile Archipelagos = new(WorldType.Archipelagos, 14, 6, .020, 2, .04, 5, 12, 15, 6);

    // Frequencies count horizontal cycles; coast scale is measured in Grid.Rows and component scale in sqrt(map share).
    // Height coefficients are provisional normalized units; all profiles share the same base interval.
    private ElevationProfile(WorldType worldType, double initial, double coastal, double coastScale,
        double component, double componentScale, int primaryFrequency, int secondaryFrequency,
        double primaryAmplitude, double secondaryAmplitude)
    {
        if (!Enum.IsDefined(worldType) || worldType == WorldType.RealEarth ||
            new[] { initial, coastal, coastScale, component, componentScale, primaryAmplitude, secondaryAmplitude }
                .Any(value => !double.IsFinite(value) || value <= 0) ||
            initial < MinimumBaseHeight || initial > MaximumBaseHeight ||
            primaryFrequency < 1 || secondaryFrequency <= primaryFrequency || secondaryFrequency > int.MaxValue / 4)
            throw new ArgumentException("Invalid provisional Elevation profile.");
        WorldType = worldType;
        InitialLevel = initial;
        CoastalAmplitude = coastal;
        CoastalDecayScale = coastScale;
        ComponentAmplitude = component;
        ComponentScale = componentScale;
        PrimaryFrequency = primaryFrequency;
        SecondaryFrequency = secondaryFrequency;
        PrimaryAmplitude = primaryAmplitude;
        SecondaryAmplitude = secondaryAmplitude;
    }

    public static ElevationProfile ForWorldType(WorldType type) => type switch
    {
        WorldType.Pangea => Pangea,
        WorldType.Continents => Continents,
        WorldType.Archipelagos => Archipelagos,
        WorldType.RealEarth => throw new NotSupportedException("Continental Base for RealEarth is not implemented."),
        _ => throw new ArgumentOutOfRangeException(nameof(type))
    };

    // Calibration supplies explicit immutable coefficients without changing productive selection or global defaults.
    internal static ElevationProfile CreateExperimental(WorldType type, double initial, double coastal,
        double coastScale, double component, double componentScale, int primaryFrequency,
        int secondaryFrequency, double primaryAmplitude, double secondaryAmplitude) =>
        new(type, initial, coastal, coastScale, component, componentScale, primaryFrequency,
            secondaryFrequency, primaryAmplitude, secondaryAmplitude);
}

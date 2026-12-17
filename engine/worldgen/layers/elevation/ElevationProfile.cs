// Centralizes the owner-selected BALANCED coefficients for the shared Continental Base algorithm.
// Immutable world-type profiles retain the provisional base scale, independently of future relief contributions.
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

    private static readonly ElevationProfile Pangea = new(WorldType.Pangea, 17, 2.5, .035, 2.5, .18, 2, 5, 16, 5.5);
    private static readonly ElevationProfile Continents = new(WorldType.Continents, 17, 3.5, .030, 2.5, .12, 3, 8, 15, 5);
    private static readonly ElevationProfile Archipelagos = new(WorldType.Archipelagos, 15.5, 4.5, .020, 1.5, .04, 5, 12, 13, 4.5);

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

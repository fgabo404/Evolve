// Selects the shared immutable B3/B4 candidate catalog and retains test-only evaluation criteria.
// All alternatives use the production ContinentalBase engine; productive ForWorldType remains unchanged.
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Elevation;

namespace Evolve.WorldGeneration.Elevation.Checks;

internal static class ContinentalBaseCalibrationProfiles
{
    internal static readonly long[] TrainingSeeds = [0, 1, -1];
    internal static readonly long[] ReservedSeeds = [2, 42, 12345, -42, 2026, long.MinValue, long.MaxValue];
    internal static readonly string[] Names = ["BASELINE", "BALANCED", "REGIONAL"];
    internal const double RelativeRadius = .02;
    internal const double LowReliefRange = 2;
    internal const double CoastalBand = .02;
    internal const double InteriorBand = .05;

    // B3 and Laboratory consume the same immutable catalog; production defaults remain unchanged.
    internal static ElevationProfile Get(string name, WorldType type) =>
        ContinentalBaseProfiles.Get(name switch
        {
            "BASELINE" => ContinentalBaseVariant.Baseline,
            "BALANCED" => ContinentalBaseVariant.Balanced,
            "REGIONAL" => ContinentalBaseVariant.Regional,
            _ => throw new ArgumentException("Unknown calibration candidate.")
        }, type);
}

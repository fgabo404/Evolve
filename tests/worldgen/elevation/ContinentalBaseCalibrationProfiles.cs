// Fixes test-only B3 candidate coefficients and exploratory criteria before any reserved-seed evaluation.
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

    // Candidates are specified once from B2 training evidence; no adaptive search or reserved-seed tuning occurs.
    internal static ElevationProfile Get(string name, WorldType type)
    {
        if (name == "BASELINE") return ElevationProfile.ForWorldType(type);
        return (name, type) switch
        {
            ("BALANCED", WorldType.Pangea) => ElevationProfile.CreateExperimental(type, 17, 2.5, .035, 2.5, .18, 2, 5, 16, 5.5),
            ("BALANCED", WorldType.Continents) => ElevationProfile.CreateExperimental(type, 17, 3.5, .030, 2.5, .12, 3, 8, 15, 5),
            ("BALANCED", WorldType.Archipelagos) => ElevationProfile.CreateExperimental(type, 15.5, 4.5, .020, 1.5, .04, 5, 12, 13, 4.5),
            ("REGIONAL", WorldType.Pangea) => ElevationProfile.CreateExperimental(type, 17, 2.75, .035, 2.5, .18, 1, 4, 17, 6),
            ("REGIONAL", WorldType.Continents) => ElevationProfile.CreateExperimental(type, 17, 4, .030, 2.5, .12, 2, 6, 17, 5.5),
            ("REGIONAL", WorldType.Archipelagos) => ElevationProfile.CreateExperimental(type, 15, 5, .020, 1.5, .04, 4, 9, 15, 4.5),
            _ => throw new ArgumentException("Unknown calibration candidate or unsupported WorldType.")
        };
    }
}

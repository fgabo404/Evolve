// Isolates fine intensity calibration against the frozen Very-high 1.60 reference.
// Keeps Coastal and neutral profiles available only for historical verification.
namespace Evolve.Experimental.Archipelagos;

internal static class CalibrationProfiles
{
    internal const string Selected = "coastal";
    internal static IReadOnlyDictionary<string, ArchipelagosProfile> All { get; } = new Dictionary<string, ArchipelagosProfile>
    {
        ["reference"] = new(),
        ["coastal"] = new() { NoiseCostWeight = 2.5, FineNoiseMix = .35 },
        ["very-high"] = new() { NoiseCostWeight = 2.5, FineNoiseMix = .35, DeformationStrength = 1.60 },
        ["variant-a"] = new() { NoiseCostWeight = 2.5, FineNoiseMix = .35, DeformationStrength = 1.70 },
        ["variant-b"] = new() { NoiseCostWeight = 2.5, FineNoiseMix = .35, DeformationStrength = 1.75 },
        ["variant-c"] = new() { NoiseCostWeight = 2.5, FineNoiseMix = .35, DeformationStrength = 1.80 }
    };
}

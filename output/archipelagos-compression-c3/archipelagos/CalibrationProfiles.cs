// Defines three coherent deformation intensities against the unchanged Coastal reference.
// Keeps the neutral historical profile accessible for earlier optimization checks.
namespace Evolve.Experimental.Archipelagos;

internal static class CalibrationProfiles
{
    internal const string Selected = "coastal";
    internal static IReadOnlyDictionary<string, ArchipelagosProfile> All { get; } = new Dictionary<string, ArchipelagosProfile>
    {
        ["reference"] = new(),
        ["coastal"] = new() { NoiseCostWeight = 2.5, FineNoiseMix = .35 },
        ["moderate"] = new() { NoiseCostWeight = 2.5, FineNoiseMix = .35, DeformationStrength = .65 },
        ["high"] = new() { NoiseCostWeight = 2.5, FineNoiseMix = .35, DeformationStrength = 1.10 },
        ["very-high"] = new() { NoiseCostWeight = 2.5, FineNoiseMix = .35, DeformationStrength = 1.60 }
    };
}

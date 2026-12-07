// Defines reproducible experimental alternatives relative to the hierarchy in commit 6c492b7.
// Defaults remain the neutral reference so optimization equivalence can be tested separately.
namespace Evolve.Experimental.Archipelagos;

internal static class CalibrationProfiles
{
    internal const string Selected = "coastal";
    internal static IReadOnlyDictionary<string, ArchipelagosProfile> All { get; } = new Dictionary<string, ArchipelagosProfile>
    {
        ["reference"] = new(),
        ["coastal"] = new() { NoiseCostWeight = 2.5, FineNoiseMix = .35 },
        ["grouped"] = new()
        {
            NoiseCostWeight = 2,
            FineNoiseMix = .30,
            BirthDriftFraction = .18,
            GroupGraphExtentFraction = .25,
            PrimaryBudgetShare = .40,
            BirthPreferenceScale = .14,
            GroupSpreadScaleFraction = .30
        },
        ["varied"] = new()
        {
            NoiseCostWeight = 4,
            FineNoiseMix = .45,
            PrimaryBudgetShare = .22,
            SmallChildWeight = .10,
            BudgetWeightPower = 3.2
        }
    };
}

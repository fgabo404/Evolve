// Centralizes the local compression-growth experiment; no production profile or version is changed.
// Defines hierarchy, bounded budget alternatives and prospective component identity limits.
namespace Evolve.Experimental.Archipelagos;

internal sealed record ArchipelagosProfile
{
    public double MinimumLandFraction { get; init; } = .35;
    public double MaximumLandFraction { get; init; } = .40;
    public int GroupTargets { get; init; } = 20;
    public int NucleiPerGroup { get; init; } = 5;
    public int BudgetAlternatives { get; init; } = 12;
    public int HierarchicalChildren { get; init; } = 6;
    public double PrimaryBudgetShare { get; init; } = .3;
    public double MaximumComponentTargetShare { get; init; } = .10;
    public double BirthDriftFraction { get; init; } = .25;
    public int BirthAlternatives { get; init; } = 32;
    public double MinimumConvergence { get; init; } = .15;
    public double GroupGraphExtentFraction { get; init; } = .30;
    public double GroupSpreadScaleFraction { get; init; } = .35;
    public double NucleusSpreadScaleFraction { get; init; } = .14;
    public double NucleusCompressionPower { get; init; } = 2;
    public double CompressionCostWeight { get; init; } = 16;
    public double NoiseCostWeight { get; init; } = .5;
    public double FineNoiseMix { get; init; }
    public int FineNoiseFrequency { get; init; } = 53;
    public double BirthPreferenceScale { get; init; } = .20;
    public double SmallChildWeight { get; init; } = .20;
    public double DeformationStrength { get; init; }
    public int BroadNoiseFrequency { get; init; } = 7;
    public int CoastalNoiseFrequency { get; init; } = 23;
    public double MinimumBudgetWeight { get; init; } = .2;
    public double BudgetWeightRange { get; init; } = 3;
    public double BudgetWeightPower { get; init; } = 2.5;
}

// Holds the owner-approved Coastal/1.80 compression-guided hierarchy without experimental alternatives.
// Supplies fixed production parameters to ArchipelagosGenerator and its transient growth metric.
namespace Evolve.Engine.WorldGeneration.Layers.Landmass;

internal sealed record ArchipelagosProfile
{
    public double MinimumLandFraction { get; } = .35;
    public double MaximumLandFraction { get; } = .40;
    public int GroupTargets { get; } = 20;
    public int BudgetAlternatives { get; } = 12;
    public int HierarchicalChildren { get; } = 6;
    public double PrimaryBudgetShare { get; } = .3;
    public double MaximumComponentTargetShare { get; } = .10;
    public double BirthDriftFraction { get; } = .25;
    public int BirthAlternatives { get; } = 32;
    public double MinimumConvergence { get; } = .15;
    public double GroupGraphExtentFraction { get; } = .30;
    public double GroupSpreadScaleFraction { get; } = .35;
    public double NucleusSpreadScaleFraction { get; } = .14;
    public double NucleusCompressionPower { get; } = 2;
    public double CompressionCostWeight { get; } = 16;
    public double NoiseCostWeight { get; } = 2.5;
    public double FineNoiseMix { get; } = .35;
    public int FineNoiseFrequency { get; } = 53;
    public double BirthPreferenceScale { get; } = .20;
    public double SmallChildWeight { get; } = .20;
    public double DeformationStrength { get; } = 1.80;
    public int BroadNoiseFrequency { get; } = 7;
    public int CoastalNoiseFrequency { get; } = 23;
    public double MinimumBudgetWeight { get; } = .2;
    public double BudgetWeightRange { get; } = 3;
    public double BudgetWeightPower { get; } = 2.5;
}

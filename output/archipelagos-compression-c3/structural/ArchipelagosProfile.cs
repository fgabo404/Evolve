// Defines isolated structural experiment settings over the exact approved Coastal/1.80 baseline.
// Separates directional, segmentation, prospective-shape and budget changes without modifying production.
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Landmass;

namespace Evolve.Experimental.Structural;

internal sealed record ArchipelagosProfile
{
    public double MinimumLandFraction { get; init; } = .35;
    public double MaximumLandFraction { get; init; } = .40;
    public int GroupTargets { get; init; } = 20;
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
    public double NoiseCostWeight { get; init; } = 2.5;
    public double FineNoiseMix { get; init; } = .35;
    public int FineNoiseFrequency { get; init; } = 53;
    public double BirthPreferenceScale { get; init; } = .20;
    public double SmallChildWeight { get; init; } = .20;
    public double DeformationStrength { get; init; } = 1.80;
    public int BroadNoiseFrequency { get; init; } = 7;
    public int CoastalNoiseFrequency { get; init; } = 23;
    public double MinimumBudgetWeight { get; init; } = .2;
    public double BudgetWeightRange { get; init; } = 3;
    public double BudgetWeightPower { get; init; } = 2.5;
    public double AnisotropyRetention { get; init; } = 1;
    public double DirectionalDecay { get; init; }
    public double AngularVariation { get; init; }
    public double SegmentationWeight { get; init; }
    public double ShapeWeight { get; init; }

    internal static IReadOnlyDictionary<string, ArchipelagosProfile> Alternatives { get; } = CreateProfiles();
    private static IReadOnlyDictionary<string, ArchipelagosProfile> CreateProfiles()
    {
        var reference = new ArchipelagosProfile();
        var a = reference with { AnisotropyRetention = .88, DirectionalDecay = .12, AngularVariation = .10 };
        var b = a with { SegmentationWeight = .85 };
        var c = b with { ShapeWeight = 1, PrimaryBudgetShare = .27, BudgetWeightRange = 2.7 };
        return new Dictionary<string, ArchipelagosProfile>
        {
            ["reference"] = reference, ["a"] = a, ["b"] = b, ["c"] = c,
            ["c-no-shape"] = c with { ShapeWeight = 0 },
            ["c-no-budget"] = c with { PrimaryBudgetShare = .30, BudgetWeightRange = 3 }
        };
    }
}

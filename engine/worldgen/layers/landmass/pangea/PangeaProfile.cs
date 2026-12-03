// Centralizes the adjustable experimental Pangea assembly policy, separate from frozen tectonic profiles.
// These dimensionless controls describe land distribution, never elevations or new Grid dimensions.
namespace Evolve.Engine.WorldGeneration.Layers.Landmass;

public sealed record PangeaProfile
{
    public const string Revision = "pangea-assembly-experimental-v1";
    public double MinimumLandFraction { get; init; } = .40;
    public double MaximumLandFraction { get; init; } = .45;
    public double MinimumMainlandShare { get; init; } = .90;
    public double MaximumMainlandShare { get; init; } = .97;
    public int MinimumNuclei { get; init; } = 3;
    public int MaximumNuclei { get; init; } = 6;
    public int MaximumAttempts { get; init; } = 3;
    public double JoinRadiusFraction { get; init; } = .035;
    public double CoreRadiusFraction { get; init; } = .065;
    public double AssemblyBudgetFraction { get; init; } = .32;
    public double WarpFraction { get; init; } = .045;
    public int BroadFrequency { get; init; } = 3;
    public int RegionalFrequency { get; init; } = 9;
    public int CoastalFrequency { get; init; } = 24;
    public int MinimumRegions { get; init; } = 4;
    public int MaximumRegions { get; init; } = 6;
    public int NucleusSamples { get; init; } = 1024;
    public double MinimumNucleusSpacing { get; init; } = .125;
    public double MaximumNucleusExtent { get; init; } = .9;
    public double SeparationWeight { get; init; } = 3;
    public double SeparationCap { get; init; } = .35;
    public double ExtentPenalty { get; init; } = .8;
    public double MinimumCoreScale { get; init; } = .7;
    public double MaximumCoreScale { get; init; } = 1.5;
    public double FavorCostWeight { get; init; } = .75;
    public double NoiseCostWeight { get; init; } = 2.6;
    public double MinimumGrowthCost { get; init; } = .18;
    public double MaximumGrowthCost { get; init; } = 6;
    public double MinimumIslandFraction { get; init; } = .0006;
    public double MaximumIslandFraction { get; init; } = .003;
    public double IslandNoiseWeight { get; init; } = 2;
    public double IslandJitterWeight { get; init; } = .15;
    public double BroadNoiseWeight { get; init; } = .55;
    public double RegionalNoiseWeight { get; init; } = .30;
    public double CoastalNoiseWeight { get; init; } = .15;
    public double RegionWeight { get; init; } = .65;
    public double MotionWeight { get; init; } = .25;
    public double CompressionWeight { get; init; } = .65;
    public double ExtensionWeight { get; init; } = .45;
    public double ShearWeight { get; init; } = .20;
    public double BoundaryWeight { get; init; } = .25;
    public double PotentialWeight { get; init; } = .30;
    public double FlowWeight { get; init; } = .25;
    public double VerticalWeight { get; init; } = .45;

    internal void Validate()
    {
        double[] fractions = [MinimumLandFraction, MaximumLandFraction, MinimumMainlandShare,
            MaximumMainlandShare, JoinRadiusFraction, CoreRadiusFraction, AssemblyBudgetFraction, WarpFraction];
        double[] weights = [RegionWeight, MotionWeight, CompressionWeight, ExtensionWeight, ShearWeight,
            BoundaryWeight, PotentialWeight, FlowWeight, VerticalWeight, SeparationWeight, ExtentPenalty,
            FavorCostWeight, NoiseCostWeight, IslandNoiseWeight, IslandJitterWeight,
            BroadNoiseWeight, RegionalNoiseWeight, CoastalNoiseWeight];
        double[] positive = [MinimumNucleusSpacing, MaximumNucleusExtent, SeparationCap, MinimumCoreScale,
            MaximumCoreScale, MinimumGrowthCost, MaximumGrowthCost, MinimumIslandFraction, MaximumIslandFraction];
        if (fractions.Any(value => !double.IsFinite(value) || value <= 0 || value >= 1) ||
            positive.Any(value => !double.IsFinite(value) || value <= 0 || value > 16) ||
            weights.Any(value => !double.IsFinite(value) || value < 0 || value > 4) ||
            MinimumLandFraction < .40 || MaximumLandFraction > .45 || MinimumLandFraction > MaximumLandFraction ||
            MinimumMainlandShare < .90 || MaximumMainlandShare > .97 || MinimumMainlandShare > MaximumMainlandShare ||
            MinimumNuclei < 3 || MaximumNuclei > 6 || MinimumNuclei > MaximumNuclei ||
            MaximumAttempts < 1 || MaximumAttempts > 8 ||
            MinimumRegions < 1 || MaximumRegions > 14 || MinimumRegions > MaximumRegions ||
            NucleusSamples < 1 || NucleusSamples > 16384 || MinimumCoreScale > MaximumCoreScale ||
            MinimumGrowthCost > MaximumGrowthCost || MinimumIslandFraction > MaximumIslandFraction ||
            MaximumIslandFraction >= 1 || BroadNoiseWeight + RegionalNoiseWeight + CoastalNoiseWeight <= 0 ||
            BroadFrequency < 1 || RegionalFrequency < 1 || CoastalFrequency < 1 ||
            BroadFrequency > 128 || RegionalFrequency > 128 || CoastalFrequency > 128)
            throw new ArgumentException("Invalid experimental Pangea profile.");
    }
}

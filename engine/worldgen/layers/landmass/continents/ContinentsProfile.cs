// Centralizes the experimental Continents quotas, structural shape controls and tectonic scoring weights.
// Defines a measurable continent/island boundary without changing the common Landmass binary contract.
namespace Evolve.Engine.WorldGeneration.Layers.Landmass;

public sealed record ContinentsProfile
{
    public double MinimumLandFraction { get; init; } = .40;
    public double MaximumLandFraction { get; init; } = .45;
    public int MinimumGroups { get; init; } = 2;
    public int MaximumGroups { get; init; } = 4;
    public int MinimumContinents { get; init; } = 2;
    public int MaximumContinents { get; init; } = 4;
    public int MinimumNuclei { get; init; } = 2;
    public int MaximumNuclei { get; init; } = 4;
    public double MinimumContinentShare { get; init; } = .10;
    public double MaximumIslandShare { get; init; } = .05;
    public int MaximumIslands { get; init; } = 6;
    public double MaximumIslandBudgetShare { get; init; } = .035;
    public double MinimumGroupBudgetShare { get; init; } = .14;
    public double MinimumBudgetWeight { get; init; } = .55;
    public double MaximumBudgetWeight { get; init; } = 2;
    public double MinimumIslandScale { get; init; } = .6;
    public double MaximumIslandScale { get; init; } = 1.4;
    public int MinimumRegions { get; init; } = 2;
    public int MaximumRegions { get; init; } = 4;
    public int MaximumAttempts { get; init; } = 16;
    public int AnchorSamples { get; init; } = 768;
    public int NucleusSamples { get; init; } = 512;
    public double MinimumAnchorSpacing { get; init; } = .60;
    public double AnchorSpreadWeight { get; init; } = 4;
    public double NucleusReach { get; init; } = 1.2;
    public double MinimumNucleusSpacing { get; init; } = .06;
    public double NucleusSpreadWeight { get; init; } = 1.1;
    public double NucleusDistancePenalty { get; init; } = .3;
    public double NucleusDirectionWeight { get; init; } = .9;
    public double JoinRadiusFraction { get; init; } = .018;
    public double CoreRadiusFraction { get; init; } = .025;
    public double MinimumCoreScale { get; init; } = .6;
    public double MaximumCoreScale { get; init; } = 1.5;
    public double InitialBudgetFraction { get; init; } = .60;
    public double DirectionalGrowthWeight { get; init; } = .75;
    public double DirectionalDriftWeight { get; init; } = .2;
    public double WarpFraction { get; init; } = .08;
    public int BroadFrequency { get; init; } = 2;
    public int RegionalFrequency { get; init; } = 7;
    public int CoastalFrequency { get; init; } = 24;
    public double BroadNoiseWeight { get; init; } = .62;
    public double RegionalNoiseWeight { get; init; } = .30;
    public double CoastalNoiseWeight { get; init; } = .08;
    public double FavorCostWeight { get; init; } = .7;
    public double NoiseCostWeight { get; init; } = 2.3;
    public double MinimumGrowthCost { get; init; } = .18;
    public double MaximumGrowthCost { get; init; } = 6;
    public double RegionWeight { get; init; } = .55;
    public double MotionWeight { get; init; } = .25;
    public double CompressionWeight { get; init; } = .65;
    public double ExtensionWeight { get; init; } = .45;
    public double ShearWeight { get; init; } = .20;
    public double BoundaryWeight { get; init; } = .25;
    public double PotentialWeight { get; init; } = .30;
    public double FlowWeight { get; init; } = .25;
    public double VerticalWeight { get; init; } = .45;
    public double IslandNoiseWeight { get; init; } = 2;
    public double IslandJitterWeight { get; init; } = .15;
    public double IslandClearanceWeight { get; init; } = 1.35;
    public double IslandSpaceWeight { get; init; } = .65;
    public double IslandRadiusMultiplier { get; init; } = 1.7;
    public double IslandCapacityMultiplier { get; init; } = 1.5;
    public int IslandShortlist { get; init; } = 32;

    // Validate quotas against the authorized envelope; shape controls remain explicit calibration inputs.
    internal void Validate()
    {
        double[] positive = [MinimumAnchorSpacing, AnchorSpreadWeight, NucleusReach, MinimumNucleusSpacing,
            NucleusSpreadWeight, NucleusDistancePenalty, NucleusDirectionWeight, JoinRadiusFraction,
            CoreRadiusFraction, MinimumCoreScale, MaximumCoreScale, InitialBudgetFraction,
            WarpFraction, MinimumGrowthCost, MaximumGrowthCost, IslandRadiusMultiplier, IslandCapacityMultiplier,
            MinimumBudgetWeight, MaximumBudgetWeight, MinimumIslandScale, MaximumIslandScale];
        double[] weights = [DirectionalGrowthWeight, DirectionalDriftWeight, BroadNoiseWeight, RegionalNoiseWeight,
            CoastalNoiseWeight, FavorCostWeight, NoiseCostWeight, RegionWeight, MotionWeight, CompressionWeight,
            ExtensionWeight, ShearWeight, BoundaryWeight, PotentialWeight, FlowWeight, VerticalWeight,
            IslandNoiseWeight, IslandJitterWeight, IslandClearanceWeight, IslandSpaceWeight];
        if (!double.IsFinite(MinimumLandFraction) || !double.IsFinite(MaximumLandFraction) ||
            MinimumLandFraction < .40 || MaximumLandFraction > .45 || MinimumLandFraction > MaximumLandFraction ||
            !double.IsFinite(MinimumContinentShare) || MinimumContinentShare <= .05 || MinimumContinentShare > .25 ||
            !double.IsFinite(MaximumIslandShare) || MaximumIslandShare < 0 || MaximumIslandShare > .05 ||
            !double.IsFinite(MaximumIslandBudgetShare) || MaximumIslandBudgetShare < 0 || MaximumIslandBudgetShare > MaximumIslandShare ||
            !double.IsFinite(MinimumGroupBudgetShare) || MinimumGroupBudgetShare <= MinimumContinentShare || MinimumGroupBudgetShare * MaximumGroups >= 1 ||
            MinimumGroups < 2 || MaximumGroups > 4 || MinimumGroups > MaximumGroups ||
            MinimumContinents < 2 || MaximumContinents > 4 || MinimumContinents > MaximumContinents ||
            MinimumNuclei < 2 || MaximumNuclei > 4 || MinimumNuclei > MaximumNuclei ||
            MaximumIslands < 0 || MaximumIslands > 6 || MaximumAttempts < 1 || MaximumAttempts > 64 ||
            AnchorSamples < 1 || AnchorSamples > 16384 || NucleusSamples < 1 || NucleusSamples > 16384 ||
            IslandShortlist < 1 || IslandShortlist > 1024 ||
            MinimumRegions < 1 || MaximumRegions > 14 || MinimumRegions > MaximumRegions ||
            positive.Any(value => !double.IsFinite(value) || value <= 0 || value > 16) ||
            weights.Any(value => !double.IsFinite(value) || value < 0 || value > 8) ||
            MinimumCoreScale > MaximumCoreScale || MinimumBudgetWeight > MaximumBudgetWeight ||
            MinimumIslandScale > MaximumIslandScale || InitialBudgetFraction >= 1 ||
            MinimumGrowthCost > MaximumGrowthCost ||
            BroadNoiseWeight + RegionalNoiseWeight + CoastalNoiseWeight <= 0 ||
            BroadFrequency < 1 || RegionalFrequency < 1 || CoastalFrequency < 1 ||
            BroadFrequency > 128 || RegionalFrequency > 128 || CoastalFrequency > 128)
            throw new ArgumentException("Invalid experimental Continents profile.");
    }
}

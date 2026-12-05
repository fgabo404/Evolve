// Centralizes the authorized Archipelagos envelope and experimental convergence/shape controls.
// Keeps source association and group coherence explicit without changing the common Landmass codec.
namespace Evolve.Engine.WorldGeneration.Layers.Landmass;

public sealed record ArchipelagosProfile
{
    public double MinimumLandFraction { get; init; } = .35;
    public double MaximumLandFraction { get; init; } = .40;
    public int MinimumGroups { get; init; } = 4;
    public int MaximumGroups { get; init; } = 8;
    public int MinimumIslands { get; init; } = 20;
    public int MaximumIslands { get; init; } = 60;
    public double MaximumIslandShare { get; init; } = .08;
    // Births are intermediate nuclei, not final islands. Smaller initial unions retain headroom
    // for sourced expansion and natural mergers without imposing an ocean exclusion ring.
    public double MaximumBirthIslandShare { get; init; } = .025;
    public int MinimumBirths { get; init; } = 60;
    public int MaximumBirths { get; init; } = 80;
    public int MinimumBirthsPerGroup { get; init; } = 3;
    public int MaximumAttempts { get; init; } = 24;
    public int MaximumBirthTrials { get; init; } = 24;
    public int MaximumExpansionTrials { get; init; } = 512;
    public int DeferredBirthReserve { get; init; } = 8;
    public double ExpansionBudgetFraction { get; init; } = .002;
    public double MinimumConvergence { get; init; } = .1;
    public double MinimumSegmentLength { get; init; } = .08;
    public int MaximumSourceGap { get; init; } = 4;
    public double MinimumConvergentFraction { get; init; } = .5;
    public double MaximumNucleusOffset { get; init; } = .20;
    // Fractions of Grid rows are explicit geometric belts, not kilometers or a physical mantle model.
    public double MaximumLandSourceDistance { get; init; } = .30;
    public double MaximumGroupGap { get; init; } = .14;
    public double SegmentSpreadWeight { get; init; } = 2;
    public double SegmentStrengthWeight { get; init; } = .5;
    public double SegmentLengthWeight { get; init; } = .6;
    public double MinimumBudgetWeight { get; init; } = .45;
    public double MaximumBudgetWeight { get; init; } = 1.7;
    public double BirthClearanceWeight { get; init; } = 6;
    public double BirthSpaceWeight { get; init; } = 1;
    public double BirthJitterWeight { get; init; } = .2;
    public int BirthCandidates { get; init; } = 96;
    public double DirectionalGrowthWeight { get; init; } = .3;
    public double SourceDistanceWeight { get; init; } = .1;
    public double CrowdingCostWeight { get; init; } = 8;
    public double WarpFraction { get; init; } = .07;
    public int BroadFrequency { get; init; } = 3;
    public int RegionalFrequency { get; init; } = 9;
    public int CoastalFrequency { get; init; } = 25;
    public double BroadNoiseWeight { get; init; } = .55;
    public double RegionalNoiseWeight { get; init; } = .35;
    public double CoastalNoiseWeight { get; init; } = .5;
    public double NoiseCostWeight { get; init; } = 3;
    public double FavorCostWeight { get; init; } = .4;
    public double MinimumGrowthCost { get; init; } = .2;
    public double MaximumGrowthCost { get; init; } = 6;
    public double CompressionWeight { get; init; } = .7;
    public double ExtensionWeight { get; init; } = .3;
    public double ShearWeight { get; init; } = .15;
    public double PotentialWeight { get; init; } = .25;
    public double FlowWeight { get; init; } = .2;
    public double VerticalWeight { get; init; } = .45;
    public double MotionWeight { get; init; } = .2;
    public double MotionNormalizationSpeed { get; init; } = 8;

    // Shape calibration may tighten the envelope, but cannot silently change any owner-approved quota.
    internal void Validate()
    {
        double[] positive = [MinimumConvergence, MinimumSegmentLength, MaximumLandSourceDistance, MaximumGroupGap,
            MinimumBudgetWeight, MaximumBudgetWeight, MinimumGrowthCost, MaximumGrowthCost, ExpansionBudgetFraction, MotionNormalizationSpeed];
        double[] weights = [SegmentSpreadWeight, SegmentStrengthWeight, SegmentLengthWeight, BirthClearanceWeight,
            BirthSpaceWeight, BirthJitterWeight, DirectionalGrowthWeight, SourceDistanceWeight, CrowdingCostWeight, WarpFraction,
            BroadNoiseWeight, RegionalNoiseWeight, CoastalNoiseWeight, NoiseCostWeight, FavorCostWeight,
            CompressionWeight, ExtensionWeight, ShearWeight, PotentialWeight, FlowWeight, VerticalWeight, MotionWeight];
        if (!double.IsFinite(MinimumLandFraction) || !double.IsFinite(MaximumLandFraction) ||
            MinimumLandFraction < .35 || MaximumLandFraction > .40 || MinimumLandFraction > MaximumLandFraction ||
            MinimumGroups < 4 || MaximumGroups > 8 || MinimumGroups > MaximumGroups ||
            MinimumIslands < 20 || MaximumIslands > 60 || MinimumIslands > MaximumIslands ||
            !double.IsFinite(MaximumIslandShare) || MaximumIslandShare <= 0 || MaximumIslandShare > .08 ||
            !double.IsFinite(MaximumBirthIslandShare) || MaximumBirthIslandShare <= 0 || MaximumBirthIslandShare > MaximumIslandShare ||
            MinimumBirths < MinimumIslands || MaximumBirths > 160 || MinimumBirths > MaximumBirths ||
            MinimumBirthsPerGroup < 1 || MinimumBirthsPerGroup > 8 || MinimumBirths < MaximumGroups * MinimumBirthsPerGroup ||
            MaximumAttempts < 1 || MaximumAttempts > 64 || BirthCandidates < 1 || BirthCandidates > 2048 ||
            MaximumBirthTrials < 1 || MaximumBirthTrials > 128 ||
            MaximumExpansionTrials < 1 || MaximumExpansionTrials > 1024 ||
            DeferredBirthReserve < 0 || DeferredBirthReserve > MaximumIslands - MinimumIslands ||
            MaximumSourceGap < 0 || MaximumSourceGap > 8 || !double.IsFinite(MinimumConvergentFraction) ||
            MinimumConvergentFraction < .5 || MinimumConvergentFraction > 1 ||
            !double.IsFinite(MaximumNucleusOffset) || MaximumNucleusOffset < 0 || MaximumNucleusOffset > .20 ||
            positive.Any(value => !double.IsFinite(value) || value <= 0 || value > 64) ||
            weights.Any(value => !double.IsFinite(value) || value < 0 || value > 16) ||
            MinimumBudgetWeight > MaximumBudgetWeight || MinimumGrowthCost > MaximumGrowthCost ||
            MaximumNucleusOffset > MaximumLandSourceDistance ||
            MaximumLandSourceDistance > .30 || MaximumGroupGap > .30 || MinimumSegmentLength > 1 || ExpansionBudgetFraction > .01 ||
            BroadNoiseWeight + RegionalNoiseWeight + CoastalNoiseWeight <= 0 ||
            BroadFrequency < 1 || RegionalFrequency < 1 || CoastalFrequency < 1 ||
            BroadFrequency > 128 || RegionalFrequency > 128 || CoastalFrequency > 128)
            throw new ArgumentException("Invalid Archipelagos profile or unauthorized geographic envelope.");
    }
}

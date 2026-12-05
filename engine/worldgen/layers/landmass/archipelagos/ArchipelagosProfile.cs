// Defines continuous whole-arc field controls and the authorized land-coverage envelope.
// Island counts, family counts and individual shares are reported references, never patch-growth quotas.
namespace Evolve.Engine.WorldGeneration.Layers.Landmass;

public sealed record ArchipelagosProfile
{
    public double MinimumLandFraction { get; init; } = .35;
    public double MaximumLandFraction { get; init; } = .40;
    public int MaximumArcs { get; init; } = 32;
    public int MaximumAttempts { get; init; } = 3;
    public double MinimumConvergence { get; init; } = .15;
    public double ConvergenceContrast { get; init; } = .65;
    public double MinimumConvergentLength { get; init; } = .04;
    public double ArcSpreadWeight { get; init; } = 1;
    public double ArcIntensityWeight { get; init; } = 1;
    public double ArcLengthWeight { get; init; } = 1;
    public double SamplingFraction { get; init; } = .01;
    public double ConvergenceSmoothingFraction { get; init; } = .025;
    public double TangentSmoothingFraction { get; init; } = .025;
    public double LongitudinalScale { get; init; } = .18;
    public double RegionalScale { get; init; } = .12;
    public double RegionalWeight { get; init; } = .6;
    public double TransverseFrequencyRatio { get; init; } = 3;
    public double LongitudinalContrast { get; init; } = 4;
    public double FormationBias { get; init; } = -.15;
    public double WidthFraction { get; init; } = .08;
    public double WidthVariation { get; init; } = .65;
    public double CurvatureWidthWeight { get; init; } = .3;
    public double KernelAlongFraction { get; init; } = .02;
    public double WarpFraction { get; init; } = .025;
    public int WarpFrequency { get; init; } = 6;
    public int CoastFrequency { get; init; } = 28;
    public double CoastWeight { get; init; } = .8;
    public double CoastBias { get; init; } = .15;
    public double CompressionWeight { get; init; } = .25;
    public double ExtensionWeight { get; init; } = .15;
    public double ShearWeight { get; init; } = .1;
    public double PotentialWeight { get; init; } = .2;
    public double FlowWeight { get; init; } = .15;
    public double VerticalWeight { get; init; } = .3;
    public double MotionWeight { get; init; } = .1;

    // Bounds protect field arithmetic and coverage without turning experimental shape references into gates.
    internal void Validate()
    {
        double[] fractions = [MinimumConvergentLength, SamplingFraction, ConvergenceSmoothingFraction,
            TangentSmoothingFraction, LongitudinalScale, RegionalScale, WidthFraction, KernelAlongFraction];
        double[] weights = [ArcSpreadWeight, ArcIntensityWeight, ArcLengthWeight, CurvatureWidthWeight, CoastWeight,
            CompressionWeight, ExtensionWeight, ShearWeight, PotentialWeight, FlowWeight, VerticalWeight, MotionWeight];
        if (!double.IsFinite(MinimumLandFraction) || !double.IsFinite(MaximumLandFraction) ||
            MinimumLandFraction < .35 || MaximumLandFraction > .40 || MinimumLandFraction > MaximumLandFraction ||
            MaximumArcs < 1 || MaximumArcs > 32 || MaximumAttempts < 1 || MaximumAttempts > 8 ||
            !double.IsFinite(MinimumConvergence) || MinimumConvergence <= 0 || MinimumConvergence > 64 ||
            fractions.Any(value => !double.IsFinite(value) || value < .005 || value > .5) || WidthFraction > .15 ||
            weights.Any(value => !double.IsFinite(value) || value < 0 || value > 4) ||
            !double.IsFinite(WidthVariation) || WidthVariation < 0 || WidthVariation > .8 ||
            !double.IsFinite(RegionalWeight) || RegionalWeight < 0 || RegionalWeight > 1 ||
            !double.IsFinite(CoastBias) || CoastBias < 0 || CoastBias > 1 ||
            !double.IsFinite(ConvergenceContrast) || ConvergenceContrast < 0 || ConvergenceContrast > 1 ||
            !double.IsFinite(TransverseFrequencyRatio) || TransverseFrequencyRatio < 1 || TransverseFrequencyRatio > 8 ||
            !double.IsFinite(WarpFraction) || WarpFraction < 0 || WarpFraction > .05 ||
            !double.IsFinite(LongitudinalContrast) || LongitudinalContrast < 0 || LongitudinalContrast > 8 ||
            !double.IsFinite(FormationBias) || FormationBias < -2 || FormationBias > 2 ||
            WarpFrequency < 1 || WarpFrequency > 128 || CoastFrequency < 1 || CoastFrequency > 128)
            throw new ArgumentException("Invalid continuous archipelago field profile.");
    }
}

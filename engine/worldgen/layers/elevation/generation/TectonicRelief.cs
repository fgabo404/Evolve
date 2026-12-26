// Computes a signed private tectonic contribution from published deformation and boundary geometry.
// Selects exact C2 BALANCED by default while retaining explicit historical profiles and CORE publication authority.
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

namespace Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;

internal readonly record struct TectonicReliefParameters(double Uplift, double Rift, double Shoulder, double Shear,
    double CoreWeight, double FoothillWeight, double RegionalWeight, double WidthBroad, double WidthRegional,
    double LongitudinalBroad, double LongitudinalRegional, double CrestVariation);

internal readonly record struct TectonicReliefProfile(double CoreWidth, double FoothillWidth, double RegionalWidth,
    TectonicReliefVariant Variant = TectonicReliefVariant.Baseline)
{
    internal const double Uplift = 42, RiftDepth = 10, RiftShoulder = 3, ShearHeight = 2, SpeedScale = 8;
    internal const int BroadFrequency = 3, RegionalFrequency = 11;
    public TectonicReliefParameters Parameters => Variant switch
    {
        TectonicReliefVariant.Baseline => new(42, 10, 3, 2, .65, .25, .10, .22, .12, .20, .10, 0),
        TectonicReliefVariant.Balanced => new(50, 12, 4, 2, .55, .30, .15, .30, .20, .25, .20, .45),
        TectonicReliefVariant.Alpine => new(62, 14, 4, 2.2, .72, .20, .08, .30, .20, .30, .20, .65),
        _ => throw new ArgumentOutOfRangeException(nameof(Variant))
    };
    internal static TectonicReliefProfile ForVariant(WorldType type, TectonicReliefVariant variant)
    {
        if (!Enum.IsDefined(variant)) throw new ArgumentOutOfRangeException(nameof(variant));
        var baseline = ForWorldType(type);
        return variant switch
        {
            TectonicReliefVariant.Balanced => new(baseline.CoreWidth * 1.10, baseline.FoothillWidth * 1.15, baseline.RegionalWidth * 1.10, variant),
            TectonicReliefVariant.Alpine => new(baseline.CoreWidth * .90, baseline.FoothillWidth * 1.10, baseline.RegionalWidth * .90, variant),
            _ => baseline
        };
    }
    // Historical C1 widths remain independent of the selected productive profile.
    internal static TectonicReliefProfile SelectedForWorldType(WorldType type) => ForVariant(type, TectonicReliefVariant.Balanced);
    internal static TectonicReliefProfile ForWorldType(WorldType type) => type switch
    {
        WorldType.Pangea => new(.012, .030, .055),
        WorldType.Continents => new(.010, .025, .045),
        WorldType.Archipelagos => new(.008, .018, .035),
        WorldType.RealEarth => throw new NotSupportedException("Tectonic relief for RealEarth is not implemented."),
        _ => throw new ArgumentOutOfRangeException(nameof(type))
    };
}

internal readonly record struct TectonicReliefTerms(double Uplift, double Rift, double Shoulder, double Shear)
{
    public double Total => Uplift - Rift + Shoulder + Shear;
}

internal sealed class TectonicRelief
{
    private readonly double[] contributions;
    private readonly ContinentalBase continentalBase;
    private readonly HexGridData grid;
    private readonly TectonicData tectonics;
    private readonly LandmassData landmass;
    private readonly ulong broadSeed, regionalSeed;
    public TectonicGeometry Geometry { get; }
    public TectonicReliefProfile Profile { get; }
    public int CellCount => contributions.Length;

    // Later private contributions must share this exact Base instance, not an equivalent rebuilt view.
    internal bool UsesBase(ContinentalBase candidate) => ReferenceEquals(continentalBase, candidate);

    internal MantleAdjustment CreateMantle(GenerationRequest request, MantleAdjustmentVariant variant) =>
        new(request, grid, tectonics, landmass, this, variant);

    // Bind downstream composition to the same immutable inputs and selected relief.
    internal bool UsesSelectedInputs(GenerationRequest request, HexGridData candidateGrid,
        TectonicData candidateTectonics, LandmassData candidateLandmass) =>
        ReferenceEquals(grid, candidateGrid) && ReferenceEquals(tectonics, candidateTectonics) &&
        ReferenceEquals(landmass, candidateLandmass) && continentalBase.UsesInputs(request, candidateGrid, candidateLandmass) &&
        Profile == TectonicReliefProfile.SelectedForWorldType(request.Settings.WorldType);

    private TectonicRelief(ContinentalBase continentalBase, TectonicGeometry geometry, TectonicReliefProfile profile,
        double[] contributions, HexGridData grid, TectonicData tectonics, LandmassData landmass, ulong broadSeed, ulong regionalSeed)
    {
        this.continentalBase = continentalBase; Geometry = geometry; Profile = profile; this.contributions = contributions;
        this.grid = grid; this.tectonics = tectonics; this.landmass = landmass;
        this.broadSeed = broadSeed; this.regionalSeed = regionalSeed;
    }

    // All inputs are immutable published views; this private calculation never executes or publishes a CORE layer.
    public static TectonicRelief Create(GenerationRequest request, HexGridData grid, TectonicData tectonics,
        LandmassData landmass, ContinentalBase continentalBase)
    {
        ArgumentNullException.ThrowIfNull(request);
        return Create(request, grid, tectonics, landmass, continentalBase, TectonicReliefProfile.SelectedForWorldType(request.Settings.WorldType));
    }

    internal static TectonicRelief Create(GenerationRequest request, HexGridData grid, TectonicData tectonics,
        LandmassData landmass, ContinentalBase continentalBase, TectonicReliefProfile profile) =>
        Create(request, grid, tectonics, landmass, continentalBase, profile, null);

    private static TectonicRelief Create(GenerationRequest request, HexGridData grid, TectonicData tectonics,
        LandmassData landmass, ContinentalBase continentalBase, TectonicReliefProfile profile, TectonicGeometry? preparedGeometry)
    {
        ArgumentNullException.ThrowIfNull(request); ArgumentNullException.ThrowIfNull(grid);
        ArgumentNullException.ThrowIfNull(tectonics); ArgumentNullException.ThrowIfNull(landmass); ArgumentNullException.ThrowIfNull(continentalBase);
        if (!tectonics.HasMotion || !tectonics.HasBoundaries || !tectonics.HasInfluence || !tectonics.HasMantle ||
            tectonics.CellCount != grid.CellCount || landmass.CellCount != grid.CellCount || continentalBase.CellCount != grid.CellCount ||
            tectonics.Size != request.Settings.MapSize || landmass.Size != request.Settings.MapSize ||
            !continentalBase.UsesInputs(request, grid, landmass) ||
            !ReferenceEquals(continentalBase.Profile, ElevationProfile.ForWorldType(request.Settings.WorldType)))
            throw new ArgumentException("Tectonic relief requires matching complete published dynamics, Grid, Landmass and Continental Base.");
        int reach = checked((int)Math.Ceiling((double)tectonics.DynamicsProfile.Radius * tectonics.DynamicsProfile.Cutoff));
        var geometry = preparedGeometry ?? TectonicGeometry.Create(grid, Enumerable.Range(0, tectonics.BoundaryCount).Select(tectonics.GetBoundary), Math.Min(grid.CellCount - 1, reach));
        var random = ElevationGenerator.CreateProcessRandom(request, ElevationProcess.TectonicRelief);
        ulong broadSeed = random.NextUInt64(), regionalSeed = random.NextUInt64();
        var values = new double[grid.CellCount];
        var result = new TectonicRelief(continentalBase, geometry, profile, values, grid, tectonics, landmass, broadSeed, regionalSeed);
        for (int cell = 0; cell < grid.CellCount; cell++)
        {
            if (landmass.IsOcean(cell)) continue;
            var terms = result.GetTerms(cell);
            // Preserve C1's exact channel grouping, including floating-point evaluation order.
            double raw = terms.Uplift + (terms.Shoulder - terms.Rift) + terms.Shear;
            if (!double.IsFinite(raw)) throw new InvalidOperationException("Tectonic relief produced a non-finite contribution.");
            values[cell] = raw;
        }
        return result;
    }

    // Profiles change only scalar morphology and output values, so the immutable source geometry is reused.
    internal TectonicRelief WithProfile(GenerationRequest request, TectonicReliefProfile profile) =>
        Create(request, grid, tectonics, landmass, continentalBase, profile, Geometry);

    // Inspection recomputes scalar terms only for the selected cell, avoiding four permanent inspection arrays.
    public TectonicReliefTerms GetTerms(int cell)
    {
        if ((uint)cell >= (uint)CellCount) throw new ArgumentOutOfRangeException(nameof(cell));
        if (landmass.IsOcean(cell)) return default;
        var influence = tectonics.GetInfluence(cell);
        TectonicReliefTerms Channel(int channel)
        {
            var guide = Geometry.GetGuide(cell, channel);
            if (guide.BoundaryIndex < 0) return default;
            var variation = SampleVariation(grid, cell, Geometry.GetBoundary(guide.BoundaryIndex).Normal, broadSeed, regionalSeed);
            return Evaluate(Profile, grid.Rows, influence, guide.Distance, variation.Broad, variation.Regional);
        }
        var c = Channel(0); var e = Channel(1); var s = Channel(2);
        return new(c.Uplift, e.Rift, e.Shoulder, s.Shear);
    }

    public double GetContribution(int cellId)
    {
        double raw = GetRawContribution(cellId), height = continentalBase.GetBaseHeight(cellId);
        // A depression cannot turn existing land into water. Retain raw diagnostics without a second world array.
        return height == 0 ? 0 : Math.Max(1 - height, raw);
    }
    public double GetRawContribution(int cellId)
    {
        if ((uint)cellId >= (uint)CellCount) throw new ArgumentOutOfRangeException(nameof(cellId));
        return contributions[cellId];
    }
    public double GetProvisionalHeight(int cellId) => continentalBase.GetBaseHeight(cellId) + GetContribution(cellId);

    // The same pure kernel is exercised by controlled synthetic tests; no boundary amplitude is added twice.
    internal static TectonicReliefTerms Evaluate(TectonicReliefProfile profile, int rows, TectonicCellInfluence influence,
        double activeDistance, double broad, double regional)
    {
        if (rows <= 0 || !double.IsFinite(activeDistance) || activeDistance < 0 ||
            !double.IsFinite(broad) || !double.IsFinite(regional) || Math.Abs(broad) > 1 || Math.Abs(regional) > 1 ||
            !float.IsFinite(influence.Compression) || !float.IsFinite(influence.Extension) || !float.IsFinite(influence.Shear) ||
            influence.Compression < 0 || influence.Extension < 0 || influence.Shear < 0)
            throw new ArgumentException("Invalid tectonic relief kernel input.");
        double core = Math.Max(.75, rows * profile.CoreWidth);
        var parameters = profile.Parameters;
        double foothill = Math.Max(1.5, rows * profile.FoothillWidth);
        double regionalWidth = Math.Max(2, rows * profile.RegionalWidth);
        double d = activeDistance * (1 + parameters.WidthBroad * broad + parameters.WidthRegional * regional);
        double published = influence.DistanceToBoundary;
        double proximity = Math.Exp(-Math.Pow(published / regionalWidth, 2));
        double Strength(float value) => value / (value + TectonicReliefProfile.SpeedScale);
        double c = Strength(influence.Compression), e = Strength(influence.Extension), s = Strength(influence.Shear);
        double longitudinal = 1 + parameters.LongitudinalBroad * broad + parameters.LongitudinalRegional * regional;
        double crest = 1 + parameters.CrestVariation * (.6 * regional + .4 * broad);
        double uplift = parameters.Uplift * longitudinal * proximity *
            (parameters.CoreWeight * c * Math.Exp(-Math.Pow(d / core, 2)) * crest + parameters.FoothillWeight * Math.Sqrt(c) * Math.Exp(-Math.Pow(d / foothill, 2)) +
             parameters.RegionalWeight * Math.Sqrt(Math.Sqrt(c)) * Math.Exp(-Math.Pow(d / regionalWidth, 2)));
        double rift = parameters.Rift * e * longitudinal * Math.Exp(-Math.Pow(d / core, 2));
        double side = d / foothill;
        double shoulder = parameters.Shoulder * Math.Sqrt(e) * side * side * Math.Exp(1 - side * side);
        double shear = parameters.Shear * s * regional * Math.Exp(-Math.Pow(d / foothill, 2));
        return new(uplift, rift, shoulder, shear);
    }

    // Symmetric tangent samples preserve axial orientation (n and -n agree), horizontal periodicity and open poles.
    internal static (double Broad, double Regional) SampleVariation(HexGridData grid, int cell, TectonicVector normal, ulong broadSeed, ulong regionalSeed)
    {
        var center = FlatHexGeometry.Center(grid.GetOffset(cell));
        double width = FlatHexGeometry.PeriodWidth(grid.Columns), height = FlatHexGeometry.MapHeight(grid.Rows);
        double offset = .015 * grid.Rows * Math.Sqrt(3);
        return SampleVariation(center.X / width, center.Y / height, -normal.Y * offset / width, normal.X * offset / height, broadSeed, regionalSeed);
    }

    internal static (double Broad, double Regional) SampleVariation(double u, double v, double tangentX, double tangentY, ulong broadSeed, ulong regionalSeed)
    {
        if (!double.IsFinite(u) || !double.IsFinite(v) || !double.IsFinite(tangentX) || !double.IsFinite(tangentY))
            throw new ArgumentException("Relief noise coordinates must be finite.");
        u -= Math.Floor(u);
        double Broad(double x, double y) => PeriodicTectonicNoise.Sample(x, y, 1, 1, TectonicReliefProfile.BroadFrequency, broadSeed);
        double broad = .5 * Broad(u, v) + .25 * (Broad(u + tangentX, v + tangentY) + Broad(u - tangentX, v - tangentY));
        double regional = PeriodicTectonicNoise.Sample(u, v, 1, 1, TectonicReliefProfile.RegionalFrequency, regionalSeed);
        return (broad, regional);
    }
}

// Computes a signed private tectonic contribution from published deformation and boundary geometry.
// Shares one provisional model across WorldTypes; preserves BALANCED, ocean identity and CORE publication authority.
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

namespace Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;

internal readonly record struct TectonicReliefProfile(double CoreWidth, double FoothillWidth, double RegionalWidth)
{
    internal const double Uplift = 42, RiftDepth = 10, RiftShoulder = 3, ShearHeight = 2, SpeedScale = 8;
    internal const int BroadFrequency = 3, RegionalFrequency = 11;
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
    public TectonicGeometry Geometry { get; }
    public TectonicReliefProfile Profile { get; }
    public int CellCount => contributions.Length;

    private TectonicRelief(ContinentalBase continentalBase, TectonicGeometry geometry, TectonicReliefProfile profile, double[] contributions) =>
        (this.continentalBase, Geometry, Profile, this.contributions) = (continentalBase, geometry, profile, contributions);

    // All inputs are immutable published views; this private calculation never executes or publishes a CORE layer.
    public static TectonicRelief Create(GenerationRequest request, HexGridData grid, TectonicData tectonics,
        LandmassData landmass, ContinentalBase continentalBase)
    {
        ArgumentNullException.ThrowIfNull(request); ArgumentNullException.ThrowIfNull(grid);
        ArgumentNullException.ThrowIfNull(tectonics); ArgumentNullException.ThrowIfNull(landmass); ArgumentNullException.ThrowIfNull(continentalBase);
        if (!tectonics.HasMotion || !tectonics.HasBoundaries || !tectonics.HasInfluence || !tectonics.HasMantle ||
            tectonics.CellCount != grid.CellCount || landmass.CellCount != grid.CellCount || continentalBase.CellCount != grid.CellCount ||
            tectonics.Size != request.Settings.MapSize || landmass.Size != request.Settings.MapSize ||
            !continentalBase.UsesInputs(request, grid, landmass) ||
            !ReferenceEquals(continentalBase.Profile, ElevationProfile.ForWorldType(request.Settings.WorldType)))
            throw new ArgumentException("Tectonic relief requires matching complete published dynamics, Grid, Landmass and Continental Base.");
        var profile = TectonicReliefProfile.ForWorldType(request.Settings.WorldType);
        int reach = checked((int)Math.Ceiling((double)tectonics.DynamicsProfile.Radius * tectonics.DynamicsProfile.Cutoff));
        var geometry = TectonicGeometry.Create(grid, Enumerable.Range(0, tectonics.BoundaryCount).Select(tectonics.GetBoundary), Math.Min(grid.CellCount - 1, reach));
        var random = ElevationGenerator.CreateProcessRandom(request, ElevationProcess.TectonicRelief);
        ulong broadSeed = random.NextUInt64(), regionalSeed = random.NextUInt64();
        var values = new double[grid.CellCount];
        for (int cell = 0; cell < grid.CellCount; cell++)
        {
            if (landmass.IsOcean(cell)) continue;
            var influence = tectonics.GetInfluence(cell);
            double SumChannel(int channel)
            {
                var guide = geometry.GetGuide(cell, channel);
                if (guide.BoundaryIndex < 0) return 0;
                var normal = geometry.GetBoundary(guide.BoundaryIndex).Normal;
                var variation = SampleVariation(grid, cell, normal, broadSeed, regionalSeed);
                var terms = Evaluate(profile, grid.Rows, influence, guide.Distance, variation.Broad, variation.Regional);
                return channel == 0 ? terms.Uplift : channel == 1 ? terms.Shoulder - terms.Rift : terms.Shear;
            }
            double raw = SumChannel(0) + SumChannel(1) + SumChannel(2);
            if (!double.IsFinite(raw)) throw new InvalidOperationException("Tectonic relief produced a non-finite contribution.");
            values[cell] = raw;
        }
        return new(continentalBase, geometry, profile, values);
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
        double foothill = Math.Max(1.5, rows * profile.FoothillWidth);
        double regionalWidth = Math.Max(2, rows * profile.RegionalWidth);
        double d = activeDistance * (1 + .22 * broad + .12 * regional);
        double published = influence.DistanceToBoundary;
        double proximity = Math.Exp(-Math.Pow(published / regionalWidth, 2));
        double Strength(float value) => value / (value + TectonicReliefProfile.SpeedScale);
        double c = Strength(influence.Compression), e = Strength(influence.Extension), s = Strength(influence.Shear);
        double longitudinal = 1 + .20 * broad + .10 * regional;
        double uplift = TectonicReliefProfile.Uplift * longitudinal * proximity *
            (.65 * c * Math.Exp(-Math.Pow(d / core, 2)) + .25 * Math.Sqrt(c) * Math.Exp(-Math.Pow(d / foothill, 2)) +
             .10 * Math.Sqrt(Math.Sqrt(c)) * Math.Exp(-Math.Pow(d / regionalWidth, 2)));
        double rift = TectonicReliefProfile.RiftDepth * e * longitudinal * Math.Exp(-Math.Pow(d / core, 2));
        double side = d / foothill;
        double shoulder = TectonicReliefProfile.RiftShoulder * Math.Sqrt(e) * side * side * Math.Exp(1 - side * side);
        double shear = TectonicReliefProfile.ShearHeight * s * regional * Math.Exp(-Math.Pow(d / foothill, 2));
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

// Computes provisional double-precision regional base heights from immutable Grid and Landmass inputs.
// Reuses ContinentalGeometry and periodic noise, consuming only ELVBASE1; never publishes partial Elevation.
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

namespace Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;

internal sealed class ContinentalBase
{
    private readonly HexGridData grid;
    private readonly GenerationRequest request;
    private readonly double[] heights;
    private readonly LandmassData landmass;
    private readonly double[] componentOffsets;
    private readonly ulong primarySeed;
    private readonly ulong secondarySeed;
    public ContinentalGeometry Geometry { get; }
    public ElevationProfile Profile { get; }
    public int CellCount => heights.Length;

    private ContinentalBase(GenerationRequest request, HexGridData grid, LandmassData landmass, ContinentalGeometry geometry, ElevationProfile profile,
        ulong primarySeed, ulong secondarySeed)
    {
        this.grid = grid;
        this.request = request;
        this.landmass = landmass;
        componentOffsets = new double[geometry.ComponentCount];
        Geometry = geometry;
        Profile = profile;
        this.primarySeed = primarySeed;
        this.secondarySeed = secondarySeed;
        heights = new double[grid.CellCount];
    }

    // Derive geometry from this exact Landmass view, avoiding externally mismatched geometry/input cohorts.
    // Two seed draws are fixed across sizes/component counts; coordinate sampling consumes no further random words.
    public static ContinentalBase Create(GenerationRequest request, HexGridData grid, LandmassData landmass)
    {
        ArgumentNullException.ThrowIfNull(request);
        return Create(request, grid, landmass, ElevationProfile.ForWorldType(request.Settings.WorldType));
    }

    // Both production and isolated calibration execute this one path; no alternative owns context publication.
    internal static ContinentalBase Create(GenerationRequest request, HexGridData grid, LandmassData landmass,
        ElevationProfile profile)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(grid);
        ArgumentNullException.ThrowIfNull(landmass);
        ArgumentNullException.ThrowIfNull(profile);
        if (profile.WorldType != request.Settings.WorldType)
            throw new ArgumentException("Continental Base profile and request world types differ.");
        if (landmass.Size != request.Settings.MapSize)
            throw new ArgumentException("Continental Base request and Landmass sizes differ.");
        var geometry = ContinentalGeometry.Calculate(grid, landmass);
        var random = ElevationGenerator.CreateProcessRandom(request, ElevationProcess.ContinentalBase);
        var result = new ContinentalBase(request, grid, landmass, geometry, profile, random.NextUInt64(), random.NextUInt64());
        for (int id = 1; id <= geometry.ComponentCount; id++)
        {
            double scale = Math.Sqrt(geometry.GetComponent(id).MapShare);
            result.componentOffsets[id - 1] = profile.ComponentAmplitude * (2 * scale / (scale + profile.ComponentScale) - 1);
        }
        for (int cell = 0; cell < grid.CellCount; cell++)
        {
            if (landmass.IsOcean(cell)) continue;
            double raw = result.GetRawBaseHeight(cell);
            if (!double.IsFinite(raw)) throw new InvalidOperationException("Continental Base produced a non-finite land height.");
            result.heights[cell] = Math.Clamp(raw, ElevationProfile.MinimumBaseHeight, ElevationProfile.MaximumBaseHeight);
        }
        return result;
    }

    public double GetBaseHeight(int cellId)
    {
        if ((uint)cellId >= (uint)CellCount) throw new ArgumentOutOfRangeException(nameof(cellId));
        return heights[cellId];
    }

    // Later private contributions must compose with this exact immutable input cohort, not another world's base.
    internal bool UsesInputs(GenerationRequest candidate, HexGridData candidateGrid, LandmassData candidateLandmass) =>
        ReferenceEquals(request, candidate) && ReferenceEquals(grid, candidateGrid) && ReferenceEquals(landmass, candidateLandmass);

    // Recompute the same private composition for pre-clamp diagnostics without retaining another height array.
    // The immutable Landmass reference and small component offsets cannot change after construction.
    internal double GetRawBaseHeight(int cellId)
    {
        if ((uint)cellId >= (uint)CellCount) throw new ArgumentOutOfRangeException(nameof(cellId));
        if (landmass.IsOcean(cellId)) return 0;
        var terms = GetContributions(cellId);
        return terms.Initial + terms.Coastal + terms.Component + terms.Regional;
    }

    // Share the exact composition with read-only Laboratory inspection, preserving evaluation order.
    internal (double Initial, double Coastal, double Component, double Regional) GetContributions(int cellId)
    {
        if ((uint)cellId >= (uint)CellCount) throw new ArgumentOutOfRangeException(nameof(cellId));
        if (landmass.IsOcean(cellId)) return default;
        var (primary, secondary) = GetRegionalFields(cellId);
        double coastal = -Profile.CoastalAmplitude * Math.Exp(-Geometry.GetRelativeCoastalDistance(cellId) / Profile.CoastalDecayScale);
        double regional = Profile.PrimaryAmplitude * primary + Profile.SecondaryAmplitude * secondary;
        return (Profile.InitialLevel, coastal, componentOffsets[landmass.GetLandmassId(cellId) - 1], regional);
    }

    // Normalize actual center positions by the cylindrical period and bounded map height, including half-row offsets.
    // Continuous fields exist over ocean too; final provisional ocean heights remain exactly zero.
    public (double Primary, double Secondary) GetRegionalFields(int cellId)
    {
        var offset = grid.GetOffset(cellId);
        return SampleRegionalFields((offset.Column + 2d / 3) / grid.Columns,
            (offset.Row + .5 * (offset.Column & 1) + .5) / (grid.Rows + .5));
    }

    // X is periodic in one full world; Y is open and never wraps between poles.
    // Recompute diagnostic samples through the same pure primitive instead of retaining two extra world arrays.
    public (double Primary, double Secondary) SampleRegionalFields(double horizontal, double vertical)
    {
        if (!double.IsFinite(horizontal) || !double.IsFinite(vertical) || vertical < 0 || vertical > 1)
            throw new ArgumentOutOfRangeException(nameof(vertical), "Regional coordinates require finite X and bounded map Y.");
        horizontal -= Math.Floor(horizontal);
        return (PeriodicTectonicNoise.Sample(horizontal, vertical, 1, 1, Profile.PrimaryFrequency, primarySeed),
            PeriodicTectonicNoise.Sample(horizontal, vertical, 1, 1, Profile.SecondaryFrequency, secondarySeed));
    }
}

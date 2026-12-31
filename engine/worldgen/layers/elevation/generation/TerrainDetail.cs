// Calculates private adaptive Terrain Detail from the exact selected Base/Relief/Mantle cohort on demand.
// Reuses frozen periodic noise and cylindrical neighbors; owns no per-cell buffer and cannot publish Elevation.
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

namespace Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;

public readonly record struct TerrainDetailFields(double Regional, double Intermediate, double Local);
public readonly record struct TerrainDetailResponse(double Height, double Roughness, double Tectonics,
    double Coast, double Regional, double Intermediate, double Local);
public readonly record struct TerrainDetailSample(double Previous, double Roughness, double TectonicContribution,
    int CoastalDistance, TerrainDetailFields Fields, TerrainDetailResponse Response,
    double RegionalAmplitude, double IntermediateAmplitude, double LocalAmplitude,
    double Regional, double Intermediate, double Local, double Raw, double Applied, double Provisional)
{
    public bool FloorActive => Raw != Applied;
}

internal sealed class TerrainDetail
{
    private readonly HexGridData grid;
    private readonly LandmassData landmass;
    private readonly ContinentalGeometry geometry;
    private readonly TectonicRelief relief;
    private readonly MantleAdjustment mantle;
    internal TerrainDetailProfile Profile { get; }
    internal (ulong Regional, ulong Intermediate, ulong Local) Seeds { get; }
    internal const int SeedWordCount = 3;

    internal TerrainDetail(GenerationRequest request, HexGridData grid, TectonicData tectonics,
        LandmassData landmass, ContinentalBase continentalBase, TectonicRelief relief, MantleAdjustment mantle, TerrainDetailVariant variant = TerrainDetailVariant.Balanced)
    {
        ArgumentNullException.ThrowIfNull(request); ArgumentNullException.ThrowIfNull(grid);
        ArgumentNullException.ThrowIfNull(tectonics); ArgumentNullException.ThrowIfNull(landmass);
        ArgumentNullException.ThrowIfNull(continentalBase); ArgumentNullException.ThrowIfNull(relief);
        ArgumentNullException.ThrowIfNull(mantle);
        if (!continentalBase.UsesInputs(request, grid, landmass) || !relief.UsesBase(continentalBase) ||
            !relief.UsesSelectedInputs(request, grid, tectonics, landmass) || !mantle.UsesSelectedRelief(relief))
            throw new ArgumentException("Terrain Detail requires the exact selected Base/Relief/Mantle cohort.");
        Profile = TerrainDetailProfile.ForWorldType(request.Settings.WorldType, variant);
        this.grid = grid; this.landmass = landmass; geometry = continentalBase.Geometry;
        this.relief = relief; this.mantle = mantle;
        Seeds = DrawFieldSeeds(ElevationGenerator.CreateProcessRandom(request, ElevationProcess.TerrainDetail));
    }

    // The initial configuration consumes exactly three words, in Regional/Intermediate/Local order.
    // No PRNG instance survives construction, so cell sampling cannot advance any stream.
    internal static (ulong Regional, ulong Intermediate, ulong Local) DrawFieldSeeds(DeterministicStageRandom random)
    {
        ArgumentNullException.ThrowIfNull(random);
        return (random.NextUInt64(), random.NextUInt64(), random.NextUInt64());
    }

    internal int CellCount => grid.CellCount;
    // Profile changes reuse the original three seeds and immutable inputs; they are not a new generation attempt.
    private TerrainDetail(TerrainDetail source,TerrainDetailProfile profile)
    {
        if(profile.WorldType!=source.Profile.WorldType)throw new ArgumentException("Profile world types differ.");
        grid=source.grid;landmass=source.landmass;geometry=source.geometry;relief=source.relief;mantle=source.mantle;
        Profile=profile;Seeds=source.Seeds;
    }
    internal TerrainDetail WithProfile(TerrainDetailProfile profile)=>new(this,profile);
    // Difference diagnostics reuse invariant previous heights, roughness and response inputs rather than reevaluating B/T/M.
    internal TerrainDetailSample OnPrevious(int cell,TerrainDetailSample source,TerrainDetailProfile? sourceProfile=null)
    {
        bool land=landmass.IsLand(cell);TerrainDetailFields fields=default;
        if(land)
        {
            if(sourceProfile is null)fields=GetFields(cell);
            else
            {
                var center=FlatHexGeometry.Center(grid.GetOffset(cell));double period=FlatHexGeometry.PeriodWidth(grid.Columns);
                double u=center.X/period,v=center.Y/period;u-=Math.Floor(u);
                fields=new(Profile.RegionalFrequency==sourceProfile.RegionalFrequency?source.Fields.Regional:PeriodicTectonicNoise.Sample(u,v,1,1,Profile.RegionalFrequency,Seeds.Regional),
                    Profile.IntermediateFrequency==sourceProfile.IntermediateFrequency?source.Fields.Intermediate:PeriodicTectonicNoise.Sample(u,v,1,1,Profile.IntermediateFrequency,Seeds.Intermediate),
                    Profile.LocalFrequency==sourceProfile.LocalFrequency?source.Fields.Local:PeriodicTectonicNoise.Sample(u,v,1,1,Profile.LocalFrequency,Seeds.Local));
            }
        }
        return Evaluate(Profile,source.Previous,source.Roughness,source.TectonicContribution,source.CoastalDistance,grid.Rows,fields,land);
    }
    internal double GetPrevious(int cell) => mantle.GetSample(cell).Provisional;

    // Ignore oceans and missing polar neighbors; use only the immutable pre-detail heights.
    internal double GetRoughness(int cell)
    {
        _ = grid.GetOffset(cell);
        if (landmass.IsOcean(cell)) return 0;
        Span<double> neighbors = stackalloc double[6]; int count = 0;
        for (int direction = 0; direction < 6; direction++)
            if (grid.TryGetNeighbor(cell, (HexDirection)direction, out int neighbor) && landmass.IsLand(neighbor))
                neighbors[count++] = GetPrevious(neighbor);
        return Roughness(GetPrevious(cell), neighbors[..count]);
    }

    // Scaled RMS avoids overflowing intermediate squares and returns zero for isolated terrestrial cells.
    internal static double Roughness(double previous, ReadOnlySpan<double> terrestrialNeighbors)
    {
        if (!double.IsFinite(previous) || previous < 1) throw new ArgumentOutOfRangeException(nameof(previous));
        double scale = 0;
        foreach (double value in terrestrialNeighbors)
        {
            if (!double.IsFinite(value) || value < 1) throw new ArgumentException("Roughness requires terrestrial previous heights.");
            scale = Math.Max(scale, Math.Abs(value - previous));
        }
        if (scale == 0) return 0;
        double squares = 0;
        foreach (double value in terrestrialNeighbors) { double delta = (value - previous) / scale; squares += delta * delta; }
        return scale * Math.Sqrt(squares / terrestrialNeighbors.Length);
    }

    internal TerrainDetailFields GetFields(int cell)
    {
        var center = FlatHexGeometry.Center(grid.GetOffset(cell));
        double period = FlatHexGeometry.PeriodWidth(grid.Columns);
        return SampleFields(center.X / period, center.Y / period);
    }

    // Both axes use the same physical unit, preserving isotropic wavelengths; only X wraps.
    internal TerrainDetailFields SampleFields(double u, double v)
    {
        if (!double.IsFinite(u) || !double.IsFinite(v)) throw new ArgumentException("Terrain Detail coordinates must be finite.");
        u -= Math.Floor(u);
        return new(PeriodicTectonicNoise.Sample(u, v, 1, 1, Profile.RegionalFrequency, Seeds.Regional),
            PeriodicTectonicNoise.Sample(u, v, 1, 1, Profile.IntermediateFrequency, Seeds.Intermediate),
            PeriodicTectonicNoise.Sample(u, v, 1, 1, Profile.LocalFrequency, Seeds.Local));
    }

    internal TerrainDetailSample GetSample(int cell)
    {
        _ = grid.GetOffset(cell);
        if (landmass.IsOcean(cell)) return Evaluate(Profile, 0, 0, 0, -1, grid.Rows, default, false);
        return Evaluate(Profile, GetPrevious(cell), GetRoughness(cell), relief.GetContribution(cell),
            geometry.GetCoastalDistance(cell), grid.Rows, GetFields(cell), true);
    }

    // Sample each immutable pre-detail height once, then calculate RMS in the original neighbor order.
    // Both arrays are caller-owned temporary workspace; no world cache survives construction.
    internal void SampleAll(double[] heights, double[] roughness)
    {
        if (heights.Length != CellCount || roughness.Length != CellCount || ReferenceEquals(heights, roughness))
            throw new ArgumentException("Terrain sampling requires two distinct complete workspaces.");
        for (int cell = 0; cell < CellCount; cell++) heights[cell] = landmass.IsLand(cell) ? GetPrevious(cell) : 0;
        Span<double> neighbors = stackalloc double[6];
        for (int cell = 0; cell < CellCount; cell++)
        {
            if (landmass.IsOcean(cell)) { roughness[cell] = 0; continue; }
            int count = 0;
            for (int direction = 0; direction < 6; direction++)
                if (grid.TryGetNeighbor(cell, (HexDirection)direction, out int next) && landmass.IsLand(next))
                    neighbors[count++] = heights[next];
            roughness[cell] = Roughness(heights[cell], neighbors[..count]);
        }
        // Overwrite previous heights only after every RMS value has read the unchanged cohort.
        for (int cell = 0; cell < CellCount; cell++)
            if (landmass.IsLand(cell)) heights[cell] = Evaluate(Profile, heights[cell], roughness[cell],
                relief.GetContribution(cell), geometry.GetCoastalDistance(cell), grid.Rows, GetFields(cell), true).Provisional;
    }

    private static double Smooth(double value, double low, double high)
    {
        double t = Math.Clamp((value - low) / (high - low), 0, 1);
        return t * t * (3 - 2 * t);
    }

    // Continuous bounded responses distinguish smooth high plateaus from rough tectonic mountain belts.
    internal static TerrainDetailResponse Adapt(double previous, double roughness, double tectonic, int coast, int rows)
    {
        if (!double.IsFinite(previous) || previous < 1 || !double.IsFinite(roughness) || roughness < 0 ||
            !double.IsFinite(tectonic) || coast < 0 || rows <= 0) throw new ArgumentException("Invalid Terrain Detail adaptation input.");
        double h = Smooth(previous, 8, 40), r = Smooth(roughness, .25, 4);
        double t = 1 - 12 / (12 + Math.Abs(tectonic));
        double coastal = .35 + .65 * Smooth(coast, 0, .025 * rows);
        return new(h, r, t, coastal, .20 + .35 * h + .25 * r + .20 * t,
            .10 + .15 * h + .50 * r + .25 * t, .05 + .05 * h + .65 * r + .25 * t);
    }

    // Compose only the new contribution; original B/T/M, geography and publication ownership remain untouched.
    internal static TerrainDetailSample Evaluate(TerrainDetailProfile profile, double previous, double roughness,
        double tectonic, int coast, int rows, TerrainDetailFields fields, bool land)
    {
        ArgumentNullException.ThrowIfNull(profile);
        if (!double.IsFinite(fields.Regional) || Math.Abs(fields.Regional) > 1 ||
            !double.IsFinite(fields.Intermediate) || Math.Abs(fields.Intermediate) > 1 ||
            !double.IsFinite(fields.Local) || Math.Abs(fields.Local) > 1 || rows <= 0)
            throw new ArgumentException("Invalid Terrain Detail fields or dimensions.");
        if (!land)
        {
            if (previous != 0 || roughness != 0 || tectonic != 0 || coast != -1) throw new ArgumentException("Ocean Terrain Detail inputs must be zero with absent coast.");
            return new(0, 0, 0, -1, fields, default, 0, 0, 0, 0, 0, 0, 0, 0, 0);
        }
        var response = Adapt(previous, roughness, tectonic, coast, rows);
        double regionalAmplitude = profile.RegionalAmplitude * response.Regional * response.Coast;
        double intermediateAmplitude = profile.IntermediateAmplitude * response.Intermediate * response.Coast;
        double localAmplitude = profile.LocalAmplitude * response.Local * response.Coast;
        double regional = fields.Regional * regionalAmplitude, intermediate = fields.Intermediate * intermediateAmplitude;
        double local = fields.Local * localAmplitude, raw = regional + intermediate + local;
        double applied = Math.Max(raw, 1 - previous), provisional = previous + applied;
        if (!double.IsFinite(provisional)) throw new InvalidOperationException("Terrain Detail produced non-finite elevation.");
        return new(previous, roughness, tectonic, coast, fields, response, regionalAmplitude, intermediateAmplitude,
            localAmplitude, regional, intermediate, local, raw, applied, provisional);
    }
}

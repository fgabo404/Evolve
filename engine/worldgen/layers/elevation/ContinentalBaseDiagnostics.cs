// Exposes immutable provisional Continental Base diagnostics without publishing a CORE layer.
// Laboratory and calibration checks share the actual production algorithm and one internal profile catalog.
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;

namespace Evolve.Engine.WorldGeneration.Layers.Elevation;

public enum ContinentalBaseVariant { Baseline, Balanced, Regional }

internal static class ContinentalBaseProfiles
{
    internal static ElevationProfile Get(ContinentalBaseVariant variant, WorldType type) => variant switch
    {
        ContinentalBaseVariant.Baseline => ElevationProfile.ForWorldType(type),
        ContinentalBaseVariant.Balanced => type switch
        {
            WorldType.Pangea => ElevationProfile.CreateExperimental(type, 17, 2.5, .035, 2.5, .18, 2, 5, 16, 5.5),
            WorldType.Continents => ElevationProfile.CreateExperimental(type, 17, 3.5, .030, 2.5, .12, 3, 8, 15, 5),
            WorldType.Archipelagos => ElevationProfile.CreateExperimental(type, 15.5, 4.5, .020, 1.5, .04, 5, 12, 13, 4.5),
            _ => throw new ArgumentOutOfRangeException(nameof(type))
        },
        ContinentalBaseVariant.Regional => type switch
        {
            WorldType.Pangea => ElevationProfile.CreateExperimental(type, 17, 2.75, .035, 2.5, .18, 1, 4, 17, 6),
            WorldType.Continents => ElevationProfile.CreateExperimental(type, 17, 4, .030, 2.5, .12, 2, 6, 17, 5.5),
            WorldType.Archipelagos => ElevationProfile.CreateExperimental(type, 15, 5, .020, 1.5, .04, 4, 9, 15, 4.5),
            _ => throw new ArgumentOutOfRangeException(nameof(type))
        },
        _ => throw new ArgumentOutOfRangeException(nameof(variant))
    };
}

public readonly record struct ContinentalBaseSample(int CellId, int LandmassId, int CoastalDistance,
    double RelativeCoastalDistance, double Primary, double Secondary, double Initial,
    double Coastal, double Component, double Regional, double Raw, double Final, double Difference)
{
    public bool IsLand => LandmassId > 0;
    // Strict comparisons distinguish actual clipping from naturally exact endpoints.
    public int ClampCategory => !IsLand ? 0 : Raw < 1 ? -2 : Raw > 40 ? 2 : Raw == 1 ? -1 : Raw == 40 ? 1 : 0;
}

public sealed class ContinentalBaseDiagnostics
{
    private readonly ContinentalBase data;
    private readonly ContinentalBase baseline;
    private readonly LandmassData landmass;
    private readonly GenerationRequest request;
    private readonly HexGridData grid;
    public ContinentalBaseVariant Variant { get; }
    public int CellCount => data.CellCount;

    private ContinentalBaseDiagnostics(ContinentalBase data, ContinentalBase baseline,
        LandmassData landmass, ContinentalBaseVariant variant, GenerationRequest request, HexGridData grid)
    {
        this.data = data; this.baseline = baseline; this.landmass = landmass; Variant = variant;
        this.request = request; this.grid = grid;
    }

    // No context mutator or executor is accepted: callers supply already checked immutable upstream views.
    public static ContinentalBaseDiagnostics Create(GenerationRequest request, HexGridData grid,
        LandmassData landmass, ContinentalBaseVariant variant)
    {
        ArgumentNullException.ThrowIfNull(request);
        var data = ContinentalBase.Create(request, grid, landmass, ContinentalBaseProfiles.Get(variant, request.Settings.WorldType));
        var baseline = variant == ContinentalBaseVariant.Baseline ? data : ContinentalBase.Create(request, grid, landmass);
        return new(data, baseline, landmass, variant, request, grid);
    }

    // Reuse the immutable BASELINE comparison across switches instead of recomputing its unchanged fields.
    public ContinentalBaseDiagnostics WithVariant(ContinentalBaseVariant variant)
    {
        if (!Enum.IsDefined(variant)) throw new ArgumentOutOfRangeException(nameof(variant));
        if (variant == Variant) return this;
        var next = variant == ContinentalBaseVariant.Baseline ? baseline :
            ContinentalBase.Create(request, grid, landmass, ContinentalBaseProfiles.Get(variant, request.Settings.WorldType));
        return new(next, baseline, landmass, variant, request, grid);
    }

    public ContinentalBaseSample GetSample(int cellId)
    {
        var terms = data.GetContributions(cellId);
        var fields = data.GetRegionalFields(cellId);
        return new(cellId, landmass.GetLandmassId(cellId), data.Geometry.GetCoastalDistance(cellId),
            data.Geometry.GetRelativeCoastalDistance(cellId), fields.Primary, fields.Secondary,
            terms.Initial, terms.Coastal, terms.Component, terms.Regional, data.GetRawBaseHeight(cellId),
            data.GetBaseHeight(cellId), data.GetBaseHeight(cellId) - baseline.GetBaseHeight(cellId));
    }
}

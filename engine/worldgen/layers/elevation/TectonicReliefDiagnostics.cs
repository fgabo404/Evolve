// Exposes selected BALANCED relief over published inputs and the exact shared Continental Base.
// Normal Laboratory creates one selected result; historical variants are reachable only by internal regression checks.
using Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

namespace Evolve.Engine.WorldGeneration.Layers.Elevation;

public enum MantleAdjustmentVariant { Baseline, Balanced, Dynamic }

public enum TectonicReliefVariant { Baseline, Balanced, Alpine }

public readonly record struct TectonicReliefSample(int CellId, byte PlateId, int LandmassId, double ContinentalBase,
    float Compression, float Extension, float Shear, uint BoundaryDistance,
    int CompressionGuideDistance, int ExtensionGuideDistance, int ShearGuideDistance,
    double Uplift, double Depression, double Shoulder, double ShearContribution,
    double Raw, double Applied, double Provisional)
{
    public bool IsLand => LandmassId > 0;
}

public sealed class TectonicReliefDiagnostics
{
    private readonly GenerationRequest request;
    private readonly HexGridData grid;
    private readonly TectonicData tectonics;
    private readonly LandmassData landmass;
    private readonly ContinentalBase baseData;
    private readonly TectonicRelief selected;
    public TectonicReliefVariant Variant => selected.Profile.Variant;
    public int CellCount => selected.CellCount;

    private TectonicReliefDiagnostics(GenerationRequest request, HexGridData grid, TectonicData tectonics, LandmassData landmass,
        ContinentalBase baseData, TectonicRelief selected) =>
        (this.request, this.grid, this.tectonics, this.landmass, this.baseData, this.selected) =
        (request, grid, tectonics, landmass, baseData, selected);

    public static TectonicReliefDiagnostics Create(GenerationRequest request, HexGridData grid, TectonicData tectonics,
        LandmassData landmass, ContinentalBaseDiagnostics continentalBase)
    {
        ArgumentNullException.ThrowIfNull(continentalBase);
        var baseData = continentalBase.GetSelectedBase(request, grid, landmass);
        var selected = TectonicRelief.Create(request, grid, tectonics, landmass, baseData);
        return new(request, grid, tectonics, landmass, baseData, selected);
    }

    // Only headless historical checks select alternatives; the public factory always selects BALANCED.
    internal TectonicReliefDiagnostics WithVariant(TectonicReliefVariant variant)
    {
        if (!Enum.IsDefined(variant)) throw new ArgumentOutOfRangeException(nameof(variant));
        if (Variant == variant) return this;
        var next = selected.WithProfile(request, TectonicReliefProfile.ForVariant(request.Settings.WorldType, variant));
        return new(request, grid, tectonics, landmass, baseData, next);
    }

    public MantleAdjustment CreateMantleAdjustment() => selected.CreateMantle(request, MantleAdjustmentVariant.Balanced);

    // The detail facade must share this exact selected Base/Relief cohort rather than reconstructing it.
    public TerrainDetailDiagnostics CreateTerrainDetail() => new(request,grid,tectonics,landmass,baseData,selected);

    public TectonicReliefSample GetSample(int cellId)
    {
        var influence = tectonics.GetInfluence(cellId); var terms = selected.GetTerms(cellId);
        return new(cellId, tectonics.GetPlateId(cellId), landmass.GetLandmassId(cellId), baseData.GetBaseHeight(cellId),
            influence.Compression, influence.Extension, influence.Shear, influence.DistanceToBoundary,
            selected.Geometry.GetGuide(cellId, 0).Distance, selected.Geometry.GetGuide(cellId, 1).Distance, selected.Geometry.GetGuide(cellId, 2).Distance,
            terms.Uplift, terms.Rift, terms.Shoulder, terms.Shear, selected.GetRawContribution(cellId), selected.GetContribution(cellId),
            selected.GetProvisionalHeight(cellId));
    }

    // Stable color uploads need heights only, not recomputation of all inspection terms for every cell.
    public (double Applied, double Provisional) GetHeights(int cellId) =>
        (selected.GetContribution(cellId), selected.GetProvisionalHeight(cellId));
}

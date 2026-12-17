// Exposes immutable private C2 calibration diagnostics over existing published inputs and a shared BALANCED base.
// Retains one BASELINE comparison and geometry; profile switches cannot execute or publish any CORE stage.
using Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

namespace Evolve.Engine.WorldGeneration.Layers.Elevation;

public enum TectonicReliefVariant { Baseline, Balanced, Alpine }

public readonly record struct TectonicReliefSample(int CellId, byte PlateId, int LandmassId, double ContinentalBase,
    float Compression, float Extension, float Shear, uint BoundaryDistance,
    int CompressionGuideDistance, int ExtensionGuideDistance, int ShearGuideDistance,
    double Uplift, double Depression, double Shoulder, double ShearContribution,
    double Raw, double Applied, double Provisional, double Difference)
{
    public bool IsLand => LandmassId > 0;
}

public sealed class TectonicReliefDiagnostics
{
    private readonly GenerationRequest request;
    private readonly TectonicData tectonics;
    private readonly LandmassData landmass;
    private readonly ContinentalBase baseData;
    private readonly TectonicRelief baseline, selected;
    public TectonicReliefVariant Variant => selected.Profile.Variant;
    public int CellCount => selected.CellCount;

    private TectonicReliefDiagnostics(GenerationRequest request, TectonicData tectonics, LandmassData landmass,
        ContinentalBase baseData, TectonicRelief baseline, TectonicRelief selected) =>
        (this.request, this.tectonics, this.landmass, this.baseData, this.baseline, this.selected) =
        (request, tectonics, landmass, baseData, baseline, selected);

    public static TectonicReliefDiagnostics Create(GenerationRequest request, HexGridData grid, TectonicData tectonics,
        LandmassData landmass, ContinentalBaseDiagnostics continentalBase)
    {
        ArgumentNullException.ThrowIfNull(continentalBase);
        var baseData = continentalBase.GetSelectedBase(request, grid, landmass);
        var baseline = TectonicRelief.Create(request, grid, tectonics, landmass, baseData);
        return new(request, tectonics, landmass, baseData, baseline, baseline);
    }

    public TectonicReliefDiagnostics WithVariant(TectonicReliefVariant variant)
    {
        if (!Enum.IsDefined(variant)) throw new ArgumentOutOfRangeException(nameof(variant));
        if (Variant == variant) return this;
        var next = variant == TectonicReliefVariant.Baseline ? baseline :
            baseline.WithProfile(request, TectonicReliefProfile.ForVariant(request.Settings.WorldType, variant));
        return new(request, tectonics, landmass, baseData, baseline, next);
    }

    public TectonicReliefSample GetSample(int cellId)
    {
        var influence = tectonics.GetInfluence(cellId); var terms = selected.GetTerms(cellId);
        return new(cellId, tectonics.GetPlateId(cellId), landmass.GetLandmassId(cellId), baseData.GetBaseHeight(cellId),
            influence.Compression, influence.Extension, influence.Shear, influence.DistanceToBoundary,
            selected.Geometry.GetGuide(cellId, 0).Distance, selected.Geometry.GetGuide(cellId, 1).Distance, selected.Geometry.GetGuide(cellId, 2).Distance,
            terms.Uplift, terms.Rift, terms.Shoulder, terms.Shear, selected.GetRawContribution(cellId), selected.GetContribution(cellId),
            selected.GetProvisionalHeight(cellId), selected.GetContribution(cellId) - baseline.GetContribution(cellId));
    }

    // Stable color uploads need heights only, not recomputation of all inspection terms for every cell.
    public (double Applied, double Provisional, double Difference) GetHeights(int cellId) =>
        (selected.GetContribution(cellId), selected.GetProvisionalHeight(cellId), selected.GetContribution(cellId) - baseline.GetContribution(cellId));
}

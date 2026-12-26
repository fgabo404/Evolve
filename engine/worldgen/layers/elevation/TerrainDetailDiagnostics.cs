// Exposes immutable E2 calibration readers over the same selected Base/Relief/Mantle cohort.
// Laboratory switches small readers only; no world buffers, publication authority or prior contribution recalculation is added.
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

namespace Evolve.Engine.WorldGeneration.Layers.Elevation;

public enum TerrainDetailVariant { Baseline, Balanced, Rugged }
public readonly record struct TerrainDetailInspection(TerrainDetailSample Sample, double Adaptation, double BaselineDifference);

public sealed class TerrainDetailDiagnostics
{
    private readonly TerrainDetail baseline;
    private readonly TerrainDetail selected;
    public TerrainDetailVariant Variant { get; }
    public WorldType WorldType => selected.Profile.WorldType;
    public int CellCount => selected.CellCount;
    public (int Regional,int Intermediate,int Local) Frequencies => (selected.Profile.RegionalFrequency,selected.Profile.IntermediateFrequency,selected.Profile.LocalFrequency);
    public (double Regional,double Intermediate,double Local) Amplitudes => (selected.Profile.RegionalAmplitude,selected.Profile.IntermediateAmplitude,selected.Profile.LocalAmplitude);

    internal TerrainDetailDiagnostics(GenerationRequest request,HexGridData grid,TectonicData tectonics,LandmassData landmass,
        ContinentalBase baseData,TectonicRelief relief)
    {
        baseline=new(request,grid,tectonics,landmass,baseData,relief,new MantleAdjustment(request,grid,tectonics,landmass,relief));
        selected=baseline;Variant=TerrainDetailVariant.Baseline;
    }
    private TerrainDetailDiagnostics(TerrainDetail baseline,TerrainDetailVariant variant)
    {
        this.baseline=baseline;Variant=variant;
        selected=variant==TerrainDetailVariant.Baseline?baseline:baseline.WithProfile(TerrainDetailProfile.ForWorldType(baseline.Profile.WorldType,variant));
    }
    // Replaces only the selected profile reader; original inputs and seed words retain their identities.
    public TerrainDetailDiagnostics WithVariant(TerrainDetailVariant variant)
    {
        if(!Enum.IsDefined(variant))throw new ArgumentOutOfRangeException(nameof(variant));
        return variant==Variant?this:new(baseline,variant);
    }
    public TerrainDetailSample GetSample(int cell)=>selected.GetSample(cell);
    // Comparison is opt-in because ordinary colored views do not need an additional Baseline noise sample.
    public TerrainDetailInspection Read(int cell,bool compare=false)
    {
        var s=selected.GetSample(cell);
        double adaptation=(s.RegionalAmplitude+s.IntermediateAmplitude+s.LocalAmplitude)/selected.Profile.MaximumAbsoluteDetail;
        double difference=compare&&!ReferenceEquals(selected,baseline)?s.Applied-baseline.OnPrevious(cell,s,selected.Profile).Applied:0;
        return new(s,adaptation,difference);
    }
}

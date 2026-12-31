// Exposes the owner-selected immutable Terrain Detail diagnostics over one exact Base/Relief/Mantle cohort.
// Historical alternatives remain internal to headless regressions; no comparison state or extra world buffer is retained.
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;
namespace Evolve.Engine.WorldGeneration.Layers.Elevation;
internal enum TerrainDetailVariant { Baseline, Balanced, Rugged }
public readonly record struct TerrainDetailInspection(TerrainDetailSample Sample, double Adaptation);
public sealed class TerrainDetailDiagnostics
{
    private readonly TerrainDetail selected;
    private readonly GenerationRequest request;
    private readonly HexGridData grid;
    private readonly TectonicData tectonics;
    private readonly LandmassData landmass;
    private readonly TectonicRelief relief;
    private readonly ContinentalGeometry geometry;
    private ExceptionalMountainSystems? mountains;
    private AdaptiveCoastalTransition? coast;
    public ExceptionalMountainSystems ExceptionalMountains => mountains ??= new(request, grid, tectonics, landmass, selected, relief);
    public AdaptiveCoastalTransition CoastalTransition
    {
        get
        {
            if (coast is not null) return coast;
            double[] heights, roughness;
            double[]? compression = null;
            if (mountains is null)
                mountains = new(request, grid, tectonics, landmass, selected, relief, out heights, out roughness, out compression);
            else
            {
                heights = new double[grid.CellCount]; roughness = new double[grid.CellCount];
                selected.SampleAll(heights, roughness);
            }
            for (int cell = 0; cell < heights.Length; cell++) heights[cell] += mountains.GetAdjustment(cell);
            return coast = new(request, grid, tectonics, landmass, geometry, selected, mountains, heights, roughness, compression);
        }
    }
    public WorldType WorldType => selected.Profile.WorldType;
    public int CellCount => selected.CellCount;
    public (int Regional,int Intermediate,int Local) Frequencies => (selected.Profile.RegionalFrequency,selected.Profile.IntermediateFrequency,selected.Profile.LocalFrequency);
    public (double Regional,double Intermediate,double Local) Amplitudes => (selected.Profile.RegionalAmplitude,selected.Profile.IntermediateAmplitude,selected.Profile.LocalAmplitude);
    internal TerrainDetailDiagnostics(GenerationRequest request,HexGridData grid,TectonicData tectonics,LandmassData landmass,
        ContinentalBase baseData,TectonicRelief relief)
    {
        this.request = request; this.grid = grid; this.tectonics = tectonics; this.landmass = landmass; this.relief = relief; geometry = baseData.Geometry;
        selected=new(request,grid,tectonics,landmass,baseData,relief,new MantleAdjustment(request,grid,tectonics,landmass,relief));
    }
    public TerrainDetailSample GetSample(int cell)=>selected.GetSample(cell);
    // The combined response includes the unchanged coastal moderation and needs no historical counterfactual.
    public TerrainDetailInspection Read(int cell)
    {
        var s=selected.GetSample(cell);
        return new(s,(s.RegionalAmplitude+s.IntermediateAmplitude+s.LocalAmplitude)/selected.Profile.MaximumAbsoluteDetail);
    }
}

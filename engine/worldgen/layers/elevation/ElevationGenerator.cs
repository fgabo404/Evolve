// Composes unchanged B/T/M/D/P and adaptive coastal C in double precision into one immutable Elevation candidate.
// Quantizes only the final height; CORE retains exclusive publication, progress and reconstruction authority.
using Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;
namespace Evolve.Engine.WorldGeneration.Layers.Elevation;

public enum ElevationProcess { ContinentalBase = 0, TectonicRelief = 1, MantleAdjustment = 2, TerrainDetail = 3, ExceptionalMountains = 4, CoastalTransition = 5 }

public static class ElevationGenerator
{
    // Stream byte values directly into the existing encoder; no permanent double world buffer is introduced.
    public static LayerData<byte> Generate(GenerationRequest request, HexGridData grid, TectonicData tectonics, LandmassData landmass)
        => Generate(request, grid, tectonics, landmass, ElevationData.SupportedGenerationRevision);

    // Explicit compatibility routes protect revision-1 and revision-2 references; normal generation includes P and C.
    internal static LayerData<byte> GenerateHistorical(GenerationRequest request, HexGridData grid, TectonicData tectonics, LandmassData landmass)
        => Generate(request, grid, tectonics, landmass, 1);

    internal static LayerData<byte> GenerateMountainHistorical(GenerationRequest request, HexGridData grid, TectonicData tectonics, LandmassData landmass)
        => Generate(request, grid, tectonics, landmass, 2);

    private static LayerData<byte> Generate(GenerationRequest request, HexGridData grid, TectonicData tectonics, LandmassData landmass, uint revision)
    {
        var baseData = ContinentalBase.Create(request, grid, landmass);
        var relief = TectonicRelief.Create(request, grid, tectonics, landmass, baseData);
        var mantle = new MantleAdjustment(request, grid, tectonics, landmass, relief);
        var detail = new TerrainDetail(request, grid, tectonics, landmass, baseData, relief, mantle);
        double[]? previous = null;
        double[]? roughness = null, compression = null;
        var mountains = revision == 1 ? null : new ExceptionalMountainSystems(request, grid, tectonics, landmass, detail, relief,
            out previous, out roughness, out compression);
        AdaptiveCoastalTransition? coast = null;
        if (revision >= 3)
        {
            for (int cell = 0; cell < grid.CellCount; cell++) previous![cell] += mountains!.GetAdjustment(cell);
            coast = new(request, grid, tectonics, landmass, baseData.Geometry, detail, mountains!, previous!, roughness, compression);
        }
        IEnumerable<byte> Heights()
        {
            for (int cell = 0; cell < grid.CellCount; cell++)
                yield return Quantize((previous is null ? detail.GetSample(cell).Provisional : previous[cell]) +
                    (coast is not null ? coast.GetAdjustment(cell) : mountains?.GetAdjustment(cell) ?? 0), landmass.IsOcean(cell));
        }
        return ElevationData.CreateCandidate(request, grid, landmass, Heights(), revision);
    }

    // Validate even ocean inputs before applying the single approved final clamp/round operation.
    internal static byte Quantize(double heightProvisional, bool isOcean)
    {
        if (!double.IsFinite(heightProvisional)) throw new ArgumentException("Final Elevation requires a finite provisional height.");
        return isOcean ? (byte)0 : (byte)Math.Round(Math.Clamp(heightProvisional, 1.0, 99.0), MidpointRounding.AwayFromZero);
    }

    // Fixed little-endian ASCII domains separate processes without an order-dependent shared parent draw.
    public static DeterministicStageRandom CreateProcessRandom(GenerationRequest request, ElevationProcess process)
    {
        ArgumentNullException.ThrowIfNull(request);
        ulong domain = process switch
        {
            ElevationProcess.ContinentalBase => 0x3145534142564C45UL, // ELVBASE1
            ElevationProcess.TectonicRelief => 0x3154434554564C45UL, // ELVTECT1
            ElevationProcess.MantleAdjustment => 0x31544E414D564C45UL, // ELVMANT1
            ElevationProcess.TerrainDetail => 0x314C544544564C45UL, // ELVDETL1
            ElevationProcess.ExceptionalMountains => 0x31544E4D58564C45UL, // ELVXMNT1
            ElevationProcess.CoastalTransition => 0x3154534F43564C45UL, // ELVCOST1
            _ => throw new ArgumentOutOfRangeException(nameof(process))
        };
        return new DeterministicStageRandom(DeterministicStageRandom.DeriveSeed(request.Seed, GenerationStage.Elevation) ^ domain);
    }
}

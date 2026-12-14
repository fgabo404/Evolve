// Defines isolated deterministic streams for the four future private Elevation processes.
// Reuses CORE's seed derivation and PRNG without implementing geographic contributions or consuming other streams.
namespace Evolve.Engine.WorldGeneration.Layers.Elevation;

public enum ElevationProcess { ContinentalBase = 0, TectonicRelief = 1, MantleAdjustment = 2, TerrainDetail = 3 }

public static class ElevationGenerator
{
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
            _ => throw new ArgumentOutOfRangeException(nameof(process))
        };
        return new DeterministicStageRandom(DeterministicStageRandom.DeriveSeed(request.Seed, GenerationStage.Elevation) ^ domain);
    }
}

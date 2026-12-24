// Composes a private regional Mantle contribution with the selected Continental Base and Tectonic Relief.
// Reads the immutable published vertical field on demand without consuming random words or publishing a CORE result.
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

namespace Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;

internal readonly record struct MantleAdjustmentProfile(double SubsidenceAmplitude, double UpliftAmplitude)
{
    internal static MantleAdjustmentProfile ForWorldType(WorldType type) => type switch
    {
        WorldType.Pangea => new(8, 12),
        WorldType.Continents => new(7, 10),
        WorldType.Archipelagos => new(5, 8),
        WorldType.RealEarth => throw new NotSupportedException("Mantle adjustment for RealEarth is unavailable."),
        _ => throw new ArgumentOutOfRangeException(nameof(type))
    };
}

internal readonly record struct MantleAdjustmentSample(double SignedVertical, double Normalized,
    double Previous, double Raw, double Applied, double Provisional);

internal sealed class MantleAdjustment
{
    private readonly TectonicData tectonics;
    private readonly LandmassData landmass;
    private readonly TectonicRelief relief;
    internal MantleAdjustmentProfile Profile { get; }

    internal MantleAdjustment(GenerationRequest request, HexGridData grid, TectonicData tectonics,
        LandmassData landmass, TectonicRelief relief)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(grid);
        ArgumentNullException.ThrowIfNull(tectonics);
        ArgumentNullException.ThrowIfNull(landmass);
        ArgumentNullException.ThrowIfNull(relief);
        if (!tectonics.HasMantle || !relief.UsesSelectedInputs(request, grid, tectonics, landmass))
            throw new ArgumentException("Mantle adjustment requires the same published cohort as selected tectonic relief.");
        this.tectonics = tectonics;
        this.landmass = landmass;
        this.relief = relief;
        Profile = MantleAdjustmentProfile.ForWorldType(request.Settings.WorldType);
    }

    internal MantleAdjustmentSample GetSample(int cell) =>
        Compose(Profile, tectonics.GetMantle(cell).SignedVertical, relief.GetProvisionalHeight(cell), landmass.IsLand(cell));

    internal static MantleAdjustmentSample Compose(MantleAdjustmentProfile profile, float vertical, double previous, bool land)
    {
        if (!float.IsFinite(vertical) || Math.Abs(vertical) > MathF.BitIncrement(12) ||
            !double.IsFinite(previous) || (land ? previous < 1 : previous != 0))
            throw new ArgumentException("Invalid Mantle adjustment input.");

        // The model bound is 12. Only the codec's outward-rounded float endpoint can exceed it.
        double normalized = Math.Clamp(vertical / 12d, -1d, 1d);
        if (!land) return new(vertical, normalized, 0, 0, 0, 0);
        double raw = (normalized < 0 ? profile.SubsidenceAmplitude : profile.UpliftAmplitude) * normalized;
        double applied = Math.Max(raw, 1d - previous);
        return new(vertical, normalized, previous, raw, applied, previous + applied);
    }
}

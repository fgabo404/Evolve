// Composes a private regional Mantle contribution with the selected Continental Base and Tectonic Relief.
// Reads the immutable published vertical field on demand without consuming random words or publishing a CORE result.
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

namespace Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;

internal sealed record MantleAdjustmentProfile
{
    internal double SubsidenceAmplitude { get; }
    internal double UpliftAmplitude { get; }
    internal double Gain { get; }

    internal MantleAdjustmentProfile(double down, double up, double gain = 1)
    {
        if (!double.IsFinite(down) || down < 0 || down > 8) throw new ArgumentOutOfRangeException(nameof(down));
        if (!double.IsFinite(up) || up < 0 || up > 12) throw new ArgumentOutOfRangeException(nameof(up));
        if (gain is not (1 or 8 or 16)) throw new ArgumentOutOfRangeException(nameof(gain));
        (SubsidenceAmplitude, UpliftAmplitude, Gain) = (down, up, gain);
    }

    internal static MantleAdjustmentProfile ForWorldType(WorldType type, MantleAdjustmentVariant variant = MantleAdjustmentVariant.Baseline)
    {
        double gain = variant switch
        {
            MantleAdjustmentVariant.Baseline => 1,
            MantleAdjustmentVariant.Balanced => 8,
            MantleAdjustmentVariant.Dynamic => 16,
            _ => throw new ArgumentOutOfRangeException(nameof(variant))
        };
        return type switch
        {
            WorldType.Pangea => new(8, 12, gain),
            WorldType.Continents => new(7, 10, gain),
            WorldType.Archipelagos => new(5, 8, gain),
            WorldType.RealEarth => throw new NotSupportedException("Mantle adjustment for RealEarth is unavailable."),
            _ => throw new ArgumentOutOfRangeException(nameof(type))
        };
    }
}

public readonly record struct MantleAdjustmentSample(double SignedVertical, double Normalized,
    double Previous, double Raw, double Applied, double Provisional, double Base = 0, double Scaled = 0);

public sealed class MantleAdjustment
{
    private readonly TectonicData tectonics;
    private readonly LandmassData landmass;
    private readonly TectonicRelief relief;
    internal MantleAdjustmentProfile Profile { get; }
    public double Gain => Profile.Gain;
    public double SubsidenceAmplitude => Profile.SubsidenceAmplitude;
    public double UpliftAmplitude => Profile.UpliftAmplitude;

    // Bind Terrain Detail to the selected Mantle instance's exact relief without exposing mutable input references.
    internal bool UsesSelectedRelief(TectonicRelief candidate) => ReferenceEquals(relief, candidate) && Profile.Gain == 8;

    internal MantleAdjustment(GenerationRequest request, HexGridData grid, TectonicData tectonics,
        LandmassData landmass, TectonicRelief relief, MantleAdjustmentVariant variant = MantleAdjustmentVariant.Balanced)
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
        Profile = MantleAdjustmentProfile.ForWorldType(request.Settings.WorldType, variant);
    }

    public MantleAdjustmentSample GetSample(int cell) =>
        Compose(Profile, tectonics.GetMantle(cell).SignedVertical, relief.GetProvisionalHeight(cell), landmass.IsLand(cell));

    internal static MantleAdjustmentSample Compose(MantleAdjustmentProfile profile, float vertical, double previous, bool land)
    {
        if (!float.IsFinite(vertical) || Math.Abs(vertical) > MathF.BitIncrement(12) ||
            !double.IsFinite(previous) || (land ? previous < 1 : previous != 0))
            throw new ArgumentException("Invalid Mantle adjustment input.");

        // The model bound is 12. Only the codec's outward-rounded float endpoint can exceed it.
        double normalized = Math.Clamp(vertical / 12d, -1d, 1d);
        if (!land) return new(vertical, normalized, 0, 0, 0, 0);
        double baseAdjustment = (normalized < 0 ? profile.SubsidenceAmplitude : profile.UpliftAmplitude) * normalized;
        double scaled = baseAdjustment * profile.Gain;
        double raw = Math.Clamp(scaled, -profile.SubsidenceAmplitude, profile.UpliftAmplitude);
        double applied = Math.Max(raw, 1d - previous);
        return new(vertical, normalized, previous, raw, applied, previous + applied, baseAdjustment, scaled);
    }
}

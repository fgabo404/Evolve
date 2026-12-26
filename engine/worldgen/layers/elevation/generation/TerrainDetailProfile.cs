// Defines immutable approved E2 calibration rows without per-world normalization; BALANCED is the owner-selected automatic profile.
// BASELINE exactly retains E1; diagnostic factorial combinations are internal and never appear in Laboratory.
using Evolve.Definitions.WorldGeneration;
namespace Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;
internal sealed class TerrainDetailProfile
{
    public WorldType WorldType { get; }
    public TerrainDetailVariant Variant { get; }
    public double RegionalAmplitude { get; }
    public double IntermediateAmplitude { get; }
    public double LocalAmplitude { get; }
    public int RegionalFrequency { get; }
    public int IntermediateFrequency { get; }
    public int LocalFrequency { get; }
    public double MaximumAbsoluteDetail => RegionalAmplitude + IntermediateAmplitude + LocalAmplitude;
    private TerrainDetailProfile(WorldType type,TerrainDetailVariant variant,double r,double i,double l,int fr,int fi,int fl)
    {
        if(!double.IsFinite(r)||!double.IsFinite(i)||!double.IsFinite(l)||r<0||i<0||l<0||fr<1||fr>=fi||fi>=fl||fl>10)
            throw new ArgumentException("Invalid Terrain Detail calibration profile.");
        (WorldType,Variant,RegionalAmplitude,IntermediateAmplitude,LocalAmplitude,RegionalFrequency,IntermediateFrequency,LocalFrequency)=(type,variant,r,i,l,fr,fi,fl);
    }
    private static readonly TerrainDetailProfile[] Profiles =
    [
        new(WorldType.Pangea,TerrainDetailVariant.Baseline,5,3,1,2,4,8),
        new(WorldType.Pangea,TerrainDetailVariant.Balanced,4,3.5,1.5,2,5,9),
        new(WorldType.Pangea,TerrainDetailVariant.Rugged,3,3.5,2.5,2,6,10),
        new(WorldType.Continents,TerrainDetailVariant.Baseline,4.5,3.5,1.5,2,5,9),
        new(WorldType.Continents,TerrainDetailVariant.Balanced,3.5,4,2,2,6,10),
        new(WorldType.Continents,TerrainDetailVariant.Rugged,2.5,4,3,3,7,10),
        new(WorldType.Archipelagos,TerrainDetailVariant.Baseline,3.5,4,1.5,3,6,10),
        new(WorldType.Archipelagos,TerrainDetailVariant.Balanced,3,4,2,3,7,10),
        new(WorldType.Archipelagos,TerrainDetailVariant.Rugged,2,4,3,4,8,10)
    ];
    public static TerrainDetailProfile ForWorldType(WorldType type,TerrainDetailVariant variant=TerrainDetailVariant.Balanced)
    {
        if(!Enum.IsDefined(variant))throw new ArgumentOutOfRangeException(nameof(variant));
        int index=type switch {WorldType.Pangea=>0,WorldType.Continents=>1,WorldType.Archipelagos=>2,
            WorldType.RealEarth=>throw new NotSupportedException("Terrain Detail for RealEarth is unavailable."),_=>throw new ArgumentOutOfRangeException(nameof(type))};
        return Profiles[index*3+(int)variant];
    }
    // Internal factorial construction reuses approved amplitudes/frequencies, without a public selection route.
    internal static TerrainDetailProfile CombineForDiagnostics(TerrainDetailProfile amplitudes,TerrainDetailProfile frequencies)
    {
        if(amplitudes.WorldType!=frequencies.WorldType)throw new ArgumentException("Factorial profiles require the same world type.");
        return new(amplitudes.WorldType,amplitudes.Variant,amplitudes.RegionalAmplitude,amplitudes.IntermediateAmplitude,
            amplitudes.LocalAmplitude,frequencies.RegionalFrequency,frequencies.IntermediateFrequency,frequencies.LocalFrequency);
    }
}

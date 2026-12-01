// Exposes immutable value-only views of published deformation, circulation and frozen profile metadata.
// Values are decoded from one validated Tectonics buffer; derived diagnostics allocate no world storage.
namespace Evolve.Engine.WorldGeneration.Layers.Tectonics;

public readonly record struct TectonicCellInfluence
{
    public uint DistanceToBoundary { get; }
    public float Compression { get; }
    public float Extension { get; }
    public float Shear { get; }
    internal TectonicCellInfluence(uint distance, float compression, float extension, float shear) =>
        (DistanceToBoundary, Compression, Extension, Shear) = (distance, compression, extension, shear);
}

public readonly record struct MantleConvectionCell
{
    public float Potential { get; }
    public float FlowX { get; }
    public float FlowY { get; }
    public float SignedVertical { get; }
    public float Upwelling => Math.Max(0, SignedVertical);
    public float Downwelling => Math.Max(0, -SignedVertical);
    public double Magnitude => Math.Sqrt((double)FlowX * FlowX + (double)FlowY * FlowY);
    internal MantleConvectionCell(float potential, float x, float y, float vertical) =>
        (Potential, FlowX, FlowY, SignedVertical) = (potential, x, y, vertical);
}

public readonly record struct TectonicDynamicsProfile
{
    public uint MantleModelKind { get; }
    public uint MantleRevision { get; }
    public uint InfluenceRevision { get; }
    public uint SeedPolicyRevision { get; }
    public uint RadiusPolicyRevision { get; }
    public uint BroadFrequency { get; }
    public uint RegionalFrequency { get; }
    public float TectonicWeight { get; }
    public float BroadWeight { get; }
    public float RegionalWeight { get; }
    public float ReferenceSpeed { get; }
    public float RadiusFraction { get; }
    public float MinimumRadius { get; }
    public float Radius { get; }
    public float Cutoff { get; }
    internal TectonicDynamicsProfile(IReadOnlyList<uint> words)
    {
        int start = checked((int)words[26]);
        float Value(int field) => BitConverter.UInt32BitsToSingle(words[start + field]);
        MantleModelKind = words[start]; BroadFrequency = words[start + 1]; RegionalFrequency = words[start + 2];
        TectonicWeight = Value(3); BroadWeight = Value(4); RegionalWeight = Value(5); ReferenceSpeed = Value(6);
        SeedPolicyRevision = words[start + 7]; RadiusPolicyRevision = words[start + 8];
        RadiusFraction = Value(9); MinimumRadius = Value(10);
        Radius = BitConverter.UInt32BitsToSingle(words[21]); Cutoff = BitConverter.UInt32BitsToSingle(words[22]);
        MantleRevision = words[25]; InfluenceRevision = words[18];
    }
}

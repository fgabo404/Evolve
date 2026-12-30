// Defines the compact immutable Elevation byte contract over canonical Grid CellIds.
// Checks request metadata and Landmass identity without generating terrain or publishing context state.
using System.Buffers.Binary;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Landmass;

namespace Evolve.Engine.WorldGeneration.Layers.Elevation;

public sealed class ElevationData
{
    public const int HeaderByteCount = 24;
    public const uint SupportedSchemaVersion = 1;
    public const uint SupportedGenerationRevision = 3;
    private const uint Magic = 0x56454C45;
    private readonly LayerData<byte> bytes;

    public uint SchemaVersion => Read(bytes, 4);
    public uint GenerationRevision => Read(bytes, 8);
    public MapSize Size => (MapSize)Read(bytes, 12);
    public int CellCount => checked((int)Read(bytes, 16));
    public WorldType WorldType => (WorldType)Read(bytes, 20);

    private ElevationData(LayerData<byte> bytes) => this.bytes = bytes;

    // A candidate is never automatically published; LayerData owns the mandatory defensive copy.
    public static LayerData<byte> CreateCandidate(GenerationRequest request, HexGridData grid,
        LandmassData landmass, IEnumerable<byte> elevations)
        => CreateCandidate(request, grid, landmass, elevations, SupportedGenerationRevision);

    // Compatibility capture is internal; the public encoder always emits the current revision.
    internal static LayerData<byte> CreateCandidate(GenerationRequest request, HexGridData grid,
        LandmassData landmass, IEnumerable<byte> elevations, uint revision)
    {
        if (revision is not (1 or 2 or SupportedGenerationRevision)) throw new ArgumentOutOfRangeException(nameof(revision));
        ValidateInputs(request, grid, landmass);
        ArgumentNullException.ThrowIfNull(elevations);
        var packed = new byte[checked(HeaderByteCount + grid.CellCount)];
        uint[] header = [Magic, SupportedSchemaVersion, revision,
            (uint)request.Settings.MapSize, (uint)grid.CellCount, (uint)request.Settings.WorldType];
        for (int word = 0; word < header.Length; word++)
            BinaryPrimitives.WriteUInt32LittleEndian(packed.AsSpan(word * 4, 4), header[word]);
        using var source = elevations.GetEnumerator();
        for (int cell = 0; cell < grid.CellCount; cell++)
        {
            if (!source.MoveNext()) throw new ArgumentException("Missing Elevation cells.", nameof(elevations));
            packed[HeaderByteCount + cell] = source.Current;
        }
        if (source.MoveNext()) throw new ArgumentException("Unexpected trailing Elevation cells.", nameof(elevations));
        Validate(packed, request, grid, landmass);
        return new LayerData<byte>(GenerationStage.Elevation, packed);
    }

    // Retain the validated immutable buffer without copying geography or exposing its backing array.
    public static ElevationData FromLayerData(LayerData data, GenerationRequest request,
        HexGridData grid, LandmassData landmass)
    {
        ArgumentNullException.ThrowIfNull(data);
        ValidateInputs(request, grid, landmass);
        if (data.Stage != GenerationStage.Elevation || data is not LayerData<byte> packed)
            throw new ArgumentException("Expected an Elevation byte result.", nameof(data));
        Validate(packed, request, grid, landmass);
        return new ElevationData(packed);
    }

    public byte GetElevation(int cellId)
    {
        if ((uint)cellId >= (uint)CellCount) throw new ArgumentOutOfRangeException(nameof(cellId));
        return bytes[HeaderByteCount + cellId];
    }

    // Zero/nonzero identity was checked against the real Landmass view, so no second mask is retained.
    public bool IsLand(int cellId) => GetElevation(cellId) != 0;
    public bool IsOcean(int cellId) => GetElevation(cellId) == 0;

    private static void ValidateInputs(GenerationRequest request, HexGridData grid, LandmassData landmass)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(grid);
        ArgumentNullException.ThrowIfNull(landmass);
        if (request.Settings.WorldType is not (WorldType.Pangea or WorldType.Continents or WorldType.Archipelagos))
            throw new ArgumentException("Elevation does not support this world type.", nameof(request));
        var preset = new HexGridData(request.Settings.MapSize);
        if (grid.Columns != preset.Columns || grid.Rows != preset.Rows ||
            landmass.Size != request.Settings.MapSize || landmass.CellCount != grid.CellCount)
            throw new ArgumentException("Elevation inputs must match the request Grid and Landmass dimensions.");
    }

    private static void Validate(IReadOnlyList<byte> packed, GenerationRequest request,
        HexGridData grid, LandmassData landmass)
    {
        if (packed.Count != HeaderByteCount + grid.CellCount || Read(packed, 0) != Magic ||
            Read(packed, 4) != SupportedSchemaVersion || Read(packed, 8) is not (1 or 2 or SupportedGenerationRevision) ||
            Read(packed, 12) != (uint)request.Settings.MapSize || Read(packed, 16) != (uint)grid.CellCount ||
            Read(packed, 20) != (uint)request.Settings.WorldType)
            throw new ArgumentException("Invalid Elevation header, revision, metadata or exact length.", nameof(packed));
        for (int cell = 0; cell < grid.CellCount; cell++)
        {
            byte height = packed[HeaderByteCount + cell];
            if (height > 99 || (height != 0) != landmass.IsLand(cell))
                throw new ArgumentException("Elevation requires ocean 0 and land 1-99.", nameof(packed));
        }
    }

    // LayerData deliberately exposes indexing rather than mutable spans; decode only the six header words.
    private static uint Read(IReadOnlyList<byte> packed, int offset) =>
        (uint)packed[offset] | (uint)packed[offset + 1] << 8 |
        (uint)packed[offset + 2] << 16 | (uint)packed[offset + 3] << 24;
}

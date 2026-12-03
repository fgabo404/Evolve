// Owns the immutable Landmasses buffer contract shared by future world-type generators.
// Validates canonical connected components against accepted Grid topology without generating geography.
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;

namespace Evolve.Engine.WorldGeneration.Layers.Landmass;

public sealed class LandmassData
{
    private const int Magic = 0x4C4D4153;
    private const int Revision = 1;
    private const int HeaderLength = 4;
    public const int MissingId = 0;
    private readonly LayerData<int> words;
    private readonly HexGridData grid;

    public int SchemaVersion => Revision;
    public MapSize Size => (MapSize)words[2];
    public int CellCount => grid.CellCount;
    public int LandmassCount { get; }
    public int OceanCount { get; }
    public int LandCellCount { get; }
    public int OceanCellCount => CellCount - LandCellCount;
    public double LandCoveragePercentage => 100d * LandCellCount / CellCount;

    private LandmassData(LayerData<int> words, HexGridData grid, (int Land, int Ocean, int Cells) counts)
    {
        this.words = words;
        this.grid = grid;
        (LandmassCount, OceanCount, LandCellCount) = counts;
    }

    // The caller supplies component identities, never per-cell mutable objects or derived coastline arrays.
    // Validate before the mandatory LayerData defensive copy; publication remains exclusively in WG-CORE.
    public static LayerData<int> CreateCandidate(HexGridData grid, IEnumerable<int> componentIds)
    {
        ArgumentNullException.ThrowIfNull(grid);
        ArgumentNullException.ThrowIfNull(componentIds);
        var packed = new int[checked(HeaderLength + grid.CellCount)];
        packed[0] = Magic;
        packed[1] = Revision;
        packed[2] = (int)ResolveSize(grid);
        packed[3] = grid.CellCount;
        using var input = componentIds.GetEnumerator();
        for (int cellId = 0; cellId < grid.CellCount; cellId++)
        {
            if (!input.MoveNext()) throw new ArgumentException("Missing cell component identities.", nameof(componentIds));
            packed[HeaderLength + cellId] = input.Current;
        }
        if (input.MoveNext()) throw new ArgumentException("Too many cell component identities.", nameof(componentIds));
        Validate(packed, grid);
        return new LayerData<int>(GenerationStage.Landmasses, packed);
    }

    // Read only a complete owned buffer; this view reuses immutable storage rather than copying the world.
    public static LandmassData FromLayerData(LayerData data, HexGridData grid)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(grid);
        if (data.Stage != GenerationStage.Landmasses || data is not LayerData<int> packed)
            throw new ArgumentException("Expected a packed Landmasses result.", nameof(data));
        return new LandmassData(packed, grid, Validate(packed, grid));
    }

    // CellId retains Grid's canonical row-major identity and bounds; no independent cell numbering is introduced.
    public int GetCellId(HexOffset coordinates) => grid.GetCellId(coordinates);
    public bool IsLand(int cellId) => Component(cellId) > 0;
    public bool IsOcean(int cellId) => Component(cellId) < 0;
    public int GetLandmassId(int cellId) => Math.Max(Component(cellId), MissingId);
    public int GetOceanId(int cellId) => Math.Max(-Component(cellId), MissingId);

    // Both sides of an actual land/ocean edge are coastal; missing polar neighbors are not ocean cells.
    public bool IsCoastal(int cellId)
    {
        bool land = IsLand(cellId);
        foreach (int neighbor in grid.GetNeighbors(cellId))
            if (IsLand(neighbor) != land) return true;
        return false;
    }

    private int Component(int cellId)
    {
        if ((uint)cellId >= (uint)CellCount) throw new ArgumentOutOfRangeException(nameof(cellId));
        return words[HeaderLength + cellId];
    }

    // An ascending first-visit scan establishes independent canonical land/ocean IDs by minimum CellId.
    // One reusable queue and visited bitmap validate maximal components in O(cells + edges) scratch space.
    private static (int Land, int Ocean, int Cells) Validate(IReadOnlyList<int> packed, HexGridData grid)
    {
        if (packed.Count != HeaderLength + grid.CellCount || packed[0] != Magic || packed[1] != Revision ||
            packed[2] != (int)ResolveSize(grid) || packed[3] != grid.CellCount)
            throw new ArgumentException("Invalid Landmasses header, size or buffer length.", nameof(packed));
        for (int id = 0; id < grid.CellCount; id++)
        {
            int label = packed[HeaderLength + id];
            if (label == 0 || label < -grid.CellCount || label > grid.CellCount)
                throw new ArgumentException("Component identities must be nonzero and bounded by the cell count.", nameof(packed));
        }
        var visited = new bool[grid.CellCount];
        var queue = new int[grid.CellCount];
        int landCount = 0, oceanCount = 0, landCells = 0;
        for (int first = 0; first < grid.CellCount; first++)
        {
            if (visited[first]) continue;
            int label = packed[HeaderLength + first];
            bool land = label > 0;
            int expected = land ? ++landCount : -++oceanCount;
            if (label != expected)
                throw new ArgumentException("Component identities must be consecutive and ordered by minimum CellId.", nameof(packed));
            int head = 0, tail = 0;
            queue[tail++] = first;
            visited[first] = true;
            while (head < tail)
            {
                int cell = queue[head++];
                if (land) landCells++;
                foreach (int neighbor in grid.GetNeighbors(cell))
                {
                    int adjacent = packed[HeaderLength + neighbor];
                    if ((adjacent > 0) != land) continue;
                    if (adjacent != label)
                        throw new ArgumentException("Adjacent cells of the same kind must belong to one maximal component.", nameof(packed));
                    if (visited[neighbor]) continue;
                    visited[neighbor] = true;
                    queue[tail++] = neighbor;
                }
            }
        }
        return (landCount, oceanCount, landCells);
    }

    // Grid owns preset dimensions but exposes no size selector; consult its presets instead of copying the mapping.
    private static MapSize ResolveSize(HexGridData grid)
    {
        foreach (var size in Enum.GetValues<MapSize>())
        {
            var preset = new HexGridData(size);
            if (preset.Columns == grid.Columns && preset.Rows == grid.Rows) return size;
        }
        throw new ArgumentException("Grid does not match an approved preset.", nameof(grid));
    }
}

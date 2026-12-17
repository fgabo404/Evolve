// Associates deformation channels with nearby published active edges for relief orientation and cross-sections.
// Reuses real cylindrical Grid neighbors; does not rebuild published Influence values or general Boundary Distance.
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

namespace Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;

internal readonly record struct TectonicGuide(int BoundaryIndex, int Distance);

internal sealed class TectonicGeometry
{
    private readonly TectonicBoundary[] edges;
    private readonly TectonicGuide[][] guides;
    public int CellCount => guides[0].Length;
    public int Reach { get; }

    private TectonicGeometry(TectonicBoundary[] edges, TectonicGuide[][] guides, int reach) =>
        (this.edges, this.guides, Reach) = (edges, guides, reach);

    // A compact edge snapshot avoids repeated decoding of normals; only new channel-specific guides are retained.
    internal static TectonicGeometry Create(HexGridData grid, IEnumerable<TectonicBoundary> boundaries, int reach)
    {
        ArgumentNullException.ThrowIfNull(grid); ArgumentNullException.ThrowIfNull(boundaries);
        if (reach < 0 || reach >= grid.CellCount) throw new ArgumentOutOfRangeException(nameof(reach));
        var edges = boundaries.OrderBy(b => b.FirstCellId).ThenBy(b => b.SecondCellId).ToArray();
        foreach (var edge in edges)
        {
            if (edge.FirstCellId >= edge.SecondCellId || grid.GetDistance(edge.FirstCellId, edge.SecondCellId) != 1 ||
                !Enum.IsDefined(edge.Kind) || !double.IsFinite(edge.Normal.X) || !double.IsFinite(edge.Normal.Y) ||
                Math.Abs(edge.Normal.X * edge.Normal.X + edge.Normal.Y * edge.Normal.Y - 1) > 1e-8 ||
                !float.IsFinite(edge.SignedNormal) || !float.IsFinite(edge.SignedTangent))
                throw new ArgumentException("Relief guidance requires valid published adjacent boundary edges.");
        }
        var guides = new TectonicGuide[3][];
        int[] queue = new int[grid.CellCount];
        for (int channel = 0; channel < 3; channel++)
        {
            var map = new TectonicGuide[grid.CellCount]; Array.Fill(map, new(-1, -1));
            for (int index = 0; index < edges.Length; index++)
            {
                var edge = edges[index];
                if (edge.Kind == TectonicInteractionKind.Quiet || Amplitude(edge, channel) <= 0) continue;
                Seed(edge.FirstCellId); Seed(edge.SecondCellId);
                void Seed(int cell)
                {
                    int old = map[cell].BoundaryIndex;
                    if (old < 0 || Amplitude(edge, channel) > Amplitude(edges[old], channel)) map[cell] = new(index, 0);
                }
            }
            int head = 0, tail = 0;
            for (int cell = 0; cell < grid.CellCount; cell++) if (map[cell].Distance == 0) queue[tail++] = cell;
            while (head < tail)
            {
                int cell = queue[head++]; var guide = map[cell];
                if (guide.Distance == reach) continue;
                for (int direction = 0; direction < 6; direction++)
                    if (grid.TryGetNeighbor(cell, (HexDirection)direction, out int next) && map[next].Distance < 0)
                    {
                        map[next] = new(guide.BoundaryIndex, guide.Distance + 1); queue[tail++] = next;
                    }
            }
            guides[channel] = map;
        }
        return new(edges, guides, reach);
    }

    public TectonicGuide GetGuide(int cellId, int channel)
    {
        if ((uint)cellId >= (uint)CellCount) throw new ArgumentOutOfRangeException(nameof(cellId));
        if ((uint)channel >= 3) throw new ArgumentOutOfRangeException(nameof(channel));
        return guides[channel][cellId];
    }
    public TectonicBoundary GetBoundary(int index)
    {
        if ((uint)index >= (uint)edges.Length) throw new ArgumentOutOfRangeException(nameof(index));
        return edges[index];
    }
    private static float Amplitude(TectonicBoundary edge, int channel) => channel switch
    { 0 => edge.Convergence, 1 => edge.Divergence, _ => edge.Shear };
}

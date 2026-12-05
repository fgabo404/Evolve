// Extracts continuous real compressional boundary segments, retaining exact source-edge provenance.
// Separates convergent and obliquely convergent motion from divergent, transform and quiet boundaries.
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

namespace Evolve.Engine.WorldGeneration.Layers.Landmass;

internal sealed record ConvergentSegment(int Id, int[] Edges, int[] Cells, double MeanConvergence, int[] GuideEdges, double SourceFraction);

internal static class ArchipelagoConvergence
{
    internal static bool Qualifies(TectonicBoundary edge, ArchipelagosProfile profile) =>
        edge.SignedNormal < 0 && edge.Convergence >= profile.MinimumConvergence &&
        edge.Kind is TectonicInteractionKind.Convergent or TectonicInteractionKind.Mixed;

    // Two inter-cell boundary edges share a real hex corner exactly when they share one cell and
    // their two other cells are neighbors. Require that relation and the same unordered plate pair.
    // Short projection/classification gaps may follow the same real boundary curve, within explicit limits.
    // Only genuine eligible edges can seed land; guide edges never become substitute convergent sources.
    internal static ConvergentSegment[] Extract(HexGridData grid, TectonicData tectonics, ArchipelagosProfile profile)
    {
        var edges = Enumerable.Range(0, tectonics.BoundaryCount).Select(tectonics.GetBoundary).ToArray();
        var byCell = new Dictionary<int, List<int>>(); var eligible = new bool[edges.Length];
        for (int i = 0; i < edges.Length; i++)
        {
            eligible[i] = Qualifies(edges[i], profile);
            foreach (int cell in new[] { edges[i].FirstCellId, edges[i].SecondCellId })
            { if (!byCell.TryGetValue(cell, out var list)) byCell[cell] = list = []; list.Add(i); }
        }
        var neighbors = new int[edges.Length][];
        for (int i = 0; i < edges.Length; i++)
        {
            var adjacent = new HashSet<int>(); var edge = edges[i];
            foreach (int cell in new[] { edge.FirstCellId, edge.SecondCellId })
                foreach (int index in byCell[cell])
                {
                    var other = edges[index];
                    if (index == i || Math.Min(edge.FirstPlateId, edge.SecondPlateId) != Math.Min(other.FirstPlateId, other.SecondPlateId) ||
                        Math.Max(edge.FirstPlateId, edge.SecondPlateId) != Math.Max(other.FirstPlateId, other.SecondPlateId)) continue;
                    int a = edge.FirstCellId == cell ? edge.SecondCellId : edge.FirstCellId;
                    int b = other.FirstCellId == cell ? other.SecondCellId : other.FirstCellId;
                    if (grid.GetDistance(a, b) == 1) adjacent.Add(index);
                }
            neighbors[i] = adjacent.Order().ToArray();
        }
        var seen = new bool[edges.Length]; var result = new List<ConvergentSegment>();
        var queue = new Queue<int>();
        for (int start = 0; start < edges.Length; start++)
        {
            if (!eligible[start] || seen[start]) continue;
            var component = new List<int>(); var guides = new HashSet<int>(); queue.Enqueue(start); seen[start] = true;
            while (queue.TryDequeue(out int current))
            {
                component.Add(current);
                guides.Add(current);
                var walk = new Queue<(int Edge, int Depth)>(); var previous = new Dictionary<int, int> { [current] = current };
                walk.Enqueue((current, 0));
                while (walk.TryDequeue(out var item))
                    foreach (int next in neighbors[item.Edge])
                    {
                        if (previous.ContainsKey(next)) continue;
                        previous[next] = item.Edge;
                        if (eligible[next])
                        {
                            if (!seen[next]) { seen[next] = true; queue.Enqueue(next); }
                            for (int trace = next; trace != current; trace = previous[trace]) guides.Add(trace);
                        }
                        else if (item.Depth < profile.MaximumSourceGap) walk.Enqueue((next, item.Depth + 1));
                    }
            }
            double fraction = component.Count / (double)guides.Count;
            if (component.Count >= Math.Max(2, (int)Math.Ceiling(grid.Rows * profile.MinimumSegmentLength)) && fraction >= profile.MinimumConvergentFraction)
            {
                int[] indices = component.Order().ToArray();
                int[] cells = indices.SelectMany(i => new[] { edges[i].FirstCellId, edges[i].SecondCellId }).Distinct().Order().ToArray();
                result.Add(new(start, indices, cells, indices.Average(i => (double)edges[i].Convergence), guides.Order().ToArray(), fraction));
            }
        }
        return result.ToArray();
    }

    // Multi-source distances carry the actual closest eligible edge, preserving curvature for local growth direction.
    internal static (int[] Distance, int[] Source) Field(HexGridData grid, TectonicData tectonics, IEnumerable<ConvergentSegment> segments)
    {
        var distance = Enumerable.Repeat(-1, grid.CellCount).ToArray(); var source = Enumerable.Repeat(-1, grid.CellCount).ToArray();
        var queue = new Queue<int>();
        foreach (int index in segments.SelectMany(segment => segment.Edges).Distinct().Order())
        {
            var edge = tectonics.GetBoundary(index);
            foreach (int cell in new[] { edge.FirstCellId, edge.SecondCellId })
                if (distance[cell] < 0) { distance[cell] = 0; source[cell] = index; queue.Enqueue(cell); }
        }
        while (queue.TryDequeue(out int cell))
            for (int direction = 0; direction < 6; direction++)
                if (grid.TryGetNeighbor(cell, (HexDirection)direction, out int next) && distance[next] < 0)
                { distance[next] = distance[cell] + 1; source[next] = source[cell]; queue.Enqueue(next); }
        return (distance, source);
    }
}

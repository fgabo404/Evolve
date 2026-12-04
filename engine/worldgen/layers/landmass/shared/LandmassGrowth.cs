// Supplies weighted connected assembly and natural patch growth for the Continents generator.
// Uses only real Grid adjacency; existing Pangea primitives and their compatibility behavior remain untouched.
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;

namespace Evolve.Engine.WorldGeneration.Layers.Landmass;

internal static class LandmassGrowth
{
    // Positive Dijkstra routes join nuclei without assigning whole plates or imposing territorial partitions.
    internal static void Join(HexGridData grid, int source, int target, double[] costs, bool[] land)
    {
        var distance = Enumerable.Repeat(double.PositiveInfinity, grid.CellCount).ToArray();
        var previous = new int[grid.CellCount]; var queue = new PriorityQueue<int, (double Cost, int Cell)>();
        distance[source] = 0; queue.Enqueue(source, (0, source));
        while (queue.TryDequeue(out int cell, out var priority))
        {
            if (priority.Cost != distance[cell]) continue;
            if (cell == target) break;
            for (int direction = 0; direction < 6; direction++)
                if (grid.TryGetNeighbor(cell, (HexDirection)direction, out int next))
                {
                    double candidate = distance[cell] + (costs[cell] + costs[next]) / 2;
                    if (candidate >= distance[next]) continue;
                    distance[next] = candidate; previous[next] = cell; queue.Enqueue(next, (candidate, next));
                }
        }
        for (int cell = target; ; cell = previous[cell]) { land[cell] = true; if (cell == source) break; }
    }

    // Broadens assembly paths before competitive growth; it never erodes or cuts a natural connection.
    internal static void Dilate(HexGridData grid, bool[] mask, int radius)
    {
        var queue = new Queue<(int Cell, int Depth)>();
        for (int cell = 0; cell < mask.Length; cell++) if (mask[cell]) queue.Enqueue((cell, 0));
        while (queue.TryDequeue(out var item))
            if (item.Depth < radius)
                for (int direction = 0; direction < 6; direction++)
                    if (grid.TryGetNeighbor(item.Cell, (HexDirection)direction, out int next) && !mask[next])
                    { mask[next] = true; queue.Enqueue((next, item.Depth + 1)); }
    }

    // Occupied cells are the only exclusion. Adjacent ocean remains eligible, including across the seam.
    internal static int GrowIsland(HexGridData grid, bool[] patch, bool[] occupied, double[] cost, int target)
    {
        var distance = Enumerable.Repeat(double.PositiveInfinity, grid.CellCount).ToArray();
        var queue = new PriorityQueue<int, (double Cost, int Cell)>(); int count = 0;
        for (int cell = 0; cell < patch.Length; cell++) if (patch[cell]) { count++; distance[cell] = 0; queue.Enqueue(cell, (0, cell)); }
        while (count < target && queue.TryDequeue(out int cell, out var priority))
        {
            if (priority.Cost != distance[cell]) continue;
            if (!patch[cell]) { patch[cell] = true; count++; }
            for (int direction = 0; direction < 6; direction++)
                if (grid.TryGetNeighbor(cell, (HexDirection)direction, out int next) && !occupied[next] && !patch[next])
                {
                    double candidate = distance[cell] + cost[next];
                    if (candidate >= distance[next]) continue;
                    distance[next] = candidate; queue.Enqueue(next, (candidate, next));
                }
        }
        return count;
    }

    // Multi-source graph distances are seed preferences, never a barrier to continental or island growth.
    internal static int[] Distances(HexGridData grid, bool[] sources)
    {
        var result = Enumerable.Repeat(-1, grid.CellCount).ToArray(); var queue = new Queue<int>();
        for (int cell = 0; cell < result.Length; cell++) if (sources[cell]) { result[cell] = 0; queue.Enqueue(cell); }
        while (queue.TryDequeue(out int cell))
            for (int direction = 0; direction < 6; direction++)
                if (grid.TryGetNeighbor(cell, (HexDirection)direction, out int next) && result[next] < 0)
                { result[next] = result[cell] + 1; queue.Enqueue(next); }
        return result;
    }
}

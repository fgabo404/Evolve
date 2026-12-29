// Computes identical elder-rule key saddles with stable ordering and caller-owned temporary workspaces.
// Published integer heights use counting order; arbitrary doubles retain descending height/ascending CellId order.
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;
namespace Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;

internal static class MountainProminence
{
    // A workspace belongs to one private build; no arrays are cached globally or retained by a publication.
    internal sealed class Workspace(int count)
    {
        internal readonly int[] Parent = new int[count];
        internal readonly int[] Summit = new int[count];
        internal readonly int[] Order = new int[count];
    }
    internal static double[] Saddles(HexGridData grid, double[] heights)
    {
        var result = new double[grid.CellCount];
        Calculate(grid, heights, new Workspace(grid.CellCount), result);
        return result;
    }
    internal static void Calculate(HexGridData grid, double[] heights, Workspace work, double[] result)
    {
        if (heights.Length != grid.CellCount || result.Length != heights.Length || work.Parent.Length != heights.Length ||
            ReferenceEquals(heights, result) || heights.Any(h => !double.IsFinite(h) || h < 0))
            throw new ArgumentException("Prominence requires finite matching heights and separate output storage.");
        bool integers = true; int count = 0;
        foreach (double h in heights) if (h > 99 || h != Math.Floor(h)) { integers = false; break; }
        if (integers)
        {
            Span<int> sizes = stackalloc int[100]; sizes.Clear();
            Span<int> cursor = stackalloc int[100]; cursor.Clear();
            foreach (double h in heights) if (h > 0) sizes[(int)h]++;
            for (int h = 99; h > 0; h--) { cursor[h] = count; count += sizes[h]; }
            // Ascending input IDs make every equal-height bucket exactly match the original ThenBy(CellId).
            for (int cell = 0; cell < heights.Length; cell++) if (heights[cell] > 0)
                work.Order[cursor[(int)heights[cell]]++] = cell;
        }
        else
        {
            for (int cell = 0; cell < heights.Length; cell++) if (heights[cell] > 0) work.Order[count++] = cell;
            Array.Sort(work.Order, 0, count, Comparer<int>.Create((a, b) =>
            {
                int height = heights[b].CompareTo(heights[a]); return height != 0 ? height : a.CompareTo(b);
            }));
        }
        Array.Fill(work.Parent, -1); Array.Clear(result);
        int Find(int cell)
        {
            int root = cell; while (work.Parent[root] != root) root = work.Parent[root];
            while (cell != root) { int next = work.Parent[cell]; work.Parent[cell] = root; cell = next; }
            return root;
        }
        for (int index = 0; index < count; index++)
        {
            int cell = work.Order[index]; work.Parent[cell] = cell; work.Summit[cell] = cell;
            for (int d = 0; d < 6; d++)
            {
                if (!grid.TryGetNeighbor(cell, (HexDirection)d, out int next) || work.Parent[next] < 0) continue;
                int a = Find(cell), b = Find(next); if (a == b) continue;
                int sa = work.Summit[a], sb = work.Summit[b];
                if (heights[sa] < heights[sb] || heights[sa] == heights[sb] && sa > sb) (a, b) = (b, a);
                result[work.Summit[b]] = heights[cell]; work.Parent[b] = a;
            }
        }
    }
}

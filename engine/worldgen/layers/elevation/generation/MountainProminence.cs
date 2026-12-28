// Computes topographic key saddles by joining descending land superlevel components on the real cylindrical Grid.
// Equal heights use canonical CellIds; oceans are sea-level bases and polar boundaries remain open.
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;
namespace Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;

internal static class MountainProminence
{
    internal static double[] Saddles(HexGridData grid, double[] heights)
    {
        if (heights.Length != grid.CellCount || heights.Any(h => !double.IsFinite(h) || h < 0))
            throw new ArgumentException("Prominence requires finite matching heights.");
        int[] parent = new int[heights.Length]; Array.Fill(parent, -1);
        int[] summit = new int[heights.Length]; var saddles = new double[heights.Length];
        int Find(int cell)
        {
            int root = cell; while (parent[root] != root) root = parent[root];
            while (cell != root) { int next = parent[cell]; parent[cell] = root; cell = next; }
            return root;
        }
        foreach (int cell in Enumerable.Range(0, heights.Length).Where(i => heights[i] > 0)
            .OrderByDescending(i => heights[i]).ThenBy(i => i))
        {
            parent[cell] = cell; summit[cell] = cell;
            for (int d = 0; d < 6; d++)
            {
                if (!grid.TryGetNeighbor(cell, (HexDirection)d, out int next) || parent[next] < 0) continue;
                int a = Find(cell), b = Find(next); if (a == b) continue;
                int sa = summit[a], sb = summit[b];
                if (heights[sa] < heights[sb] || heights[sa] == heights[sb] && sa > sb) (a, b) = (b, a);
                saddles[summit[b]] = heights[cell]; parent[b] = a;
            }
        }
        return saddles;
    }
}

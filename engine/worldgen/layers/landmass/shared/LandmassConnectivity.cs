// Converts a temporary land mask into canonical signed component IDs for the existing Landmass codec.
// Traverses only the accepted Grid topology, including its cylindrical seam and missing polar neighbors.
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;

namespace Evolve.Engine.WorldGeneration.Layers.Landmass;

internal static class LandmassConnectivity
{
    internal static int[] Label(HexGridData grid, bool[] land)
    {
        var labels = new int[grid.CellCount];
        var queue = new int[grid.CellCount];
        int lands = 0, oceans = 0;
        for (int start = 0; start < labels.Length; start++)
        {
            if (labels[start] != 0) continue;
            int label = land[start] ? ++lands : --oceans;
            int head = 0, tail = 0;
            queue[tail++] = start; labels[start] = label;
            while (head < tail)
            {
                int cell = queue[head++];
                for (int direction = 0; direction < 6; direction++)
                    if (grid.TryGetNeighbor(cell, (HexDirection)direction, out int next) &&
                        labels[next] == 0 && land[next] == land[start])
                    {
                        labels[next] = label;
                        queue[tail++] = next;
                    }
            }
        }
        return labels;
    }
}

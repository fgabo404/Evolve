// Rejects a whole uncommitted growth proposal if it would close an ocean perforation.
// Uses transient connectivity to permit natural joins between distinct land components, without cutting or filling published masks.
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Landmass;

namespace Evolve.Experimental.Structural;

internal sealed class ArchipelagosOceanTopology(HexGridData grid, bool[] land, Func<int, int> existingRoot)
{
    private readonly int[] stamp = new int[grid.CellCount], parent = new int[grid.CellCount];
    private readonly bool[] neighbors = new bool[6];
    private readonly int[] roots = new int[6];
    private int epoch;
    internal bool ClosesPerforation(IReadOnlyList<int> proposal)
    {
        if (++epoch == int.MaxValue) { Array.Clear(stamp); epoch = 1; }
        int holeDelta = 0;
        foreach (int cell in proposal)
        {
            int count = 0, arcs = 0, active = 0;
            for (int direction = 0; direction < 6; direction++)
            {
                bool occupied = grid.TryGetNeighbor(cell, (HexDirection)direction, out int next) && (land[next] || stamp[next] == epoch);
                neighbors[direction] = occupied;
                if (!occupied) continue;
                active++; int root = Find(next);
                if (!roots.AsSpan(0, count).Contains(root)) roots[count++] = root;
            }
            for (int direction = 0; direction < 6; direction++) if (neighbors[direction] && !neighbors[(direction + 5) % 6]) arcs++;
            if (active == 6) arcs = 1;
            // Separate local arcs already connected through land close a cycle.
            // Arcs belonging to different components are a permitted natural merger.
            holeDelta += active == 6 ? -1 : arcs - count;
            stamp[cell] = epoch; parent[cell] = cell;
            for (int i = 0; i < count; i++) parent[Find(roots[i])] = cell;
        }
        // A later cell may naturally fill an enclosure inside this same proposal.
        // Judge the complete candidate, never force a water barrier around individual cells.
        return holeDelta > 0;
    }
    private int Find(int cell)
    {
        if (land[cell]) cell = existingRoot(cell);
        if (stamp[cell] != epoch) { stamp[cell] = epoch; parent[cell] = cell; }
        int root = cell; while (parent[root] != root) root = parent[root];
        while (parent[cell] != cell) { int next = parent[cell]; parent[cell] = root; cell = next; }
        return root;
    }
}

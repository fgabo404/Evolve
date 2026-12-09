// Completes only the minimum residual budget after all original Archipelagos alternatives fail.
// Extends existing islands in private scratch state using approved edge costs, component limits and ocean topology.
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;

using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Landmass;

namespace Evolve.Experimental.Structural;

internal sealed partial class ArchipelagosGenerator
{
    // Each ocean cell is considered at most once. No new nuclei, random draws, cuts or post-growth hole filling.
    // Returning null discards the entire private recovery; the best immutable source remains unchanged.
    private LayerData<int>? RecoverResidual(HexGridData grid, LayerData<int> source, int target, double[] costs, double[] edgeFactors)
    {
        var data = LandmassData.FromLayerData(source, grid);
        int minimum = (int)Math.Ceiling(grid.CellCount * profile.MinimumLandFraction);
        int maximum = (int)Math.Floor(grid.CellCount * profile.MaximumLandFraction);
        int cap = (int)Math.Floor(target * profile.MaximumComponentTargetShare);
        if (data.LandCellCount >= minimum || data.LandmassCount == 0) return null;

        // A pre-existing enclosed ocean is a failed input, never a quota-completion opportunity.
        // Use the checked canonical component IDs and the approved largest-ocean/polar convention.
        var oceanSizes = new int[data.OceanCount + 1]; var polar = new bool[oceanSizes.Length];
        for (int cell = 0; cell < grid.CellCount; cell++)
            if (data.IsOcean(cell))
            {
                int id = data.GetOceanId(cell), row = grid.GetOffset(cell).Row;
                oceanSizes[id]++; polar[id] |= row == 0 || row == grid.Rows - 1;
            }
        int largestOcean = Enumerable.Range(1, data.OceanCount).OrderByDescending(id => oceanSizes[id]).First();
        if (Enumerable.Range(1, data.OceanCount).Any(id => id != largestOcean && !polar[id])) return null;

        var land = new bool[grid.CellCount]; var parent = Enumerable.Repeat(-1, grid.CellCount).ToArray();
        var sizes = new int[grid.CellCount]; var roots = Enumerable.Repeat(-1, data.LandmassCount + 1).ToArray();
        for (int cell = 0; cell < grid.CellCount; cell++)
            if (data.IsLand(cell))
            {
                int id = data.GetLandmassId(cell);
                if (roots[id] < 0) roots[id] = cell;
                land[cell] = true; parent[cell] = roots[id]; sizes[roots[id]]++;
            }
        if (roots.Skip(1).Any(root => sizes[root] > cap)) return null;

        var topology = new ArchipelagosOceanTopology(grid, land, Find);
        var frontier = new PriorityQueue<int, (double Cost, int Cell)>();
        var queuedCost = Enumerable.Repeat(double.PositiveInfinity, grid.CellCount).ToArray();
        var considered = new bool[grid.CellCount]; var contacts = new int[6]; var proposal = new int[1];
        int total = data.LandCellCount;
        for (int cell = 0; cell < grid.CellCount; cell++) QueueCoast(cell);
        while (total < minimum && frontier.TryDequeue(out int cell, out var priority))
        {
            if (land[cell] || considered[cell] || priority.Cost != queuedCost[cell]) continue;
            considered[cell] = true;
            int count = 0, contactSize = 0;
            for (int direction = 0; direction < 6; direction++)
                if (grid.TryGetNeighbor(cell, (HexDirection)direction, out int next) && land[next])
                {
                    int root = Find(next);
                    if (contacts.AsSpan(0, count).Contains(root)) continue;
                    contacts[count++] = root; contactSize += sizes[root];
                }
            if (count == 0 || 1 + contactSize > cap) continue;
            proposal[0] = cell;
            if (topology.ClosesPerforation(proposal)) continue;

            // Commit a whole validated one-cell extension, including any permitted natural merger.
            land[cell] = true; parent[cell] = cell; sizes[cell] = 1;
            for (int i = 0; i < count; i++) Union(cell, contacts[i]);
            total++;
            foreach (int next in grid.GetNeighbors(cell)) QueueCoast(next);
        }
        if (total < minimum || total > maximum) return null;
        return LandmassData.CreateCandidate(grid, LandmassConnectivity.Label(grid, land));

        // Rank real coastal edges by the same positive compression/noise and deformation costs as normal growth.
        // A CellId tie-break is deterministic; stale heap entries never consume another proposal evaluation.
        void QueueCoast(int cell)
        {
            if (land[cell] || considered[cell]) return;
            double best = double.PositiveInfinity;
            for (int direction = 0; direction < 6; direction++)
                if (grid.TryGetNeighbor(cell, (HexDirection)direction, out int next) && land[next])
                {
                    double cost = (costs[cell] + costs[next]) / 2 * edgeFactors[cell * 6 + direction];
                    if (!double.IsFinite(cost) || cost <= 0) throw new InvalidOperationException("Invalid Archipelagos residual growth cost.");
                    best = Math.Min(best, cost);
                }
            if (best >= queuedCost[cell]) return;
            queuedCost[cell] = best; frontier.Enqueue(cell, (best, cell));
        }
        int Find(int cell)
        {
            int root = cell; while (parent[root] != root) root = parent[root];
            while (parent[cell] != cell) { int next = parent[cell]; parent[cell] = root; cell = next; }
            return root;
        }
        void Union(int a, int b)
        {
            a = Find(a); b = Find(b); if (a == b) return;
            if (sizes[a] < sizes[b]) (a, b) = (b, a);
            parent[b] = a; sizes[a] += sizes[b];
        }
    }
}

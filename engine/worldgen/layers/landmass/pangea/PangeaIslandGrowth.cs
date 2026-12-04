// Implements the approved FIX01 island birth scoring, unrestricted growth and bounded recovery budget.
// Shares the unchanged continental fields and Grid topology with PangeaGenerator; never publishes data.
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

namespace Evolve.Engine.WorldGeneration.Layers.Landmass;

public sealed partial class PangeaGenerator
{
    // Exact parameters accepted from the isolated 34-world experiment; not a new calibration.
    private const double ClearanceWeight = 1.35;
    private const double SpaceWeight = .65;
    private const double EstimatedRadiusMultiplier = 1.7;
    private const double SpaceBudgetMultiplier = 1.5;
    private const double ReserveClearanceBoost = 1;
    private const int CandidateShortlist = 32;
    private const int MaximumOperations = 96;
    private const int MaximumIslandAttempts = 3;

    // Seed capacity and clearance are soft preferences; growth may cross any unoccupied ocean cell.
    // Returns only a complete valid mask. Failed scratch masks never escape to CORE publication.
    private bool[]? GrowIslands(HexGridData grid, bool[] mainland, double[] favor, double[] noise,
        double[] cost, int totalBudget, DeterministicStageRandom random, ulong selectionSalt, ulong[] initialWords)
    {
        var land = mainland.ToArray(); var ocean = land.Select(value => !value).ToArray();
        var components = new DynamicComponents(grid, land);
        int total = components.MainlandCells, target = totalBudget;
        int minimumLand = (int)Math.Ceiling(grid.CellCount * profile.MinimumLandFraction), maximumLand = (int)Math.Floor(grid.CellCount * profile.MaximumLandFraction);
        int[] distance = Distance(grid, land, components); int[] stamps = new int[grid.CellCount], queue = new int[grid.CellCount], depth = new int[grid.CellCount]; int stamp = 0;
        for (int operation = 0; operation < MaximumOperations; operation++)
        {
            int main = components.MainlandCells, independent = total - main;
            // A natural union increases the mainland and may require more independent land.
            // Raise the total target only within the original coverage/share limits; never cut a connection.
            int minimumRequired = Math.Max(minimumLand, (int)Math.Ceiling(main / profile.MaximumMainlandShare));
            int maximumAllowed = Math.Min(maximumLand, (int)Math.Floor(main / profile.MinimumMainlandShare));
            if (minimumRequired > maximumAllowed || total > maximumAllowed)
                return null;
            target = Math.Clamp(Math.Max(target, minimumRequired), Math.Max(total, minimumRequired), maximumAllowed);
            if (total >= target)
                return total >= minimumLand && total <= maximumLand && (double)main / total >= .9 && (double)main / total <= .97 ? land : null;
            int missingIndependent = Math.Max(0, (int)Math.Ceiling(main * (1d / profile.MaximumMainlandShare - 1)) - independent);
            double pressure = Math.Clamp((double)missingIndependent / Math.Max(1, maximumAllowed - total), 0, 1);
            double unit = ((operation < initialWords.Length ? initialWords[operation] : random.NextUInt64()) >> 11) * (1d / 9007199254740992d);
            int budget = Math.Min(target - total, Math.Max(3, (int)(grid.CellCount * (profile.MinimumIslandFraction +
                (profile.MaximumIslandFraction - profile.MinimumIslandFraction) * unit) * (1 - .5 * pressure))));
            double radius = Math.Sqrt(budget / 3d), clearanceWeight = ClearanceWeight + pressure * ReserveClearanceBoost;
            var shortlist = new PriorityQueue<int, (double Score, int Tie)>();
            for (int cell = 0; cell < land.Length; cell++)
            {
                if (land[cell]) continue;
                double clearance = distance[cell] / (distance[cell] + EstimatedRadiusMultiplier * radius);
                double score = favor[cell] + profile.IslandNoiseWeight * noise[cell] +
                    profile.IslandJitterWeight * PeriodicTectonicNoise.Hash(cell, 0, selectionSalt) + clearanceWeight * clearance;
                shortlist.Enqueue(cell, (score, -cell));
                if (shortlist.Count > CandidateShortlist) shortlist.Dequeue();
            }
            int best = -1; double bestScore = double.NegativeInfinity;
            foreach (var item in shortlist.UnorderedItems.OrderBy(item => item.Element))
            {
                int cell = item.Element; int available = OceanRoom(cell, Math.Max(1, (int)Math.Ceiling(radius * EstimatedRadiusMultiplier)),
                    Math.Max(budget, (int)Math.Ceiling(budget * SpaceBudgetMultiplier)));
                double score = item.Priority.Score + SpaceWeight * Math.Min(1, (double)available / (budget * SpaceBudgetMultiplier));
                if (score > bestScore) { bestScore = score; best = cell; }
            }
            if (best < 0) return null;
            var patch = new bool[grid.CellCount]; patch[best] = true;
            // Occupied land is the only ineligible set. Adjacent ocean is always available to Grow.
            int grown = Grow(grid, patch, cost, budget, ocean);
            int oldMain = components.MainlandCells;
            for (int cell = 0; cell < patch.Length; cell++) if (patch[cell] && !land[cell])
            { land[cell] = true; ocean[cell] = false; components.Add(cell); total++; }
            int absorbed = components.MainlandCells - oldMain;
            if (grown == 0) return null;
            if (absorbed > 0) distance = Distance(grid, land, components);
        }
        return null;

        int OceanRoom(int seed, int radius, int capacity)
        {
            stamp++; int head = 0, tail = 0; queue[tail++] = seed; stamps[seed] = stamp; depth[seed] = 0;
            while (head < tail && tail < capacity)
            {
                int cell = queue[head++]; if (depth[cell] >= radius) continue;
                for (int direction = 0; direction < 6; direction++)
                    if (grid.TryGetNeighbor(cell, (HexDirection)direction, out int next) && !land[next] && stamps[next] != stamp)
                    { stamps[next] = stamp; depth[next] = depth[cell] + 1; queue[tail++] = next; if (tail >= capacity) break; }
            }
            return tail;
        }
    }

    private static int[] Distance(HexGridData grid, bool[] land, DynamicComponents components)
    {
        var distances = Enumerable.Repeat(-1, grid.CellCount).ToArray(); var queue = new Queue<int>();
        for (int cell = 0; cell < land.Length; cell++) if (land[cell] && components.IsMainland(cell)) { distances[cell] = 0; queue.Enqueue(cell); }
        while (queue.TryDequeue(out int cell)) for (int direction = 0; direction < 6; direction++)
            if (grid.TryGetNeighbor(cell, (HexDirection)direction, out int next) && distances[next] < 0)
            { distances[next] = distances[cell] + 1; queue.Enqueue(next); }
        return distances;
    }

    // Temporary union-find tracks real connectivity after every added cell, including seam connections.
    private sealed class DynamicComponents
    {
        private readonly HexGridData grid; private readonly int[] parent, sizes; private readonly int originalMain;
        public int MainlandCells => sizes[Find(originalMain)];
        public DynamicComponents(HexGridData grid, bool[] initial)
        {
            this.grid = grid; parent = Enumerable.Repeat(-1, grid.CellCount).ToArray(); sizes = new int[grid.CellCount];
            originalMain = Array.FindIndex(initial, value => value);
            for (int cell = 0; cell < initial.Length; cell++) if (initial[cell]) { parent[cell] = originalMain; sizes[originalMain]++; }
            parent[originalMain] = originalMain;
        }
        public bool IsMainland(int cell) => parent[cell] >= 0 && Find(cell) == Find(originalMain);
        public void Add(int cell)
        {
            parent[cell] = cell; sizes[cell] = 1;
            for (int direction = 0; direction < 6; direction++)
                if (grid.TryGetNeighbor(cell, (HexDirection)direction, out int next) && parent[next] >= 0)
                {
                    int a = Find(cell), b = Find(next); if (a == b) continue;
                    if (sizes[a] < sizes[b] || (sizes[a] == sizes[b] && a > b)) (a, b) = (b, a);
                    parent[b] = a; sizes[a] += sizes[b];
                }
        }
        private int Find(int cell) { while (parent[cell] != cell) { parent[cell] = parent[parent[cell]]; cell = parent[cell]; } return cell; }
    }
}

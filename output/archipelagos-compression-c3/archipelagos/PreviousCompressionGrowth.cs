// Experiments with connected growth rooted in actual convergent compression concentrations.
// Uses unchanged Grid topology/shared labeling and returns a candidate only to a local experimental CORE runner.
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

namespace Evolve.Experimental.Archipelagos;

internal sealed class PreviousCompressionGrowth(ArchipelagosProfile profile)
{
    internal sealed record Nucleus(int Cell, int Group, double Weight);
    internal sealed record Growth(int Cell, int Group, int Requested, int Added, bool Absorbed);
    internal sealed record Checkpoint(int LandCells, double LandPct, int Components, double LargestShare);
    internal sealed record Outcome(LayerData<int> Data, Nucleus[] Nuclei, Growth[] Growths, double[] Compression, int Target, int Actual, int[] GroupOwner, Checkpoint[] Checkpoints);

    // Ablations suppress only the local use of a field; the published tectonic buffer is never modified.
    internal Outcome Generate(HexGridData grid, TectonicData tectonics, DeterministicStageRandom random, bool compressionEnabled = true, bool noiseEnabled = true)
    {
        var compression = Enumerable.Range(0, grid.CellCount).Select(cell => (double)tectonics.GetInfluence(cell).Compression).ToArray();
        double maximum = compression.Max();
        if (maximum <= 0) throw new InvalidOperationException("No published compression exists.");
        var normalized = compression.Select(value => compressionEnabled ? Math.Sqrt(value / maximum) : 0d).ToArray();
        var sources = new bool[grid.CellCount];
        for (int index = 0; index < tectonics.BoundaryCount; index++)
        {
            var edge = tectonics.GetBoundary(index);
            if (edge.Convergence >= profile.MinimumConvergence && edge.Kind is TectonicInteractionKind.Convergent or TectonicInteractionKind.Mixed)
                sources[edge.FirstCellId] = sources[edge.SecondCellId] = true;
        }
        int[] candidates = Enumerable.Range(0, grid.CellCount).Where(cell => sources[cell]).ToArray();
        if (candidates.Length == 0) throw new InvalidOperationException("No actual convergent sources exist.");
        // Source-graph balls follow real boundary/compression continuity, not arbitrary planar circles.
        var nuclei = new List<Nucleus>(); var used = new HashSet<int>();
        double Unit() => (random.NextUInt64() >> 11) * (1d / (1UL << 53));
        ulong noiseSeed = random.NextUInt64();
        int target = (int)Math.Round(grid.CellCount * (profile.MinimumLandFraction + Unit() * (profile.MaximumLandFraction - profile.MinimumLandFraction)));
        for (int group = 0; group < profile.GroupTargets; group++)
        {
            int anchor = candidates.Where(cell => !used.Contains(cell)).OrderByDescending(cell =>
            {
                double separation = used.Count == 0 ? double.PositiveInfinity : used.Min(old => grid.GetDistance(cell, old));
                // Soft regional saturation favors a different compression concentration, not an ocean buffer.
                // It never excludes an adjacent cell from growth or imposes a minimum island separation.
                double spread = 1 - Math.Exp(-Math.Pow(separation / (grid.Rows * profile.GroupSpreadScaleFraction), 2));
                return Math.Pow(.05 + normalized[cell], profile.NucleusCompressionPower) * spread;
            }).ThenBy(cell => cell).FirstOrDefault(-1);
            if (anchor < 0) break;
            var distance = Enumerable.Repeat(-1, grid.CellCount).ToArray(); var queue = new Queue<int>();
            distance[anchor] = 0; queue.Enqueue(anchor); var pool = new List<int>();
            while (queue.TryDequeue(out int cell))
            {
                if (!used.Contains(cell)) pool.Add(cell);
                if (distance[cell] >= grid.Rows * profile.GroupGraphExtentFraction) continue;
                foreach (int next in grid.GetNeighbors(cell)) if (sources[next] && distance[next] < 0) { distance[next] = distance[cell] + 1; queue.Enqueue(next); }
            }
            var local = new List<int>();
            for (int index = 0; index < profile.NucleiPerGroup && pool.Count > 0; index++)
            {
                int next = index == 0 ? anchor : pool.OrderByDescending(cell =>
                {
                    double spread = Math.Min(4, local.Min(old => grid.GetDistance(cell, old)) / (grid.Rows * profile.NucleusSpreadScaleFraction));
                    return Math.Pow(.05 + normalized[cell], profile.NucleusCompressionPower) * (.1 + spread);
                }).ThenBy(cell => cell).First();
                if (used.Add(next))
                {
                    local.Add(next); nuclei.Add(new(next, group, profile.MinimumBudgetWeight + profile.BudgetWeightRange * Math.Pow(Unit(), profile.BudgetWeightPower)));
                }
                pool.Remove(next);
            }
        }
        if (nuclei.Count == 0) throw new InvalidOperationException("No compression-rooted nuclei are available.");
        // Compression dominates accumulated graph costs. Low-cost ridge directions emerge from the real field.
        // Noise is a bounded secondary perturbation and cannot create extra nuclei or select disconnected cells.
        var costs = new double[grid.CellCount];
        for (int cell = 0; cell < costs.Length; cell++)
        {
            var offset = grid.GetOffset(cell); double row = offset.Row + .5 * (offset.Column & 1);
            double noise = .65 * PeriodicTectonicNoise.Sample(offset.Column, row, grid.Columns, grid.Rows, profile.BroadNoiseFrequency, noiseSeed) +
                .35 * PeriodicTectonicNoise.Sample(offset.Column, row, grid.Columns, grid.Rows, profile.CoastalNoiseFrequency, noiseSeed ^ 0xD391UL);
            costs[cell] = 1 + (compressionEnabled ? profile.CompressionCostWeight * Math.Pow(1 - normalized[cell], 2) : 0) +
                (noiseEnabled ? profile.NoiseCostWeight * (1 + noise) : 0);
        }
        var land = new bool[grid.CellCount]; var owners = Enumerable.Repeat(-1, grid.CellCount).ToArray();
        double totalWeight = nuclei.Sum(item => item.Weight);
        int[] budgets = nuclei.Select(item => Math.Max(1, (int)Math.Floor(target * item.Weight / totalWeight))).ToArray();
        for (int index = 0; budgets.Sum() < target; index = (index + 1) % budgets.Length) budgets[index]++;
        var counts = new int[nuclei.Count]; var fronts = new PriorityQueue<int, (double Cost, int Cell)>[nuclei.Count];
        var distances = new Dictionary<int, double>[nuclei.Count];
        for (int index = 0; index < nuclei.Count; index++)
        {
            int source = nuclei[index].Cell; land[source] = true; owners[source] = nuclei[index].Group; counts[index] = 1;
            fronts[index] = new(); distances[index] = new() { [source] = 0 }; Extend(index, source, 0);
        }
        // Interleaving fronts preserves every chosen nucleus before its neighbors grow.
        // It needs sparse per-front distances, unlike the shared single-patch all-at-once primitive.
        // Ownership records growth only; adjacent fronts connect naturally in the final component graph.
        bool changed; var checkpoints = new List<Checkpoint>();
        double[] milestones = [.10, .15, .20, .25, .30, .35, .375, .40]; int milestone = 0;
        do
        {
            changed = false;
            for (int index = 0; index < nuclei.Count; index++)
            {
                if (counts[index] >= budgets[index]) continue;
                while (fronts[index].TryDequeue(out int cell, out var priority))
                {
                    if (land[cell] || distances[index][cell] != priority.Cost) continue;
                    land[cell] = true; owners[cell] = nuclei[index].Group; counts[index]++; changed = true;
                    Extend(index, cell, priority.Cost); break;
                }
            }
            int reached = counts.Sum();
            if (milestone < milestones.Length && reached >= grid.CellCount * milestones[milestone])
            {
                Record(reached); while (milestone < milestones.Length && reached >= grid.CellCount * milestones[milestone]) milestone++;
            }
        } while (changed);
        int total = counts.Sum();
        if (checkpoints.Count == 0 || checkpoints[^1].LandCells != total) Record(total);
        var growths = nuclei.Select((item, index) => new Growth(item.Cell, item.Group, budgets[index], counts[index], false)).ToList();
        void Extend(int index, int cell, double distance)
        {
            foreach (int next in grid.GetNeighbors(cell))
            {
                if (land[next]) continue;
                double candidate = distance + (costs[cell] + costs[next]) / 2;
                if (distances[index].TryGetValue(next, out double previous) && previous <= candidate) continue;
                distances[index][next] = candidate; fronts[index].Enqueue(next, (candidate, next));
            }
        }
        // Milestones observe natural merges only; they never stop, cut or steer growth.
        void Record(int count)
        {
            var labels = LandmassConnectivity.Label(grid, land);
            int[] areas = labels.Where(label => label > 0).GroupBy(label => label).Select(group => group.Count()).ToArray();
            checkpoints.Add(new(count, 100d * count / grid.CellCount, areas.Length, areas.Max() / (double)count));
        }
        // No quota recovery, global sorting, erosion, cuts or supplemental seeds hide an undershoot.
        var data = LandmassData.CreateCandidate(grid, LandmassConnectivity.Label(grid, land));
        return new(data, nuclei.ToArray(), growths.ToArray(), compression, target, total, owners, checkpoints.ToArray());
    }
}

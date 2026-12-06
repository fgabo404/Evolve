// Experiments with connected growth rooted in actual convergent compression concentrations.
// Uses unchanged Grid topology/shared labeling and returns a candidate only to a local experimental CORE runner.
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

namespace Evolve.Experimental.Archipelagos;

internal sealed class ArchipelagosGenerator(ArchipelagosProfile profile)
{
    internal sealed record Nucleus(int Cell, int Group, double Weight, int ParentAnchor = -1, int Tier = 0);
    internal sealed record Growth(int Cell, int Group, int Requested, int Added, bool Absorbed);
    internal sealed record BudgetTrial(int Alternative, double LandPct, string SHA256);
    internal sealed record Checkpoint(int LandCells, double LandPct, int Components, double LargestShare);
    internal sealed record Outcome(LayerData<int> Data, Nucleus[] Nuclei, Growth[] Growths, double[] Compression, int Target, int Actual, int[] GroupOwner, Checkpoint[] Checkpoints, int RejectedUnions, int AcceptedUnions, int BirthAttempts, int BudgetAlternative = 0, BudgetTrial[]? BudgetTrials = null);

    // Ablations suppress only the local use of a field; the published tectonic buffer is never modified.
    internal Outcome Generate(HexGridData grid, TectonicData tectonics, DeterministicStageRandom random, bool compressionEnabled = true, bool noiseEnabled = true)
    {
        // Budget alternatives share fields/parents and remain unpublished until the whole candidate is valid.
        // Preserve every failed outcome's coverage/hash; never refill a failed mask with unrelated islands.
        var seeds = ReadSeeds(random, grid);
        var trials = new List<BudgetTrial>(); Outcome? best = null;
        for (int alternative = 0; alternative < profile.BudgetAlternatives; alternative++)
        {
            var candidate = Build(grid, tectonics, new DeterministicStageRandom(seeds.Budgets), compressionEnabled, noiseEnabled, alternative, seeds.Noise, seeds.Target);
            double fraction = candidate.Actual / (double)grid.CellCount;
            string hash = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Runtime.InteropServices.MemoryMarshal.AsBytes(candidate.Data.ToArray().AsSpan())));
            trials.Add(new(alternative, 100 * fraction, hash));
            candidate = candidate with { BudgetAlternative = alternative };
            if (fraction is >= .35 and <= .40) return candidate with { BudgetTrials = trials.ToArray() };
            if (best is null || candidate.Actual > best.Actual) best = candidate;
        }
        return best! with { BudgetTrials = trials.ToArray() };
    }
    internal Outcome FixedBudget(HexGridData grid, TectonicData tectonics, DeterministicStageRandom random, bool compressionEnabled, bool noiseEnabled, int alternative)
    {
        var seeds = ReadSeeds(random, grid);
        return Build(grid, tectonics, new DeterministicStageRandom(seeds.Budgets), compressionEnabled, noiseEnabled, alternative, seeds.Noise, seeds.Target);
    }
    private (ulong Noise, ulong Budgets, int Target) ReadSeeds(DeterministicStageRandom random, HexGridData grid)
    {
        // The previous experiment's first two draws still define the identical noise field and target.
        ulong noise = random.NextUInt64(); double unit = (random.NextUInt64() >> 11) * (1d / (1UL << 53));
        int target = (int)Math.Round(grid.CellCount * (profile.MinimumLandFraction + unit * (profile.MaximumLandFraction - profile.MinimumLandFraction)));
        return (noise, random.NextUInt64(), target);
    }
    private Outcome Build(HexGridData grid, TectonicData tectonics, DeterministicStageRandom random, bool compressionEnabled, bool noiseEnabled, int alternative, ulong noiseSeed, int target)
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
        var nuclei = new List<Nucleus>(); var used = new HashSet<int>(); var groupBanks = new Dictionary<int, int[]>();
        double Unit() => (random.NextUInt64() >> 11) * (1d / (1UL << 53));
        for (int word = 0; word < alternative * (1 + profile.GroupTargets * (profile.HierarchicalChildren + 2)); word++) random.NextUInt64();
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
                for (int direction = 0; direction < 6; direction++) if (grid.TryGetNeighbor(cell, (HexDirection)direction, out int next) && sources[next] && distance[next] < 0) { distance[next] = distance[cell] + 1; queue.Enqueue(next); }
            }
            groupBanks[group] = pool.ToArray();
            var local = new List<int>();
            for (int index = 0; index <= profile.HierarchicalChildren; index++)
            {
                int next = index == 0 || pool.Count == 0 ? anchor : pool.OrderByDescending(cell =>
                {
                    double spread = Math.Min(4, local.Min(old => grid.GetDistance(cell, old)) / (grid.Rows * profile.NucleusSpreadScaleFraction));
                    return Math.Pow(.05 + normalized[cell], profile.NucleusCompressionPower) * (.1 + spread);
                }).ThenBy(cell => cell).First();
                if (index > 0 || used.Add(next))
                {
                    used.Add(next); local.Add(next); nuclei.Add(new(next, group, profile.MinimumBudgetWeight + profile.BudgetWeightRange * Math.Pow(Unit(), profile.BudgetWeightPower), anchor, index == 0 ? 0 : index <= 3 ? 1 : 2));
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
        var parent = Enumerable.Repeat(-1, grid.CellCount).ToArray(); var sizes = new int[grid.CellCount];
        int cap = (int)Math.Floor(target * profile.MaximumComponentTargetShare);
        var accepted = new List<Nucleus>(); var growths = new List<Growth>(); var checkpoints = new List<Checkpoint>();
        int rejectedUnions = 0, acceptedUnions = 0, birthAttempts = 0, total = 0;
        var searchCosts = new double[grid.CellCount]; var searchEpoch = new int[grid.CellCount]; var patchEpoch = new int[grid.CellCount]; int epoch = 0;
        var proposal = new List<int>(); var frontier = new PriorityQueue<int, (double Cost, int Cell)>();
        var families = nuclei.GroupBy(item => item.Group).ToArray();
        double[] familyWeights = families.Select(group => .6 + Math.Sqrt(normalized[group.First().Cell]) + .4 * Unit()).ToArray();
        int[] familyBudgets = familyWeights.Select(weight => (int)Math.Floor(target * weight / familyWeights.Sum())).ToArray();
        for (int i = 0; familyBudgets.Sum() < target; i = (i + 1) % families.Length) familyBudgets[i]++;
        var birthBanks = new Dictionary<int, List<int>>();
        // Establish all primaries before medium and small offspring; no earlier family can consume later births.
        for (int index = 0; index <= profile.HierarchicalChildren; index++)
        {
            for (int familyIndex = 0; familyIndex < families.Length; familyIndex++)
            {
                var family = families[familyIndex].ToArray(); int group = family[0].Group, remaining = familyBudgets[familyIndex];
                if (index >= family.Length) continue;
                // Birth alternatives stay inside this parent's real compressed corridor. This is never a growth mask.
                var queue = new Queue<int>();
                if (!birthBanks.TryGetValue(group, out var bank))
                {
                    var depth = Enumerable.Repeat(-1, grid.CellCount).ToArray();
                    foreach (int cell in groupBanks[group]) { depth[cell] = 0; queue.Enqueue(cell); }
                    bank = new List<int>();
                    while (queue.TryDequeue(out int cell))
                    {
                        if (compression[cell] > 0) bank.Add(cell);
                        if (depth[cell] >= Math.Max(1, grid.Rows * profile.BirthDriftFraction)) continue;
                        for (int direction = 0; direction < 6; direction++) if (grid.TryGetNeighbor(cell, (HexDirection)direction, out int next) && depth[next] < 0 && compression[next] > 0)
                        { depth[next] = depth[cell] + 1; queue.Enqueue(next); }
                    }
                    birthBanks[group] = bank;
                }
                double[] weights = family.Select((item, i) => i == 0 ? 0 : item.Weight * (item.Tier == 1 ? 1 : .2)).ToArray();
                double childWeight = weights.Sum();
                weights[0] = childWeight * profile.PrimaryBudgetShare / (1 - profile.PrimaryBudgetShare);
                if (childWeight == 0) weights[0] = 1;

                int requested = Math.Min(cap, (int)Math.Round(remaining * weights[index] / weights.Skip(index).Sum()));
                if (requested <= 0) continue;
                var clearance = Enumerable.Repeat(-1, grid.CellCount).ToArray();
                for (int cell = 0; cell < land.Length; cell++) if (land[cell]) { clearance[cell] = 0; queue.Enqueue(cell); }
                while (queue.TryDequeue(out int cell)) for (int direction = 0; direction < 6; direction++) if (grid.TryGetNeighbor(cell, (HexDirection)direction, out int next) && clearance[next] < 0) { clearance[next] = clearance[cell] + 1; queue.Enqueue(next); }
                var ranked = bank.Where(cell => !land[cell]).Select(cell => (Cell: cell, Score:
                    Math.Pow(.05 + normalized[cell], profile.NucleusCompressionPower) *
                    Math.Pow(.01 + (total == 0 ? 1 : Math.Min(2, clearance[cell] / Math.Sqrt(requested))), 2) /
                    (1 + grid.GetDistance(cell, family[index].Cell) / (grid.Rows * .2)))).ToArray();
                var alternatives = new List<int>();
                // Explore distinct birth hypotheses rather than retrying adjacent positions on one failed coast.
                // This changes birth ranking only; growth still sees every ocean neighbor without an exclusion ring.
                var diversity = Enumerable.Repeat(double.PositiveInfinity, ranked.Length).ToArray();
                var selectedBirth = new bool[ranked.Length];
                while (alternatives.Count < profile.BirthAlternatives && alternatives.Count < ranked.Length)
                {
                    int best = -1; double score = double.NegativeInfinity;
                    for (int i = 0; i < ranked.Length; i++)
                    {
                        if (selectedBirth[i]) continue;
                        double candidate = ranked[i].Score * (alternatives.Count == 0 ? 1 : .05 + Math.Min(1, diversity[i] / Math.Sqrt(requested)));
                        if (candidate > score || candidate == score && ranked[i].Cell < ranked[best].Cell) { best = i; score = candidate; }
                    }
                    selectedBirth[best] = true; alternatives.Add(ranked[best].Cell);
                    for (int i = 0; i < ranked.Length; i++) diversity[i] = Math.Min(diversity[i], grid.GetDistance(ranked[best].Cell, ranked[i].Cell));
                }
                int[] births = alternatives.ToArray();
                bool committed = false;
                foreach (double fraction in new[] { 1d, .5, .25, .125, .0625, .03125, .015625 })
                {
                    int budget = Math.Max(1, (int)Math.Round(requested * fraction));
                    foreach (int birth in births)
                    {
                        birthAttempts++; var immediate = grid.GetNeighbors(birth).Where(cell => land[cell]).Select(Find).Distinct().ToArray();
                        if (1 + immediate.Sum(root => sizes[root]) > cap) { rejectedUnions++; continue; }
                        var patch = Propose(birth, budget);
                        var touching = Contacts(patch);
                        int resultingSize = patch.Count + touching.Sum(root => sizes[root]);
                        if (resultingSize > cap) { rejectedUnions++; continue; }
                        // Validate the WHOLE tentative island before accepting any cell. No coast ring is excluded;
                        // a later valid island may occupy or connect any of these still-ocean cells.
                        foreach (int cell in patch) { land[cell] = true; owners[cell] = group; parent[cell] = cell; sizes[cell] = 1; }
                        foreach (int cell in patch) foreach (int next in grid.GetNeighbors(cell)) if (land[next]) Union(cell, next);
                        if (touching.Count > 0) acceptedUnions++;
                        total += patch.Count; familyBudgets[familyIndex] -= patch.Count;
                        accepted.Add(new(birth, group, family[index].Weight, family[index].ParentAnchor, family[index].Tier));
                        growths.Add(new(birth, group, requested, patch.Count, false)); Record(); committed = true; break;
                    }
                    if (committed) break;
                }
                if (!committed) growths.Add(new(family[index].Cell, group, requested, 0, false));
            }
        }
        var data = LandmassData.CreateCandidate(grid, LandmassConnectivity.Label(grid, land));
        return new(data, accepted.ToArray(), growths.ToArray(), compression, target, total, owners, checkpoints.ToArray(), rejectedUnions, acceptedUnions, birthAttempts);

        // Reuses the same positive compression/noise costs and neighbor topology as the previous fronts.
        // A proposal contains connected NEW cells; existing land may be touched, but is never removed.
        List<int> Propose(int source, int budget)
        {
            // Reuse one transient search workspace; candidate retries do not copy the world.
            if (++epoch == int.MaxValue) { Array.Clear(searchEpoch); Array.Clear(patchEpoch); epoch = 1; }
            proposal.Clear(); frontier.Clear(); searchCosts[source] = 0; searchEpoch[source] = epoch;
            frontier.Enqueue(source, (0, source));
            while (proposal.Count < budget && frontier.TryDequeue(out int cell, out var priority))
            {
                if (land[cell] || patchEpoch[cell] == epoch || searchEpoch[cell] != epoch || priority.Cost != searchCosts[cell]) continue;
                proposal.Add(cell); patchEpoch[cell] = epoch;
                for (int direction = 0; direction < 6; direction++)
                {
                    if (!grid.TryGetNeighbor(cell, (HexDirection)direction, out int next) || land[next] || patchEpoch[next] == epoch) continue;
                    double candidate = priority.Cost + (costs[cell] + costs[next]) / 2;
                    if (searchEpoch[next] == epoch && searchCosts[next] <= candidate) continue;
                    searchEpoch[next] = epoch; searchCosts[next] = candidate; frontier.Enqueue(next, (candidate, next));
                }
            }
            return proposal;
        }
        HashSet<int> Contacts(List<int> patch)
        {
            var roots = new HashSet<int>();
            foreach (int cell in patch) for (int direction = 0; direction < 6; direction++)
                if (grid.TryGetNeighbor(cell, (HexDirection)direction, out int next) && land[next]) roots.Add(Find(next));
            return roots;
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
        void Record()
        {
            int[] areas = Enumerable.Range(0, grid.CellCount).Where(cell => parent[cell] == cell).Select(cell => sizes[cell]).ToArray();
            checkpoints.Add(new(total, 100d * total / grid.CellCount, areas.Length, areas.Max() / (double)total));
        }
    }
}
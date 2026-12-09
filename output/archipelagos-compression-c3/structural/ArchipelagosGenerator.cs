// Explores structural costs and budgets over the existing compression-guided connected island hierarchy.
// Returns immutable candidates only to the headless experiment; the production implementation remains untouched.
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

using Evolve.Engine.WorldGeneration.Layers.Landmass;

namespace Evolve.Experimental.Structural;

internal sealed partial class ArchipelagosGenerator(ArchipelagosProfile profile)
{
    internal LayerData<int>? LastCandidate { get; private set; }
    internal int LastAttempts { get; private set; }
    internal int LastRecoveryCells { get; private set; }
    internal bool LastRecoveryUsed { get; private set; }
    internal int LastNaturalUnions { get; private set; }
    internal int[] LastPrimaryCells { get; private set; } = [];
    private sealed record Candidate(LayerData<int> Data, int Actual, int NaturalUnions);
    private sealed record Nucleus(int Cell, int Group, double Weight, int Tier = 0);

    // All budget alternatives reuse one deterministic field and remain private until coverage succeeds.
    // Only exhaustion enables bounded connected residual growth; CORE alone records failure/publication.
    public LayerData<int> Generate(HexGridData grid, TectonicData tectonics, DeterministicStageRandom random)
    {
        ArgumentNullException.ThrowIfNull(grid);
        ArgumentNullException.ThrowIfNull(tectonics);
        ArgumentNullException.ThrowIfNull(random);
        if (tectonics.CellCount != grid.CellCount || !tectonics.HasMotion || !tectonics.HasBoundaries || !tectonics.HasInfluence || !tectonics.HasMantle)
            throw new ArgumentException("Archipelagos requires matching complete tectonic dynamics.");
        LastCandidate = null; LastAttempts = 0; LastRecoveryCells = 0; LastRecoveryUsed = false; LastNaturalUnions = 0;
        var seeds = ReadSeeds(random, grid);
        var prepared = Prepare(grid, tectonics, seeds.Noise);
        LastPrimaryCells = prepared.Nuclei.Where(nucleus => nucleus.Tier == 0).Select(nucleus => nucleus.Cell).ToArray();
        Candidate? best = null;
        for (int alternative = 0; alternative < profile.BudgetAlternatives; alternative++)
        {
            var candidate = Build(grid, new DeterministicStageRandom(seeds.Budgets), alternative, seeds.Target, prepared);
            LastAttempts = alternative + 1;
            double fraction = candidate.Actual / (double)grid.CellCount;
            if (fraction >= profile.MinimumLandFraction && fraction <= profile.MaximumLandFraction) { LastCandidate = candidate.Data; LastNaturalUnions = candidate.NaturalUnions; return candidate.Data; }
            if (best is null || candidate.Actual > best.Actual) best = candidate;
        }
        LastCandidate = best!.Data; LastNaturalUnions = best.NaturalUnions; LastRecoveryUsed = true;
        var recovered = RecoverResidual(grid, best!.Data, seeds.Target, prepared.Costs, prepared.EdgeFactors);
        if (recovered is not null) { LastCandidate = recovered; LastRecoveryCells = LandmassData.FromLayerData(recovered, grid).LandCellCount - best.Actual; return recovered; }
        throw new InvalidOperationException(FormattableString.Invariant(
            $"Archipelagos coverage failed after {profile.BudgetAlternatives} bounded budget alternatives and bounded residual growth: best {best.Actual}/{grid.CellCount} cells ({100d * best.Actual / grid.CellCount:G17}%) before recovery."));
    }

    private (ulong Noise, ulong Budgets, int Target) ReadSeeds(DeterministicStageRandom random, HexGridData grid)
    {
        // Preserve the approved noise, target and budget draws from the supplied stage stream.
        ulong noise = random.NextUInt64(); double unit = (random.NextUInt64() >> 11) * (1d / (1UL << 53));
        int target = (int)Math.Round(grid.CellCount * (profile.MinimumLandFraction + unit * (profile.MaximumLandFraction - profile.MinimumLandFraction)));
        return (noise, random.NextUInt64(), target);
    }
    // Fields and source placement do not depend on the budget alternative. Reuse them
    // within one call only, preserving the original random draws and all growth decisions.
    private sealed record Prepared(double[] Compression, double[] Normalized, Nucleus[] Nuclei,
        Dictionary<int, int[]> GroupBanks, double[] Costs, double[] EdgeFactors);
    private Prepared Prepare(HexGridData grid, TectonicData tectonics, ulong noiseSeed)
    {
        var compression = Enumerable.Range(0, grid.CellCount).Select(cell => (double)tectonics.GetInfluence(cell).Compression).ToArray();
        double maximum = compression.Max();
        if (maximum <= 0) throw new InvalidOperationException("No published compression exists.");
        var normalized = compression.Select(value => Math.Sqrt(value / maximum)).ToArray();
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
                    used.Add(next); local.Add(next); nuclei.Add(new(next, group, 0, index == 0 ? 0 : index <= 3 ? 1 : 2));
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
            // A separate periodic octave perturbs coast-scale costs without moving compression sources.
            if (profile.FineNoiseMix > 0) noise = (1 - profile.FineNoiseMix) * noise + profile.FineNoiseMix *
                PeriodicTectonicNoise.Sample(offset.Column, row, grid.Columns, grid.Rows, profile.FineNoiseFrequency, noiseSeed ^ 0xC815UL);
            costs[cell] = 1 + (profile.CompressionCostWeight * Math.Pow(1 - normalized[cell], 2)) +
                (profile.NoiseCostWeight * (1 + noise));
        }
        // Smooth positive cost modulation segments compressed corridors without excluding any ocean cell.
        if (profile.SegmentationWeight > 0)
            for (int cell = 0; cell < costs.Length; cell++)
            {
                var offset = grid.GetOffset(cell); double y = offset.Row + .5 * (offset.Column & 1);
                double wave = .7 * PeriodicTectonicNoise.Sample(offset.Column, y, grid.Columns, grid.Rows, 6, noiseSeed ^ 0xB481UL) +
                    .3 * PeriodicTectonicNoise.Sample(offset.Column, y, grid.Columns, grid.Rows, 13, noiseSeed ^ 0xB482UL);
                double t = Math.Clamp(.5 + .5 * wave, 0, 1);
                costs[cell] *= 1 + profile.SegmentationWeight * normalized[cell] * t * t * (3 - 2 * t);
            }
        var factors = ArchipelagosGrowthDeformation.Create(grid, compression, profile.DeformationStrength, noiseSeed, profile);
        return new(compression, normalized, nuclei.ToArray(), groupBanks, costs, factors);
    }
    private Candidate Build(HexGridData grid, DeterministicStageRandom random, int alternative, int target, Prepared prepared)
    {
        var compression = prepared.Compression; var normalized = prepared.Normalized;
        var groupBanks = prepared.GroupBanks; var costs = prepared.Costs;
        double Unit() => (random.NextUInt64() >> 11) * (1d / (1UL << 53));
        for (int word = 0; word < alternative * (1 + profile.GroupTargets * (profile.HierarchicalChildren + 2)); word++) random.NextUInt64();
        var nuclei = prepared.Nuclei.Select(item => item with
        { Weight = profile.MinimumBudgetWeight + profile.BudgetWeightRange * Math.Pow(Unit(), profile.BudgetWeightPower) }).ToList();
        var land = new bool[grid.CellCount];
        var parent = Enumerable.Repeat(-1, grid.CellCount).ToArray(); var sizes = new int[grid.CellCount];
        int cap = (int)Math.Floor(target * profile.MaximumComponentTargetShare);
        int total = 0, naturalUnions = 0;
        double period = FlatHexGeometry.PeriodWidth(grid.Columns);
        var componentMoments = profile.ShapeWeight > 0 ? new ShapeMoments[grid.CellCount] : null;
        var prospectiveRoots = new int[6];
        ShapeMoments Point(int cell) { var p = FlatHexGeometry.Center(grid.GetOffset(cell)); return ShapeMoments.Point(p.X, p.Y); }
        var searchCosts = new double[grid.CellCount]; var searchEpoch = new int[grid.CellCount]; var patchEpoch = new int[grid.CellCount]; int epoch = 0;
        var proposal = new List<int>(); var frontier = new PriorityQueue<int, (double Cost, int Cell)>();
        // Land only grows, so exact nearest-land distances can be relaxed incrementally.
        // Failed proposals never enter this field; the result equals a fresh multi-source BFS.
        var clearance = Enumerable.Repeat(-1, grid.CellCount).ToArray(); var clearanceQueue = new Queue<int>();
        var contactEpoch = new int[grid.CellCount]; int contactSize = 0;
        var topology = new ArchipelagosOceanTopology(grid, land, Find);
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
                double[] weights = family.Select((item, i) => i == 0 ? 0 : item.Weight * (item.Tier == 1 ? 1 : profile.SmallChildWeight)).ToArray();
                double childWeight = weights.Sum();
                weights[0] = childWeight * profile.PrimaryBudgetShare / (1 - profile.PrimaryBudgetShare);
                if (childWeight == 0) weights[0] = 1;

                int requested = Math.Min(cap, (int)Math.Round(remaining * weights[index] / weights.Skip(index).Sum()));
                if (requested <= 0) continue;
                var ranked = bank.Where(cell => !land[cell]).Select(cell => (Cell: cell, Score:
                    Math.Pow(.05 + normalized[cell], profile.NucleusCompressionPower) *
                    Math.Pow(.01 + (total == 0 ? 1 : Math.Min(2, clearance[cell] / Math.Sqrt(requested))), 2) /
                    (1 + grid.GetDistance(cell, family[index].Cell) / (grid.Rows * profile.BirthPreferenceScale)))).ToArray();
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
                        var patch = Propose(birth, budget);
                        if (patch.Count + contactSize > cap) continue;
                        if (topology.ClosesPerforation(patch)) continue;
                        // Validate the WHOLE tentative island before accepting any cell. No coast ring is excluded;
                        // a later valid island may occupy or connect any of these still-ocean cells.
                        foreach (int cell in patch) { land[cell] = true; parent[cell] = cell; sizes[cell] = 1; if (componentMoments is not null) componentMoments[cell] = Point(cell); }
                        foreach (int cell in patch) for (int direction = 0; direction < 6; direction++)
                            if (grid.TryGetNeighbor(cell, (HexDirection)direction, out int next) && land[next]) Union(cell, next);
                        foreach (int cell in patch) { clearance[cell] = 0; clearanceQueue.Enqueue(cell); }
                        while (clearanceQueue.TryDequeue(out int cell)) for (int direction = 0; direction < 6; direction++)
                            if (grid.TryGetNeighbor(cell, (HexDirection)direction, out int next) &&
                                (clearance[next] < 0 || clearance[next] > clearance[cell] + 1))
                            { clearance[next] = clearance[cell] + 1; clearanceQueue.Enqueue(next); }
                        if (contactSize > 0) naturalUnions++;
                        total += patch.Count; familyBudgets[familyIndex] -= patch.Count;
                        committed = true; break;
                    }
                    if (committed) break;
                }
            }
        }
        var data = LandmassData.CreateCandidate(grid, LandmassConnectivity.Label(grid, land));
        return new(data, total, naturalUnions);

        // Reuses the same positive compression/noise costs and neighbor topology as the previous fronts.
        // A proposal contains connected NEW cells; existing land may be touched, but is never removed.
        List<int> Propose(int source, int budget)
        {
            // Reuse one transient search workspace; candidate retries do not copy the world.
            if (++epoch == int.MaxValue) { Array.Clear(searchEpoch); Array.Clear(patchEpoch); Array.Clear(contactEpoch); epoch = 1; }
            ShapeMoments shape = default;
            var center = FlatHexGeometry.Center(grid.GetOffset(source));
            var axis = profile.DirectionalDecay > 0 ? ShapeMoments.Tangent(grid, compression, source) : (X: 1d, Y: 0d);
            double radius = Math.Sqrt(budget * 3 * Math.Sqrt(3) / 2);
            proposal.Clear(); contactSize = 0; frontier.Clear(); searchCosts[source] = 0; searchEpoch[source] = epoch;
            frontier.Enqueue(source, (0, source));
            while (proposal.Count < budget && frontier.TryDequeue(out int cell, out var priority))
            {
                if (land[cell] || patchEpoch[cell] == epoch || searchEpoch[cell] != epoch || priority.Cost != searchCosts[cell]) continue;
                proposal.Add(cell); patchEpoch[cell] = epoch;
                if (componentMoments is not null) shape = shape.Combine(Point(cell), period);
                // A partial proposal plus contacted components is a monotonic lower bound.
                // Rejecting it early cannot change which complete proposals would be accepted.
                for (int direction = 0; direction < 6; direction++)
                    if (grid.TryGetNeighbor(cell, (HexDirection)direction, out int neighbor) && land[neighbor])
                    { int root = Find(neighbor); if (contactEpoch[root] != epoch) { contactEpoch[root] = epoch; contactSize += sizes[root]; if (componentMoments is not null) shape = shape.Combine(componentMoments[root], period); } }
                if (proposal.Count + contactSize > cap) return proposal;
                for (int direction = 0; direction < 6; direction++)
                {
                    if (!grid.TryGetNeighbor(cell, (HexDirection)direction, out int next) || land[next] || patchEpoch[next] == epoch) continue;
                    double step = (costs[cell] + costs[next]) / 2;
                    step *= prepared.EdgeFactors[cell * 6 + direction];
                    if (profile.DirectionalDecay > 0)
                    {
                        var point = FlatHexGeometry.Center(grid.GetOffset(next)); double dx = point.X - center.X;
                        dx -= period * Math.Round(dx / period);
                        double longitudinal = Math.Abs(dx * axis.X + (point.Y - center.Y) * axis.Y) / radius;
                        step *= 1 + profile.DirectionalDecay * Math.Pow(Math.Max(0, longitudinal - 1), 2);
                    }
                    if (componentMoments is not null)
                    {
                        var prospective = shape.Combine(Point(next), period); int count = 0;
                        // Include whole contacted islands before pricing a possible natural union.
                        // Iterate the same six directions without allocating a neighbor iterator per frontier edge.
                        for (int neighborDirection = 0; neighborDirection < 6; neighborDirection++)
                        {
                            if (!grid.TryGetNeighbor(next, (HexDirection)neighborDirection, out int neighbor) || !land[neighbor]) continue;
                            int root = Find(neighbor);
                            if (contactEpoch[root] == epoch || prospectiveRoots.AsSpan(0, count).Contains(root)) continue;
                            prospectiveRoots[count++] = root; prospective = prospective.Combine(componentMoments[root], period);
                        }
                        step *= 1 + profile.ShapeWeight * (prospective.Penalty() - 1);
                    }
                    double candidate = priority.Cost + step;
                    if (searchEpoch[next] == epoch && searchCosts[next] <= candidate) continue;
                    searchEpoch[next] = epoch; searchCosts[next] = candidate; frontier.Enqueue(next, (candidate, next));
                }
            }
            return proposal;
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
            if (componentMoments is not null) componentMoments[a] = componentMoments[a].Combine(componentMoments[b], period);
            parent[b] = a; sizes[a] += sizes[b];
        }
    }
}

// Builds unequal connected continental assemblies and lets them grow competitively and merge naturally.
// Validates real final components before returning immutable Landmass data; CORE alone publishes it.
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

namespace Evolve.Engine.WorldGeneration.Layers.Landmass;

public sealed class ContinentsGenerator
{
    private readonly ContinentsProfile profile;

    public ContinentsGenerator(ContinentsProfile? profile = null)
    { this.profile = profile ?? new(); this.profile.Validate(); }

    // Each private attempt uses a substream supplied by the existing stage PRNG. Failed masks never publish.
    public LayerData<int> Generate(HexGridData grid, TectonicData tectonics, DeterministicStageRandom random)
    {
        ArgumentNullException.ThrowIfNull(grid); ArgumentNullException.ThrowIfNull(tectonics); ArgumentNullException.ThrowIfNull(random);
        if (tectonics.CellCount != grid.CellCount || !tectonics.HasMotion || !tectonics.HasBoundaries || !tectonics.HasInfluence || !tectonics.HasMantle)
            throw new ArgumentException("Continents requires matching complete tectonic dynamics.");
        string failure = "No valid initial assembly.";
        for (int attempt = 0; attempt < profile.MaximumAttempts; attempt++)
        {
            var assembly = Assemble(grid, tectonics, new(random.NextUInt64()));
            if (assembly is null) { failure = "Nucleus placement or initial assembly budget failed."; continue; }
            int[] labels = LandmassConnectivity.Label(grid, assembly.Land);
            var areas = labels.Where(label => label > 0).GroupBy(label => label).Select(group => group.Count()).ToArray();
            int land = areas.Sum(), threshold = (int)Math.Ceiling(land * profile.MinimumContinentShare);
            int main = areas.Count(area => area >= threshold), islandCells = areas.Where(area => area < threshold).Sum();
            failure = $"Initial groups {assembly.Nuclei.Length}, final main components {main}, island components {areas.Length - main}, island cells {islandCells}.";
            if (land >= Math.Ceiling(grid.CellCount * profile.MinimumLandFraction) && land <= Math.Floor(grid.CellCount * profile.MaximumLandFraction) &&
                main >= profile.MinimumContinents && main <= profile.MaximumContinents &&
                areas.Length - main <= profile.MaximumIslands && islandCells <= land * profile.MaximumIslandShare)
                return LandmassData.CreateCandidate(grid, labels);
        }
        throw new InvalidOperationException($"Continents assembly failed after {profile.MaximumAttempts} bounded attempts. {failure}");
    }

    // These private scratch records support construction and phase diagnostics, never a second published world state.
    private sealed record ContinentalAssembly(bool[] Land, int[][] Nuclei);
    private sealed record Group(bool[] Initial, double[] Cost, int Budget, double Heading, int[] Nuclei);

    private ContinentalAssembly? Assemble(HexGridData grid, TectonicData tectonics, DeterministicStageRandom random)
    {
        int total = (int)Math.Round(grid.CellCount * Between(random, profile.MinimumLandFraction, profile.MaximumLandFraction));
        int count = Integer(random, profile.MinimumGroups, profile.MaximumGroups);
        int islandCount = Integer(random, 0, profile.MaximumIslands);
        int islandBudget = islandCount == 0 ? 0 : (int)(total * Between(random, 0, profile.MaximumIslandBudgetShare));
        islandCount = Math.Min(islandCount, islandBudget);
        ulong salt = random.NextUInt64(); double heading = Between(random, 0, 2 * Math.PI);
        var globalRegions = SelectRegions(grid, tectonics, (byte)Integer(random, 0, tectonics.PlateCount - 1), random);
        var (favor, noise, costs) = BuildFields(grid, tectonics, globalRegions, heading, salt);
        var anchors = new List<int>(); var groups = new List<Group>();
        double[] weights = Enumerable.Range(0, count).Select(_ => Between(random, profile.MinimumBudgetWeight, profile.MaximumBudgetWeight)).ToArray();
        int mainlandBudget = total - islandBudget, assigned = 0;
        for (int index = 0; index < count; index++)
        {
            int anchor = SelectAnchor(grid, anchors, favor, noise, random);
            if (anchor < 0) return null;
            anchors.Add(anchor);
            int budget = index == count - 1 ? mainlandBudget - assigned : (int)(mainlandBudget *
                (profile.MinimumGroupBudgetShare + (1 - count * profile.MinimumGroupBudgetShare) * weights[index] / weights.Sum()));
            assigned += budget;
            double direction = Between(random, 0, 2 * Math.PI);
            var regions = SelectRegions(grid, tectonics, tectonics.GetPlateId(anchor), random);
            var fields = BuildFields(grid, tectonics, regions, direction, random.NextUInt64());
            int[]? cores = SelectNuclei(grid, anchor, budget, fields.Favor, fields.Noise, direction, random);
            if (cores is null) return null;
            var mask = new bool[grid.CellCount]; mask[cores[0]] = true;
            var connected = new List<int> { cores[0] };
            foreach (int core in cores.Skip(1))
            {
                int source = connected.OrderBy(cell => grid.GetDistance(cell, core)).ThenBy(cell => cell).First();
                LandmassGrowth.Join(grid, source, core, fields.Cost, mask); connected.Add(core);
            }
            LandmassGrowth.Dilate(grid, mask, Math.Max(2, (int)Math.Ceiling(grid.Rows * profile.JoinRadiusFraction)));
            foreach (int core in cores)
            {
                var patch = new bool[grid.CellCount]; patch[core] = true;
                LandmassGrowth.Dilate(grid, patch, Math.Max(1, (int)(grid.Rows * profile.CoreRadiusFraction * Between(random, profile.MinimumCoreScale, profile.MaximumCoreScale))));
                for (int cell = 0; cell < mask.Length; cell++) mask[cell] |= patch[cell];
            }
            if (mask.Count(value => value) >= budget * profile.InitialBudgetFraction) return null;
            groups.Add(new(mask, fields.Cost, budget, direction, cores));
        }
        bool[]? land = GrowContinents(grid, groups);
        if (land is null) return null;
        // Island land reserve is at most 3.5% by default. A natural union simply reduces independent share;
        // there is no independent-land minimum and no compensating archipelago or connection cutting.
        if (!AddIslands(grid, land, total, islandCount, costs, favor, noise, salt, random)) return null;
        return new(land, groups.Select(group => group.Nuclei).ToArray());
    }

    // Random sampled anchors use real cylindrical distances. Spacing constrains nuclei, not growth or shorelines.
    private int SelectAnchor(HexGridData grid, List<int> anchors, double[] favor, double[] noise, DeterministicStageRandom random)
    {
        int best = -1; double highest = double.NegativeInfinity;
        for (int sample = 0; sample < profile.AnchorSamples; sample++)
        {
            int cell = Integer(random, 0, grid.CellCount - 1);
            int nearest = anchors.Count == 0 ? grid.Rows : anchors.Min(anchor => grid.GetDistance(anchor, cell));
            if (anchors.Count > 0 && nearest < grid.Rows * profile.MinimumAnchorSpacing) continue;
            double score = favor[cell] + noise[cell] + profile.AnchorSpreadWeight * nearest / grid.Rows;
            if (score > highest || (score == highest && cell < best)) { best = cell; highest = score; }
        }
        return best;
    }

    // Multiple asymmetric partial nuclei and a preferred axis establish continental-scale structure before coast growth.
    private int[]? SelectNuclei(HexGridData grid, int anchor, int budget, double[] favor, double[] noise, double heading, DeterministicStageRandom random)
    {
        var cores = new List<int> { anchor }; int count = Integer(random, profile.MinimumNuclei, profile.MaximumNuclei);
        double radius = Math.Sqrt(budget / 3d);
        while (cores.Count < count)
        {
            int best = -1; double highest = double.NegativeInfinity;
            for (int sample = 0; sample < profile.NucleusSamples; sample++)
            {
                int cell = Integer(random, 0, grid.CellCount - 1); int distance = grid.GetDistance(anchor, cell);
                if (distance > radius * profile.NucleusReach) continue;
                int nearest = cores.Min(core => grid.GetDistance(core, cell));
                if (nearest < grid.Rows * profile.MinimumNucleusSpacing) continue;
                var delta = Displacement(grid, anchor, cell);
                double alignment = Math.Abs(delta.X * Math.Cos(heading) + delta.Y * Math.Sin(heading)) / Math.Max(1, Math.Sqrt(delta.X * delta.X + delta.Y * delta.Y));
                double score = favor[cell] + noise[cell] + profile.NucleusSpreadWeight * nearest / radius -
                    profile.NucleusDistancePenalty * distance / radius + profile.NucleusDirectionWeight * alignment;
                if (score > highest || (score == highest && cell < best)) { best = cell; highest = score; }
            }
            if (best < 0) return null;
            cores.Add(best);
        }
        return cores.ToArray();
    }

    // Competing frontiers have unequal quotas and direction-dependent travel costs. They may touch, overlap
    // initial assemblies or traverse existing land; no Voronoi fence, ocean ring or final connection cutting exists.
    private bool[]? GrowContinents(HexGridData grid, List<Group> groups)
    {
        var owner = Enumerable.Repeat(-1, grid.CellCount).ToArray(); var counts = new int[groups.Count];
        var distances = groups.Select(_ => Enumerable.Repeat(double.PositiveInfinity, grid.CellCount).ToArray()).ToArray();
        var queue = new PriorityQueue<(int Group, int Cell), (double Cost, int Group, int Cell)>();
        for (int group = 0; group < groups.Count; group++)
            for (int cell = 0; cell < grid.CellCount; cell++) if (groups[group].Initial[cell])
            {
                if (owner[cell] < 0) { owner[cell] = group; counts[group]++; }
                distances[group][cell] = 0; queue.Enqueue((group, cell), (0, group, cell));
            }
        while (queue.TryDequeue(out var item, out var priority))
        {
            int group = item.Group, cell = item.Cell; var current = groups[group];
            if (counts[group] >= current.Budget || priority.Cost != distances[group][cell]) continue;
            if (owner[cell] < 0) { owner[cell] = group; counts[group]++; }
            for (int direction = 0; direction < 6; direction++)
                if (grid.TryGetNeighbor(cell, (HexDirection)direction, out int next))
                {
                    var delta = Displacement(grid, cell, next);
                    double dot = (delta.X * Math.Cos(current.Heading) + delta.Y * Math.Sin(current.Heading)) / Math.Sqrt(3);
                    double directional = 1 + profile.DirectionalGrowthWeight * (1 - Math.Abs(dot)) + profile.DirectionalDriftWeight * (1 - dot);
                    double cost = priority.Cost + current.Cost[next] * directional;
                    if (cost >= distances[group][next]) continue;
                    distances[group][next] = cost; queue.Enqueue((group, next), (cost, group, next));
                }
        }
        return groups.Where((group, index) => counts[index] != group.Budget).Any() ? null : owner.Select(value => value >= 0).ToArray();
    }

    // Space-aware births reuse FIX01 principles. Actual component accounting is refreshed after each patch,
    // so absorbed islands reduce the independent share instead of requiring fabricated replacement islands.
    private bool AddIslands(HexGridData grid, bool[] land, int total, int planned, double[] cost, double[] favor, double[] noise, ulong salt, DeterministicStageRandom random)
    {
        int added = land.Count(value => value);
        var stamps = new int[grid.CellCount]; var queue = new int[grid.CellCount]; var depth = new int[grid.CellCount]; int stamp = 0;
        for (int operation = 0; operation < planned && added < total; operation++)
        {
            int[] labels = LandmassConnectivity.Label(grid, land);
            var areas = labels.Where(value => value > 0).GroupBy(value => value).ToDictionary(group => group.Key, group => group.Count());
            int threshold = (int)Math.Ceiling(total * profile.MinimumContinentShare);
            int independent = areas.Where(pair => pair.Value < threshold).Sum(pair => pair.Value);
            if (independent + total - added > total * profile.MaximumIslandShare) return false;
            bool[] main = labels.Select(value => value > 0 && areas[value] >= threshold).ToArray();
            int[] distance = LandmassGrowth.Distances(grid, main);
            int remaining = total - added, slots = planned - operation;
            int budget = slots == 1 ? remaining : Math.Clamp((int)(remaining / (double)slots * Between(random, profile.MinimumIslandScale, profile.MaximumIslandScale)), 1, remaining - slots + 1);
            double radius = Math.Sqrt(budget / 3d);
            var shortlist = new PriorityQueue<int, (double Score, int Tie)>();
            for (int cell = 0; cell < grid.CellCount; cell++) if (!land[cell])
            {
                double clearance = distance[cell] / (distance[cell] + profile.IslandRadiusMultiplier * radius);
                double score = favor[cell] + profile.IslandNoiseWeight * noise[cell] + profile.IslandClearanceWeight * clearance +
                    profile.IslandJitterWeight * PeriodicTectonicNoise.Hash(cell, 0, salt);
                shortlist.Enqueue(cell, (score, -cell)); if (shortlist.Count > profile.IslandShortlist) shortlist.Dequeue();
            }
            int best = -1; double highest = double.NegativeInfinity;
            foreach (var item in shortlist.UnorderedItems.OrderBy(item => item.Element))
            {
                int room = Room(item.Element, Math.Max(1, (int)Math.Ceiling(radius * profile.IslandRadiusMultiplier)), (int)Math.Ceiling(budget * profile.IslandCapacityMultiplier));
                double score = item.Priority.Score + profile.IslandSpaceWeight * Math.Min(1, room / (budget * profile.IslandCapacityMultiplier));
                if (score > highest) { best = item.Element; highest = score; }
            }
            if (best < 0) return false;
            var patch = new bool[grid.CellCount]; patch[best] = true;
            if (LandmassGrowth.GrowIsland(grid, patch, land, cost, budget) != budget) return false;
            for (int cell = 0; cell < land.Length; cell++) if (patch[cell] && !land[cell]) { land[cell] = true; added++; }
        }
        return added == total;

        int Room(int seed, int radius, int capacity)
        {
            stamp++; int head = 0, tail = 1; queue[0] = seed; stamps[seed] = stamp; depth[seed] = 0;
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

    // Plate adjacency guides a small connected preference set; whole plate territories are never marked land.
    private bool[] SelectRegions(HexGridData grid, TectonicData tectonics, byte first, DeterministicStageRandom random)
    {
        var selected = new bool[tectonics.PlateCount]; selected[first] = true; int desired = Integer(random, profile.MinimumRegions, profile.MaximumRegions);
        for (int step = 1; step < desired; step++)
        {
            var adjacent = new bool[tectonics.PlateCount];
            for (int cell = 0; cell < grid.CellCount; cell++) if (selected[tectonics.GetPlateId(cell)])
                for (int direction = 0; direction < 6; direction++)
                    if (grid.TryGetNeighbor(cell, (HexDirection)direction, out int next)) adjacent[tectonics.GetPlateId(next)] = true;
            int[] candidates = Enumerable.Range(0, selected.Length).Where(plate => adjacent[plate] && !selected[plate]).ToArray();
            if (candidates.Length == 0) break;
            selected[candidates[Integer(random, 0, candidates.Length - 1)]] = true;
        }
        return selected;
    }

    // Every accepted dynamics channel contributes directly, with observed zero-safe normalization.
    private (double[] Favor, double[] Noise, double[] Cost) BuildFields(HexGridData grid, TectonicData tectonics, bool[] regions, double heading, ulong salt)
    {
        double compression = 0, extension = 0, shear = 0, potential = 0, flow = 0, vertical = 0;
        for (int cell = 0; cell < grid.CellCount; cell++)
        {
            var influence = tectonics.GetInfluence(cell); var mantle = tectonics.GetMantle(cell);
            compression = Math.Max(compression, influence.Compression); extension = Math.Max(extension, influence.Extension); shear = Math.Max(shear, influence.Shear);
            potential = Math.Max(potential, Math.Abs(mantle.Potential)); flow = Math.Max(flow, mantle.Magnitude); vertical = Math.Max(vertical, Math.Abs(mantle.SignedVertical));
        }
        double Normalize(double value, double maximum) => maximum == 0 ? 0 : value / maximum;
        var favor = new double[grid.CellCount]; var noise = new double[grid.CellCount]; var costs = new double[grid.CellCount];
        for (int cell = 0; cell < grid.CellCount; cell++)
        {
            byte plate = tectonics.GetPlateId(cell); var influence = tectonics.GetInfluence(cell); var mantle = tectonics.GetMantle(cell); var motion = tectonics.GetMotion(plate).Velocity;
            favor[cell] = profile.RegionWeight * (regions[plate] ? 1 : -1) +
                profile.MotionWeight * (motion.X * Math.Cos(heading) + motion.Y * Math.Sin(heading)) / 8 +
                profile.CompressionWeight * Normalize(influence.Compression, compression) - profile.ExtensionWeight * Normalize(influence.Extension, extension) +
                profile.ShearWeight * Normalize(influence.Shear, shear) + profile.BoundaryWeight / (1 + influence.DistanceToBoundary) +
                profile.PotentialWeight * Normalize(mantle.Potential, potential) + profile.FlowWeight * Normalize(mantle.FlowX * Math.Cos(heading) + mantle.FlowY * Math.Sin(heading), flow) +
                profile.VerticalWeight * Normalize(mantle.SignedVertical, vertical);
            noise[cell] = LandmassNoise.SampleContinents(grid, cell, salt, profile);
            costs[cell] = Math.Clamp(Math.Exp(-profile.FavorCostWeight * favor[cell] - profile.NoiseCostWeight * noise[cell]), profile.MinimumGrowthCost, profile.MaximumGrowthCost);
        }
        return (favor, noise, costs);
    }

    // Centers and horizontal period come from Grid. Only the nearest presentation image determines direction.
    private static (double X, double Y) Displacement(HexGridData grid, int from, int to)
    {
        var a = FlatHexGeometry.Center(grid.GetOffset(from)); var b = FlatHexGeometry.Center(grid.GetOffset(to));
        double period = FlatHexGeometry.PeriodWidth(grid.Columns), x = b.X - a.X;
        x -= Math.Round(x / period) * period;
        return (x, b.Y - a.Y);
    }

    private static double Between(DeterministicStageRandom random, double minimum, double maximum) => minimum +
        (maximum - minimum) * (random.NextUInt64() >> 11) * (1d / 9007199254740992d);
    private static int Integer(DeterministicStageRandom random, int minimum, int maximum) => minimum + (int)(random.NextUInt64() % (uint)(maximum - minimum + 1));
}

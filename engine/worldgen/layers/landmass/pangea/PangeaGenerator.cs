// Assembles partial tectonic nuclei into one broad connected continent and separate secondary islands.
// Produces a checked immutable candidate; only WG-CORE can publish it or change generation progress.
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

namespace Evolve.Engine.WorldGeneration.Layers.Landmass;

public sealed class PangeaGenerator
{
    private readonly PangeaProfile profile;

    public PangeaGenerator(PangeaProfile? profile = null)
    {
        this.profile = profile ?? new();
        this.profile.Validate();
    }

    // Attempts are bounded and each receives one substream seed from CORE's Landmasses stream.
    // Failed attempts remain private scratch masks and can never become partial publications.
    public LayerData<int> Generate(HexGridData grid, TectonicData tectonics, DeterministicStageRandom random)
    {
        ArgumentNullException.ThrowIfNull(grid);
        ArgumentNullException.ThrowIfNull(tectonics);
        ArgumentNullException.ThrowIfNull(random);
        if (tectonics.CellCount != grid.CellCount || !tectonics.HasMotion || !tectonics.HasBoundaries ||
            !tectonics.HasInfluence || !tectonics.HasMantle)
            throw new ArgumentException("Pangea requires complete matching tectonic dynamics.");
        for (int attempt = 0; attempt < profile.MaximumAttempts; attempt++)
        {
            var stream = new DeterministicStageRandom(random.NextUInt64());
            var mask = Assemble(grid, tectonics, stream);
            if (mask is null) continue;
            var candidate = LandmassData.CreateCandidate(grid, LandmassConnectivity.Label(grid, mask));
            var data = LandmassData.FromLayerData(candidate, grid);
            var areas = new int[data.LandmassCount + 1];
            for (int cell = 0; cell < grid.CellCount; cell++)
                if (data.IsLand(cell)) areas[data.GetLandmassId(cell)]++;
            double mainShare = (double)areas.Max() / data.LandCellCount;
            if (data.LandCoveragePercentage >= 100 * profile.MinimumLandFraction &&
                data.LandCoveragePercentage <= 100 * profile.MaximumLandFraction &&
                mainShare >= profile.MinimumMainlandShare && mainShare <= profile.MaximumMainlandShare &&
                areas.Count(area => area > data.LandCellCount / 2) == 1)
                return candidate;
        }
        throw new InvalidOperationException($"Pangea assembly failed its distribution constraints after {profile.MaximumAttempts} bounded attempts.");
    }

    private bool[]? Assemble(HexGridData grid, TectonicData tectonics, DeterministicStageRandom random)
    {
        int total = (int)Math.Round(grid.CellCount * Between(random, profile.MinimumLandFraction, profile.MaximumLandFraction));
        int mainland = (int)Math.Round(total * Between(random, profile.MinimumMainlandShare, profile.MaximumMainlandShare));
        int nuclei = profile.MinimumNuclei + (int)(random.NextUInt64() % (uint)(profile.MaximumNuclei - profile.MinimumNuclei + 1));
        ulong noiseSeed = random.NextUInt64();
        double heading = Between(random, 0, 2 * Math.PI);
        bool[] regions = SelectRegions(grid, tectonics, random);
        var favor = new double[grid.CellCount];
        var noise = new double[grid.CellCount];
        BuildFields(grid, tectonics, regions, noiseSeed, heading, favor, noise);
        int[] cores = SelectNuclei(grid, tectonics, regions, favor, noise, nuclei, random);
        if (cores.Distinct().Count() != nuclei) return null;
        var mask = new bool[grid.CellCount];
        var cost = new double[grid.CellCount];
        for (int cell = 0; cell < cost.Length; cell++)
            cost[cell] = Math.Clamp(Math.Exp(-profile.FavorCostWeight * favor[cell] - profile.NoiseCostWeight * noise[cell]),
                profile.MinimumGrowthCost, profile.MaximumGrowthCost);

        // A weighted spanning tree joins partial nuclei. Graph dilation makes every join broad before
        // coastal growth, rather than repairing thin straight corridors after publication.
        var linked = new bool[nuclei]; linked[0] = true;
        mask[cores[0]] = true;
        for (int count = 1; count < nuclei; count++)
        {
            int target = -1, source = -1, nearest = int.MaxValue;
            for (int a = 0; a < nuclei; a++)
                if (linked[a])
                    for (int b = 0; b < nuclei; b++)
                        if (!linked[b] && grid.GetDistance(cores[a], cores[b]) < nearest)
                        { nearest = grid.GetDistance(cores[a], cores[b]); source = a; target = b; }
            Join(grid, cores[source], cores[target], cost, mask);
            linked[target] = true;
        }
        Dilate(grid, mask, Math.Max(2, (int)Math.Ceiling(grid.Rows * profile.JoinRadiusFraction)));
        foreach (int core in cores)
        {
            var patch = new bool[grid.CellCount]; patch[core] = true;
            int radius = Math.Max(2, (int)(grid.Rows * profile.CoreRadiusFraction * Between(random, profile.MinimumCoreScale, profile.MaximumCoreScale)));
            Dilate(grid, patch, radius);
            for (int cell = 0; cell < mask.Length; cell++) mask[cell] |= patch[cell];
        }
        int initial = mask.Count(value => value);
        if (initial >= mainland || initial > grid.CellCount * profile.AssemblyBudgetFraction) return null;
        Grow(grid, mask, cost, mainland, null);

        // Leave a complete ocean ring between the mainland and every secondary island. Eligibility
        // uses actual neighbors, so the exclusion remains correct across the cylindrical seam.
        var eligible = new bool[grid.CellCount];
        for (int cell = 0; cell < eligible.Length; cell++)
        {
            if (mask[cell]) continue;
            eligible[cell] = true;
            for (int d = 0; d < 6; d++)
                if (grid.TryGetNeighbor(cell, (HexDirection)d, out int other) && mask[other])
                { eligible[cell] = false; break; }
        }
        var islands = new bool[grid.CellCount];
        int remaining = total - mainland;
        // Ranking favors uplift/deformation and coherent periodic chains, with deterministic jitter.
        int[] ranked = Enumerable.Range(0, grid.CellCount).Where(cell => eligible[cell])
            .OrderByDescending(cell => favor[cell] + profile.IslandNoiseWeight * noise[cell] +
                profile.IslandJitterWeight * PeriodicTectonicNoise.Hash(cell, 0, noiseSeed)).ThenBy(cell => cell).ToArray();
        foreach (int seed in ranked)
        {
            if (remaining == 0) break;
            if (islands[seed]) continue;
            int budget = Math.Min(remaining, Math.Max(3, (int)(grid.CellCount * Between(random, profile.MinimumIslandFraction, profile.MaximumIslandFraction))));
            var patch = new bool[grid.CellCount]; patch[seed] = true;
            int grown = Grow(grid, patch, cost, budget, eligible);
            for (int cell = 0; cell < patch.Length; cell++)
                if (patch[cell] && !islands[cell]) { islands[cell] = true; eligible[cell] = false; remaining--; }
            if (grown == 0) break;
        }
        if (remaining != 0) return null;
        for (int cell = 0; cell < mask.Length; cell++) mask[cell] |= islands[cell];
        return mask;
    }

    // Plate adjacency is read from real region ownership. A connected subset guides nucleus placement,
    // but no whole plate is classified as land. All final membership comes from the cell growth mask.
    private bool[] SelectRegions(HexGridData grid, TectonicData tectonics, DeterministicStageRandom random)
    {
        int count = tectonics.PlateCount;
        var adjacent = new bool[count, count];
        for (int cell = 0; cell < grid.CellCount; cell++)
            for (int d = 0; d < 6; d++)
                if (grid.TryGetNeighbor(cell, (HexDirection)d, out int next))
                    adjacent[tectonics.GetPlateId(cell), tectonics.GetPlateId(next)] = true;
        var selected = new bool[count];
        selected[(int)(random.NextUInt64() % (uint)count)] = true;
        int desired = profile.MinimumRegions + (int)(random.NextUInt64() % (uint)(profile.MaximumRegions - profile.MinimumRegions + 1));
        for (int step = 1; step < desired; step++)
        {
            int best = -1; ulong highest = 0;
            for (int plate = 0; plate < count; plate++)
            {
                if (selected[plate]) continue;
                bool neighbor = false;
                for (int prior = 0; prior < count; prior++) neighbor |= selected[prior] && adjacent[prior, plate];
                if (!neighbor) continue;
                ulong score = random.NextUInt64();
                if (best < 0 || score > highest) { best = plate; highest = score; }
            }
            if (best < 0) break;
            selected[best] = true;
        }
        return selected;
    }

    // Observed channel maxima normalize geographic preferences without changing published numerical fields.
    private void BuildFields(HexGridData grid, TectonicData tectonics, bool[] regions, ulong seed,
        double heading, double[] favor, double[] noise)
    {
        double compression = 0, extension = 0, shear = 0, potential = 0, flow = 0, vertical = 0;
        for (int cell = 0; cell < grid.CellCount; cell++)
        {
            var influence = tectonics.GetInfluence(cell); var mantle = tectonics.GetMantle(cell);
            compression = Math.Max(compression, influence.Compression); extension = Math.Max(extension, influence.Extension);
            shear = Math.Max(shear, influence.Shear); potential = Math.Max(potential, Math.Abs(mantle.Potential));
            flow = Math.Max(flow, mantle.Magnitude); vertical = Math.Max(vertical, Math.Abs(mantle.SignedVertical));
        }
        double Normalize(double value, double maximum) => maximum == 0 ? 0 : value / maximum;
        for (int cell = 0; cell < grid.CellCount; cell++)
        {
            byte plate = tectonics.GetPlateId(cell);
            var influence = tectonics.GetInfluence(cell); var mantle = tectonics.GetMantle(cell);
            var motion = tectonics.GetMotion(plate).Velocity;
            favor[cell] = profile.RegionWeight * (regions[plate] ? 1 : -1) +
                profile.MotionWeight * (motion.X * Math.Cos(heading) + motion.Y * Math.Sin(heading)) / 8 +
                profile.CompressionWeight * Normalize(influence.Compression, compression) -
                profile.ExtensionWeight * Normalize(influence.Extension, extension) +
                profile.ShearWeight * Normalize(influence.Shear, shear) +
                profile.BoundaryWeight / (1 + influence.DistanceToBoundary) +
                profile.PotentialWeight * Normalize(mantle.Potential, potential) +
                profile.FlowWeight * Normalize(mantle.FlowX * Math.Cos(heading) + mantle.FlowY * Math.Sin(heading), flow) +
                profile.VerticalWeight * Normalize(mantle.SignedVertical, vertical);
            noise[cell] = LandmassNoise.Sample(grid, cell, seed, profile);
        }
    }

    // Separation favors several partial nuclei in the chosen region, without a fixed map center or axis.
    private int[] SelectNuclei(HexGridData grid, TectonicData tectonics, bool[] regions,
        double[] favor, double[] noise, int count, DeterministicStageRandom random)
    {
        var cores = new int[count];
        for (int index = 0; index < count; index++)
        {
            int best = -1; double highest = double.NegativeInfinity;
            for (int sample = 0; sample < profile.NucleusSamples; sample++)
            {
                int cell = (int)(random.NextUInt64() % (uint)grid.CellCount);
                if (!regions[tectonics.GetPlateId(cell)]) continue;
                int nearest = grid.Rows;
                for (int prior = 0; prior < index; prior++) nearest = Math.Min(nearest, grid.GetDistance(cell, cores[prior]));
                if (nearest < Math.Max(3, (int)(grid.Rows * profile.MinimumNucleusSpacing))) continue;
                double extent = index == 0 ? 0 : grid.GetDistance(cell, cores[0]) / (double)grid.Rows;
                if (extent > profile.MaximumNucleusExtent) continue;
                double score = favor[cell] + noise[cell] + profile.SeparationWeight * Math.Min(profile.SeparationCap, nearest / (double)grid.Rows) - profile.ExtentPenalty * extent;
                if (score > highest) { best = cell; highest = score; }
            }
            if (best < 0) best = tectonics.GetPlate((byte)Array.FindIndex(regions, value => value)).SeedCellId;
            cores[index] = best;
        }
        return cores;
    }

    // Stable priority tuples explicitly break equal floating-point costs by CellId, independent of heap order.
    private static void Join(HexGridData grid, int start, int target, double[] cost, bool[] mask)
    {
        var distances = Enumerable.Repeat(double.PositiveInfinity, grid.CellCount).ToArray();
        var previous = new int[grid.CellCount];
        var frontier = new PriorityQueue<int, (double Cost, int Cell)>();
        distances[start] = 0; frontier.Enqueue(start, (0, start));
        while (frontier.TryDequeue(out int cell, out var priority))
        {
            if (priority.Cost != distances[cell]) continue;
            if (cell == target) break;
            for (int d = 0; d < 6; d++)
                if (grid.TryGetNeighbor(cell, (HexDirection)d, out int next))
                {
                    double value = distances[cell] + (cost[cell] + cost[next]) / 2;
                    if (value >= distances[next]) continue;
                    distances[next] = value; previous[next] = cell; frontier.Enqueue(next, (value, next));
                }
        }
        for (int cell = target; ; cell = previous[cell])
        { mask[cell] = true; if (cell == start) break; }
    }

    private static void Dilate(HexGridData grid, bool[] mask, int radius)
    {
        var queue = new Queue<(int Cell, int Distance)>();
        for (int cell = 0; cell < mask.Length; cell++) if (mask[cell]) queue.Enqueue((cell, 0));
        while (queue.TryDequeue(out var item))
        {
            if (item.Distance >= radius) continue;
            for (int d = 0; d < 6; d++)
                if (grid.TryGetNeighbor(item.Cell, (HexDirection)d, out int next) && !mask[next])
                { mask[next] = true; queue.Enqueue((next, item.Distance + 1)); }
        }
    }

    // Multi-source first-arrival growth preserves connectivity without an ellipse or a radial mask.
    // An eligibility mask keeps secondary growth off the mainland's ocean separation ring.
    private static int Grow(HexGridData grid, bool[] mask, double[] cost, int target, bool[]? eligible)
    {
        var distances = Enumerable.Repeat(double.PositiveInfinity, grid.CellCount).ToArray();
        var frontier = new PriorityQueue<int, (double Cost, int Cell)>();
        int count = 0;
        for (int cell = 0; cell < mask.Length; cell++)
            if (mask[cell]) { count++; distances[cell] = 0; frontier.Enqueue(cell, (0, cell)); }
        while (count < target && frontier.TryDequeue(out int cell, out var priority))
        {
            if (priority.Cost != distances[cell]) continue;
            if (!mask[cell]) { mask[cell] = true; count++; }
            for (int d = 0; d < 6; d++)
                if (grid.TryGetNeighbor(cell, (HexDirection)d, out int next) && !mask[next] && (eligible is null || eligible[next]))
                {
                    double value = distances[cell] + cost[next];
                    if (value >= distances[next]) continue;
                    distances[next] = value; frontier.Enqueue(next, (value, next));
                }
        }
        return count;
    }

    private static double Between(DeterministicStageRandom random, double minimum, double maximum) =>
        minimum + (maximum - minimum) * (random.NextUInt64() >> 11) * (1d / 9007199254740992d);
}

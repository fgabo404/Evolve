// Grows island families exclusively from stored convergent tectonic boundary segments.
// Rejects out-of-profile components and incoherent groups privately; CORE alone publishes immutable results.
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

namespace Evolve.Engine.WorldGeneration.Layers.Landmass;

public sealed class ArchipelagosGenerator
{
    private readonly ArchipelagosProfile profile;
    public ArchipelagosGenerator(ArchipelagosProfile? profile = null)
    { this.profile = profile ?? new(); this.profile.Validate(); }

    // No substitute source or relaxed quota is used when real convergence cannot support the profile.
    public LayerData<int> Generate(HexGridData grid, TectonicData tectonics, DeterministicStageRandom random)
    {
        ArgumentNullException.ThrowIfNull(grid); ArgumentNullException.ThrowIfNull(tectonics); ArgumentNullException.ThrowIfNull(random);
        if (tectonics.CellCount != grid.CellCount || !tectonics.HasMotion || !tectonics.HasBoundaries || !tectonics.HasInfluence || !tectonics.HasMantle)
            throw new ArgumentException("Archipelagos requires matching complete tectonic dynamics.");
        var sources = ArchipelagoConvergence.Extract(grid, tectonics, profile);
        if (sources.Length < profile.MinimumGroups)
            throw new InvalidOperationException($"Archipelagos has {sources.Length} eligible real convergence segments; at least {profile.MinimumGroups} are required.");
        string failure = "No complete island family.";
        for (int attempt = 0; attempt < profile.MaximumAttempts; attempt++)
        {
            var candidate = Assemble(grid, tectonics, sources, new(random.NextUInt64()));
            int[] labels = LandmassConnectivity.Label(grid, candidate.Land);
            var assessment = Assess(grid, tectonics, candidate, labels); failure = assessment.Diagnostic;
            if (assessment.Accepted) return LandmassData.CreateCandidate(grid, labels);
        }
        throw new InvalidOperationException($"Archipelagos failed after {profile.MaximumAttempts} bounded attempts. {failure}");
    }

    // Provenance is private construction scratch, not a second publication or a new Landmass binary format.
    private sealed record Nucleus(int Cell, int SourceEdge, int Group);
    private sealed record IslandAttempt(bool[] Land, List<Nucleus> Nuclei, ConvergentSegment[] Segments, int[][] Distances, bool Complete, string Diagnostic, List<BirthTrial> Trials);
    private sealed record BirthTrial(int Slot, int Trial, int Group, int Cell, int SourceEdge, int Budget, bool Accepted, string Diagnostic, ulong ShapeSeed = 0, bool Expansion = false, bool DeferredBirth = false);
    private sealed record Assessment(bool Accepted, string Diagnostic, int LandCells, int Islands, int Groups, double LargestShare, int MaximumSourceDistance, int MaximumSeedOffset);

    // Allocate one attempt's private mask and sourced budgets, retaining whole-candidate recovery evidence.
    private IslandAttempt Assemble(HexGridData grid, TectonicData tectonics, ConvergentSegment[] sources, DeterministicStageRandom random)
    {
        int total = (int)Math.Round(grid.CellCount * Between(random, profile.MinimumLandFraction, profile.MaximumLandFraction));
        // Use the available family budget rather than randomly omitting scarce genuine corridors.
        // Final represented families still follow actual islands and may merge only through real land.
        int count = Math.Min(profile.MaximumGroups, sources.Length);
        var selected = SelectSegments(grid, sources, count, random);
        var fields = selected.Select(segment => ArchipelagoConvergence.Field(grid, tectonics, [segment])).ToArray();
        var distances = fields.Select(field => field.Distance).ToArray();
        var land = new bool[grid.CellCount]; var nuclei = new List<Nucleus>(); var trials = new List<BirthTrial>();
        var globalField = ArchipelagoConvergence.Field(grid, tectonics, selected);
        int maximumDistance = Math.Max(1, (int)Math.Ceiling(grid.Rows * profile.MaximumLandSourceDistance));
        if (globalField.Distance.Count(distance => distance <= maximumDistance) < total)
            return Result(false, "Selected convergent corridors have insufficient area for the requested coverage.");
        double[] costs = BuildCosts(grid, tectonics);
        int births = Integer(random, profile.MinimumBirths, profile.MaximumBirths);
        var slots = new List<int>();
        for (int group = 0; group < count; group++)
            for (int birth = 0; birth < profile.MinimumBirthsPerGroup; birth++) slots.Add(group);
        while (slots.Count < births)
        {
            double draw = Unit(random) * selected.Sum(segment => segment.Edges.Length); int group = 0;
            while (group + 1 < count && draw >= selected[group].Edges.Length) draw -= selected[group++].Edges.Length;
            slots.Add(group);
        }
        for (int i = slots.Count - 1; i > 0; i--) { int other = Integer(random, 0, i); (slots[i], slots[other]) = (slots[other], slots[i]); }
        double[] weights = slots.Select(_ => Between(random, profile.MinimumBudgetWeight, profile.MaximumBudgetWeight)).ToArray();
        int[] budgets = new int[slots.Count]; int assigned = 0;
        for (int i = 0; i < budgets.Length; i++) { budgets[i] = i + 1 == budgets.Length ? total - assigned : (int)(total * weights[i] / weights.Sum()); assigned += budgets[i]; }
        int[] order = Enumerable.Range(0, slots.Count).OrderByDescending(index => budgets[index]).ThenBy(index => index).ToArray();
        slots = order.Select(index => slots[index]).ToList(); budgets = order.Select(index => budgets[index]).ToArray();
        // Exact incremental multi-source BFS: adding land can only decrease clearance. This avoids a
        // complete world traversal for every birth without changing any shortest-distance preference.
        var clearance = Enumerable.Repeat(int.MaxValue, grid.CellCount).ToArray(); var wave = new Queue<int>();
        var acceptedBudgets = new List<int>(); var components = new IslandComponents(grid);
        for (int index = 0; index < slots.Count; index++)
        {
            bool accepted = false; int budget = budgets[index];
            for (int trial = 0; trial < profile.MaximumBirthTrials; trial++)
            {
                int group = trial < profile.MaximumBirthTrials / 2 ? slots[index] : Integer(random, 0, selected.Length - 1);
                var birth = SelectBirth(grid, tectonics, selected[group], group, land, clearance, budget, nuclei, acceptedBudgets.ToArray(), random);
                if (birth is null) { trials.Add(new(index, trial, group, -1, -1, budget, false, "No bounded unoccupied convergent birth.")); continue; }
                var patch = new bool[grid.CellCount]; patch[birth.Cell] = true;
                ulong shapeSeed = random.NextUInt64();
                int grown = GrowPatch(grid, tectonics, patch, land, costs, fields[group].Source, distances[group], clearance, budget, shapeSeed);
                string reason = "Accepted whole connected island candidate.";
                bool fits = grown == budget;
                if (!fits) reason = "Connected ocean space exhausted.";
                var touched = new HashSet<int>();
                for (int cell = 0; cell < patch.Length; cell++) if (patch[cell])
                {
                    if (distances[group][cell] > maximumDistance) { fits = false; reason = "Candidate exceeds its own real source envelope."; }
                    for (int direction = 0; direction < 6; direction++)
                        if (grid.TryGetNeighbor(cell, (HexDirection)direction, out int next) && land[next]) touched.Add(components.Find(next));
                }
                int mergedArea = grown + touched.Sum(root => components.Area(root));
                int futureCount = components.Count + 1 - touched.Count;
                if (mergedArea > total * profile.MaximumBirthIslandShare) { fits = false; reason = "Whole birth merger exceeds the reserved initial island budget."; }
                if (futureCount + slots.Count - index - 1 < profile.MinimumIslands) { fits = false; reason = "Natural merger leaves insufficient remaining births for the final island minimum."; }
                trials.Add(new(index, trial, group, birth.Cell, birth.SourceEdge, budget, fits, reason, shapeSeed));
                if (!fits) continue;
                for (int cell = 0; cell < land.Length; cell++) if (patch[cell])
                { land[cell] = true; components.Add(cell); clearance[cell] = 0; wave.Enqueue(cell); }
                while (wave.TryDequeue(out int cell))
                    for (int direction = 0; direction < 6; direction++)
                        if (grid.TryGetNeighbor(cell, (HexDirection)direction, out int next) && clearance[next] > clearance[cell] + 1)
                        { clearance[next] = clearance[cell] + 1; wave.Enqueue(next); }
                nuclei.Add(birth); acceptedBudgets.Add(budget); accepted = true; break;
            }
            // An unplaceable patch contributes no land. Defer its budget; later smaller births must
            // still use these selected genuine sources, never unrelated replacement islands.
            if (!accepted) trials.Add(new(index, profile.MaximumBirthTrials, slots[index], -1, -1, budget, false, "Unplaceable birth quota deferred to sourced component expansion."));
        }
        int currentLand = land.Count(value => value);
        var foreignClearances = new Dictionary<int, int[]>();
        for (int trial = 0; currentLand < total && trial < profile.MaximumExpansionTrials; trial++)
        {
            var options = nuclei.GroupBy(nucleus => components.Find(nucleus.Cell)).Select(group =>
                (Root: group.Key, Origins: group.ToArray(), Area: components.Area(group.Key))).Where(item => item.Area + 1 <= total * profile.MaximumIslandShare)
                .OrderBy(item => item.Area).ThenBy(item => item.Root).ToArray();
            bool deferredBirth = nuclei.Count < profile.MaximumBirths && components.Count <= profile.MinimumIslands + profile.DeferredBirthReserve && (trial & 1) == 0;
            if (options.Length == 0 && !deferredBirth) continue;
            int budget = Math.Min(total - currentLand, Math.Max(1, (int)(grid.CellCount * profile.ExpansionBudgetFraction)));
            Nucleus nucleus; int root = -1, area = 0;
            if (deferredBirth)
            {
                int family = slots[Integer(random, 0, slots.Count - 1)];
                var proposed = SelectBirth(grid, tectonics, selected[family], family, land, clearance, budget, nuclei, acceptedBudgets.ToArray(), random);
                if (proposed is null) { trials.Add(new(slots.Count, trial, family, -1, -1, budget, false, "Deferred sourced birth has no unoccupied bounded origin.", 0, true, true)); continue; }
                nucleus = proposed;
            }
            else
            {
                var option = options[trial % options.Length]; root = option.Root; area = option.Area;
                nucleus = option.Origins[Integer(random, 0, option.Origins.Length - 1)];
                budget = Math.Min(budget, (int)Math.Floor(total * profile.MaximumIslandShare) - area);
            }
            int group = nucleus.Group; var patch = new bool[grid.CellCount];
            if (deferredBirth) patch[nucleus.Cell] = true;
            else for (int cell = 0; cell < patch.Length; cell++) if (land[cell] && components.Find(cell) == root) patch[cell] = true;
            // Expansion must measure distance to OTHER islands. Including its own coastline makes
            // every adjacent water cell distance one and destroys the intended finite crowding preference.
            // Cache exact shared BFS fields only while the accepted land mask is unchanged.
            int[] growthClearance = clearance;
            if (!deferredBirth)
            {
                if (!foreignClearances.TryGetValue(root, out growthClearance!))
                {
                    var foreign = new bool[grid.CellCount];
                    for (int cell = 0; cell < foreign.Length; cell++) foreign[cell] = land[cell] && components.Find(cell) != root;
                    growthClearance = LandmassGrowth.Distances(grid, foreign);
                    for (int cell = 0; cell < growthClearance.Length; cell++) if (growthClearance[cell] < 0) growthClearance[cell] = int.MaxValue;
                    foreignClearances[root] = growthClearance;
                }
            }
            ulong shapeSeed = random.NextUInt64();
            int grown = GrowPatch(grid, tectonics, patch, land, costs, fields[group].Source, distances[group], growthClearance, area + budget, shapeSeed);
            bool fits = grown == area + budget;
            string reason = fits ? "Accepted whole sourced expansion candidate." : "Connected expansion space exhausted.";
            var touched = new HashSet<int>(); if (!deferredBirth) touched.Add(root);
            for (int cell = 0; cell < patch.Length; cell++) if (patch[cell] && !land[cell])
            {
                if (distances[group][cell] > maximumDistance) { fits = false; reason = "Expansion exceeds its real source envelope."; }
                for (int direction = 0; direction < 6; direction++)
                    if (grid.TryGetNeighbor(cell, (HexDirection)direction, out int next) && land[next]) touched.Add(components.Find(next));
            }
            if (budget + touched.Sum(component => components.Area(component)) > total * profile.MaximumIslandShare ||
                components.Count + 1 - touched.Count < Math.Min(profile.MinimumIslands, components.Count))
            { fits = false; reason = "Natural expansion merger violates final island count or area."; }
            if (deferredBirth && touched.Count != 0)
            { fits = false; reason = "Whole deferred birth consumes a reserved nucleus without restoring island-count headroom."; }
            trials.Add(new(slots.Count, trial, group, nucleus.Cell, nucleus.SourceEdge, budget, fits, reason, shapeSeed, true, deferredBirth));
            if (!fits) continue;
            foreignClearances.Clear();
            if (deferredBirth) { nuclei.Add(nucleus); acceptedBudgets.Add(budget); }
            for (int cell = 0; cell < land.Length; cell++) if (patch[cell] && !land[cell])
            { land[cell] = true; currentLand++; components.Add(cell); clearance[cell] = 0; wave.Enqueue(cell); }
            while (wave.TryDequeue(out int cell))
                for (int direction = 0; direction < 6; direction++)
                    if (grid.TryGetNeighbor(cell, (HexDirection)direction, out int next) && clearance[next] > clearance[cell] + 1)
                    { clearance[next] = clearance[cell] + 1; wave.Enqueue(next); }
        }
        if (currentLand != total) return Result(false, "Bounded sourced expansion exhausted without reaching the original land budget.");
        return Result(true, "Complete private island candidate.");
        IslandAttempt Result(bool complete, string diagnostic) => new(land, nuclei, selected, distances, complete, diagnostic, trials);
    }

    // Favor sufficiently long/intense true segments, while spreading their actual source cells across the cylinder.
    private ConvergentSegment[] SelectSegments(HexGridData grid, ConvergentSegment[] sources, int count, DeterministicStageRandom random)
    {
        var selected = new List<ConvergentSegment>(); ulong salt = random.NextUInt64();
        double longest = sources.Max(segment => segment.Edges.Length), strongest = sources.Max(segment => segment.MeanConvergence);
        while (selected.Count < count)
        {
            var next = sources.Where(segment => selected.All(old => old.Id != segment.Id)).Select(segment =>
            {
                int anchor = segment.Cells[segment.Cells.Length / 2];
                int separation = selected.Count == 0 ? grid.Rows : selected.Min(old => grid.GetDistance(anchor, old.Cells[old.Cells.Length / 2]));
                double score = profile.SegmentSpreadWeight * separation / grid.Rows + profile.SegmentLengthWeight * segment.Edges.Length / longest +
                    profile.SegmentStrengthWeight * segment.MeanConvergence / strongest + profile.BirthJitterWeight * PeriodicTectonicNoise.Hash(segment.Id, 0, salt);
                return (Segment: segment, Score: score);
            }).OrderByDescending(item => item.Score).ThenBy(item => item.Segment.Id).First().Segment;
            selected.Add(next);
        }
        return selected.ToArray();
    }

    // Every birth retains a genuine source-edge index. A short normal walk models bounded forearc/backarc offset;
    // distance and free ocean space are preferences, not an exclusion ring around existing islands.
    private Nucleus? SelectBirth(HexGridData grid, TectonicData tectonics, ConvergentSegment segment, int group, bool[] land, int[] clearance, int budget, IReadOnlyList<Nucleus> previous, int[] budgets, DeterministicStageRandom random)
    {
        int offsetLimit = (int)Math.Floor(grid.Rows * profile.MaximumNucleusOffset); Nucleus? best = null; double highest = double.NegativeInfinity;
        for (int sample = 0; sample < profile.BirthCandidates; sample++)
        {
            int index = segment.Edges[Integer(random, 0, segment.Edges.Length - 1)]; var edge = tectonics.GetBoundary(index);
            bool second = (random.NextUInt64() & 1) != 0;
            int cell = OffsetCell(grid, edge, second, Integer(random, 0, offsetLimit));
            if (land[cell]) continue;
            double radius = Math.Sqrt(budget / 3d), distance = clearance[cell] == int.MaxValue ? grid.Rows : clearance[cell];
            for (int old = 0; old < previous.Count; old++) distance = Math.Min(distance, grid.GetDistance(cell, previous[old].Cell) - Math.Sqrt(budgets[old] / 3d));
            double room = grid.GetNeighbors(cell).Count(neighbor => !land[neighbor]) / 6d;
            double score = profile.BirthClearanceWeight * distance / (Math.Max(0, distance) + 2 * radius) + profile.BirthSpaceWeight * room + profile.BirthJitterWeight * Unit(random);
            if (score > highest) { highest = score; best = new(cell, index, group); }
        }
        return best;
    }

    // Recover by rejecting whole invalid patches, never by cropping coastlines or cutting a natural union.
    // Adjacent ocean always remains eligible; all space/direction preferences are finite positive costs.
    private int GrowPatch(HexGridData grid, TectonicData tectonics, bool[] patch, bool[] occupied, double[] costs,
        int[] sources, int[] distances, int[] clearance, int target, ulong shapeSeed)
    {
        var arrival = new Dictionary<int, double>(); var cache = new Dictionary<int, double>();
        var frontier = new PriorityQueue<int, (double Cost, int Cell)>();
        int count = 0;
        for (int cell = 0; cell < patch.Length; cell++) if (patch[cell]) { count++; arrival[cell] = 0; frontier.Enqueue(cell, (0, cell)); }
        double radius = Math.Sqrt(target / 3d);
        while (count < target && frontier.TryDequeue(out int cell, out var priority))
        {
            if (priority.Cost != arrival[cell]) continue;
            if (!patch[cell]) { patch[cell] = true; count++; }
            var source = tectonics.GetBoundary(sources[cell]); double tx = -source.Normal.Y, ty = source.Normal.X;
            var motion = tectonics.GetMotion(tectonics.GetPlateId(cell)).Velocity;
            double motionFactor = Math.Exp(-profile.MotionWeight * (motion.X * tx + motion.Y * ty) / profile.MotionNormalizationSpeed);
            for (int direction = 0; direction < 6; direction++)
                if (grid.TryGetNeighbor(cell, (HexDirection)direction, out int next) && !occupied[next] && !patch[next])
                {
                    if (!cache.TryGetValue(next, out double cost))
                    {
                        cost = Math.Clamp(costs[next] * Math.Exp(-profile.NoiseCostWeight * LandmassNoise.SampleArchipelagos(grid, next, shapeSeed, profile)),
                            profile.MinimumGrowthCost, profile.MaximumGrowthCost);
                        cache[next] = cost;
                    }
                    var delta = Delta(grid, cell, next); double dot = Math.Abs(delta.X * tx + delta.Y * ty) / Math.Sqrt(3);
                    double candidate = priority.Cost + cost * motionFactor * (1 + profile.DirectionalGrowthWeight * (1 - dot)) *
                        (1 + profile.SourceDistanceWeight * distances[next] / Math.Max(1, radius)) *
                        (1 + profile.CrowdingCostWeight / (1d + clearance[next]));
                    if (arrival.TryGetValue(next, out double previous) && candidate >= previous) continue;
                    arrival[next] = candidate; frontier.Enqueue(next, (candidate, next));
                }
        }
        return count;
    }

    // Incremental real components validate potential natural mergers before accepting an entire new patch.
    private sealed class IslandComponents(HexGridData grid)
    {
        private readonly int[] parent = Enumerable.Repeat(-1, grid.CellCount).ToArray();
        private readonly int[] size = new int[grid.CellCount];
        internal int Count { get; private set; }
        internal int Find(int cell) { while (parent[cell] != cell) { parent[cell] = parent[parent[cell]]; cell = parent[cell]; } return cell; }
        internal int Area(int root) => size[Find(root)];
        internal void Add(int cell)
        {
            parent[cell] = cell; size[cell] = 1; Count++;
            for (int direction = 0; direction < 6; direction++)
                if (grid.TryGetNeighbor(cell, (HexDirection)direction, out int next) && parent[next] >= 0)
                {
                    int a = Find(cell), b = Find(next); if (a == b) continue;
                    if (size[a] < size[b] || (size[a] == size[b] && a > b)) (a, b) = (b, a);
                    parent[b] = a; size[a] += size[b]; Count--;
                }
        }
    }

    // The bounded normal offset retains its exact convergent origin even across another regional
    // plate edge. Region IDs are not land-placement fences; final source-distance validation still applies.
    private static int OffsetCell(HexGridData grid, TectonicBoundary edge, bool second, int steps)
    {
        int cell = second ? edge.SecondCellId : edge.FirstCellId;
        double nx = edge.Normal.X * (second ? 1 : -1), ny = edge.Normal.Y * (second ? 1 : -1);
        for (int step = 0; step < steps; step++)
        {
            int best = cell; double highest = 0;
            foreach (int neighbor in grid.GetNeighbors(cell))
            {
                var delta = Delta(grid, cell, neighbor); double dot = delta.X * nx + delta.Y * ny;
                if (dot > highest) { highest = dot; best = neighbor; }
            }
            cell = best;
        }
        return cell;
    }

    // Normalize real channels once per attempt. A zero envelope contributes zero, never fabricated signal.
    private double[] BuildCosts(HexGridData grid, TectonicData tectonics)
    {
        double compression = 0, extension = 0, shear = 0, potential = 0, flow = 0, vertical = 0;
        for (int cell = 0; cell < grid.CellCount; cell++)
        {
            var influence = tectonics.GetInfluence(cell); var mantle = tectonics.GetMantle(cell);
            compression = Math.Max(compression, influence.Compression); extension = Math.Max(extension, influence.Extension); shear = Math.Max(shear, influence.Shear);
            potential = Math.Max(potential, Math.Abs(mantle.Potential)); flow = Math.Max(flow, mantle.Magnitude); vertical = Math.Max(vertical, Math.Abs(mantle.SignedVertical));
        }
        double Norm(double value, double maximum) => maximum == 0 ? 0 : value / maximum;
        var result = new double[grid.CellCount];
        for (int cell = 0; cell < result.Length; cell++)
        {
            var influence = tectonics.GetInfluence(cell); var mantle = tectonics.GetMantle(cell);
            double favor = profile.CompressionWeight * Norm(influence.Compression, compression) - profile.ExtensionWeight * Norm(influence.Extension, extension) +
                profile.ShearWeight * Norm(influence.Shear, shear) + profile.PotentialWeight * Norm(mantle.Potential, potential) +
                profile.FlowWeight * Norm(mantle.Magnitude, flow) + profile.VerticalWeight * Norm(mantle.SignedVertical, vertical);
            result[cell] = Math.Clamp(Math.Exp(-profile.FavorCostWeight * favor), profile.MinimumGrowthCost, profile.MaximumGrowthCost);
        }
        return result;
    }

    // Final IDs and areas come from the actual mask. Group identity follows nucleus provenance and natural unions.
    private Assessment Assess(HexGridData grid, TectonicData tectonics, IslandAttempt attempt, int[] labels)
    {
        var areas = labels.Where(label => label > 0).GroupBy(label => label).ToDictionary(group => group.Key, group => group.Count());
        int total = areas.Values.Sum(), count = areas.Count, maxSource = 0, maxOffset = 0;
        var origins = new Dictionary<int, HashSet<int>>();
        foreach (var nucleus in attempt.Nuclei)
        {
            var edge = tectonics.GetBoundary(nucleus.SourceEdge);
            int offset = Math.Min(grid.GetDistance(nucleus.Cell, edge.FirstCellId), grid.GetDistance(nucleus.Cell, edge.SecondCellId)); maxOffset = Math.Max(maxOffset, offset);
            if (!ArchipelagoConvergence.Qualifies(edge, profile) || !attempt.Segments[nucleus.Group].Edges.Contains(nucleus.SourceEdge) || offset > Math.Floor(grid.Rows * profile.MaximumNucleusOffset))
                return Fail("Nucleus lacks an eligible bounded real convergent origin.");
            int label = labels[nucleus.Cell]; if (label <= 0) return Fail("Nucleus is absent from final land.");
            if (!origins.TryGetValue(label, out var set)) origins[label] = set = [];
            set.Add(nucleus.Group);
        }
        if (areas.Keys.Any(label => !origins.ContainsKey(label))) return Fail("Dispersed island without a convergent nucleus.");
        for (int cell = 0; cell < labels.Length; cell++) if (labels[cell] > 0)
        {
            int distance = origins[labels[cell]].Min(group => attempt.Distances[group][cell]); maxSource = Math.Max(maxSource, distance);
        }
        // A natural merger can share more than one real source curve. Assign its dominant nucleus
        // lineage instead of transitively collapsing otherwise separate families through that one island.
        var affiliation = areas.Keys.ToDictionary(label => label, label => attempt.Nuclei.Where(nucleus => labels[nucleus.Cell] == label)
            .GroupBy(nucleus => nucleus.Group).OrderByDescending(group => group.Count()).ThenBy(group => group.Key).First().Key);
        int represented = affiliation.Values.Distinct().Count();
        bool coherent = CoherentGroups(grid, labels, affiliation, (int)Math.Ceiling(grid.Rows * profile.MaximumGroupGap));
        double largest = total == 0 ? 1 : areas.Values.Max() / (double)total;
        bool valid = attempt.Complete && coherent && maxSource <= Math.Ceiling(grid.Rows * profile.MaximumLandSourceDistance) && total >= Math.Ceiling(grid.CellCount * profile.MinimumLandFraction) && total <= Math.Floor(grid.CellCount * profile.MaximumLandFraction) &&
            count >= profile.MinimumIslands && count <= profile.MaximumIslands && largest <= profile.MaximumIslandShare &&
            represented >= profile.MinimumGroups && represented <= profile.MaximumGroups;
        string diagnostic = $"{attempt.Diagnostic} Land {total}/{grid.CellCount}; islands {count}; groups {represented}; coherent {coherent}; largest share {largest:G9}; max source distance {maxSource}.";
        return new(valid, diagnostic, total, count, represented, largest, maxSource, maxOffset);
        Assessment Fail(string why) => new(false, why, total, count, attempt.Nuclei.Select(nucleus => nucleus.Group).Distinct().Count(), total == 0 ? 1 : areas.Values.Max() / (double)total, maxSource, maxOffset);
    }

    // A family must form one water-gap graph along its real source lineage. Foreign-family land
    // cannot be used as a bridge; no ocean/land classification is changed to enforce this check.
    private static bool CoherentGroups(HexGridData grid, int[] labels, Dictionary<int, int> affiliation, int maximumGap)
    {
        foreach (int family in affiliation.Values.Distinct())
        {
            int[] islands = affiliation.Where(item => item.Value == family).Select(item => item.Key).ToArray();
            var parent = islands.ToDictionary(island => island, island => island);
            var owner = new int[grid.CellCount]; var distance = new int[grid.CellCount]; var wave = new Queue<int>();
            for (int cell = 0; cell < labels.Length; cell++) if (labels[cell] > 0 && affiliation[labels[cell]] == family)
            { owner[cell] = labels[cell]; wave.Enqueue(cell); }
            while (wave.TryDequeue(out int cell))
                foreach (int next in grid.GetNeighbors(cell))
                {
                    if (labels[next] > 0 && affiliation[labels[next]] != family) continue;
                    if (owner[next] != 0)
                    {
                        if (distance[cell] + distance[next] <= maximumGap)
                            parent[Root(owner[cell])] = Root(owner[next]);
                    }
                    else if (distance[cell] < maximumGap)
                    { owner[next] = owner[cell]; distance[next] = distance[cell] + 1; wave.Enqueue(next); }
                }
            if (islands.Select(Root).Distinct().Count() != 1) return false;
            int Root(int island) { while (parent[island] != island) { parent[island] = parent[parent[island]]; island = parent[island]; } return island; }
        }
        return true;
    }

    private static (double X, double Y) Delta(HexGridData grid, int a, int b)
    {
        var first = FlatHexGeometry.Center(grid.GetOffset(a)); var second = FlatHexGeometry.Center(grid.GetOffset(b));
        double period = FlatHexGeometry.PeriodWidth(grid.Columns), x = second.X - first.X; x -= Math.Round(x / period) * period;
        return (x, second.Y - first.Y);
    }
    private static double Unit(DeterministicStageRandom random) => (random.NextUInt64() >> 11) * (1d / 9007199254740992d);
    private static double Between(DeterministicStageRandom random, double minimum, double maximum) => minimum + (maximum - minimum) * Unit(random);
    private static int Integer(DeterministicStageRandom random, int minimum, int maximum) => minimum + (int)(random.NextUInt64() % (uint)(maximum - minimum + 1));
}

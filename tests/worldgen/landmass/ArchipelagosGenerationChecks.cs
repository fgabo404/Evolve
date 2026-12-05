// Verifies real Archipelagos publication, convergence provenance and independent spatial invariants.
// Keeps diagnostic reflection read-only and test-local; failures and synthetic layers cannot publish fake geography.
using System.Collections;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;
using Evolve.Engine.WorldGeneration.Layers.Landmass;

namespace Evolve.WorldGeneration.Landmass.Checks;

internal static class ArchipelagosGenerationChecks
{
    internal static readonly (string Name, Action Check)[] All =
    [
        ("30 real Archipelagos worlds, source provenance, spatial coherence and immutable replay", Matrix),
        ("30 accepted Continents results preserved exactly", ContinentsReferences),
        ("genuine convergence required and bounded failures remain atomic with retry", Failure),
        ("Archipelagos quotas cannot relax and real tectonic/shape terms affect results", ProfilesAndAblations)
    ];
    private static readonly List<string> Measurements = ["Size,Seed,LandPct,Islands,Groups,MinimumIsland,MaximumIsland,LargestShare,Attempt,LocalTrials,RejectedTrials,Unions,MaxSeedOffset,MaxSourceDistance,MaxWitnessedGroupGap,ElapsedMs,AllocatedBytes,RetainedDeltaBytes,SHA256"];
    private static readonly List<object> Evidence = [];
    private static readonly List<string> Ablations = ["Term,ChangedCells,SHA256,Outcome"];
    private static readonly BindingFlags Private = BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;
    private static readonly long[] Seeds = [0, -1, long.MinValue, long.MaxValue, 1, 2, 17, 42, 8675309, -2026];
    private sealed class TestLayer(GenerationStage stage, Func<GenerationLayerInputs, LayerExecutionResult> run) : IWorldGenerationLayer
    { public GenerationStage Stage => stage; public LayerExecutionResult Execute(GenerationLayerInputs inputs) => run(inputs); }
    private static void Require(bool condition, string why) { if (!condition) throw new InvalidOperationException(why); }
    private static WorldGenerationOrchestrator Runner(IWorldGenerationLayer? land = null) => new(new WorldGenerationLayerRegistry(Enum.GetValues<GenerationStage>().Select(stage => stage switch
    {
        GenerationStage.Grid => (IWorldGenerationLayer)new HexGridLayer(), GenerationStage.Tectonics => new TectonicPlatesLayer(),
        GenerationStage.Landmasses => land ?? new LandmassLayer(), _ => new TestLayer(stage, _ => LayerExecutionResult.Failed("Later geography is unavailable in this test."))
    })));
    private static GenerationContext Context(WorldGenerationOrchestrator runner, MapSize size, long seed, WorldType type = WorldType.Archipelagos)
    {
        var context = runner.CreateGeneration(new(seed, new(type, size))); runner.RunUntil(context, GenerationStage.Tectonics);
        Require(context.GetProgress().GetStatus(GenerationStage.Tectonics) == GenerationStageStatus.Completed, "Real prerequisites failed."); return context;
    }
    private static string Hash(LayerData<int> data) => Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(data.ToArray().AsSpan())));
    private static object Get(object value, string name) => value.GetType().GetProperty(name)!.GetValue(value)!;
    private static object[] Items(object value) => ((IEnumerable)value).Cast<object>().ToArray();

    // Independent BFS verifies maximal canonical components, seam edges and absent polar neighbors.
    private static int[] Verify(HexGridData grid, LandmassData data)
    {
        var seen = new bool[grid.CellCount]; var wave = new Queue<int>(); var areas = new List<int>(); int landId = 0, oceanId = 0;
        for (int start = 0; start < grid.CellCount; start++)
        {
            if (seen[start]) continue;
            bool land = data.IsLand(start); int id = land ? ++landId : ++oceanId, count = 0; seen[start] = true; wave.Enqueue(start);
            while (wave.TryDequeue(out int cell))
            {
                count++; Require((land ? data.GetLandmassId(cell) : data.GetOceanId(cell)) == id, "Noncanonical or disconnected component.");
                Require(data.IsCoastal(cell) == grid.GetNeighbors(cell).Any(next => data.IsLand(next) != land), "False polar ocean or seam coast.");
                foreach (int next in grid.GetNeighbors(cell)) if (!seen[next] && data.IsLand(next) == land) { seen[next] = true; wave.Enqueue(next); }
            }
            if (land) areas.Add(count);
        }
        Require(data.LandCoveragePercentage is >= 35 and <= 40 && data.LandCellCount + data.OceanCellCount == grid.CellCount &&
            areas.Count is >= 20 and <= 60 && areas.Max() <= areas.Sum() * .08 && landId == data.LandmassCount && oceanId == data.OceanCount,
            "Archipelagos geographic envelope violated.");
        return areas.ToArray();
    }

    private static void Matrix()
    {
        // Warm the actual publication path; measurements exclude prerequisites, tracing, replay and assertions.
        var warm = Runner(); var wc = Context(warm, MapSize.Small, 17); warm.RunNext(wc);
        foreach (var size in Enum.GetValues<MapSize>()) foreach (long seed in Seeds)
        {
            var runner = Runner(); var context = Context(runner, size, seed); var grid = new HexGridData(size);
            var priorGrid = context.GetLayerData(GenerationStage.Grid); var priorTectonics = context.GetLayerData(GenerationStage.Tectonics);
            long retainedStart = GC.GetTotalMemory(true), start = GC.GetAllocatedBytesForCurrentThread(); var watch = Stopwatch.StartNew(); runner.RunNext(context); watch.Stop();
            long bytes = GC.GetAllocatedBytesForCurrentThread() - start, retained = GC.GetTotalMemory(true) - retainedStart;
            Require(context.GetProgress().GetStatus(GenerationStage.Landmasses) == GenerationStageStatus.Completed, $"{size}/{seed}: {context.GetProgress().GetFailure(GenerationStage.Landmasses)}");
            var packed = (LayerData<int>)context.GetLayerData(GenerationStage.Landmasses)!;
            var data = LandmassData.FromLayerData(packed, grid); int[] areas = Verify(grid, data); string hash = Hash(packed);
            var tectonics = TectonicData.FromLayerData(priorTectonics!, grid);
            var trace = Trace(grid, tectonics, seed, packed);
            var shapes = ContinentsShapeMeasurements.Measure(grid, data);
            Require(shapes.All(shape => !shape.Main && double.IsFinite(shape.Compactness) && shape.Compactness > 0 && double.IsFinite(shape.OutlineToHullRatio)), "Invalid island shape metric or main continent.");
            Evidence.Add(new { Size = size.ToString(), Seed = seed.ToString(), Trace = trace.Attempts, Shapes = shapes });
            int[] copy = packed.ToArray(); Array.Fill(copy, 0); runner.RebuildFrom(context, GenerationStage.Landmasses);
            Require(context.GetLayerData(GenerationStage.Landmasses) is null && Hash(packed) == hash && data.LandCellCount == areas.Sum(), "History changed through a copy or rebuild.");
            runner.RunNext(context);
            Require(packed.SequenceEqual((LayerData<int>)context.GetLayerData(GenerationStage.Landmasses)!) && ReferenceEquals(priorGrid, context.GetLayerData(GenerationStage.Grid)) &&
                ReferenceEquals(priorTectonics, context.GetLayerData(GenerationStage.Tectonics)) && context.GetProgress().GetStatus(GenerationStage.Elevation) == GenerationStageStatus.Pending,
                "Replay changed geography, prerequisites or later stages.");
            string row = FormattableString.Invariant($"{size},{seed},{data.LandCoveragePercentage:F6},{areas.Length},{trace.Groups},{areas.Min()},{areas.Max()},{areas.Max() / (double)areas.Sum():F9},{trace.Attempts.Count},{trace.LocalTrials},{trace.RejectedTrials},{trace.Unions},{trace.MaxOffset},{trace.MaxDistance},{trace.MaxGroupGap},{watch.Elapsed.TotalMilliseconds:F3},{bytes},{retained},{hash}");
            Measurements.Add(row); Console.WriteLine("ARCHIPELAGOS " + row);
        }
    }

    private sealed record TraceResult(List<object> Attempts, int Groups, int LocalTrials, int RejectedTrials, int Unions, int MaxOffset, int MaxDistance, int MaxGroupGap);

    // Read private construction scratch to prove real public output and nuclear origins agree, without
    // exposing production mutators or publishing diagnostic metadata in the immutable Landmass codec.
    private static TraceResult Trace(HexGridData grid, TectonicData tectonics, long seed, LayerData<int> published)
    {
        var policy = new ArchipelagosProfile(); var generator = new ArchipelagosGenerator(policy); Type type = generator.GetType();
        var sources = type.Assembly.GetType("Evolve.Engine.WorldGeneration.Layers.Landmass.ArchipelagoConvergence")!.GetMethod("Extract", Private)!.Invoke(null, [grid, tectonics, policy])!;
        var assemble = type.GetMethod("Assemble", Private)!; var assess = type.GetMethod("Assess", Private)!;
        var label = type.Assembly.GetType("Evolve.Engine.WorldGeneration.Layers.Landmass.LandmassConnectivity")!.GetMethod("Label", Private)!;
        var random = new DeterministicStageRandom(DeterministicStageRandom.DeriveSeed(seed, GenerationStage.Landmasses)); var attempts = new List<object>(); int trials = 0, rejected = 0;
        for (int index = 1; index <= policy.MaximumAttempts; index++)
        {
            object attempt = assemble.Invoke(generator, [grid, tectonics, sources, new DeterministicStageRandom(random.NextUInt64())])!;
            int[] labels = (int[])label.Invoke(null, [grid, Get(attempt, "Land")])!; object result = assess.Invoke(generator, [grid, tectonics, attempt, labels])!;
            bool accepted = (bool)Get(result, "Accepted"); object[] local = Items(Get(attempt, "Trials")); trials += local.Length; rejected += local.Count(trial => !(bool)Get(trial, "Accepted"));
            attempts.Add(new { Attempt = index, Accepted = accepted, Assessment = result, Trials = local, Nuclei = Get(attempt, "Nuclei"), Segments = Get(attempt, "Segments") });
            if (!accepted) continue;
            Require(published.SequenceEqual(LandmassData.CreateCandidate(grid, labels)), "Diagnostic trace differs from normal CORE publication.");
            object[] nuclei = Items(Get(attempt, "Nuclei")), segments = Items(Get(attempt, "Segments"));
            foreach (object nucleus in nuclei)
            {
                int cell = (int)Get(nucleus, "Cell"), source = (int)Get(nucleus, "SourceEdge"), group = (int)Get(nucleus, "Group");
                var edge = tectonics.GetBoundary(source);
                Require(edge.SignedNormal < 0 && edge.Convergence >= policy.MinimumConvergence && edge.Kind is TectonicInteractionKind.Convergent or TectonicInteractionKind.Mixed,
                    "Nucleus substituted arbitrary, divergent or pure transform boundary proximity for real convergence.");
                Require(((int[])Get(segments[group], "Edges")).Contains(source) &&
                    Math.Min(grid.GetDistance(cell, edge.FirstCellId), grid.GetDistance(cell, edge.SecondCellId)) <= Math.Floor(grid.Rows * policy.MaximumNucleusOffset), "Unbounded or unrelated source offset.");
            }
            var affiliation = labels.Where(value => value > 0).Distinct().ToDictionary(id => id, id => nuclei.Where(nucleus => labels[(int)Get(nucleus, "Cell")] == id)
                .GroupBy(nucleus => (int)Get(nucleus, "Group")).OrderByDescending(group => group.Count()).ThenBy(group => group.Key).First().Key);
            Require(affiliation.Values.Distinct().Count() is >= 4 and <= 8, "Unrepresented or excessive island families.");
            CheckSourceEnvelopes(grid, tectonics, labels, nuclei, segments, policy);
            int witnessedGap = CheckCoherence(grid, labels, affiliation, (int)Math.Ceiling(grid.Rows * policy.MaximumGroupGap));
            return new(attempts, affiliation.Values.Distinct().Count(), trials, rejected, nuclei.Length - affiliation.Count, (int)Get(result, "MaximumSeedOffset"), (int)Get(result, "MaximumSourceDistance"), witnessedGap);
        }
        throw new InvalidOperationException("Published world has no matching bounded accepted production trace.");
    }

    // Recompute distances from actual eligible edges, not from the generator's saved distance arrays.
    private static void CheckSourceEnvelopes(HexGridData grid, TectonicData tectonics, int[] labels, object[] nuclei, object[] segments, ArchipelagosProfile policy)
    {
        var distances = new List<int[]>();
        foreach (object segment in segments)
        {
            int[] edges = (int[])Get(segment, "Edges"), guides = (int[])Get(segment, "GuideEdges");
            Require(edges.Length >= Math.Ceiling(grid.Rows * policy.MinimumSegmentLength) && edges.Length / (double)guides.Length >= policy.MinimumConvergentFraction && edges.All(guides.Contains), "Unbounded or insufficiently convergent source segment.");
            CheckGuideContinuity(grid, tectonics, edges, guides, policy.MaximumSourceGap);
            var distance = Enumerable.Repeat(-1, grid.CellCount).ToArray(); var wave = new Queue<int>();
            foreach (int index in edges)
            {
                var edge = tectonics.GetBoundary(index);
                Require(edge.SignedNormal < 0 && edge.Convergence >= policy.MinimumConvergence && edge.Kind is TectonicInteractionKind.Convergent or TectonicInteractionKind.Mixed, "Nonconvergent segment source.");
                foreach (int cell in new[] { edge.FirstCellId, edge.SecondCellId }) if (distance[cell] < 0) { distance[cell] = 0; wave.Enqueue(cell); }
            }
            while (wave.TryDequeue(out int cell)) foreach (int next in grid.GetNeighbors(cell)) if (distance[next] < 0) { distance[next] = distance[cell] + 1; wave.Enqueue(next); }
            distances.Add(distance);
        }
        var origins = labels.Where(value => value > 0).Distinct().ToDictionary(id => id, id => nuclei.Where(nucleus => labels[(int)Get(nucleus, "Cell")] == id).Select(nucleus => (int)Get(nucleus, "Group")).Distinct().ToArray());
        for (int cell = 0; cell < labels.Length; cell++) if (labels[cell] > 0)
            Require(origins[labels[cell]].Length > 0 && origins[labels[cell]].Min(group => distances[group][cell]) <= Math.Ceiling(grid.Rows * policy.MaximumLandSourceDistance), "Dispersed island land outside its own genuine source envelope.");
    }

    // Build an independent physical-corner graph over the retained evidence, rather than relying
    // on extractor adjacency or connecting edges merely because their cells happen to be nearby.
    private static void CheckGuideContinuity(HexGridData grid, TectonicData tectonics, int[] sources, int[] guides, int maximumGap)
    {
        var edges = guides.ToDictionary(index => index, tectonics.GetBoundary); var first = edges[guides[0]];
        var pair = (Math.Min(first.FirstPlateId, first.SecondPlateId), Math.Max(first.FirstPlateId, first.SecondPlateId));
        Require(edges.Values.All(edge => (Math.Min(edge.FirstPlateId, edge.SecondPlateId), Math.Max(edge.FirstPlateId, edge.SecondPlateId)) == pair), "Source guide crosses to a different plate pair.");
        var adjacency = guides.ToDictionary(index => index, _ => new List<int>());
        for (int a = 0; a < guides.Length; a++) for (int b = a + 1; b < guides.Length; b++)
        {
            var left = edges[guides[a]]; var right = edges[guides[b]];
            int[] shared = new[] { left.FirstCellId, left.SecondCellId }.Intersect(new[] { right.FirstCellId, right.SecondCellId }).ToArray();
            if (shared.Length != 1) continue;
            int outsideLeft = left.FirstCellId == shared[0] ? left.SecondCellId : left.FirstCellId;
            int outsideRight = right.FirstCellId == shared[0] ? right.SecondCellId : right.FirstCellId;
            if (!grid.GetNeighbors(outsideLeft).Contains(outsideRight)) continue;
            adjacency[guides[a]].Add(guides[b]); adjacency[guides[b]].Add(guides[a]);
        }
        var sourceSet = sources.ToHashSet(); var depth = guides.ToDictionary(index => index, _ => int.MaxValue); var wave = new Queue<int>();
        depth[sources[0]] = 0; wave.Enqueue(sources[0]);
        while (wave.TryDequeue(out int edge)) foreach (int next in adjacency[edge])
        {
            int nextDepth = sourceSet.Contains(next) ? 0 : depth[edge] + 1;
            if (nextDepth > maximumGap || nextDepth >= depth[next]) continue;
            depth[next] = nextDepth; wave.Enqueue(next);
        }
        Require(depth.Values.All(value => value <= maximumGap), "Discontinuous or excessive nonconvergent guide gap.");
    }

    // Per-island BFS is intentionally distinct from production's family-wide multi-source wave.
    private static int CheckCoherence(HexGridData grid, int[] labels, Dictionary<int, int> affiliation, int gap)
    {
        int witnessedGap = 0;
        foreach (int family in affiliation.Values.Distinct())
        {
            int[] islands = affiliation.Where(item => item.Value == family).Select(item => item.Key).ToArray(); var reached = new HashSet<int> { islands[0] }; var pending = new Queue<int>(); pending.Enqueue(islands[0]);
            while (pending.TryDequeue(out int island))
            {
                var distance = Enumerable.Repeat(-1, grid.CellCount).ToArray(); var wave = new Queue<int>();
                for (int cell = 0; cell < labels.Length; cell++) if (labels[cell] == island) { distance[cell] = 0; wave.Enqueue(cell); }
                while (wave.TryDequeue(out int cell)) foreach (int next in grid.GetNeighbors(cell))
                {
                    if (distance[next] >= 0 || distance[cell] > gap || (labels[next] > 0 && affiliation[labels[next]] != family)) continue;
                    distance[next] = distance[cell] + 1;
                    if (labels[next] > 0 && reached.Add(labels[next]))
                    { witnessedGap = Math.Max(witnessedGap, distance[next] - 1); pending.Enqueue(labels[next]); }
                    wave.Enqueue(next);
                }
            }
            Require(islands.All(reached.Contains), "Island family is not geographically coherent through bounded ocean gaps.");
        }
        return witnessedGap;
    }

    private static void ContinentsReferences()
    {
        string[] rows = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "continents-reference.csv")); Require(rows.Length == 31, "Missing accepted Continents references.");
        foreach (string line in rows.Skip(1))
        {
            string[] columns = line.Replace("\"", "").Split(','); var size = Enum.Parse<MapSize>(columns[0]); long seed = long.Parse(columns[1], System.Globalization.CultureInfo.InvariantCulture);
            var runner = Runner(); var context = Context(runner, size, seed, WorldType.Continents); runner.RunNext(context);
            Require(context.GetLayerData(GenerationStage.Landmasses) is LayerData<int> data && Hash(data) == columns[2], $"Accepted Continents result changed: {size}/{seed}.");
        }
    }

    private static void Failure()
    {
        bool fail = true;
        var layer = new TestLayer(GenerationStage.Landmasses, inputs =>
        {
            var grid = ((LayerData<HexGridDescriptor>)inputs.GetLayerData(GenerationStage.Grid))[0].ToGridData();
            var tectonics = TectonicData.FromLayerData(inputs.GetLayerData(GenerationStage.Tectonics), grid);
            return LayerExecutionResult.Success(new ArchipelagosGenerator(fail ? new() { MinimumConvergence = 32 } : new()).Generate(grid, tectonics, inputs.Random));
        });
        var runner = Runner(layer); var context = Context(runner, MapSize.Small, 17); var prior = context.GetLayerData(GenerationStage.Tectonics);
        runner.RunAll(context);
        Require(context.GetProgress().GetStatus(GenerationStage.Landmasses) == GenerationStageStatus.Failed && context.GetLayerData(GenerationStage.Landmasses) is null &&
            context.GetProgress().GetFailure(GenerationStage.Landmasses)!.Contains("eligible real convergence segments", StringComparison.Ordinal) &&
            ReferenceEquals(prior, context.GetLayerData(GenerationStage.Tectonics)) && context.GetProgress().GetStatus(GenerationStage.Elevation) == GenerationStageStatus.Pending, "Missing convergence leaked fallback geography or partial publication.");
        fail = false; runner.RunNext(context); Require(context.GetProgress().GetStatus(GenerationStage.Landmasses) == GenerationStageStatus.Completed, "Failed source validation could not retry normally.");
        var gridData = new HexGridData(MapSize.Small); var dynamics = TectonicData.FromLayerData(prior!, gridData);
        bool exhausted = false;
        try { new ArchipelagosGenerator(new() { MaximumAttempts = 1, MaximumBirthTrials = 1, MaximumExpansionTrials = 1 }).Generate(gridData, dynamics, new(DeterministicStageRandom.DeriveSeed(0, GenerationStage.Landmasses))); }
        catch (InvalidOperationException exception) { exhausted = exception.Message.Contains("1 bounded attempts", StringComparison.Ordinal); }
        Require(exhausted, "Recovery did not honor the explicit attempt bound.");
    }

    private static void ProfilesAndAblations()
    {
        foreach (var policy in new ArchipelagosProfile[] { new() { MinimumLandFraction = .34 }, new() { MaximumLandFraction = .41 }, new() { MaximumIslandShare = .09 },
            new() { MinimumGroups = 3 }, new() { MaximumGroups = 9 }, new() { MinimumIslands = 19 }, new() { MaximumIslands = 61 }, new() { MaximumAttempts = 0 },
            new() { MinimumConvergentFraction = .49 }, new() { MaximumNucleusOffset = double.NaN }, new() { MaximumBirthIslandShare = .1 }, new() { MotionWeight = double.PositiveInfinity },
            new() { MotionNormalizationSpeed = 0 }, new() { MinimumBirths = 20, MaximumBirths = 20 } })
        {
            bool rejected = false; try { _ = new ArchipelagosGenerator(policy); } catch (ArgumentException) { rejected = true; }
            Require(rejected, "Profile accepted a relaxed quota or non-finite control.");
        }
        var runner = Runner(); var context = Context(runner, MapSize.Small, 17); var grid = new HexGridData(MapSize.Small); var tectonics = TectonicData.FromLayerData(context.GetLayerData(GenerationStage.Tectonics)!, grid);
        LayerData<int> Generate(ArchipelagosProfile policy) => new ArchipelagosGenerator(policy).Generate(grid, tectonics, new(DeterministicStageRandom.DeriveSeed(17, GenerationStage.Landmasses)));
        var reference = Generate(new());
        (string Name, ArchipelagosProfile Policy)[] policies =
        [
            ("Compression", new() { CompressionWeight = 0 }), ("Extension", new() { ExtensionWeight = 0 }), ("Shear", new() { ShearWeight = 0 }),
            ("Potential", new() { PotentialWeight = 0 }), ("Flow", new() { FlowWeight = 0 }), ("Vertical", new() { VerticalWeight = 0 }),
            ("Motion", new() { MotionWeight = 0 }), ("SourceDirection", new() { DirectionalGrowthWeight = 0 }), ("BroadNoise", new() { BroadNoiseWeight = 0 }), ("CoastalNoise", new() { CoastalNoiseWeight = 0 })
        ];
        foreach (var (name, policy) in policies)
        {
            try
            {
                var result = Generate(policy); int changed = Enumerable.Range(4, reference.Count - 4).Count(index => (reference[index] > 0) != (result[index] > 0));
                Require(changed > 0, $"{name} has no effective influence."); Ablations.Add($"{name},{changed},{Hash(result)},Valid");
            }
            catch (InvalidOperationException exception) when (exception.Message.StartsWith("Archipelagos failed after", StringComparison.Ordinal))
            { Ablations.Add($"{name},,,Bounded rejection"); }
        }
    }

    internal static void WriteReports()
    {
        if (PangeaGenerationChecks.ReportDirectory is not { } directory) return;
        File.WriteAllLines(Path.Combine(directory, "archipelagos-measurements.csv"), Measurements);
        File.WriteAllLines(Path.Combine(directory, "archipelagos-ablations.csv"), Ablations);
        File.WriteAllText(Path.Combine(directory, "archipelagos-attempts.json"), JsonSerializer.Serialize(Evidence, new JsonSerializerOptions { WriteIndented = true }));
        File.WriteAllText(Path.Combine(directory, "archipelagos-profile.json"), JsonSerializer.Serialize(new ArchipelagosProfile(), new JsonSerializerOptions { WriteIndented = true }));
        File.WriteAllText(Path.Combine(directory, "archipelagos-environment.txt"), $"Runtime={RuntimeInformation.FrameworkDescription}\nOS={RuntimeInformation.OSDescription}\nArchitecture={RuntimeInformation.ProcessArchitecture}\nProcessor={Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER")}\nLogicalProcessors={Environment.ProcessorCount}\n" +
            "Warmup=one Small seed 17 real RunNext\nMeasurement=one Landmass RunNext per case; includes CORE and Stopwatch allocation; excludes prerequisites, trace, BFS, hashing and replay\nRetained=forced-GC delta, not peak memory; no hardware-independent performance threshold\n");
    }
}

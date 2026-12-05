// Checks the real continuous arc-field executor and immutable CORE lifecycle with independent topology measurements.
// Geographic diagnostics report unfavorable shapes explicitly; technical PASS never means visual acceptance.
using System.Collections;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

namespace Evolve.WorldGeneration.Landmass.Checks;

internal static class ArchipelagosGenerationChecks
{
    internal static readonly (string Name, Action Check)[] All =
    [
        ("30 continuous arc-field worlds: technical invariants and reported geographic limitations", Matrix),
        ("real dynamics and structural arc-field ablations", Ablations),
        ("missing convergence fails atomically; retry and history remain immutable", Failure),
        ("arc-field profile rejects invalid arithmetic and coverage", Profiles)
    ];
    private static readonly List<string> Rows = ["Size,Seed,LandPct,Islands,LargestLandShare,Arcs,Within1Width,Within2Widths,MeanTransverse,OceanLargestShare,OceanInteriorRadius,Attempts,ElapsedMs,AllocatedBytes,SHA256"];
    private static readonly List<object> Structures = [];
    private static readonly List<string> Effects = ["Channel,ChangedCells,ChangedDensityCells,MaximumDensityDelta,Outcome"];
    private static readonly long[] Seeds = [0, -1, long.MinValue, long.MaxValue, 1, 2, 17, 42, 8675309, -2026];
    private static object Get(object instance, string name) => instance.GetType().GetProperty(name)!.GetValue(instance)!;
    private static void Require(bool value, string why) { if (!value) throw new InvalidOperationException(why); }
    private static string Hash(LayerData<int> data) => Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(data.ToArray().AsSpan())));
    private sealed class TestLayer(GenerationStage stage, Func<GenerationLayerInputs, LayerExecutionResult> execute) : IWorldGenerationLayer
    { public GenerationStage Stage => stage; public LayerExecutionResult Execute(GenerationLayerInputs inputs) => execute(inputs); }
    private static WorldGenerationOrchestrator Runner(IWorldGenerationLayer? land = null) => new(new WorldGenerationLayerRegistry(Enum.GetValues<GenerationStage>().Select(stage => stage switch
    {
        GenerationStage.Grid => (IWorldGenerationLayer)new HexGridLayer(), GenerationStage.Tectonics => new TectonicPlatesLayer(),
        GenerationStage.Landmasses => land ?? new LandmassLayer(), _ => new TestLayer(stage, _ => LayerExecutionResult.Failed("Later stage not implemented."))
    })));
    private static GenerationContext Ready(WorldGenerationOrchestrator runner, MapSize size, long seed)
    {
        var context = runner.CreateGeneration(new(seed, new(WorldType.Archipelagos, size)));
        runner.RunUntil(context, GenerationStage.Tectonics);
        Require(context.GetProgress().GetStatus(GenerationStage.Tectonics) == GenerationStageStatus.Completed, "Real prerequisites failed.");
        return context;
    }

    // Independent public-neighbor BFS validates maximal canonical components, including the cylindrical seam.
    private static (int[] Land, int[] Ocean, int Radius) Topology(HexGridData grid, LandmassData data)
    {
        var seen = new bool[grid.CellCount]; var queue = new Queue<int>(); var lands = new List<int>(); var oceans = new List<int>();
        for (int start = 0; start < grid.CellCount; start++)
        {
            if (seen[start]) continue;
            bool land = data.IsLand(start); int component = (land ? lands.Count : oceans.Count) + 1, count = 0;
            seen[start] = true; queue.Enqueue(start);
            while (queue.TryDequeue(out int cell))
            {
                count++; Require((land ? data.GetLandmassId(cell) : data.GetOceanId(cell)) == component, "Disconnected/noncanonical component.");
                bool coastal = false;
                foreach (int next in grid.GetNeighbors(cell))
                {
                    coastal |= data.IsLand(next) != land;
                    if (!seen[next] && data.IsLand(next) == land) { seen[next] = true; queue.Enqueue(next); }
                }
                Require(data.IsCoastal(cell) == coastal, "Coast differs from real topology.");
            }
            (land ? lands : oceans).Add(count);
        }
        Require(lands.Count == data.LandmassCount && oceans.Count == data.OceanCount && lands.Sum() == data.LandCellCount, "Component totals differ.");
        var distance = Enumerable.Repeat(-1, grid.CellCount).ToArray();
        for (int cell = 0; cell < grid.CellCount; cell++) if (data.IsLand(cell)) { distance[cell] = 0; queue.Enqueue(cell); }
        while (queue.TryDequeue(out int cell)) foreach (int next in grid.GetNeighbors(cell)) if (distance[next] < 0) { distance[next] = distance[cell] + 1; queue.Enqueue(next); }
        return (lands.ToArray(), oceans.ToArray(), distance.Max());
    }

    private static void Matrix()
    {
        var warm = Runner(); var warmContext = Ready(warm, MapSize.Small, 0); warm.RunNext(warmContext);
        foreach (var size in Enum.GetValues<MapSize>()) foreach (long seed in Seeds)
        {
            var runner = Runner(); var context = Ready(runner, size, seed); var grid = new HexGridData(size);
            var prior = context.GetLayerData(GenerationStage.Tectonics); var gridPrior = context.GetLayerData(GenerationStage.Grid);
            long allocation = GC.GetAllocatedBytesForCurrentThread(); var timer = Stopwatch.StartNew(); runner.RunNext(context); timer.Stop();
            allocation = GC.GetAllocatedBytesForCurrentThread() - allocation;
            Require(context.GetProgress().GetStatus(GenerationStage.Landmasses) == GenerationStageStatus.Completed, $"{size}/{seed}: {context.GetProgress().GetFailure(GenerationStage.Landmasses)}");
            var packed = (LayerData<int>)context.GetLayerData(GenerationStage.Landmasses)!; string hash = Hash(packed);
            var data = LandmassData.FromLayerData(packed, grid); var topology = Topology(grid, data);
            Require(data.LandCoveragePercentage is >= 35 and <= 40, "Coverage outside authorized envelope.");
            var tectonics = TectonicData.FromLayerData(prior!, grid);
            // Read-only inspection of actual scratch ties structural diagnostics to the published candidate.
            // This introduces no public mutator and does not duplicate the construction algorithm in tests.
            var candidate = typeof(ArchipelagosGenerator).GetMethod("Construct", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(new ArchipelagosGenerator(),
                [grid, tectonics, new DeterministicStageRandom(DeterministicStageRandom.DeriveSeed(seed, GenerationStage.Landmasses))])!;
            Require(packed.SequenceEqual(LandmassData.CreateCandidate(grid, (int[])Get(candidate, "Labels"))), "Diagnostic replay differs from publication.");
            object field = Get(candidate, "Field"); var arcs = ((IEnumerable)Get(field, "Arcs")).Cast<object>().ToArray();
            int[] owners = (int[])Get(field, "ArcIds"); double[] across = (double[])Get(field, "Across"), widths = (double[])Get(field, "Widths"), along = (double[])Get(field, "Along");
            double[] tx = (double[])Get(field, "TangentX"), ty = (double[])Get(field, "TangentY");
            var landCells = Enumerable.Range(0, grid.CellCount).Where(data.IsLand).ToArray();
            double[] transverse = landCells.Select(cell => Math.Abs(across[cell]) / widths[cell]).ToArray();
            Require(landCells.All(cell => owners[cell] >= 0) && transverse.All(value => double.IsFinite(value) && value < 4), "Land lacks finite real-arc support.");
            var arcMeasurements = new List<object>();
            for (int arcId = 0; arcId < arcs.Length; arcId++)
            {
                var arc = arcs[arcId]; int[] edges = (int[])Get(arc, "Edges"); var vertices = ((IEnumerable)Get(arc, "Vertices")).Cast<object>().ToArray();
                Require(vertices.Length == edges.Length + 1 && edges.Distinct().Count() == edges.Length, "Trajectory is not ordered and simple in edges.");
                var pair = tectonics.GetBoundary(edges[0]);
                int genuine = 0;
                for (int i = 0; i < edges.Length; i++)
                {
                    var edge = tectonics.GetBoundary(edges[i]);
                    Require(Math.Min(edge.FirstPlateId, edge.SecondPlateId) == Math.Min(pair.FirstPlateId, pair.SecondPlateId) &&
                        Math.Max(edge.FirstPlateId, edge.SecondPlateId) == Math.Max(pair.FirstPlateId, pair.SecondPlateId), "Trajectory invented a plate pair.");
                    int dx = (int)Get(vertices[i + 1], "X") - (int)Get(vertices[i], "X"); dx -= (int)Math.Round(dx / (3d * grid.Columns)) * 3 * grid.Columns;
                    int dy = (int)Get(vertices[i + 1], "Y") - (int)Get(vertices[i], "Y");
                    Require(dx * dx + 3 * dy * dy == 4 && grid.GetNeighbors(edge.FirstCellId).Contains(edge.SecondCellId), "Trajectory contains a non-geometric jump.");
                    if (edge.Convergence >= .15 && edge.Kind is TectonicInteractionKind.Convergent or TectonicInteractionKind.Mixed) genuine++;
                }
                Require(genuine >= Math.Max(2, Math.Ceiling(grid.Rows * .04)), "Arc lacks real convergent sources.");
                int bins = Math.Max(1, (int)Math.Ceiling(edges.Length / (grid.Rows * .05)));
                var occupied = new bool[bins];
                foreach (int cell in landCells.Where(cell => owners[cell] == arcId)) occupied[Math.Clamp((int)(along[cell] / edges.Length * bins), 0, bins - 1)] = true;
                int longest = 0, current = 0;
                foreach (bool value in occupied) { current = value ? current + 1 : 0; longest = Math.Max(longest, current); }
                arcMeasurements.Add(new { Arc = arcId, Edges = edges.Length, GenuineConvergentEdges = genuine, Bins = bins, OccupiedBins = occupied.Count(value => value), LongestOccupiedRun = longest, Closed = Get(arc, "Closed") });
            }
            // Compare island principal axes to the dominant arc tangent tensor, not merely source proximity.
            var orientations = new List<object>(); double period = FlatHexGeometry.PeriodWidth(grid.Columns);
            foreach (var group in landCells.GroupBy(data.GetLandmassId).Where(group => group.Count() >= 8))
            {
                int[] cells = group.ToArray(); var raw = cells.Select(cell => FlatHexGeometry.Center(grid.GetOffset(cell))).ToArray();
                double[] xs = raw.Select(point => (double)point.X).Distinct().Order().ToArray(); double origin = xs[0], gap = -1;
                for (int i = 0; i < xs.Length; i++) { double next = i + 1 < xs.Length ? xs[i + 1] : xs[0] + period; if (next - xs[i] > gap) { gap = next - xs[i]; origin = next % period; } }
                var points = raw.Select(point => (X: (point.X - origin + period) % period, Y: point.Y)).ToArray();
                double mx = points.Average(point => point.X), my = points.Average(point => point.Y);
                double xx = points.Average(point => Math.Pow(point.X - mx, 2)), yy = points.Average(point => Math.Pow(point.Y - my, 2)), xy = points.Average(point => (point.X - mx) * (point.Y - my));
                double angle = .5 * Math.Atan2(2 * xy, xx - yy), ax = Math.Cos(angle), ay = Math.Sin(angle);
                orientations.Add(new { Component = group.Key, Cells = cells.Length, MeanSquaredTangentAlignment = cells.Average(cell => Math.Pow(ax * tx[cell] + ay * ty[cell], 2)), PlanarCutAmbiguous = xs.Length == grid.Columns });
            }
            Structures.Add(new { Size = size.ToString(), Seed = seed.ToString(), ArcProgression = arcMeasurements, IslandOrientations = orientations, Shapes = ContinentsShapeMeasurements.Measure(grid, data) });
            int[] copy = packed.ToArray(); Array.Fill(copy, 0); runner.RebuildFrom(context, GenerationStage.Landmasses);
            Require(context.GetLayerData(GenerationStage.Landmasses) is null && Hash(packed) == hash, "History or defensive ownership changed.");
            runner.RunNext(context);
            Require(packed.SequenceEqual((LayerData<int>)context.GetLayerData(GenerationStage.Landmasses)!) && ReferenceEquals(prior, context.GetLayerData(GenerationStage.Tectonics)) &&
                ReferenceEquals(gridPrior, context.GetLayerData(GenerationStage.Grid)) && context.GetProgress().GetStatus(GenerationStage.Elevation) == GenerationStageStatus.Pending, "Replay or execution authority changed.");
            string row = FormattableString.Invariant($"{size},{seed},{data.LandCoveragePercentage:F6},{topology.Land.Length},{topology.Land.Max() / (double)data.LandCellCount:F9},{arcs.Length},{transverse.Count(value => value <= 1) / (double)landCells.Length:F6},{transverse.Count(value => value <= 2) / (double)landCells.Length:F6},{transverse.Average():F6},{topology.Ocean.Max() / (double)data.OceanCellCount:F6},{topology.Radius},{Get(candidate, "Attempts")},{timer.Elapsed.TotalMilliseconds:F3},{allocation},{hash}");
            Rows.Add(row); Console.WriteLine("ARCHIPELAGOS TECHNICAL " + row);
        }
        Console.WriteLine("ARCHIPELAGOS GEOGRAPHY: continental-size unions and excess tiny islands remain; no visual/geographic acceptance is claimed.");
    }

    private static void Ablations()
    {
        var runner = Runner(); var context = Ready(runner, MapSize.Small, 0); var grid = new HexGridData(MapSize.Small);
        var tectonics = TectonicData.FromLayerData(context.GetLayerData(GenerationStage.Tectonics)!, grid);
        LayerData<int> Generate(ArchipelagosProfile profile) => new ArchipelagosGenerator(profile).Generate(grid, tectonics, new(DeterministicStageRandom.DeriveSeed(0, GenerationStage.Landmasses)));
        var reference = Generate(new());
        (string Name, ArchipelagosProfile Profile)[] variants =
        [
            ("Motion", new() { MotionWeight = 0 }), ("Compression", new() { CompressionWeight = 0 }), ("Extension", new() { ExtensionWeight = 0 }),
            ("Shear", new() { ShearWeight = 0 }), ("Potential", new() { PotentialWeight = 0 }), ("Flow", new() { FlowWeight = 0 }), ("Vertical", new() { VerticalWeight = 0 }),
            ("Curvature", new() { CurvatureWidthWeight = 0 }), ("Warp", new() { WarpFraction = 0 }),
            ("LongitudinalDepressions", new() { LongitudinalContrast = 0, FormationBias = .3 })
        ];
        foreach (var (name, profile) in variants)
        {
            try
            {
                var altered = Generate(profile); int changed = Enumerable.Range(4, grid.CellCount).Count(cell => (reference[cell] > 0) != (altered[cell] > 0));
                object Scratch(ArchipelagosProfile controls) => typeof(ArchipelagosGenerator).GetMethod("Construct", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(new ArchipelagosGenerator(controls),
                    [grid, tectonics, new DeterministicStageRandom(DeterministicStageRandom.DeriveSeed(0, GenerationStage.Landmasses))])!;
                object original = Scratch(new()), modified = Scratch(profile);
                double[] a = (double[])Get(Get(original, "Field"), "Density"), b = (double[])Get(Get(modified, "Field"), "Density");
                int changedDensity = a.Zip(b).Count(pair => pair.First != pair.Second);
                double delta = a.Zip(b).Max(pair => Math.Abs(pair.First - pair.Second));
                Require(changedDensity > 0 && double.IsFinite(delta), $"{name} is disconnected from field formation.");
                // Multiplicative biases may move density without changing a low quantile's classification.
                // Preserve zero output changes explicitly; do not call field sensitivity geographic success.
                Effects.Add(FormattableString.Invariant($"{name},{changed},{changedDensity},{delta:G17},completed"));
                Console.WriteLine($"ARCHIPELAGOS ABLATION {name}: {changed} changed classifications, {changedDensity} changed densities.");
            }
            catch (InvalidOperationException exception) when (exception.Message.StartsWith("Continuous archipelago field failed", StringComparison.Ordinal))
            { Effects.Add($"{name},,,,bounded coverage failure"); Console.WriteLine($"ARCHIPELAGOS ABLATION {name}: bounded coverage failure."); }
        }
    }

    private static void Failure()
    {
        bool fail = true;
        var layer = new TestLayer(GenerationStage.Landmasses, inputs =>
        {
            var grid = ((LayerData<HexGridDescriptor>)inputs.GetLayerData(GenerationStage.Grid))[0].ToGridData();
            var tectonics = TectonicData.FromLayerData(inputs.GetLayerData(GenerationStage.Tectonics), grid);
            return LayerExecutionResult.Success(new ArchipelagosGenerator(fail ? new() { MinimumConvergence = 64 } : new()).Generate(grid, tectonics, inputs.Random));
        });
        var runner = Runner(layer); var context = Ready(runner, MapSize.Small, 0); var prior = context.GetLayerData(GenerationStage.Tectonics);
        runner.RunAll(context);
        Require(context.GetProgress().GetStatus(GenerationStage.Landmasses) == GenerationStageStatus.Failed && context.GetLayerData(GenerationStage.Landmasses) is null &&
            ReferenceEquals(prior, context.GetLayerData(GenerationStage.Tectonics)) && context.GetProgress().GetStatus(GenerationStage.Elevation) == GenerationStageStatus.Pending, "Failure published partial output or advanced.");
        fail = false; runner.RunNext(context);
        Require(context.GetProgress().GetStatus(GenerationStage.Landmasses) == GenerationStageStatus.Completed, "Deterministic retry failed.");
    }

    private static void Profiles()
    {
        ArchipelagosProfile[] bad = [new() { MinimumLandFraction = .34 }, new() { MaximumLandFraction = .41 }, new() { WidthFraction = double.NaN },
            new() { WarpFraction = double.PositiveInfinity }, new() { MaximumArcs = 0 }, new() { MaximumAttempts = 0 }, new() { FormationBias = double.NaN }];
        foreach (var profile in bad)
        {
            bool rejected = false; try { _ = new ArchipelagosGenerator(profile); } catch (ArgumentException) { rejected = true; }
            Require(rejected, "Invalid arc profile was accepted.");
        }
    }

    internal static void WriteReports()
    {
        if (PangeaGenerationChecks.ReportDirectory is not string directory) return;
        Directory.CreateDirectory(directory);
        File.WriteAllLines(Path.Combine(directory, "archipelagos-measurements.csv"), Rows);
        File.WriteAllLines(Path.Combine(directory, "archipelagos-ablations.csv"), Effects);
        File.WriteAllText(Path.Combine(directory, "archipelagos-structure.json"), JsonSerializer.Serialize(Structures, new JsonSerializerOptions { WriteIndented = true }));
        File.WriteAllText(Path.Combine(directory, "archipelagos-profile.json"), JsonSerializer.Serialize(new ArchipelagosProfile(), new JsonSerializerOptions { WriteIndented = true }));
    }
}

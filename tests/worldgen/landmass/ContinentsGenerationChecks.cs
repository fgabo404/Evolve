// Exercises the real Continents executor, independent component invariants and bounded failure through CORE.
// Reports quantitative shape and generation costs without freezing the experimental algorithm or claiming realism.
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

namespace Evolve.WorldGeneration.Landmass.Checks;

internal static class ContinentsGenerationChecks
{
    internal static readonly (string Name, Action Check)[] All =
    [
        ("30 real Continents worlds, independent topology, shape metrics and immutable rebuild", Matrix),
        ("nine tectonic and three structural Continents ablations", Ablation),
        ("rejected united continents and nucleus failures stay atomic with bounded retry", Failure),
        ("Continents profile bounds, nucleus controls and exact single-hex shape metrics", Profiles)
    ];
    private static readonly List<string> Measurements = ["Size,Seed,MainContinents,Islands,LandPct,MainPct,IslandPct,MinimumMainCells,MaximumMainCells,ElapsedMs,AllocatedBytes,RetainedDeltaBytes,SHA256"];
    private static readonly List<object> Shapes = [];
    private static readonly List<string> Ablations = ["Channel,ChangedLandCells,ReferenceSHA256,AlteredSHA256"];
    private static void Require(bool condition, string why) { if (!condition) throw new InvalidOperationException(why); }
    private sealed class TestLayer(GenerationStage stage, Func<GenerationLayerInputs, LayerExecutionResult> run) : IWorldGenerationLayer
    { public GenerationStage Stage => stage; public LayerExecutionResult Execute(GenerationLayerInputs inputs) => run(inputs); }
    private static WorldGenerationOrchestrator Runner(IWorldGenerationLayer? land = null) => new(new WorldGenerationLayerRegistry(Enum.GetValues<GenerationStage>().Select(stage => stage switch
    { GenerationStage.Grid => (IWorldGenerationLayer)new HexGridLayer(), GenerationStage.Tectonics => new TectonicPlatesLayer(), GenerationStage.Landmasses => land ?? new LandmassLayer(), _ => new TestLayer(stage, _ => LayerExecutionResult.Failed("Later stage unavailable in this test.")) })));
    private static GenerationContext Context(WorldGenerationOrchestrator runner, MapSize size, long seed)
    {
        var context = runner.CreateGeneration(new(seed, new(WorldType.Continents, size))); runner.RunUntil(context, GenerationStage.Tectonics);
        Require(context.GetProgress().GetStatus(GenerationStage.Tectonics) == GenerationStageStatus.Completed, "Real Continents prerequisites failed."); return context;
    }
    private static string Hash(LayerData<int> packed) => Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(packed.ToArray().AsSpan())));

    // Public-neighbor BFS proves canonical maximal components independently of the production labeler.
    private static int[] Verify(HexGridData grid, LandmassData data)
    {
        var seen = new bool[grid.CellCount]; var queue = new Queue<int>(); var landAreas = new List<int>(); int lands = 0, oceans = 0;
        for (int start = 0; start < grid.CellCount; start++)
        {
            if (seen[start]) continue;
            bool land = data.IsLand(start); int id = land ? ++lands : ++oceans, count = 0; queue.Enqueue(start); seen[start] = true;
            while (queue.TryDequeue(out int cell))
            {
                count++; Require((land ? data.GetLandmassId(cell) : data.GetOceanId(cell)) == id, "Disconnected or noncanonical Continents component.");
                foreach (int next in grid.GetNeighbors(cell)) if (!seen[next] && data.IsLand(next) == land) { seen[next] = true; queue.Enqueue(next); }
            }
            if (land) landAreas.Add(count);
        }
        int total = landAreas.Sum(), threshold = (int)Math.Ceiling(total * .10);
        int main = landAreas.Count(area => area >= threshold), islandCells = landAreas.Where(area => area < threshold).Sum();
        Require(lands == data.LandmassCount && oceans == data.OceanCount && total == data.LandCellCount &&
            data.LandCoveragePercentage >= 40 && data.LandCoveragePercentage <= 45 && main >= 2 && main <= 4 &&
            lands - main <= 6 && islandCells <= total * .05, "Continents geographic profile violated.");
        return landAreas.ToArray();
    }

    private static void Matrix()
    {
        var warm = Runner(); var wc = Context(warm, MapSize.Small, 42); warm.RunNext(wc);
        var observedCounts = new HashSet<int>();
        foreach (var size in Enum.GetValues<MapSize>())
        {
            var hashes = new HashSet<string>();
            foreach (long seed in new long[] { 0, -1, long.MinValue, long.MaxValue, 1, 2, 17, 42, 8675309, -2026 })
            {
                var runner = Runner(); var context = Context(runner, size, seed); var grid = new HexGridData(size);
                var prior = context.GetLayerData(GenerationStage.Tectonics); var gridPrior = context.GetLayerData(GenerationStage.Grid);
                long retainedBefore = GC.GetTotalMemory(true), start = GC.GetAllocatedBytesForCurrentThread(); var timer = Stopwatch.StartNew(); runner.RunNext(context); timer.Stop();
                long bytes = GC.GetAllocatedBytesForCurrentThread() - start, retained = GC.GetTotalMemory(true) - retainedBefore;
                Require(context.GetProgress().GetStatus(GenerationStage.Landmasses) == GenerationStageStatus.Completed, $"{size}/{seed}: {context.GetProgress().GetFailure(GenerationStage.Landmasses)}");
                var packed = (LayerData<int>)context.GetLayerData(GenerationStage.Landmasses)!; var data = LandmassData.FromLayerData(packed, grid); int[] areas = Verify(grid, data);
                int threshold = (int)Math.Ceiling(data.LandCellCount * .1), main = areas.Count(area => area >= threshold), independent = areas.Where(area => area < threshold).Sum();
                int[] major = areas.Where(area => area >= threshold).ToArray(); observedCounts.Add(main);
                var shapes = ContinentsShapeMeasurements.Measure(grid, data);
                Require(shapes.Where(shape => shape.Main).All(shape => double.IsFinite(shape.Compactness) && shape.Compactness > 0 && shape.Elongation is > 0 && double.IsFinite(shape.OutlineToHullRatio)), "Invalid shape measurement.");
                Shapes.Add(new { Size = size.ToString(), Seed = seed.ToString(), Components = shapes });
                string hash = Hash(packed); hashes.Add(hash); int[] copy = packed.ToArray(); Array.Fill(copy, 0);
                runner.RebuildFrom(context, GenerationStage.Landmasses);
                Require(context.GetLayerData(GenerationStage.Landmasses) is null && Hash(packed) == hash && data.LandCellCount == areas.Sum(), "Rebuild or copy mutation changed history.");
                runner.RunNext(context);
                Require(packed.SequenceEqual((LayerData<int>)context.GetLayerData(GenerationStage.Landmasses)!) && ReferenceEquals(prior, context.GetLayerData(GenerationStage.Tectonics)) &&
                    ReferenceEquals(gridPrior, context.GetLayerData(GenerationStage.Grid)) && context.GetProgress().GetStatus(GenerationStage.Elevation) == GenerationStageStatus.Pending, "Continents replay mutated prerequisites or ran a later layer.");
                string row = FormattableString.Invariant($"{size},{seed},{main},{areas.Length - main},{data.LandCoveragePercentage:F6},{100d * (data.LandCellCount - independent) / data.LandCellCount:F6},{100d * independent / data.LandCellCount:F6},{major.Min()},{major.Max()},{timer.Elapsed.TotalMilliseconds:F3},{bytes},{retained},{hash}");
                Measurements.Add(row); Console.WriteLine("CONTINENTS " + row);
            }
            Require(hashes.Count == 10, "Continents seed variation produced identical full results.");
        }
        Require(observedCounts.SetEquals(new[] { 2, 3, 4 }), "Declared matrix no longer covers two, three and four main continents.");
    }

    private static void Ablation()
    {
        var runner = Runner(); var context = Context(runner, MapSize.Small, 0); var grid = new HexGridData(MapSize.Small);
        var tectonics = TectonicData.FromLayerData(context.GetLayerData(GenerationStage.Tectonics)!, grid);
        LayerData<int> Generate(ContinentsProfile profile) => new ContinentsGenerator(profile).Generate(grid, tectonics, new(DeterministicStageRandom.DeriveSeed(0, GenerationStage.Landmasses)));
        var reference = Generate(new()); string hash = Hash(reference);
        (string Name, ContinentsProfile Profile)[] profiles =
        [
            ("Regions", new() { RegionWeight = 0 }), ("Motion", new() { MotionWeight = 0 }), ("Compression", new() { CompressionWeight = 0 }),
            ("Extension", new() { ExtensionWeight = 0 }), ("Shear", new() { ShearWeight = 0 }), ("Boundary", new() { BoundaryWeight = 0 }),
            ("MantlePotential", new() { PotentialWeight = 0 }), ("MantleFlow", new() { FlowWeight = 0 }), ("MantleVertical", new() { VerticalWeight = 0 }),
            ("DirectionalGrowth", new() { DirectionalGrowthWeight = 0, DirectionalDriftWeight = 0 }),
            ("BroadNoise", new() { BroadNoiseWeight = 0 }), ("CoastalNoise", new() { CoastalNoiseWeight = 0 })
        ];
        foreach (var (name, profile) in profiles)
        {
            var altered = Generate(profile); Verify(grid, LandmassData.FromLayerData(altered, grid));
            int changed = Enumerable.Range(0, grid.CellCount).Count(cell => (reference[cell + 4] > 0) != (altered[cell + 4] > 0));
            Require(changed > 0, $"Continents {name} had no membership effect.");
            Ablations.Add($"{name},{changed},{hash},{Hash(altered)}"); Console.WriteLine($"CONTINENTS ABLATION {name}: {changed} changed land/ocean cells.");
        }
    }

    private static void Failure()
    {
        // Small/1's first true attempt merges its initial groups into one main continent. Reject it intact.
        foreach (bool invalidPlacement in new[] { false, true })
        {
            bool fail = true;
            var layer = new TestLayer(GenerationStage.Landmasses, inputs =>
            {
                var grid = ((LayerData<HexGridDescriptor>)inputs.GetLayerData(GenerationStage.Grid))[0].ToGridData();
                var tectonics = TectonicData.FromLayerData(inputs.GetLayerData(GenerationStage.Tectonics), grid);
                var profile = !fail ? new ContinentsProfile() : invalidPlacement ? new() { MaximumAttempts = 1, MinimumAnchorSpacing = 16 } : new() { MaximumAttempts = 1 };
                return LayerExecutionResult.Success(new ContinentsGenerator(profile).Generate(grid, tectonics, inputs.Random));
            });
            var runner = Runner(layer); var context = Context(runner, MapSize.Small, 1); var prior = context.GetLayerData(GenerationStage.Tectonics);
            runner.RunAll(context); string failure = context.GetProgress().GetFailure(GenerationStage.Landmasses) ?? "";
            Require(context.GetProgress().GetStatus(GenerationStage.Landmasses) == GenerationStageStatus.Failed && failure.Contains("1 bounded attempts", StringComparison.Ordinal) &&
                (invalidPlacement || failure.Contains("final main components 1", StringComparison.Ordinal)) && context.GetLayerData(GenerationStage.Landmasses) is null &&
                ReferenceEquals(prior, context.GetLayerData(GenerationStage.Tectonics)) && context.GetProgress().GetStatus(GenerationStage.Elevation) == GenerationStageStatus.Pending, "Invalid Continents attempt published or altered prerequisites.");
            fail = false; runner.RunNext(context);
            Require(context.GetProgress().GetStatus(GenerationStage.Landmasses) == GenerationStageStatus.Completed, "Bounded Continents retry failed.");
        }
    }

    private static void Profiles()
    {
        foreach (var profile in new ContinentsProfile[] { new() { MinimumLandFraction = .39 }, new() { MaximumLandFraction = .46 }, new() { MaximumIslands = 7 },
            new() { MinimumContinentShare = .04 }, new() { MaximumIslandShare = .06 }, new() { MaximumAttempts = 0 }, new() { WarpFraction = double.NaN }, new() { MinimumNuclei = 1 } })
        {
            bool rejected = false; try { _ = new ContinentsGenerator(profile); } catch (ArgumentException) { rejected = true; }
            Require(rejected, "Invalid Continents profile accepted.");
        }
        bool nullRejected = false; try { _ = new ContinentsGenerator().Generate(null!, null!, null!); } catch (ArgumentNullException) { nullRejected = true; }
        Require(nullRejected, "Null Continents input accepted.");
        var runner = Runner(); var context = Context(runner, MapSize.Small, 0); var grid = new HexGridData(MapSize.Small);
        var tectonics = TectonicData.FromLayerData(context.GetLayerData(GenerationStage.Tectonics)!, grid); LayerData<int>? previous = null;
        foreach (int count in new[] { 2, 4 })
        {
            var value = new ContinentsGenerator(new() { MinimumNuclei = count, MaximumNuclei = count }).Generate(grid, tectonics, new(DeterministicStageRandom.DeriveSeed(0, GenerationStage.Landmasses)));
            Verify(grid, LandmassData.FromLayerData(value, grid)); Require(previous is null || !previous.SequenceEqual(value), "Nucleus count has no effect."); previous = value;
        }
        // Analytic regular-hex fixtures check metric meaning, including the distinction between polar edges
        // and real coastline. These contract fixtures remain test-only and are never geographic publications.
        foreach (int cell in new[] { grid.GetCellId(new(100, 50)), grid.GetCellId(new(100, 0)) })
        {
            int[] labels = Enumerable.Repeat(-1, grid.CellCount).ToArray(); labels[cell] = 1;
            var data = LandmassData.FromLayerData(LandmassData.CreateCandidate(grid, labels), grid);
            var shape = ContinentsShapeMeasurements.Measure(grid, data).Single();
            Require(shape.OutlineEdges == 6 && shape.CoastEdges == grid.GetNeighbors(cell).Count() &&
                Math.Abs(shape.Compactness - Math.PI * Math.Sqrt(3) / 6) < 1e-10 &&
                Math.Abs(shape.HullPerimeter - 6) < 1e-10 && Math.Abs(shape.HullFill - 1) < 1e-10 &&
                shape.Elongation is null && !shape.AllColumnsOccupied, "Single-hex shape metrics or polar-coast semantics changed.");
        }
    }

    internal static void WriteReports()
    {
        if (PangeaGenerationChecks.ReportDirectory is not { } directory) return;
        File.WriteAllLines(Path.Combine(directory, "continents-measurements.csv"), Measurements);
        File.WriteAllLines(Path.Combine(directory, "continents-ablations.csv"), Ablations);
        File.WriteAllText(Path.Combine(directory, "continents-components.json"), JsonSerializer.Serialize(Shapes, new JsonSerializerOptions { WriteIndented = true }));
    }
}

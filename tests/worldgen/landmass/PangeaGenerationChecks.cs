// Exercises real Pangea assembly with production Grid/Tectonics and independent component traversal.
// Records experimental performance and controlled weight ablations without freezing geographic output.
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

namespace Evolve.WorldGeneration.Landmass.Checks;

internal static class PangeaGenerationChecks
{
    internal static readonly (string Name, Action Check)[] All =
    [
        ("34 approved FIX01 worlds, exact prototype hashes, channels, topology and immutable rebuild", Matrix),
        ("controlled individual tectonic-channel ablation changes assembly", Ablation),
        ("bounded Pangea failure is atomic and retry preserves prerequisites", Failure),
        ("experimental profile validation and nucleus-count controls", Profiles)
    ];
    internal static string? ReportDirectory { get; set; }
    private static readonly List<string> Measurements =
        ["Size,Seed,LandCells,LandPercent,MainlandPercent,LandComponents,OceanComponents,ElapsedMs,AllocatedBytes,RetainedDeltaBytes,SHA256,ChannelCells"];
    private static readonly List<string> Ablations = ["Channel,ChangedLandCells,ReferenceSHA256,AblatedSHA256"];
    private static void Require(bool value, string message)
    { if (!value) throw new InvalidOperationException(message); }

    private sealed class TestLayer(GenerationStage stage, Func<GenerationLayerInputs, LayerExecutionResult> run) : IWorldGenerationLayer
    {
        public GenerationStage Stage => stage;
        public LayerExecutionResult Execute(GenerationLayerInputs inputs) => run(inputs);
    }

    private static WorldGenerationOrchestrator Runner(IWorldGenerationLayer? land = null) => new(
        new WorldGenerationLayerRegistry(Enum.GetValues<GenerationStage>().Select(stage => stage switch
        {
            GenerationStage.Grid => (IWorldGenerationLayer)new HexGridLayer(),
            GenerationStage.Tectonics => new TectonicPlatesLayer(),
            GenerationStage.Landmasses => land ?? new LandmassLayer(),
            _ => new TestLayer(stage, _ => LayerExecutionResult.Failed("Later stages are deliberately unavailable in this test."))
        })));

    private static GenerationContext Context(WorldGenerationOrchestrator runner, MapSize size, long seed)
    {
        var context = runner.CreateGeneration(new(seed, new(WorldType.Pangea, size)));
        runner.RunUntil(context, GenerationStage.Tectonics);
        Require(context.GetProgress().GetStatus(GenerationStage.Tectonics) == GenerationStageStatus.Completed, "Real tectonic prerequisites failed.");
        return context;
    }

    private static string Hash(LayerData<int> data) => Convert.ToHexString(SHA256.HashData(
        MemoryMarshal.AsBytes(data.ToArray().AsSpan())));

    // Independent BFS uses public neighbor enumeration rather than the production labeler's direction loop.
    // Counts maximal components, checks canonical minimum-ID ordering and verifies real seam adjacency.
    private static double Verify(HexGridData grid, LandmassData data)
    {
        var seen = new bool[grid.CellCount]; var queue = new Queue<int>();
        int lands = 0, oceans = 0, largest = 0, total = 0;
        for (int start = 0; start < grid.CellCount; start++)
        {
            if (seen[start]) continue;
            bool land = data.IsLand(start); int id = land ? ++lands : ++oceans;
            int count = 0; queue.Enqueue(start); seen[start] = true;
            while (queue.TryDequeue(out int cell))
            {
                count++;
                Require((land ? data.GetLandmassId(cell) : data.GetOceanId(cell)) == id, "Noncanonical or disconnected component.");
                foreach (int next in grid.GetNeighbors(cell))
                    if (!seen[next] && data.IsLand(next) == land) { seen[next] = true; queue.Enqueue(next); }
            }
            if (land) { total += count; largest = Math.Max(largest, count); }
        }
        double share = (double)largest / total;
        Require(total == data.LandCellCount && lands == data.LandmassCount && oceans == data.OceanCount &&
            data.LandCoveragePercentage >= 40 && data.LandCoveragePercentage <= 45 &&
            share >= .90 && share <= .97 && lands > 1, "Pangea distribution or topology violated.");
        return share;
    }

    private static void Matrix()
    {
        // Compact hash references come from the visually approved isolated prototype.
        // Permanent checks need neither the diagnostic projects nor their ignored output directory.
        var cases = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "pangea-fix01.csv")).Skip(1)
            .Select(line => line.Split(',')).ToArray();
        Require(cases.Length == 34 && cases.Select(row => (row[0], row[1])).Distinct().Count() == 34,
            "FIX01 references must contain all 34 distinct cases.");
        int originalChannels = 0, channelCells = 0;
        // One unmeasured real assembly warms up JIT and reusable runtime paths before measurement.
        var warm = Runner(); var warmContext = Context(warm, MapSize.Small, 42); warm.RunNext(warmContext);
        foreach (var size in Enum.GetValues<MapSize>())
        {
            var unique = new HashSet<string>(); var masks = new List<bool[]>();
            var sizeCases = cases.Where(row => Enum.Parse<MapSize>(row[0]) == size).ToArray();
            foreach (var expected in sizeCases)
            {
                long seed = long.Parse(expected[1], CultureInfo.InvariantCulture);
                var runner = Runner(); var context = Context(runner, size, seed); var grid = new HexGridData(size);
                var prior = context.GetLayerData(GenerationStage.Tectonics); var gridPrior = context.GetLayerData(GenerationStage.Grid);
                long retainedBefore = GC.GetTotalMemory(true), allocatedBefore = GC.GetAllocatedBytesForCurrentThread();
                var timer = Stopwatch.StartNew(); runner.RunNext(context); timer.Stop();
                long allocated = GC.GetAllocatedBytesForCurrentThread() - allocatedBefore;
                long retained = GC.GetTotalMemory(true) - retainedBefore;
                Require(context.GetProgress().GetStatus(GenerationStage.Landmasses) == GenerationStageStatus.Completed,
                    $"{size}/{seed}: {context.GetProgress().GetFailure(GenerationStage.Landmasses)}");
                var packed = (LayerData<int>)context.GetLayerData(GenerationStage.Landmasses)!;
                var data = LandmassData.FromLayerData(packed, grid); double share = Verify(grid, data);
                string hash = Hash(packed); unique.Add(hash); bool[] mask = Enumerable.Range(0, grid.CellCount).Select(data.IsLand).ToArray();
                Require(hash == expected[2], $"{size}/{seed}: production differs from the accepted prototype.");
                int channels = CountChannels(grid, data);
                Require(channels == int.Parse(expected[3], CultureInfo.InvariantCulture), "Narrow-channel metric changed.");
                channelCells += channels;
                originalChannels += int.Parse(expected[4], CultureInfo.InvariantCulture);
                foreach (var previous in masks)
                    Require(mask.Where((value, cell) => value != previous[cell]).Any(),
                        "Seed variation did not change geography in the declared sample.");
                masks.Add(mask);
                int[] defensive = packed.ToArray(); Array.Fill(defensive, 0);
                runner.RebuildFrom(context, GenerationStage.Landmasses);
                Require(context.GetLayerData(GenerationStage.Landmasses) is null && Hash(packed) == hash &&
                    data.LandCellCount == mask.Count(value => value), "Rebuild or consumer copy mutated history.");
                runner.RunUntil(context, GenerationStage.Landmasses);
                Require(packed.SequenceEqual((LayerData<int>)context.GetLayerData(GenerationStage.Landmasses)!) &&
                    ReferenceEquals(prior, context.GetLayerData(GenerationStage.Tectonics)) &&
                    ReferenceEquals(gridPrior, context.GetLayerData(GenerationStage.Grid)) &&
                    context.GetProgress().GetStatus(GenerationStage.Elevation) == GenerationStageStatus.Pending,
                    "Deterministic rebuild changed output, prerequisites or downstream ownership.");
                string row = FormattableString.Invariant($"{size},{seed},{data.LandCellCount},{data.LandCoveragePercentage:F6},{share * 100:F6},{data.LandmassCount},{data.OceanCount},{timer.Elapsed.TotalMilliseconds:F3},{allocated},{retained},{hash},{channels}");
                Measurements.Add(row); Console.WriteLine("PANGEA " + row);
            }
            Require(unique.Count == sizeCases.Length, "Distinct seeds produced the same complete buffer.");
        }
        Require(originalChannels == 1439 && channelCells == 25, "Approved channel totals changed.");
        Console.WriteLine($"FIX01 34/34 prototype hashes match; narrow channel cells {originalChannels}->{channelCells}.");
    }

    // Counts ocean cells touching both the final dominant component and a secondary island.
    // This diagnostic metric is not a rule rejecting every naturally narrow strait.
    private static int CountChannels(HexGridData grid, LandmassData data)
    {
        var areas = new int[data.LandmassCount + 1];
        for (int cell = 0; cell < grid.CellCount; cell++) if (data.IsLand(cell)) areas[data.GetLandmassId(cell)]++;
        int main = Array.IndexOf(areas, areas.Max()), count = 0;
        for (int cell = 0; cell < grid.CellCount; cell++)
        {
            if (data.IsLand(cell)) continue;
            bool mainland = false, island = false;
            foreach (int next in grid.GetNeighbors(cell))
                if (data.IsLand(next))
                { if (data.GetLandmassId(next) == main) mainland = true; else island = true; }
            if (mainland && island) count++;
        }
        return count;
    }

    private static void Ablation()
    {
        var runner = Runner(); var context = Context(runner, MapSize.Small, 0); var grid = new HexGridData(MapSize.Small);
        var tectonics = TectonicData.FromLayerData(context.GetLayerData(GenerationStage.Tectonics)!, grid);
        LayerData<int> Generate(PangeaProfile profile) => new PangeaGenerator(profile).Generate(grid, tectonics,
            new(DeterministicStageRandom.DeriveSeed(0, GenerationStage.Landmasses)));
        var reference = Generate(new()); string hash = Hash(reference);
        (string Name, PangeaProfile Profile)[] profiles =
        [
            ("Regions", new() { RegionWeight = 0 }), ("Motion", new() { MotionWeight = 0 }),
            ("Compression", new() { CompressionWeight = 0 }), ("Extension", new() { ExtensionWeight = 0 }),
            ("Shear", new() { ShearWeight = 0 }), ("Boundary distance", new() { BoundaryWeight = 0 }),
            ("Mantle potential", new() { PotentialWeight = 0 }), ("Mantle flow", new() { FlowWeight = 0 }),
            ("Mantle vertical", new() { VerticalWeight = 0 })
        ];
        foreach (var (name, profile) in profiles)
        {
            var altered = Generate(profile); Verify(grid, LandmassData.FromLayerData(altered, grid));
            int changes = Enumerable.Range(0, grid.CellCount).Count(cell => (reference[cell + 4] > 0) != (altered[cell + 4] > 0));
            Require(changes > 0, $"Ablating {name} had no land/ocean effect.");
            Ablations.Add($"{name},{changes},{hash},{Hash(altered)}"); Console.WriteLine($"ABLATION {name}: {changes} changed land/ocean cells.");
        }
    }

    private static void Failure()
    {
        bool fail = true;
        var layer = new TestLayer(GenerationStage.Landmasses, inputs =>
        {
            var grid = ((LayerData<HexGridDescriptor>)inputs.GetLayerData(GenerationStage.Grid))[0].ToGridData();
            var tectonics = TectonicData.FromLayerData(inputs.GetLayerData(GenerationStage.Tectonics), grid);
            var profile = fail ? new PangeaProfile { MaximumAttempts = 1, AssemblyBudgetFraction = .000001 } : new();
            return LayerExecutionResult.Success(new PangeaGenerator(profile).Generate(grid, tectonics, inputs.Random));
        });
        var runner = Runner(layer); var context = Context(runner, MapSize.Small, -1);
        var prior = context.GetLayerData(GenerationStage.Tectonics);
        runner.RunAll(context);
        Require(context.GetProgress().GetStatus(GenerationStage.Landmasses) == GenerationStageStatus.Failed &&
            context.GetProgress().GetFailure(GenerationStage.Landmasses)!.Contains("1 bounded attempts", StringComparison.Ordinal) &&
            context.GetLayerData(GenerationStage.Landmasses) is null && ReferenceEquals(prior, context.GetLayerData(GenerationStage.Tectonics)) &&
            context.GetProgress().GetStatus(GenerationStage.Elevation) == GenerationStageStatus.Pending, "Bounded failure leaked a candidate.");
        fail = false; runner.RunNext(context);
        Require(context.GetProgress().GetStatus(GenerationStage.Landmasses) == GenerationStageStatus.Completed, "Pangea retry failed.");
    }

    private static void Profiles()
    {
        foreach (var profile in new PangeaProfile[] { new() { MinimumLandFraction = .39 }, new() { MaximumLandFraction = .46 },
            new() { MotionWeight = double.NaN }, new() { MaximumAttempts = 0 }, new() { MinimumNuclei = 2 } })
        {
            bool rejected = false;
            try { _ = new PangeaGenerator(profile); } catch (ArgumentException) { rejected = true; }
            Require(rejected, "Invalid experimental profile accepted.");
        }
        var runner = Runner(); var context = Context(runner, MapSize.Small, 1); var grid = new HexGridData(MapSize.Small);
        var tectonics = TectonicData.FromLayerData(context.GetLayerData(GenerationStage.Tectonics)!, grid);
        LayerData<int>? previous = null;
        foreach (int count in new[] { 3, 6 })
        {
            var packed = new PangeaGenerator(new() { MinimumNuclei = count, MaximumNuclei = count }).Generate(grid, tectonics,
                new(DeterministicStageRandom.DeriveSeed(1, GenerationStage.Landmasses)));
            Verify(grid, LandmassData.FromLayerData(packed, grid));
            Require(previous is null || !previous.SequenceEqual(packed), "Nucleus control has no effect."); previous = packed;
        }
    }

    internal static void WriteReports()
    {
        if (ReportDirectory is null) return;
        Directory.CreateDirectory(ReportDirectory);
        File.WriteAllLines(Path.Combine(ReportDirectory, "pangea-measurements.csv"), Measurements);
        File.WriteAllLines(Path.Combine(ReportDirectory, "pangea-ablation.csv"), Ablations);
        File.WriteAllText(Path.Combine(ReportDirectory, "environment.txt"),
            $"Runtime={RuntimeInformation.FrameworkDescription}\nOS={RuntimeInformation.OSDescription}\nArchitecture={RuntimeInformation.ProcessArchitecture}\n" +
            $"Processor={Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER")}\nLogicalProcessors={Environment.ProcessorCount}\n" +
            "Warmup=one Small seed 42 Grid/Tectonics/Pangea execution\nMeasurement=one isolated Pangea RunNext per case after prerequisites; Stopwatch and thread allocations; forced-GC retained delta\n" +
            "Harness=includes CORE publication and timer allocation, excludes independent BFS, hashing, fixture construction and replay\nNo hardware-independent threshold or peak-memory claim\n");
    }
}

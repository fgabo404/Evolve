// Verifies the real approved Archipelagos executor against exact references and an expanded seed matrix.
// Independently checks cylindrical components, immutable rebuilding, bounded failure and measured generation costs.
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Reflection;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

namespace Evolve.WorldGeneration.Landmass.Checks;

internal static class ArchipelagosGenerationChecks
{
    internal static readonly (string Name, Action Check)[] All =
    [
        ("30 Archipelagos worlds, 28 unchanged hashes, residual coverage and immutable replay", Matrix),
        ("residual coast growth respects component caps, holes, exhaustion and CORE atomicity", ResidualContracts),
        ("Archipelagos rejects null and mismatched inputs without consuming the stage stream", InvalidInputs)
    ];
    private static readonly List<string> Rows = ["Size,Seed,Status,LandPct,Components,LargestShare,TinyUnder8,EnclosedOceans,CompressionEnrichment,ElapsedMs,AllocatedBytes,SHA256,Failure"];
    private static void Require(bool condition, string why) { if (!condition) throw new InvalidOperationException(why); }
    private sealed class Unavailable(GenerationStage stage) : IWorldGenerationLayer
    { public GenerationStage Stage => stage; public LayerExecutionResult Execute(GenerationLayerInputs inputs) => LayerExecutionResult.Failed("Later stage unavailable."); }
    private static WorldGenerationOrchestrator Runner(IWorldGenerationLayer? land = null) => new(new WorldGenerationLayerRegistry(Enum.GetValues<GenerationStage>().Select(stage => stage switch
    { GenerationStage.Grid => (IWorldGenerationLayer)new HexGridLayer(), GenerationStage.Tectonics => new TectonicPlatesLayer(), GenerationStage.Landmasses => land ?? new LandmassLayer(), _ => new Unavailable(stage) })));
    private static GenerationContext Context(WorldGenerationOrchestrator runner, MapSize size, long seed)
    {
        var context = runner.CreateGeneration(new(seed, new(WorldType.Archipelagos, size)));
        runner.RunUntil(context, GenerationStage.Tectonics);
        Require(context.GetProgress().GetStatus(GenerationStage.Tectonics) == GenerationStageStatus.Completed, "Archipelagos prerequisites failed.");
        return context;
    }
    private static string Hash(LayerData<int> data) => Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(data.ToArray().AsSpan())));

    // Independent public-neighbor BFS includes the periodic seam and missing polar neighbors.
    private static (int[] Land, int Enclosed) Components(HexGridData grid, LandmassData data)
    {
        var seen = new bool[grid.CellCount]; var queue = new Queue<int>();
        var areas = new List<int>(); var oceans = new List<(int Count, bool Polar)>(); int landId = 0, oceanId = 0;
        for (int start = 0; start < grid.CellCount; start++)
        {
            if (seen[start]) continue;
            bool land = data.IsLand(start), polar = false; int id = land ? ++landId : ++oceanId, count = 0;
            seen[start] = true; queue.Enqueue(start);
            while (queue.TryDequeue(out int cell))
            {
                count++; int row = grid.GetOffset(cell).Row; polar |= row == 0 || row == grid.Rows - 1;
                Require((land ? data.GetLandmassId(cell) : data.GetOceanId(cell)) == id, "Noncanonical or disconnected component.");
                foreach (int next in grid.GetNeighbors(cell))
                    if (!seen[next] && data.IsLand(next) == land) { seen[next] = true; queue.Enqueue(next); }
                Require(data.IsCoastal(cell) == grid.GetNeighbors(cell).Any(next => data.IsLand(next) != land), "Coast/seam query differs from real topology.");
            }
            if (land) areas.Add(count); else oceans.Add((count, polar));
        }
        Require(landId == data.LandmassCount && oceanId == data.OceanCount && areas.Sum() == data.LandCellCount, "Component metadata mismatch.");
        return (areas.ToArray(), oceans.OrderByDescending(item => item.Count).Skip(1).Count(item => !item.Polar));
    }

    private static void Matrix()
    {
        var references = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "archipelagos-c3.csv")).Skip(1).Select(line => line.Split(',')).ToArray();
        Require(references.Length == 15, "Expected fifteen approved references.");
        var baselines = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "archipelagos-c3-baseline.csv")).Skip(1).Select(line => line.Split(',')).ToArray();
        Require(baselines.Length == 28, "Expected 28 original successful buffers.");
        int matched = 0, unchanged = 0; var failures = new List<string>();
        // Explicit, non-adaptive matrix: original fifteen followed by five additional seeds per size.
        long[] seeds = [-1560842622393740912, 0, 17, -1, 42, long.MinValue, long.MaxValue, 1, 2, 8675309];
        var warm = Runner(); var warmContext = Context(warm, MapSize.Small, 42); warm.RunNext(warmContext);
        foreach (var size in Enum.GetValues<MapSize>()) foreach (long seed in seeds)
        {
            var runner = Runner(); var context = Context(runner, size, seed); var grid = new HexGridData(size);
            var prior = context.GetLayerData(GenerationStage.Tectonics); var gridPrior = context.GetLayerData(GenerationStage.Grid);
            var tectonics = TectonicData.FromLayerData(prior!, grid);
            long start = GC.GetAllocatedBytesForCurrentThread(); var timer = Stopwatch.StartNew(); runner.RunNext(context); timer.Stop();
            long allocated = GC.GetAllocatedBytesForCurrentThread() - start;
            var status = context.GetProgress().GetStatus(GenerationStage.Landmasses);
            if (status != GenerationStageStatus.Completed)
            {
                string failure = context.GetProgress().GetFailure(GenerationStage.Landmasses) ?? "Missing failure diagnostic.";
                Require(status == GenerationStageStatus.Failed && context.GetLayerData(GenerationStage.Landmasses) is null &&
                    ReferenceEquals(prior, context.GetLayerData(GenerationStage.Tectonics)) && ReferenceEquals(gridPrior, context.GetLayerData(GenerationStage.Grid)) &&
                    context.GetProgress().GetStatus(GenerationStage.Elevation) == GenerationStageStatus.Pending, "Failure published partial data or changed prerequisites.");
                runner.RunAll(context);
                Require(context.GetLayerData(GenerationStage.Landmasses) is null && failure == context.GetProgress().GetFailure(GenerationStage.Landmasses), "Failed retry was not deterministic/atomic.");
                failures.Add($"{size}/{seed}: {failure}");
                Rows.Add(FormattableString.Invariant($"{size},{seed},Failed,,,,,,,{timer.Elapsed.TotalMilliseconds:F3},{allocated},,{failure.Replace(',', ';')}"));
                Console.WriteLine($"ARCHIPELAGOS FAILED {size}/{seed}: {failure}");
                continue;
            }
            var packed = (LayerData<int>)context.GetLayerData(GenerationStage.Landmasses)!;
            var data = LandmassData.FromLayerData(packed, grid); var components = Components(grid, data);
            Require(data.LandCoveragePercentage is >= 35 and <= 40 && components.Enclosed == 0, "Coverage/perforation contract failed.");
            var stream = new DeterministicStageRandom(DeterministicStageRandom.DeriveSeed(seed, GenerationStage.Landmasses)); stream.NextUInt64();
            int target = (int)Math.Round(grid.CellCount * (.35 + (stream.NextUInt64() >> 11) * (1d / (1UL << 53)) * (.40 - .35)));
            Require(components.Land.Max() <= Math.Floor(target * .10), "Approved island component cap exceeded.");
            string hash = Hash(packed);
            var known = references.SingleOrDefault(row => row[0] == size.ToString() && row[1] == seed.ToString(CultureInfo.InvariantCulture));
            if (known is not null) { Require(hash == known[2], "Approved C/1.80 hash changed."); matched++; }
            var original = baselines.SingleOrDefault(row => row[0] == size.ToString() && row[1] == seed.ToString(CultureInfo.InvariantCulture));
            if (original is not null) { Require(hash == original[2], "An originally successful buffer changed."); unchanged++; }
            double totalCompression = Enumerable.Range(0, grid.CellCount).Sum(cell => (double)tectonics.GetInfluence(cell).Compression);
            double landCompression = Enumerable.Range(0, grid.CellCount).Where(data.IsLand).Sum(cell => (double)tectonics.GetInfluence(cell).Compression);
            double enrichment = landCompression / data.LandCellCount / (totalCompression / grid.CellCount);
            int[] copy = packed.ToArray(); Array.Fill(copy, 0);
            runner.RebuildFrom(context, GenerationStage.Landmasses);
            Require(context.GetLayerData(GenerationStage.Landmasses) is null && Hash(packed) == hash && data.LandCellCount == components.Land.Sum(), "Rebuild/copy mutation changed historical data.");
            runner.RunNext(context);
            Require(packed.SequenceEqual((LayerData<int>)context.GetLayerData(GenerationStage.Landmasses)!) &&
                ReferenceEquals(prior, context.GetLayerData(GenerationStage.Tectonics)) && ReferenceEquals(gridPrior, context.GetLayerData(GenerationStage.Grid)) &&
                context.GetProgress().GetStatus(GenerationStage.Elevation) == GenerationStageStatus.Pending, "Replay changed prerequisites or advanced later stages.");
            string row = FormattableString.Invariant($"{size},{seed},Completed,{data.LandCoveragePercentage:F6},{components.Land.Length},{components.Land.Max() / (double)data.LandCellCount:F9},{components.Land.Count(area => area < 8)},{components.Enclosed},{enrichment:F6},{timer.Elapsed.TotalMilliseconds:F3},{allocated},{hash},");
            Rows.Add(row); Console.WriteLine("ARCHIPELAGOS " + row);
        }
        Require(matched == 15, $"Only {matched}/15 approved results reproduced.");
        Require(unchanged == 28, $"Only {unchanged}/28 original successful buffers reproduced.");
        Require(failures.Count == 0, $"Expanded matrix has {failures.Count}/30 coverage failures; technical acceptance is blocked. " + string.Join(" | ", failures));
    }

    // Reflection is restricted to this private pure recovery seam, avoiding public configuration/mutation hooks.
    private static LayerData<int>? Recover(HexGridData grid, LayerData<int> source) =>
        (LayerData<int>?)typeof(ArchipelagosGenerator).GetMethod("RecoverResidual", BindingFlags.NonPublic | BindingFlags.Instance)!
            .Invoke(new ArchipelagosGenerator(), [grid, source, 7000, Enumerable.Repeat(1d, grid.CellCount).ToArray(), Enumerable.Repeat(1d, grid.CellCount * 6).ToArray()]);

    private sealed class RecoveryFixture(Func<LayerData<int>?> recover) : IWorldGenerationLayer
    {
        public GenerationStage Stage => GenerationStage.Landmasses;
        public LayerExecutionResult Execute(GenerationLayerInputs inputs) => recover() is { } data
            ? LayerExecutionResult.Success(data) : LayerExecutionResult.Failed("Controlled residual budget exhausted.");
    }

    private static void ResidualContracts()
    {
        var grid = new HexGridData(MapSize.Small);
        LayerData<int> Stripes(int bands, params int[] removed)
        {
            bool Land(int cell) { var offset = grid.GetOffset(cell); return offset.Column < bands * 20 && offset.Column % 20 < 7 && !removed.Contains(cell); }
            var labels = new int[grid.CellCount]; var queue = new Queue<int>(); int lands = 0, oceans = 0;
            for (int start = 0; start < grid.CellCount; start++)
            {
                if (labels[start] != 0) continue;
                bool land = Land(start); int label = land ? ++lands : --oceans;
                labels[start] = label; queue.Enqueue(start);
                while (queue.TryDequeue(out int cell)) foreach (int next in grid.GetNeighbors(cell))
                    if (labels[next] == 0 && Land(next) == land) { labels[next] = label; queue.Enqueue(next); }
            }
            return LandmassData.CreateCandidate(grid, labels);
        }
        int corner = grid.GetCellId(new(0, 0));
        // Nine saturated bands permit no completion; one deficient band permits private progress but still exhausts.
        foreach (var source in new[] { Stripes(9), Stripes(9, corner) })
        {
            string before = Hash(source);
            Require(Recover(grid, source) is null && Hash(source) == before, "Residual exhaustion returned partial data or mutated its source.");
        }
        var completable = Stripes(10, corner); string originalHash = Hash(completable);
        var complete = Recover(grid, completable)!; var completeView = LandmassData.FromLayerData(complete, grid);
        Require(completeView.LandCellCount == 7000 && Components(grid, completeView).Land.Max() == 700 &&
            complete.SequenceEqual(Recover(grid, completable)!) && Hash(completable) == originalHash,
            "Residual completion exceeded the cap/budget, changed replay or source.");
        // A deliberately enclosed ocean must be rejected, never filled to repair coverage.
        var perforated = Stripes(10, corner, grid.GetCellId(new(3, 50)));
        Require(Components(grid, LandmassData.FromLayerData(perforated, grid)).Enclosed == 1 && Recover(grid, perforated) is null,
            "Residual growth accepted or filled an existing perforation.");
        bool fail = true; var incomplete = Stripes(9, corner);
        var runner = Runner(new RecoveryFixture(() => Recover(grid, fail ? incomplete : completable)));
        var context = Context(runner, MapSize.Small, 0); var prior = context.GetLayerData(GenerationStage.Tectonics);
        runner.RunAll(context);
        Require(context.GetProgress().GetStatus(GenerationStage.Landmasses) == GenerationStageStatus.Failed &&
            context.GetLayerData(GenerationStage.Landmasses) is null && ReferenceEquals(prior, context.GetLayerData(GenerationStage.Tectonics)) &&
            context.GetProgress().GetStatus(GenerationStage.Elevation) == GenerationStageStatus.Pending, "Incomplete residual growth escaped CORE atomicity.");
        fail = false; runner.RunNext(context);
        Require(complete.SequenceEqual((LayerData<int>)context.GetLayerData(GenerationStage.Landmasses)!) && ReferenceEquals(prior, context.GetLayerData(GenerationStage.Tectonics)), "Residual retry failed or changed prerequisites.");
    }

    private static void InvalidInputs()
    {
        var generator = new ArchipelagosGenerator();
        try { generator.Generate(null!, null!, null!); throw new InvalidOperationException("Null input accepted."); } catch (ArgumentNullException) { }
        var runner = Runner(); var context = Context(runner, MapSize.Small, 0); var grid = new HexGridData(MapSize.Small);
        var tectonics = TectonicData.FromLayerData(context.GetLayerData(GenerationStage.Tectonics)!, grid);
        var random = new DeterministicStageRandom(1); var expected = new DeterministicStageRandom(1);
        try { generator.Generate(new HexGridData(MapSize.Medium), tectonics, random); throw new InvalidOperationException("Mismatched inputs accepted."); } catch (ArgumentException) { }
        Require(random.NextUInt64() == expected.NextUInt64(), "Invalid input consumed deterministic stream.");
    }

    internal static void WriteReports()
    {
        if (PangeaGenerationChecks.ReportDirectory is { } directory) File.WriteAllLines(Path.Combine(directory, "archipelagos-measurements.csv"), Rows);
    }
}

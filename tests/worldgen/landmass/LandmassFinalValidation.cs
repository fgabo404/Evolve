// Runs the fixed 900-world expansion and the 94 approved references through actual production layers and CORE.
// Separates warmed generation timings from independent topology checks, private-method probes and deterministic replay.
using System.Buffers.Binary;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

namespace Evolve.WorldGeneration.Landmass.Checks;

internal static class LandmassFinalValidation
{
    private sealed record Case(WorldType Type, MapSize Size, long Seed, string Expected = "");
    private sealed record Row(string Type, string Size, string Seed, bool Reference, string Status, bool Valid,
        double Ms, long AllocatedBytes, int Attempts, bool Recovery, int IslandRecoveryCalls, int ResidualCells,
        double LandPct, int Components, int LargestCells, int EnclosedOceans, double GlobalOceanMs, long GlobalOceanBytes,
        bool IncrementalFullRejects, int Fallbacks, int NucleusViolations, string SHA256, string Failure, string Errors);
    private sealed class Missing(GenerationStage stage) : IWorldGenerationLayer
    { public GenerationStage Stage => stage; public LayerExecutionResult Execute(GenerationLayerInputs inputs) => LayerExecutionResult.Failed("Later stages remain unavailable in final checks."); }
    internal static WorldGenerationOrchestrator Runner() => new(new WorldGenerationLayerRegistry(Enum.GetValues<GenerationStage>().Select(stage => stage switch
    { GenerationStage.Grid => (IWorldGenerationLayer)new HexGridLayer(), GenerationStage.Tectonics => new TectonicPlatesLayer(), GenerationStage.Landmasses => new LandmassLayer(), _ => new Missing(stage) })));
    private static void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
    internal static string Hash<T>(LayerData<T> data) where T : unmanaged => Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(data.ToArray().AsSpan())));
    private static readonly JsonSerializerOptions Json = new() { WriteIndented = true };

    internal static int Run(string[] args)
    {
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture; CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;
            Require(args.Length is 1 or 2 && (args.Length == 1 || args[1] == "--smoke"), "Usage: --final-validation <new-directory> [--smoke]");
            Require(!Directory.Exists(args[0]), "Choose a NEW final-validation directory.");
            string destination = Path.GetFullPath(args[0]); Directory.CreateDirectory(destination); bool smoke = args.Length == 2;
            var references = References().ToArray(); Require(references.Length == 94, "Expected 94 existing approved references.");
            // Fix this domain/index scheme before inspecting outcomes: never filter or replace a seed by geography.
            long[] seeds = Enumerable.Range(0, 100).Select(index => BinaryPrimitives.ReadInt64LittleEndian(SHA256.HashData(Encoding.UTF8.GetBytes($"Evolve/WG-02-D/fixed-seed/{index:D3}")))).ToArray();
            Require(seeds.Distinct().Count() == 100 && !seeds.Any(seed => references.Any(item => item.Seed == seed)), "Seed collision; stop instead of choosing another outcome.");
            File.WriteAllLines(Path.Combine(destination, "seeds.csv"), new[] { "Index,Seed" }.Concat(seeds.Select((seed, index) => $"{index},{seed}")));
            var types = new[] { WorldType.Pangea, WorldType.Continents, WorldType.Archipelagos };
            var expanded = from type in types from size in Enum.GetValues<MapSize>() from seed in (smoke ? seeds.Take(1) : seeds) select new Case(type, size, seed);
            var cases = (smoke ? expanded : references.Concat(expanded)).ToArray();
            File.WriteAllText(Path.Combine(destination, "environment.json"), JsonSerializer.Serialize(new
            {
                Baseline = "cb0584f7d6624f629dc08cf0dd23dfa581a421ad", Production = "191b834a188d4f4be62e02ecb13a283c8c278307", Smoke = smoke,
                Runtime = RuntimeInformation.FrameworkDescription, OS = RuntimeInformation.OSDescription, Architecture = RuntimeInformation.ProcessArchitecture.ToString(),
                Processor = Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER"), LogicalProcessors = Environment.ProcessorCount,
                Warmup = "One complete Small/42 execution per production generator, followed by its probe and exact-buffer comparison.",
                Timing = "Serial warmed RunNext only; includes LandmassLayer prerequisite reading/CORE publication. Excludes Grid/Tectonics generation, probe/replay, BFS, hashing, files and summary. Current-thread cumulative allocations, not peak/retained/GPU memory.",
                Quantiles = "Type-7 linear interpolation; all predetermined cases including failures; one sample per case; no hardware-independent acceptance thresholds."
            }, Json));
            File.WriteAllText(Path.Combine(destination, "topology-fixtures.json"), JsonSerializer.Serialize(LandmassFinalOracle.TopologyFixtures(), Json));
            // Prove instrumentation can replay real production before starting the large timed matrix.
            foreach (var type in types)
            {
                var runner = Runner(); var context = runner.CreateGeneration(new(42, new(type, MapSize.Small))); runner.RunUntil(context, GenerationStage.Landmasses);
                Require(context.GetLayerData(GenerationStage.Landmasses) is LayerData<int>, "Warm-up production failed.");
                var grid = new HexGridData(MapSize.Small); var tectonics = TectonicData.FromLayerData(context.GetLayerData(GenerationStage.Tectonics)!, grid);
                var trace = LandmassFinalProbe.Trace(type, grid, tectonics, DeterministicStageRandom.DeriveSeed(42, GenerationStage.Landmasses));
                Require(trace.Output is not null && trace.Output.SequenceEqual((LayerData<int>)context.GetLayerData(GenerationStage.Landmasses)!), "Diagnostic instrumentation differs from actual production: " + trace.Error);
                if (type == WorldType.Pangea)
                    File.WriteAllText(Path.Combine(destination, "instrumentation-selftest.json"), JsonSerializer.Serialize(LandmassFinalProbe.VerifyFallbackCounter(grid, tectonics), Json));
            }
            var rows = new List<Row>();
            using var details = new StreamWriter(Path.Combine(destination, "details.jsonl"), false, new UTF8Encoding(false));
            foreach (var item in cases)
            {
                var runner = Runner(); var context = runner.CreateGeneration(new(item.Seed, new(item.Type, item.Size)));
                runner.RunUntil(context, GenerationStage.Tectonics);
                var grid = new HexGridData(item.Size); var gridBuffer = context.GetLayerData(GenerationStage.Grid);
                var tectonicBuffer = context.GetLayerData(GenerationStage.Tectonics) as LayerData<uint>;
                Require(gridBuffer is not null && tectonicBuffer is not null, "Real prerequisites failed before matrix Landmass execution.");
                string sourceHash = Hash(tectonicBuffer!); var tectonics = TectonicData.FromLayerData(tectonicBuffer!, grid);
                long allocation = GC.GetAllocatedBytesForCurrentThread(); var clock = Stopwatch.StartNew(); runner.RunNext(context); clock.Stop();
                allocation = GC.GetAllocatedBytesForCurrentThread() - allocation;
                string status = context.GetProgress().GetStatus(GenerationStage.Landmasses).ToString(); string failure = context.GetProgress().GetFailure(GenerationStage.Landmasses) ?? "";
                var output = context.GetLayerData(GenerationStage.Landmasses) as LayerData<int>; var errors = new List<string>();
                var probeClock = Stopwatch.StartNew();
                var trace = LandmassFinalProbe.Trace(item.Type, grid, tectonics, DeterministicStageRandom.DeriveSeed(item.Seed, GenerationStage.Landmasses)); probeClock.Stop();
                if ((output is null) != (trace.Output is null) || output is not null && !output.SequenceEqual(trace.Output!)) errors.Add("Diagnostic replay differs from production.");
                if (output is null && failure != trace.Error) errors.Add("Failure replay differs: " + trace.Error);
                FinalWorldMetrics? metrics = output is null ? null : LandmassFinalOracle.Measure(grid, output, item.Type == WorldType.Archipelagos);
                if (metrics is not null) errors.AddRange(LandmassFinalOracle.GeographicErrors(item.Type, metrics, trace.Target));
                string hash = output is null ? "" : Hash(output);
                if (item.Expected.Length > 0 && hash != item.Expected) errors.Add("Approved reference hash changed.");
                Require(ReferenceEquals(gridBuffer, context.GetLayerData(GenerationStage.Grid)) && ReferenceEquals(tectonicBuffer, context.GetLayerData(GenerationStage.Tectonics)) && sourceHash == Hash(tectonicBuffer!), "Production/probe mutated prerequisites.");
                Require(context.GetProgress().GetStatus(GenerationStage.Elevation) == GenerationStageStatus.Pending, "A future stage was executed.");
                if (output is null)
                {
                    Require(status == "Failed", "Missing output without Failed state."); runner.RunNext(context);
                    Require(context.GetLayerData(GenerationStage.Landmasses) is null && context.GetProgress().GetFailure(GenerationStage.Landmasses) == failure, "Retry published partial data or changed failure.");
                }
                else
                {
                    int[] external = output.ToArray(); Array.Clear(external); Require(Hash(output) == hash, "External copy changed publication.");
                    runner.RebuildFrom(context, GenerationStage.Landmasses);
                    Require(context.GetLayerData(GenerationStage.Landmasses) is null && Hash(output) == hash, "Rebuild changed historical publication.");
                    if (item.Seed == seeds[0])
                    { runner.RunNext(context); Require(context.GetLayerData(GenerationStage.Landmasses) is LayerData<int> replay && replay.SequenceEqual(output), "Actual CORE rebuild differs."); }
                }
                Require(ReferenceEquals(gridBuffer, context.GetLayerData(GenerationStage.Grid)) && ReferenceEquals(tectonicBuffer, context.GetLayerData(GenerationStage.Tectonics)), "Retry/rebuild replaced prerequisites.");
                var row = new Row(item.Type.ToString(), item.Size.ToString(), item.Seed.ToString(CultureInfo.InvariantCulture), item.Expected.Length > 0, status,
                    output is not null && errors.Count == 0, clock.Elapsed.TotalMilliseconds, allocation, trace.Attempts,
                    trace.Residual || trace.IslandRecoveries > 0 || trace.Attempts > 1, trace.IslandRecoveries, trace.ResidualCells,
                    metrics?.LandPct ?? 0, metrics?.LandAreas.Length ?? 0, metrics?.LandAreas.FirstOrDefault() ?? 0,
                    metrics?.EnclosedOceans ?? -1, metrics?.GlobalOceanMs ?? 0, metrics?.GlobalOceanBytes ?? 0,
                    metrics?.IncrementalFullRejects ?? false, trace.Nuclei.Sum(nucleus => nucleus.Fallbacks), trace.Nuclei.Count(nucleus => nucleus.Violates),
                    hash, failure, string.Join(" | ", errors));
                rows.Add(row);
                details.WriteLine(JsonSerializer.Serialize(new { Case = row, ProbeMs = probeClock.Elapsed.TotalMilliseconds, Probe = trace, Metrics = metrics })); details.Flush();
                WriteCsv(Path.Combine(destination, "worlds.csv"), rows);
                Console.WriteLine($"FINAL {rows.Count}/{cases.Length} {item.Type}/{item.Size}/{item.Seed}: {status}; valid={row.Valid}; attempts={row.Attempts}; {row.Ms:F1}ms {row.Failure} {row.Errors}");
            }
            var summaries = rows.Where(row => !row.Reference).GroupBy(row => (row.Type, row.Size)).Select(group => new
            {
                group.Key.Type, group.Key.Size, Count = group.Count(), Valid = group.Count(row => row.Valid), GenerationFailures = group.Count(row => row.Status == "Failed"),
                InvalidPublished = group.Count(row => row.Status == "Completed" && !row.Valid), MeanMs = group.Average(row => row.Ms), MedianMs = Quantile(group.Select(row => row.Ms), .5),
                P95Ms = Quantile(group.Select(row => row.Ms), .95), MaximumMs = group.Max(row => row.Ms), MeanAllocatedBytes = group.Average(row => (double)row.AllocatedBytes),
                MaximumAllocatedBytes = group.Max(row => row.AllocatedBytes), MeanAttempts = group.Average(row => row.Attempts), MaximumAttempts = group.Max(row => row.Attempts),
                RecoveryWorlds = group.Count(row => row.Recovery), ResidualCells = group.Sum(row => row.ResidualCells), NucleusFallbacks = group.Sum(row => row.Fallbacks),
                NucleusViolationAttempts = group.Sum(row => row.NucleusViolations), GlobalOceanMeanMs = group.Where(row => row.Status == "Completed").Select(row => row.GlobalOceanMs).DefaultIfEmpty().Average(),
                IncrementalGlobalDisagreements = group.Count(row => row.Status == "Completed" && row.IncrementalFullRejects != (row.EnclosedOceans > 0)),
                WorstCases = group.OrderByDescending(row => row.Ms).Take(3).Select(row => new { row.Seed, row.Ms, row.Attempts, row.AllocatedBytes }),
                Failures = group.Where(row => !row.Valid).Select(row => new { row.Seed, row.Status, row.Failure, row.Errors })
            }).ToArray();
            File.WriteAllText(Path.Combine(destination, "summary.json"), JsonSerializer.Serialize(summaries, Json));
            int invalid = rows.Count(row => !row.Valid);
            Console.WriteLine($"FINAL COMPLETE: {rows.Count} recorded, {rows.Count(row => row.Reference)} approved references, {invalid} unsuccessful/invalid; no case replaced.");
            // Exit 3 means the investigation completed but the geography matrix did not fully pass.
            return invalid == 0 ? 0 : 3;
        }
        catch (Exception exception) { Console.Error.WriteLine(exception); return 1; }
    }

    private static IEnumerable<Case> References()
    {
        foreach (var (type, file) in new[] { (WorldType.Pangea, "tests/worldgen/landmass/pangea-fix01.csv"),
            (WorldType.Continents, "output/continents-c2/headless-verified/continents-measurements.csv"),
            (WorldType.Archipelagos, "output/archipelagos-compression-c3/integration/results/measurements.csv") })
        {
            string[] lines = File.ReadAllLines(file); string[] names = lines[0].Split(','); int hash = Array.IndexOf(names, "SHA256");
            foreach (string line in lines.Skip(1)) { string[] fields = line.Split(','); yield return new(type, Enum.Parse<MapSize>(fields[0]), long.Parse(fields[1], CultureInfo.InvariantCulture), fields[hash]); }
        }
    }
    private static double Quantile(IEnumerable<double> values, double q)
    { double[] ordered = values.Order().ToArray(); double position = (ordered.Length - 1) * q; int lower = (int)Math.Floor(position); return ordered[lower] + (position - lower) * (ordered[(int)Math.Ceiling(position)] - ordered[lower]); }
    private static void WriteCsv(string path, List<Row> rows)
    {
        var properties = typeof(Row).GetProperties();
        string Quote(object? value) => "\"" + (Convert.ToString(value, CultureInfo.InvariantCulture) ?? "").Replace("\"", "\"\"") + "\"";
        File.WriteAllLines(path, new[] { string.Join(',', properties.Select(property => Quote(property.Name))) }.Concat(rows.Select(row => string.Join(',', properties.Select(property => Quote(property.GetValue(row)))))));
    }
}

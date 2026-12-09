// Compares isolated structural variants against actual production v0.0.65 using the same real tectonic inputs.
// Records failures, deterministic replays, exact baseline buffers and representative diagnostic images through CORE.
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;
using ExperimentGenerator = Evolve.Experimental.Structural.ArchipelagosGenerator;

namespace Evolve.Experimental.Structural;

internal static class StructuralExperimentEntryPoint
{
    private sealed class Unavailable(GenerationStage stage) : IWorldGenerationLayer
    { public GenerationStage Stage => stage; public LayerExecutionResult Execute(GenerationLayerInputs inputs) => LayerExecutionResult.Failed("Later stage unavailable."); }
    private sealed class ExperimentLayer : IWorldGenerationLayer
    {
        internal ArchipelagosProfile? Profile;
        internal ExperimentGenerator? Generator;
        public GenerationStage Stage => GenerationStage.Landmasses;
        public LayerExecutionResult Execute(GenerationLayerInputs inputs)
        {
            if (Profile is null) return new LandmassLayer().Execute(inputs);
            var grid = ((LayerData<HexGridDescriptor>)inputs.GetLayerData(GenerationStage.Grid))[0].ToGridData();
            Generator = new(Profile);
            return LayerExecutionResult.Success(Generator.Generate(grid, TectonicData.FromLayerData(inputs.GetLayerData(GenerationStage.Tectonics), grid), inputs.Random));
        }
    }
    private static void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
    private static string Hash<T>(LayerData<T> data) where T : unmanaged => Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(data.ToArray().AsSpan())));
    private static int Main(string[] args)
    {
        try { Run(args); return 0; } catch (Exception exception) { Console.Error.WriteLine(exception); return 1; }
    }
    private static bool Initial(MapSize size, long seed) => size == MapSize.Small ? seed is -1560842622393740912 or long.MinValue or 8675309 : seed is -1560842622393740912 or 17 or -1;
    private static void Run(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture; CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;
        Require(args.Length > 0 && !Directory.Exists(args[0]), "Choose a new destination.");
        string destination = Path.GetFullPath(args[0]); Directory.CreateDirectory(destination);
        bool full = args.Contains("--full");
        int singleCase = Array.IndexOf(args, "--case");
        string[] names = args.Contains("--contributions-only") ? ["c-no-shape", "c-no-budget"] : args.Contains("--contributions") ? ["reference", "a", "b", "c", "c-no-shape", "c-no-budget"] : ["reference", "a", "b", "c"];
        var references = File.ReadLines("output/archipelagos-compression-c3/integration/results/measurements.csv").Skip(1).Select(line => line.Split(',')).ToArray();
        var metrics = new List<object>(); var rows = new List<string> { "Size,Seed,Profile,Published,LandPct,Islands,LargestShare,TinyUnder8,TinyLandShare,ElongationMean,ElongationMedian,ElongationP90,MajorElongationWeighted,MajorElongationMedian,MajorElongationP90,DiameterAreaWeighted,Compactness,CoastHull,HullDeficit,ThinArmShare,ThinChainP90,NarrowOceanCells,EnclosedOceans,CompressionEnrichment,Attempts,RecoveryUsed,RecoveryCells,NaturalContacts,ElapsedMs,AllocatedBytes,SHA256,Failure" };
        var json = new JsonSerializerOptions { WriteIndented = true };
        File.WriteAllText(Path.Combine(destination, "profiles.json"), JsonSerializer.Serialize(ArchipelagosProfile.Alternatives, json));
        StructuralMetricChecks.Run();
        // Warm each implementation without including setup, diagnostics, PNGs or replay in the measured scope.
        Warmup(names);
        int extraFailureImages = 0;
        foreach (var size in Enum.GetValues<MapSize>())
            foreach (long seed in new long[] { -1560842622393740912, 0, 17, -1, 42, long.MinValue, long.MaxValue, 1, 2, 8675309 })
            {
                if (singleCase >= 0 && (size != Enum.Parse<MapSize>(args[singleCase + 1]) || seed != long.Parse(args[singleCase + 2], CultureInfo.InvariantCulture))) continue;
                if (!full && !Initial(size, seed)) continue;
                var layer = new ExperimentLayer();
                var runner = new WorldGenerationOrchestrator(new WorldGenerationLayerRegistry(Enum.GetValues<GenerationStage>().Select(stage => stage switch
                { GenerationStage.Grid => (IWorldGenerationLayer)new HexGridLayer(), GenerationStage.Tectonics => new TectonicPlatesLayer(), GenerationStage.Landmasses => layer, _ => new Unavailable(stage) })));
                var context = runner.CreateGeneration(new(seed, new(WorldType.Archipelagos, size))); runner.RunUntil(context, GenerationStage.Tectonics);
                var grid = new HexGridData(size); var prior = (LayerData<uint>)context.GetLayerData(GenerationStage.Tectonics)!; string priorHash = Hash(prior);
                var tectonics = TectonicData.FromLayerData(prior, grid);
                var compression = Enumerable.Range(0, grid.CellCount).Select(cell => (double)tectonics.GetInfluence(cell).Compression).ToArray();
                ulong stageSeed = DeterministicStageRandom.DeriveSeed(seed, GenerationStage.Landmasses);
                var images = new List<(string Name, LayerData<int> Buffer, bool Published, double Pct)>(); bool anyFailure = false;
                int[]? primaryCells = null;
                var realSources = Enumerable.Range(0, tectonics.BoundaryCount).Select(tectonics.GetBoundary)
                    .Where(edge => edge.Convergence >= .15 && edge.Kind is TectonicInteractionKind.Convergent or TectonicInteractionKind.Mixed)
                    .SelectMany(edge => new[] { edge.FirstCellId, edge.SecondCellId }).ToHashSet();
                foreach (string name in names)
                {
                    layer.Profile = name == "reference" ? null : ArchipelagosProfile.Alternatives[name];
                    long start = GC.GetAllocatedBytesForCurrentThread(); var timer = Stopwatch.StartNew(); runner.RunNext(context); timer.Stop();
                    long allocated = GC.GetAllocatedBytesForCurrentThread() - start;
                    bool published = context.GetProgress().GetStatus(GenerationStage.Landmasses) == GenerationStageStatus.Completed;
                    string failure = context.GetProgress().GetFailure(GenerationStage.Landmasses) ?? "";
                    var generator = name == "reference" ? new ExperimentGenerator(ArchipelagosProfile.Alternatives[name]) : layer.Generator!;
                    if (name == "reference")
                    {
                        var baseline = generator.Generate(grid, tectonics, new(stageSeed));
                        Require(published && baseline.SequenceEqual((LayerData<int>)context.GetLayerData(GenerationStage.Landmasses)!), "Experimental baseline differs from production.");
                    }
                    var buffer = published ? (LayerData<int>)context.GetLayerData(GenerationStage.Landmasses)! : generator.LastCandidate!;
                    if (buffer is null) throw new InvalidOperationException($"No diagnostic candidate {size}/{seed}/{name}: {failure}");
                    string hash = Hash(buffer); var data = LandmassData.FromLayerData(buffer, grid);
                    primaryCells ??= generator.LastPrimaryCells;
                    Require(primaryCells.SequenceEqual(generator.LastPrimaryCells) && primaryCells.Length == 20 &&
                        primaryCells.All(cell => realSources.Contains(cell) && compression[cell] > 0), "Parent roots moved away from actual compression/convergence.");
                    if (name == "reference") Require(hash == references.Single(row => row[0] == size.ToString() && row[1] == seed.ToString(CultureInfo.InvariantCulture))[11], "Production reference hash changed.");
                    Require(published == (data.LandCoveragePercentage is >= 35 and <= 40), "Coverage/publication mismatch.");
                    var measures = StructuralMeasurements.Measure(grid, data, compression);
                    Require(measures.EnclosedOceans == 0, "Experimental candidate has an enclosed ocean perforation.");
                    var random = new DeterministicStageRandom(stageSeed); random.NextUInt64();
                    int target = (int)Math.Round(grid.CellCount * (.35 + (random.NextUInt64() >> 11) * (1d / (1UL << 53)) * (.40 - .35)));
                    Require(measures.Components.All(island => island.Cells <= Math.Floor(.1 * target)), "Island cap exceeded.");
                    int attempts = generator.LastAttempts, recoveryCells = generator.LastRecoveryCells, contacts = generator.LastNaturalUnions; bool recovery = generator.LastRecoveryUsed;
                    var replay = new ExperimentGenerator(ArchipelagosProfile.Alternatives[name]); bool replayFailed = false;
                    try { replay.Generate(grid, tectonics, new(stageSeed)); } catch (InvalidOperationException) { replayFailed = true; }
                    Require(replayFailed == !published && replay.LastCandidate is not null && buffer.SequenceEqual(replay.LastCandidate), "Full replay changed output/failure.");
                    var copied = buffer.ToArray(); Array.Fill(copied, 0);
                    Require(Hash(buffer) == hash && Hash(prior) == priorHash, "Source/result ownership changed.");
                    string row = FormattableString.Invariant($"{size},{seed},{name},{published},{measures.LandPct:F6},{measures.Islands},{measures.LargestShare:F9},{measures.TinyUnder8},{measures.TinyLandShare:F9},{measures.ElongationMean:F6},{measures.ElongationMedian:F6},{measures.ElongationP90:F6},{measures.MajorElongationWeighted:F6},{measures.MajorElongationMedian:F6},{measures.MajorElongationP90:F6},{measures.DiameterAreaWeighted:F6},{measures.Compactness:F6},{measures.CoastHull:F6},{measures.HullDeficit:F6},{measures.ThinArmShare:F9},{measures.ThinChainP90:F6},{measures.NarrowOceanCells},{measures.EnclosedOceans},{measures.CompressionEnrichment:F6},{attempts},{recovery},{recoveryCells},{contacts},{timer.Elapsed.TotalMilliseconds:F3},{allocated},{hash},{failure.Replace(',', ';')}");
                    rows.Add(row); metrics.Add(new { Size = size.ToString(), Seed = seed.ToString(), Profile = name, Published = published, Measurements = measures });
                    Console.WriteLine(row); File.WriteAllLines(Path.Combine(destination, "metrics.csv"), rows);
                    File.WriteAllText(Path.Combine(destination, "components.json"), JsonSerializer.Serialize(metrics, json));
                    if (name is "reference" or "a" or "b" or "c") images.Add((name, buffer, published, measures.LandPct));
                    anyFailure |= !published;
                    runner.RebuildFrom(context, GenerationStage.Landmasses);
                    Require(context.GetLayerData(GenerationStage.Landmasses) is null && ReferenceEquals(prior, context.GetLayerData(GenerationStage.Tectonics)), "Rebuild changed prerequisites.");
                }
                if (images.Count != 0 && (Initial(size, seed) || anyFailure && extraFailureImages++ < 3))
                {
                    string prefix = $"{size}-{seed}"; double maximum = compression.Max();
                    DiagnosticMap.Save(Path.Combine(destination, prefix + "-compression.png"), grid, $"COMPRESSION - {size} {seed}", "SAME REAL INPUT - SHARED TWENTY PRIMARY ROOTS", cell => DiagnosticMap.Heat(compression[cell], 0, maximum), markers: primaryCells, snapshotNote: "REAL GRID DATA - CPU DIAGNOSTIC - NOT LABORATORY");
                    foreach (var image in images)
                    {
                        var data = LandmassData.FromLayerData(image.Buffer, grid);
                        DiagnosticMap.Save(Path.Combine(destination, prefix + "-" + image.Name + ".png"), grid, $"{image.Name.ToUpperInvariant()} - {size} {seed}", $"LAND {image.Pct:F3}% - {(image.Published ? "COVERAGE VALID" : "REJECTED - UNPUBLISHED")}", cell => data.IsLand(cell) ? DiagnosticMap.Mainland : DiagnosticMap.Ocean, snapshotNote: "STRUCTURAL CALIBRATION ONLY - NO PRODUCTION CHANGE");
                    }
                }
            }
        File.WriteAllText(Path.Combine(destination, "environment.json"), JsonSerializer.Serialize(new { Runtime = System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription, OS = System.Runtime.InteropServices.RuntimeInformation.OSDescription, Architecture = System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture.ToString(), LogicalProcessors = Environment.ProcessorCount, Processor = Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER"), Warmup = "One full call per implementation on Small/42", Scope = "Single serial RunNext; includes CORE, excludes prerequisites/metrics/replay/images; cumulative current-thread bytes, not peak memory" }, json));
    }
    private static void Warmup(string[] names)
    {
        var runner = new WorldGenerationOrchestrator(new WorldGenerationLayerRegistry(Enum.GetValues<GenerationStage>().Select(stage => stage switch
        { GenerationStage.Grid => (IWorldGenerationLayer)new HexGridLayer(), GenerationStage.Tectonics => new TectonicPlatesLayer(), GenerationStage.Landmasses => new LandmassLayer(), _ => new Unavailable(stage) })));
        var context = runner.CreateGeneration(new(42, new(WorldType.Archipelagos, MapSize.Small))); runner.RunUntil(context, GenerationStage.Tectonics);
        var grid = new HexGridData(MapSize.Small); var tectonics = TectonicData.FromLayerData(context.GetLayerData(GenerationStage.Tectonics)!, grid);
        runner.RunNext(context);
        foreach (string name in names) try { new ExperimentGenerator(ArchipelagosProfile.Alternatives[name]).Generate(grid, tectonics, new(DeterministicStageRandom.DeriveSeed(42, GenerationStage.Landmasses))); } catch (InvalidOperationException) { }
    }
}

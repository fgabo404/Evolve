// Compares isolated calibration profiles using actual published Grid/Tectonics and CORE-owned publication.
// Records unfavorable outcomes, immutable replays and diagnostic plots without enabling production Archipelagos.
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using System.Globalization;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;
using Evolve.Experimental.Archipelagos;
using ArchipelagosGenerator = Evolve.Experimental.Archipelagos.ArchipelagosGenerator;
internal static class CompressionExperimentEntryPoint
{
    private sealed class Unavailable(GenerationStage stage) : IWorldGenerationLayer
    { public GenerationStage Stage => stage; public LayerExecutionResult Execute(GenerationLayerInputs inputs) => LayerExecutionResult.Failed("Later stage unavailable."); }
    private sealed class PrototypeLayer : IWorldGenerationLayer
    {
        internal ArchipelagosProfile Profile { get; set; } = new();
        internal ArchipelagosGenerator.Outcome? Outcome { get; private set; }
        public GenerationStage Stage => GenerationStage.Landmasses;
        public LayerExecutionResult Execute(GenerationLayerInputs inputs)
        {
            var grid = ((LayerData<HexGridDescriptor>)inputs.GetLayerData(GenerationStage.Grid))[0].ToGridData();
            var tectonics = TectonicData.FromLayerData(inputs.GetLayerData(GenerationStage.Tectonics), grid);
            Outcome = new ArchipelagosGenerator(Profile).Generate(grid, tectonics, inputs.Random);
            double share = Outcome.Actual / (double)grid.CellCount;
            return share >= .35 && share <= .40 ? LayerExecutionResult.Success(Outcome.Data) : LayerExecutionResult.Failed("Experimental candidate outside coverage; no artificial recovery.");
        }
    }
    private static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
    private static string Hash<T>(LayerData<T> data) where T : unmanaged => Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(data.ToArray().AsSpan())));
    private static int Main(string[] args)
    {
        try { Run(args); return 0; }
        catch (Exception exception) { Console.Error.WriteLine(exception); return 1; }
    }
    private static void Run(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture; CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;
        Require(args.Length > 0, "Provide a new destination."); string destination = Path.GetFullPath(args[0]); Require(!Directory.Exists(destination), "Destination already exists."); Directory.CreateDirectory(destination);
        string selected = CalibrationProfiles.Selected; int choice = Array.IndexOf(args, "--selected"); if (choice >= 0) selected = args[choice + 1]; Require(CalibrationProfiles.All.ContainsKey(selected), "Unknown profile.");
        string[] profiles = args.Contains("--reference-only") ? ["reference"] : choice >= 0 ? ["very-high", selected] : ["very-high", "variant-a", "variant-b", "variant-c"];
        const long owner = -1560842622393740912;
        var cases = Enum.GetValues<MapSize>().SelectMany(size => new[] { owner, 0L, 17L, -1L, 42L }.Select(seed => (size, seed))).ToArray();
        if (args.Contains("--initial-nine")) cases = cases.Where(item => item.seed != 0 && item.seed != 42).ToArray();
        if (args.Contains("--pilot")) cases = [(MapSize.Small, owner), (MapSize.Small, 0L), (MapSize.Medium, 0L), (MapSize.Large, 0L), (MapSize.Large, 17L)];
        int option = Array.IndexOf(args, "--case"); if (option >= 0) cases = [(Enum.Parse<MapSize>(args[option + 1]), long.Parse(args[option + 2]))];
        var references = File.ReadLines("output/archipelagos-compression-c3/reference-hashes.csv").Skip(1).Select(line => line.Split(',')).ToArray();
        var coastalReferences = File.ReadLines("output/archipelagos-compression-c3/coastal-hashes.csv").Skip(1).Select(line => line.Split(',')).ToArray();
        var veryHighReferences = File.ReadLines("output/archipelagos-compression-c3/very-high-reference.csv").Skip(1).Select(line => line.Split(',')).ToArray();
        var rows = new List<string> { "Size,Seed,Profile,Published,LandPct,Islands,LargestShare,MinimumCells,P25Cells,MedianCells,P75Cells,MaximumCells,TinyUnder8,CoastToHull,Compactness,Elongation,CompressionEnrichment,GroupPurity,MixedComponents,NarrowOceanCells,OpenOceanShare,MaximumOceanDistance,BudgetTrials,AcceptedContacts,RejectedUnions,CompressionAblationChangedCells,DeformationAblationChangedCells,ElapsedMs,AllocatedBytes,SHA256,HullDeficit,ThinArmShare,ErodedCores,EnclosedOceanComponents,SmallEnclosedOceanComponents,RejectedPerforations" };
        var metricChecks = new List<object>();
        var details = new List<object>(); var options = new JsonSerializerOptions { WriteIndented = true };
        File.WriteAllText(Path.Combine(destination, "profiles.json"), JsonSerializer.Serialize(CalibrationProfiles.All, options));
        foreach (var (size, seed) in cases)
        {
            var layer = new PrototypeLayer(); var runner = new WorldGenerationOrchestrator(new WorldGenerationLayerRegistry(Enum.GetValues<GenerationStage>().Select(stage => stage switch
            { GenerationStage.Grid => (IWorldGenerationLayer)new HexGridLayer(), GenerationStage.Tectonics => new TectonicPlatesLayer(), GenerationStage.Landmasses => layer, _ => new Unavailable(stage) })));
            var context = runner.CreateGeneration(new(seed, new(WorldType.Archipelagos, size))); runner.RunUntil(context, GenerationStage.Tectonics);
            var grid = new HexGridData(size); var prior = (LayerData<uint>)context.GetLayerData(GenerationStage.Tectonics)!; string inputHash = Hash(prior);
            var tectonics = TectonicData.FromLayerData(prior, grid); ulong stageSeed = DeterministicStageRandom.DeriveSeed(seed, GenerationStage.Landmasses);
            if (seed == 0 && args.Contains("--metric-checks")) { metricChecks.Add(MetricDiagnostics.Measure(grid, tectonics)); File.WriteAllText(Path.Combine(destination, "metric-checks.json"), JsonSerializer.Serialize(metricChecks, options)); }
            foreach (string name in profiles.Distinct())
            {
                var profile = CalibrationProfiles.All[name]; layer.Profile = profile; runner.RunNext(context);
                var outcome = layer.Outcome!; var data = LandmassData.FromLayerData(outcome.Data, grid); string hash = Hash(outcome.Data);
                bool published = context.GetLayerData(GenerationStage.Landmasses) is LayerData<int>; Require(published == (data.LandCoveragePercentage is >= 35 and <= 40), "Publication disagrees with coverage.");
                if (name == "reference") { var known = references.SingleOrDefault(row => row[0] == size.ToString() && row[1] == seed.ToString()); if (known != null) Require(hash == known[^1], "Neutral optimization changed reference hash."); }
                if (name == "coastal") { var known = coastalReferences.Single(row => row[0] == size.ToString() && row[1] == seed.ToString()); Require(hash == known[^1], "Coastal reference changed."); }
                if (name == "very-high") { var known = veryHighReferences.Single(row => row[0] == size.ToString() && row[1] == seed.ToString()); Require(hash == known[29], "Very-high reference changed."); }
                long before = GC.GetAllocatedBytesForCurrentThread(); var watch = Stopwatch.StartNew(); var repeat = new ArchipelagosGenerator(profile).Generate(grid, tectonics, new(stageSeed)); watch.Stop(); long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
                Require(Hash(repeat.Data) == hash, "Timed replay changed result.");
                var measures = ExperimentMeasurements.Measure(grid, data, outcome); Require(measures.MaximumCells <= Math.Floor(outcome.Target * profile.MaximumComponentTargetShare), "Component cap exceeded.");
                if (profile.DeformationStrength > 0) Require(measures.EnclosedOceanComponents == 0, "Deformed growth closed an ocean perforation.");
                Require(outcome.Nuclei.All(item => outcome.Compression[item.Cell] > 0), "Unassociated birth.");
                // Independently verify a bounded positive-compression path from each real source parent.
                var sources = new HashSet<int>(); for (int i = 0; i < tectonics.BoundaryCount; i++) { var edge = tectonics.GetBoundary(i); if (edge.Convergence >= profile.MinimumConvergence && edge.Kind is TectonicInteractionKind.Convergent or TectonicInteractionKind.Mixed) { sources.Add(edge.FirstCellId); sources.Add(edge.SecondCellId); } }
                foreach (var family in outcome.Nuclei.GroupBy(item => item.ParentAnchor))
                {
                    Require(sources.Contains(family.Key), "Parent not a real convergent source."); var distance = Enumerable.Repeat(-1, grid.CellCount).ToArray(); var queue = new Queue<int>(); distance[family.Key] = 0; queue.Enqueue(family.Key);
                    int bound = (int)Math.Ceiling(grid.Rows * (profile.GroupGraphExtentFraction + profile.BirthDriftFraction)) + 2;
                    while (queue.TryDequeue(out int cell)) { if (distance[cell] >= bound) continue; foreach (int next in grid.GetNeighbors(cell)) if (distance[next] < 0 && outcome.Compression[next] > 0) { distance[next] = distance[cell] + 1; queue.Enqueue(next); } }
                    Require(family.All(item => distance[item.Cell] >= 0), "Offspring lacks bounded compressed connection.");
                }
                int compressionChange = -1, noiseChange = -1;
                if (args.Contains("--ablations"))
                {
                    var generator = new ArchipelagosGenerator(profile); var noCompression = generator.FixedBudget(grid, tectonics, new(stageSeed), false, true, outcome.BudgetAlternative);
                    var noNoise = new ArchipelagosGenerator(profile with { DeformationStrength = 0 }).FixedBudget(grid, tectonics, new(stageSeed), true, true, outcome.BudgetAlternative);
                    int Difference(LayerData<int> other) => Enumerable.Range(0, grid.CellCount).Count(cell => (other[cell + 4] > 0) != data.IsLand(cell));
                    compressionChange = Difference(noCompression.Data); noiseChange = Difference(noNoise.Data);
                    details.Add(new { Size = size.ToString(), Seed = seed.ToString(), Profile = name, Ablation = "conditional fixed-budget", NoCompressionLandPct = 100d * noCompression.Actual / grid.CellCount, NoDeformationLandPct = 100d * noNoise.Actual / grid.CellCount });
                }
                string row = FormattableString.Invariant($"{size},{seed},{name},{published},{data.LandCoveragePercentage:F6},{measures.Islands},{measures.LargestShare:F9},{measures.MinimumCells},{measures.P25Cells},{measures.MedianCells},{measures.P75Cells},{measures.MaximumCells},{measures.TinyUnder8},{measures.CoastToHull:F6},{measures.Compactness:F6},{measures.Elongation:F6},{measures.CompressionEnrichment:F6},{measures.GroupPurity:F6},{measures.MixedComponents},{measures.NarrowOceanCells},{measures.OpenOceanShare:F6},{measures.MaximumOceanDistance},{outcome.BudgetTrials!.Length},{outcome.AcceptedUnions},{outcome.RejectedUnions},{compressionChange},{noiseChange},{watch.Elapsed.TotalMilliseconds:F3},{allocated},{hash},{measures.HullDeficit:F6},{measures.ThinArmShare:F6},{measures.ErodedCores},{measures.EnclosedOceanComponents},{measures.SmallEnclosedOceanComponents},{outcome.RejectedPerforations}");
                rows.Add(row); Console.WriteLine(row);
                details.Add(new { Size = size.ToString(), Seed = seed.ToString(), Profile = name, Published = published, outcome.Target, outcome.Actual, outcome.Nuclei, outcome.Growths, outcome.BudgetTrials, outcome.Checkpoints, outcome.RejectedPerforations, Measurements = measures, Oceans = Enumerable.Range(0, grid.CellCount).Where(data.IsOcean).GroupBy(data.GetOceanId).Select(group => new { Cells = group.Count(), North = group.Any(cell => grid.GetOffset(cell).Row == 0), South = group.Any(cell => grid.GetOffset(cell).Row == grid.Rows - 1) }) });
                if (args.Contains("--images"))
                {
                    string prefix = $"{size}-{seed}"; double maximum = outcome.Compression.Max();
                    if (name == "very-high") DiagnosticMap.Save(Path.Combine(destination, prefix + "-compression.png"), grid, $"REAL COMPRESSION - {size} {seed}", "SAME PUBLISHED TECTONIC INPUT FOR ALL PROFILES", cell => DiagnosticMap.Heat(outcome.Compression[cell], 0, maximum));
                    DiagnosticMap.Save(Path.Combine(destination, prefix + "-" + name + ".png"), grid, $"{name.ToUpperInvariant()} - {size} {seed}", $"LAND {data.LandCoveragePercentage:F2}% - EXPERIMENT ONLY", cell => data.IsLand(cell) ? DiagnosticMap.Mainland : DiagnosticMap.Ocean);
                }
                var copy = outcome.Data.ToArray(); Array.Fill(copy, 0); Require(Hash(outcome.Data) == hash && Hash(prior) == inputHash, "Published input/result mutated.");
                runner.RebuildFrom(context, GenerationStage.Landmasses); Require(context.GetLayerData(GenerationStage.Landmasses) is null && ReferenceEquals(prior, context.GetLayerData(GenerationStage.Tectonics)), "Rebuild changed prerequisites.");
                File.WriteAllLines(Path.Combine(destination, "metrics.csv"), rows); File.WriteAllText(Path.Combine(destination, "structure.json"), JsonSerializer.Serialize(details, options));
            }
        }
        File.WriteAllText(Path.Combine(destination, "environment.json"), JsonSerializer.Serialize(new { Runtime = RuntimeInformation.FrameworkDescription, OS = RuntimeInformation.OSDescription, Architecture = RuntimeInformation.ProcessArchitecture.ToString(), LogicalProcessors = Environment.ProcessorCount, Processor = Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER"), Method = "Serial warmed generator-only sample per profile/case, cumulative current-thread bytes; not peak memory." }, options));
    }
}

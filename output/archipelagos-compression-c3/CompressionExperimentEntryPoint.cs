// Evaluates isolated compression-rooted growth against unchanged real Grid/Tectonics and CORE contracts.
// Exports a modest diagnostic gallery and honest counterfactual metrics without integrating the prototype into Game.
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;
using Evolve.Experimental.Archipelagos;
using Evolve.WorldGeneration.Landmass.Checks;

internal static class CompressionExperimentEntryPoint
{
    private sealed class Unavailable(GenerationStage stage) : IWorldGenerationLayer
    { public GenerationStage Stage => stage; public LayerExecutionResult Execute(GenerationLayerInputs _) => LayerExecutionResult.Failed("Later experimental stage unavailable."); }
    private sealed class PrototypeLayer(ArchipelagosProfile profile) : IWorldGenerationLayer
    {
        public GenerationStage Stage => GenerationStage.Landmasses;
        public ArchipelagosGenerator.Outcome? Outcome { get; private set; }
        public LayerExecutionResult Execute(GenerationLayerInputs inputs)
        {
            var grid = ((LayerData<HexGridDescriptor>)inputs.GetLayerData(GenerationStage.Grid))[0].ToGridData();
            var tectonics = TectonicData.FromLayerData(inputs.GetLayerData(GenerationStage.Tectonics), grid);
            Outcome = new ArchipelagosGenerator(profile).Generate(grid, tectonics, inputs.Random);
            double fraction = Outcome.Actual / (double)grid.CellCount;
            return fraction >= .35 && fraction <= .40 ? LayerExecutionResult.Success(Outcome.Data) :
                LayerExecutionResult.Failed("Experimental growth cannot satisfy coverage without artificial recovery; raw candidate retained only in diagnostics.");
        }
    }
    private static void Require(bool value, string why) { if (!value) throw new InvalidOperationException(why); }
    private static string Hash<T>(LayerData<T> data) where T : unmanaged => Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(data.ToArray().AsSpan())));
    private static void Main(string[] args)
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
        System.Globalization.CultureInfo.CurrentUICulture = System.Globalization.CultureInfo.InvariantCulture;
        string destination = Path.GetFullPath(args[0]); Require(!Directory.Exists(destination), "Choose a new output destination."); Directory.CreateDirectory(destination);
        var profile = new ArchipelagosProfile();
        File.WriteAllText(Path.Combine(destination, "profile.json"), JsonSerializer.Serialize(profile, new JsonSerializerOptions { WriteIndented = true }));
        long ownerSeed = -1560842622393740912;
        var cases = args.Contains("--quick") ? new[] { (MapSize.Small, ownerSeed), (MapSize.Small, 0L), (MapSize.Medium, 0L), (MapSize.Large, 0L) } :
            Enum.GetValues<MapSize>().SelectMany(size => new[] { ownerSeed, 0L, 17L }.Select(seed => (size, seed))).ToArray();
        int caseOption = Array.IndexOf(args, "--case");
        if (caseOption >= 0)
        {
            Require(caseOption + 2 < args.Length && Enum.TryParse<MapSize>(args[caseOption + 1], out _) && long.TryParse(args[caseOption + 2], out _), "Use --case <Small|Medium|Large> <signed-seed>.");
            cases = [(Enum.Parse<MapSize>(args[caseOption + 1]), long.Parse(args[caseOption + 2], System.Globalization.CultureInfo.InvariantCulture))];
        }
        var rows = new List<string> { "Size,Seed,Published,LandPct,Islands,LargestShare,TinyUnder8,Groups,Nuclei,AbsorbedNuclei,MeanLandCompression,MeanWorldCompression,CompressionEnrichment,HighCompressionLandFraction,CompressionAblationChangedCells,NoiseAblationChangedCells,ElapsedMs,AllocatedBytes,SHA256" };
        var details = new List<object>();
        var comparisons = new List<string> { "Size,Seed,PreviousLandPct,NewLandPct,PreviousComponents,NewComponents,PreviousLargestShare,NewLargestShare,PreviousMs,NewMs,PreviousBytes,NewBytes,AcceptedContacts,RejectedUnions,BudgetAlternative,BudgetTrials,PreviousSHA256,NewSHA256" };
        string baselineRoot = Path.Combine("output", "archipelagos-compression-c3", "evaluation");
        var previousProfile = JsonSerializer.Deserialize<ArchipelagosProfile>(File.ReadAllText(Path.Combine(baselineRoot, "profile.json")))!;
        var referenceRows = File.ReadLines(Path.Combine(baselineRoot, "measurements.csv")).Skip(1).Select(row => row.Split(',')).ToArray();
        foreach (var (size, seed) in cases)
        {
            var layer = new PrototypeLayer(profile);
            var runner = new WorldGenerationOrchestrator(new WorldGenerationLayerRegistry(Enum.GetValues<GenerationStage>().Select(stage => stage switch
            { GenerationStage.Grid => (IWorldGenerationLayer)new HexGridLayer(), GenerationStage.Tectonics => new TectonicPlatesLayer(), GenerationStage.Landmasses => layer, _ => new Unavailable(stage) })));
            var context = runner.CreateGeneration(new(seed, new(WorldType.Archipelagos, size))); runner.RunUntil(context, GenerationStage.Tectonics);
            var grid = new HexGridData(size); var prior = (LayerData<uint>)context.GetLayerData(GenerationStage.Tectonics)!;
            var tectonics = TectonicData.FromLayerData(prior, grid); string priorHash = Hash(prior);
            long before = GC.GetAllocatedBytesForCurrentThread(); var timer = Stopwatch.StartNew(); runner.RunNext(context); timer.Stop();
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            var outcome = layer.Outcome!; var data = LandmassData.FromLayerData(outcome.Data, grid); string hash = Hash(outcome.Data);
            bool published = context.GetLayerData(GenerationStage.Landmasses) is LayerData<int>;
            Require(published == (data.LandCoveragePercentage is >= 35 and <= 40), "Coverage rejection/publication disagrees.");
            // Match generator-only scopes after warm-up, including each method's real bookkeeping.
            var oldGenerator = new PreviousCompressionGrowth(previousProfile);
            _ = oldGenerator.Generate(grid, tectonics, new(DeterministicStageRandom.DeriveSeed(seed, GenerationStage.Landmasses)));
            long oldStart = GC.GetAllocatedBytesForCurrentThread(); var oldWatch = Stopwatch.StartNew();
            var old = oldGenerator.Generate(grid, tectonics, new(DeterministicStageRandom.DeriveSeed(seed, GenerationStage.Landmasses)));
            oldWatch.Stop(); long oldBytes = GC.GetAllocatedBytesForCurrentThread() - oldStart;
            long newStart = GC.GetAllocatedBytesForCurrentThread(); var newWatch = Stopwatch.StartNew();
            var repeated = new ArchipelagosGenerator(profile).Generate(grid, tectonics, new(DeterministicStageRandom.DeriveSeed(seed, GenerationStage.Landmasses)));
            newWatch.Stop(); long newBytes = GC.GetAllocatedBytesForCurrentThread() - newStart;
            string previousHash = Hash(old.Data);
            string[] reference = referenceRows.Single(row => row[0] == size.ToString() && row[1] == seed.ToString(System.Globalization.CultureInfo.InvariantCulture));
            Require(previousHash == reference[^1] && Hash(repeated.Data) == hash, "Previous/new compatibility or timed replay changed.");
            Require(old.Compression.SequenceEqual(outcome.Compression) && old.Target == outcome.Target, "Compared fields or original requested target changed.");
            var oldData = LandmassData.FromLayerData(old.Data, grid);
            int[] oldAreas = Enumerable.Range(0, grid.CellCount).Where(oldData.IsLand).GroupBy(oldData.GetLandmassId).Select(group => group.Count()).ToArray();
            int[] land = Enumerable.Range(0, grid.CellCount).Where(data.IsLand).ToArray();
            var areas = land.GroupBy(data.GetLandmassId).Select(group => group.Count()).ToArray();
            Require(areas.Max() <= Math.Floor(outcome.Target * profile.MaximumComponentTargetShare), "A committed union exceeds the identity limit.");
            comparisons.Add(FormattableString.Invariant($"{size},{seed},{oldData.LandCoveragePercentage:F6},{data.LandCoveragePercentage:F6},{oldAreas.Length},{areas.Length},{oldAreas.Max() / (double)oldData.LandCellCount:F9},{areas.Max() / (double)data.LandCellCount:F9},{oldWatch.Elapsed.TotalMilliseconds:F3},{newWatch.Elapsed.TotalMilliseconds:F3},{oldBytes},{newBytes},{outcome.AcceptedUnions},{outcome.RejectedUnions},{outcome.BudgetAlternative},{outcome.BudgetTrials!.Length},{previousHash},{hash}"));
            File.WriteAllLines(Path.Combine(destination, "comparison.csv"), comparisons);
            var noCompression = new ArchipelagosGenerator(profile).FixedBudget(grid, tectonics, new(DeterministicStageRandom.DeriveSeed(seed, GenerationStage.Landmasses)), false, true, outcome.BudgetAlternative);
            var noNoise = new ArchipelagosGenerator(profile).FixedBudget(grid, tectonics, new(DeterministicStageRandom.DeriveSeed(seed, GenerationStage.Landmasses)), true, false, outcome.BudgetAlternative);
            int Difference(LayerData<int> other) => Enumerable.Range(0, grid.CellCount).Count(cell => (other[cell + 4] > 0) != data.IsLand(cell));
            int compressionChange = Difference(noCompression.Data), noiseChange = Difference(noNoise.Data);
            Require(compressionChange > 0, "Compression has no geographic effect.");
            double meanLand = land.Average(cell => outcome.Compression[cell]), meanWorld = outcome.Compression.Average();
            double high = outcome.Compression.Order().ElementAt((int)(grid.CellCount * .75));
            // Source graph connectivity independently checks the grouping, not just distance to any boundary.
            var sources = new HashSet<int>();
            for (int i = 0; i < tectonics.BoundaryCount; i++) { var edge = tectonics.GetBoundary(i); if (edge.Convergence >= profile.MinimumConvergence && edge.Kind is TectonicInteractionKind.Convergent or TectonicInteractionKind.Mixed) { sources.Add(edge.FirstCellId); sources.Add(edge.SecondCellId); } }
            Require(outcome.Nuclei.All(nucleus => sources.Contains(nucleus.ParentAnchor) && outcome.Compression[nucleus.Cell] > 0 && grid.GetDistance(nucleus.Cell, nucleus.ParentAnchor) <= Math.Ceiling(grid.Rows * profile.GroupGraphExtentFraction) + Math.Ceiling(grid.Rows * profile.BirthDriftFraction) + 2), "Birth is not associated with its real compressed parent corridor.");
            var groups = new List<object>();
            foreach (var group in outcome.Nuclei.GroupBy(nucleus => nucleus.Group))
            {
                int[] cells = group.Select(nucleus => nucleus.ParentAnchor).Distinct().ToArray(); var seen = new HashSet<int> { cells[0] }; var queue = new Queue<int>(); queue.Enqueue(cells[0]);
                while (queue.TryDequeue(out int cell)) foreach (int next in grid.GetNeighbors(cell)) if (sources.Contains(next) && seen.Add(next)) queue.Enqueue(next);
                Require(cells.All(seen.Contains), "Group nuclei do not share a real connected convergent region.");
                var depth = Enumerable.Repeat(-1, grid.CellCount).ToArray(); queue.Clear(); queue.Enqueue(cells[0]); depth[cells[0]] = 0;
                int bound = (int)Math.Ceiling(grid.Rows * profile.GroupGraphExtentFraction) + (int)Math.Ceiling(grid.Rows * profile.BirthDriftFraction) + 2;
                while (queue.TryDequeue(out int cell))
                {
                    if (depth[cell] >= bound) continue;
                    foreach (int next in grid.GetNeighbors(cell)) if (depth[next] < 0 && outcome.Compression[next] > 0)
                    { depth[next] = depth[cell] + 1; queue.Enqueue(next); }
                }
                Require(group.All(nucleus => depth[nucleus.Cell] >= 0), "Offspring lacks a bounded positive-compression path to its real parent.");
                groups.Add(new { Group = group.Key, SourceParents = cells, ActualBirths = group.Select(nucleus => nucleus.Cell).ToArray(), MaximumCompressionPathSteps = group.Max(nucleus => depth[nucleus.Cell]), LandCells = outcome.GroupOwner.Count(owner => owner == group.Key) });
            }
            double max = outcome.Compression.Max(); var markerCells = outcome.Nuclei.Select(nucleus => nucleus.Cell).ToArray();
            string prefix = $"{size}-{seed}";
            DiagnosticMap.Save(Path.Combine(destination, prefix + "-compression.png"), grid, $"PUBLISHED COMPRESSION - {size} {seed}", "REAL TECTONIC COMPRESSION - LINEAR COLOR SCALE", cell => DiagnosticMap.Heat(outcome.Compression[cell], 0, max));
            DiagnosticMap.Save(Path.Combine(destination, prefix + "-nuclei.png"), grid, $"COMPRESSION-ROOTED NUCLEI - {size} {seed}", "WHITE: SOURCE NUCLEI - BACKGROUND: UNCHANGED COMPRESSION", cell => DiagnosticMap.Heat(outcome.Compression[cell], 0, max), markers: markerCells);
            DiagnosticMap.Save(Path.Combine(destination, prefix + "-land.png"), grid, $"CONNECTED GROWTH CANDIDATE - {size} {seed}", $"LAND {data.LandCoveragePercentage:F2}% - LOCAL EXPERIMENT ONLY - NOT PRODUCTION", cell => data.IsLand(cell) ? DiagnosticMap.Mainland : DiagnosticMap.Ocean);
            DiagnosticMap.Save(Path.Combine(destination, prefix + "-overlay.png"), grid, $"COMPRESSION / LAND OVERLAY - {size} {seed}", "LAND: COMPRESSION COLORS - OCEAN: BLUE", cell => data.IsLand(cell) ? DiagnosticMap.Heat(outcome.Compression[cell], 0, max) : DiagnosticMap.Ocean, markers: markerCells);
            if (size == MapSize.Small && seed == ownerSeed)
            {
                var flat = LandmassData.FromLayerData(noCompression.Data, grid); var smooth = LandmassData.FromLayerData(noNoise.Data, grid);
                DiagnosticMap.Save(Path.Combine(destination, prefix + "-compression-ablation.png"), grid, "COMPRESSION STRUCTURE REMOVED - SAME SEED", $"COUNTERFACTUAL LOCAL EXPERIMENT - {compressionChange} CHANGED LAND/OCEAN CELLS", cell => flat.IsLand(cell) ? DiagnosticMap.Mainland : DiagnosticMap.Ocean);
                DiagnosticMap.Save(Path.Combine(destination, prefix + "-noise-ablation.png"), grid, "SECONDARY NOISE REMOVED - SAME SEED", $"COUNTERFACTUAL LOCAL EXPERIMENT - {noiseChange} CHANGED LAND/OCEAN CELLS", cell => smooth.IsLand(cell) ? DiagnosticMap.Mainland : DiagnosticMap.Ocean);
            }
            details.Add(new
            {
                Size = size.ToString(),
                Seed = seed.ToString(),
                Published = published,
                RequestedLandCells = outcome.Target,
                ActualLandCells = outcome.Actual,
                Nuclei = outcome.Nuclei,
                Growth = outcome.Growths,
                Groups = groups,
                Checkpoints = outcome.Checkpoints,
                RejectedWholeIslandUnions = outcome.RejectedUnions,
                AcceptedNaturalUnionProposals = outcome.AcceptedUnions,
                BirthAttempts = outcome.BirthAttempts,
                BudgetAlternative = outcome.BudgetAlternative,
                BudgetTrials = outcome.BudgetTrials,
                Shapes = ContinentsShapeMeasurements.Measure(grid, data),
                ComponentGroupUnions = land.GroupBy(data.GetLandmassId).Select(component => new { Component = component.Key, Cells = component.Count(), Groups = component.Select(cell => outcome.GroupOwner[cell]).Distinct().Order().ToArray() }),
                CompressionAblationLandPct = LandmassData.FromLayerData(noCompression.Data, grid).LandCoveragePercentage,
                NoiseAblationLandPct = LandmassData.FromLayerData(noNoise.Data, grid).LandCoveragePercentage
            });
            var copy = outcome.Data.ToArray(); Array.Fill(copy, 0);
            Require(Hash(outcome.Data) == hash && Hash(prior) == priorHash, "Defensive ownership or original Tectonics changed.");
            runner.RebuildFrom(context, GenerationStage.Landmasses); runner.RunNext(context);
            Require(layer.Outcome!.Data.SequenceEqual(outcome.Data) && ReferenceEquals(prior, context.GetLayerData(GenerationStage.Tectonics)), "Determinism or immutable reconstruction failed.");
            string row = FormattableString.Invariant($"{size},{seed},{published},{data.LandCoveragePercentage:F6},{areas.Length},{areas.Max() / (double)land.Length:F9},{areas.Count(area => area < 8)},{groups.Count},{outcome.Nuclei.Length},{outcome.Growths.Count(item => item.Absorbed)},{meanLand:G17},{meanWorld:G17},{meanLand / meanWorld:F6},{land.Count(cell => outcome.Compression[cell] >= high) / (double)land.Length:F6},{compressionChange},{noiseChange},{timer.Elapsed.TotalMilliseconds:F3},{allocated},{hash}");
            rows.Add(row); Console.WriteLine(row);
            File.WriteAllLines(Path.Combine(destination, "measurements.csv"), rows);
            File.WriteAllText(Path.Combine(destination, "structure.json"), JsonSerializer.Serialize(details, new JsonSerializerOptions { WriteIndented = true }));
        }
        File.WriteAllText(Path.Combine(destination, "environment.json"), JsonSerializer.Serialize(new
        {
            Runtime = System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription,
            OS = System.Runtime.InteropServices.RuntimeInformation.OSDescription,
            Architecture = System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture.ToString(),
            LogicalProcessors = Environment.ProcessorCount,
            Processor = Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER"),
            Method = "Serial warmed generator-only paired samples; diagnostic bookkeeping and all budget alternatives included; current-thread allocation is not peak memory."
        }, new JsonSerializerOptions { WriteIndented = true }));
    }
}

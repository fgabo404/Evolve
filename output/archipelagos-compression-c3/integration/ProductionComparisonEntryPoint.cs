// Compares the approved independent experimental implementation with actual production CORE publication.
// Retains all thirty outcomes, including exhausted budgets, without changing profiles or publishing invalid masks.
using System.Globalization;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

internal static class ProductionComparisonEntryPoint
{
    private sealed class Unavailable(GenerationStage stage) : IWorldGenerationLayer
    { public GenerationStage Stage => stage; public LayerExecutionResult Execute(GenerationLayerInputs inputs) => LayerExecutionResult.Failed("Later stage unavailable."); }
    private static void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
    private static string Hash(LayerData<int> data) => Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(data.ToArray().AsSpan())));
    private static int Main(string[] args)
    {
        try { Run(args[0], args.Skip(1).Contains("--failed-only")); return 0; } catch (Exception exception) { Console.Error.WriteLine(exception); return 1; }
    }
    private static void Run(string destination, bool failedOnly)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        Require(!Directory.Exists(destination), "Choose a new destination."); Directory.CreateDirectory(destination);
        var assembly = Assembly.Load("CompressionExperiment");
        var profileType = assembly.GetType("Evolve.Experimental.Archipelagos.ArchipelagosProfile", true)!;
        object profile = Activator.CreateInstance(profileType)!;
        foreach (var (name, value) in new[] { ("NoiseCostWeight", 2.5), ("FineNoiseMix", .35), ("DeformationStrength", 1.80) })
            profileType.GetProperty(name)!.SetValue(profile, value);
        var generatorType = assembly.GetType("Evolve.Experimental.Archipelagos.ArchipelagosGenerator", true)!;
        var method = generatorType.GetMethod("Generate", BindingFlags.Instance | BindingFlags.NonPublic)!;
        var reference = File.ReadAllLines("tests/worldgen/landmass/archipelagos-c3.csv").Skip(1).Select(line => line.Split(',')).ToArray();
        var rows = new List<string> { "Size,Seed,ApprovedReference,Published,PrototypeLandPct,PrototypeSHA256,ProductionSHA256,FullBufferEqual,BudgetAlternatives,RecoveredCells,Failure" };
        var recoveryRows = new List<string> { "Size,Seed,Batch,BeforeCells,AfterCells,AddedCells,RecoveryMs,AllocatedBytes,SourceSHA256,RecoveredSHA256,ChangedCellIds" };
        int approved = 0, fullEqual = 0, recovered = 0;
        foreach (var size in Enum.GetValues<MapSize>())
            foreach (long seed in new long[] { -1560842622393740912, 0, 17, -1, 42, long.MinValue, long.MaxValue, 1, 2, 8675309 })
            {
                if (failedOnly && (size != MapSize.Small || seed != long.MinValue && seed != 8675309)) continue;
                var runner = new WorldGenerationOrchestrator(new WorldGenerationLayerRegistry(Enum.GetValues<GenerationStage>().Select(stage => stage switch
                { GenerationStage.Grid => (IWorldGenerationLayer)new HexGridLayer(), GenerationStage.Tectonics => new TectonicPlatesLayer(), GenerationStage.Landmasses => new LandmassLayer(), _ => new Unavailable(stage) })));
                var context = runner.CreateGeneration(new(seed, new(WorldType.Archipelagos, size))); runner.RunUntil(context, GenerationStage.Tectonics);
                var grid = new HexGridData(size); var prior = context.GetLayerData(GenerationStage.Tectonics)!;
                var tectonics = TectonicData.FromLayerData(prior, grid);
                runner.RunNext(context);
                object prototype = method.Invoke(Activator.CreateInstance(generatorType, profile), [grid, tectonics, new DeterministicStageRandom(DeterministicStageRandom.DeriveSeed(seed, GenerationStage.Landmasses)), true, true])!;
                object Get(string property) => prototype.GetType().GetProperty(property)!.GetValue(prototype)!;
                var buffer = (LayerData<int>)Get("Data"); var data = LandmassData.FromLayerData(buffer, grid);
                string prototypeHash = Hash(buffer), productionHash = "";
                var known = reference.SingleOrDefault(row => row[0] == size.ToString() && row[1] == seed.ToString(CultureInfo.InvariantCulture));
                if (known is not null) { Require(prototypeHash == known[2], "Prototype differs from approved C."); approved++; }
                bool published = context.GetLayerData(GenerationStage.Landmasses) is LayerData<int>;
                bool originalValid = data.LandCoveragePercentage is >= 35 and <= 40;
                int added = 0;
                if (published)
                {
                    var production = (LayerData<int>)context.GetLayerData(GenerationStage.Landmasses)!;
                    productionHash = Hash(production);
                    if (originalValid) { Require(buffer.SequenceEqual(production), "Successful original buffer changed."); fullEqual++; }
                    else
                    {
                        Require(known is null && ((Array)Get("BudgetTrials")).Length == 12, "Recovery ran before exhaustion or changed approved reference.");
                        var after = LandmassData.FromLayerData(production, grid);
                        int[] changed = Enumerable.Range(0, grid.CellCount).Where(cell => data.IsLand(cell) != after.IsLand(cell)).ToArray();
                        added = after.LandCellCount - data.LandCellCount;
                        Require(after.LandCoveragePercentage is >= 35 and <= 40 && changed.Length == added &&
                            changed.All(cell => after.IsLand(cell)) && added == (int)Math.Ceiling(.35 * grid.CellCount) - data.LandCellCount,
                            "Recovery removed land, exceeded the residual budget or violated coverage.");
                        foreach (int cell in changed) Require(grid.GetNeighbors(cell).Any(after.IsLand), "Recovery created a disconnected filler cell.");
                        var anchored = Enumerable.Range(0, grid.CellCount).Where(data.IsLand).Select(after.GetLandmassId).ToHashSet();
                        Require(changed.All(cell => anchored.Contains(after.GetLandmassId(cell))), "Recovery created a new island without original land.");
                        recovered++;
                        // The private method is measured separately from preparation and the twelve original attempts.
                        var real = new ArchipelagosGenerator(); var realType = real.GetType();
                        ulong noise = new DeterministicStageRandom(DeterministicStageRandom.DeriveSeed(seed, GenerationStage.Landmasses)).NextUInt64();
                        object prepared = realType.GetMethod("Prepare", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(real, [grid, tectonics, noise])!;
                        object Field(string name) => prepared.GetType().GetProperty(name)!.GetValue(prepared)!;
                        var recover = realType.GetMethod("RecoverResidual", BindingFlags.Instance | BindingFlags.NonPublic)!;
                        object?[] inputs = [grid, buffer, (int)Get("Target"), Field("Costs"), Field("EdgeFactors")];
                        Require(production.SequenceEqual((LayerData<int>)recover.Invoke(real, inputs)!), "Isolated recovery differs from production.");
                        for (int batch = 0; batch < 3; batch++)
                        {
                            long start = GC.GetAllocatedBytesForCurrentThread(); var watch = Stopwatch.StartNew();
                            var repeat = (LayerData<int>)recover.Invoke(real, inputs)!; watch.Stop();
                            long allocated = GC.GetAllocatedBytesForCurrentThread() - start;
                            Require(production.SequenceEqual(repeat) && Hash(buffer) == prototypeHash, "Recovery replay mutated source or changed result.");
                            recoveryRows.Add(FormattableString.Invariant($"{size},{seed},{batch},{data.LandCellCount},{after.LandCellCount},{added},{watch.Elapsed.TotalMilliseconds:F3},{allocated},{prototypeHash},{productionHash},{string.Join(';', changed)}"));
                        }
                        string prefix = $"{size}-{seed}";
                        const string note = "REAL GRID DATA - CPU DIAGNOSTIC - NOT A LABORATORY SCREENSHOT";
                        DiagnosticMap.Save(Path.Combine(destination, prefix + "-before.png"), grid, $"BEFORE FIX01 - {size} {seed}", $"UNPUBLISHED {data.LandCoveragePercentage:F3}%", cell => data.IsLand(cell) ? DiagnosticMap.Mainland : DiagnosticMap.Ocean, snapshotNote: note);
                        DiagnosticMap.Save(Path.Combine(destination, prefix + "-after.png"), grid, $"AFTER FIX01 - {size} {seed}", $"LAND {after.LandCoveragePercentage:F3}% - {added} CONNECTED CELLS ADDED", cell => after.IsLand(cell) ? DiagnosticMap.Mainland : DiagnosticMap.Ocean, snapshotNote: note);
                        DiagnosticMap.Save(Path.Combine(destination, prefix + "-changes.png"), grid, $"FIX01 CHANGES - {size} {seed}", "YELLOW: ADDED COASTAL CELLS - NO LAND REMOVED", cell => changed.Contains(cell) ? DiagnosticMap.Current : after.IsLand(cell) ? DiagnosticMap.Mainland : DiagnosticMap.Ocean, markers: changed, snapshotNote: note);
                        File.WriteAllLines(Path.Combine(destination, "recovery-costs.csv"), recoveryRows);
                    }
                }
                else
                {
                    throw new InvalidOperationException($"Recovery failed {size}/{seed}: {context.GetProgress().GetFailure(GenerationStage.Landmasses)}");
                }
                Require(ReferenceEquals(prior, context.GetLayerData(GenerationStage.Tectonics)), "Prerequisite publication changed.");
                int trials = ((Array)Get("BudgetTrials")).Length;
                string failure = context.GetProgress().GetFailure(GenerationStage.Landmasses) ?? "";
                string row = FormattableString.Invariant($"{size},{seed},{known is not null},{published},{data.LandCoveragePercentage:F6},{prototypeHash},{productionHash},{originalValid},{trials},{added},{failure.Replace(',', ';')}");
                rows.Add(row); Console.WriteLine(row); File.WriteAllLines(Path.Combine(destination, "comparison.csv"), rows);
            }
        Require(approved == (failedOnly ? 0 : 15) && fullEqual == (failedOnly ? 0 : 28) && recovered == 2, "Missing approved references, unchanged originals or recovered cases.");
        Console.WriteLine($"COMPARISON: {approved} approved references; {fullEqual} unchanged full buffers; {recovered} recovered residual budgets.");
    }
}

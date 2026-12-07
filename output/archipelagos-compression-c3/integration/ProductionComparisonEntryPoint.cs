// Compares the approved independent experimental implementation with actual production CORE publication.
// Retains all thirty outcomes, including exhausted budgets, without changing profiles or publishing invalid masks.
using System.Globalization;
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
        try { Run(args.Single()); return 0; } catch (Exception exception) { Console.Error.WriteLine(exception); return 1; }
    }
    private static void Run(string destination)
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
        var rows = new List<string> { "Size,Seed,ApprovedReference,Published,PrototypeLandPct,PrototypeSHA256,ProductionSHA256,FullBufferEqual,BudgetAlternatives,Failure" };
        int approved = 0, fullEqual = 0, failed = 0;
        foreach (var size in Enum.GetValues<MapSize>())
            foreach (long seed in new long[] { -1560842622393740912, 0, 17, -1, 42, long.MinValue, long.MaxValue, 1, 2, 8675309 })
            {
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
                Require(published == (data.LandCoveragePercentage is >= 35 and <= 40), "Publication differs from prototype coverage.");
                if (published)
                {
                    var production = (LayerData<int>)context.GetLayerData(GenerationStage.Landmasses)!;
                    productionHash = Hash(production);
                    Require(buffer.SequenceEqual(production), "Full published buffer differs from approved prototype."); fullEqual++;
                }
                else
                {
                    Require(known is null && context.GetProgress().GetStatus(GenerationStage.Landmasses) == GenerationStageStatus.Failed, "Approved reference failed or status was not atomic."); failed++;
                }
                Require(ReferenceEquals(prior, context.GetLayerData(GenerationStage.Tectonics)), "Prerequisite publication changed.");
                int trials = ((Array)Get("BudgetTrials")).Length;
                string failure = context.GetProgress().GetFailure(GenerationStage.Landmasses) ?? "";
                string row = FormattableString.Invariant($"{size},{seed},{known is not null},{published},{data.LandCoveragePercentage:F6},{prototypeHash},{productionHash},{published},{trials},{failure.Replace(',', ';')}");
                rows.Add(row); Console.WriteLine(row); File.WriteAllLines(Path.Combine(destination, "comparison.csv"), rows);
            }
        Require(approved == 15, "Missing approved references.");
        Console.WriteLine($"COMPARISON: {approved}/15 approved references; {fullEqual} full equal buffers; {failed} correctly unpublished coverage failures. These failures block technical acceptance.");
    }
}

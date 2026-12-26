// Checks historical C2 profiles and selected C3 BALANCED against frozen references on shared CORE cohorts.
// Reconstructs weighted provenance only for diagnostics; expected relief never calls the production kernel.
using System.Diagnostics;
using System.Text;
using System.Text.Json;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Elevation;
using Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;
using ReliefDiagnostics = Evolve.Engine.WorldGeneration.Layers.Elevation.TectonicReliefDiagnostics;

namespace Evolve.WorldGeneration.Elevation.Checks;

internal static class TectonicCalibrationChecks
{
    internal static string? MantleDirectory { get; set; }
    internal static string? ConsolidationDirectory { get; set; }
    internal static string? DirectoryPath { get; set; }
    internal static string Split { get; set; } = "all";
    private static readonly WorldType[] Types = [WorldType.Pangea, WorldType.Continents, WorldType.Archipelagos];
    internal static readonly long[] Training = [0, 1, -1];
    internal static readonly long[] Reserved = [2, 42, 12345, -42, 2026, long.MinValue, long.MaxValue];
    private static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
    private sealed class Unavailable(GenerationStage stage) : IWorldGenerationLayer
    { public GenerationStage Stage => stage; public LayerExecutionResult Execute(GenerationLayerInputs inputs) => LayerExecutionResult.Failed("Unavailable test-only stage."); }
    private static string Digest(LayerData data) => data switch
    {
        LayerData<uint> p => TectonicReliefChecks.Hash(p.ToArray()), LayerData<int> p => TectonicReliefChecks.Hash(p.ToArray()),
        LayerData<HexGridDescriptor> p => Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(Encoding.UTF8.GetBytes(string.Join(',', p.Select(d => d.Size))))),
        _ => throw new InvalidOperationException("Unknown upstream payload.")
    };
    private static void CheckLock(TectonicRelief data, JsonElement expected)
    {
        Require(TectonicReliefChecks.Hash(Enumerable.Range(0, data.CellCount).Select(data.GetRawContribution).ToArray()) == expected.GetProperty("raw_sha256").GetString() &&
            TectonicReliefChecks.Hash(Enumerable.Range(0, data.CellCount).Select(data.GetContribution).ToArray()) == expected.GetProperty("applied_sha256").GetString() &&
            TectonicReliefChecks.Hash(Enumerable.Range(0, data.CellCount).Select(data.GetProvisionalHeight).ToArray()) == expected.GetProperty("height_sha256").GetString(), "C2 raw/applied/provisional bits changed.");
    }
    internal static void Matrix()
    {
        using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "c1-relief-lock.json")));
        Require(json.RootElement.GetProperty("sourceCommit").GetString() == "0db8a9bd6d6daf7c16322063bf3d8a74e4daab6e", "Wrong C1 lock provenance.");
        var locks = json.RootElement.GetProperty("worlds").EnumerateArray().ToDictionary(r => $"{r.GetProperty("world_type").GetString()}/{r.GetProperty("size").GetString()}/{r.GetProperty("seed").GetString()}");
        using var c2 = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "c2-relief-lock.json")));
        Require(c2.RootElement.GetProperty("sourceCommit").GetString() == "6aa1616b4b470728e7386464f25ffac2e5eaa5fe", "Wrong C2 lock provenance.");
        var c2Locks = c2.RootElement.GetProperty("worlds").EnumerateArray().ToDictionary(r => $"{r.GetProperty("type").GetString()}/{r.GetProperty("size").GetString()}/{r.GetProperty("seed").GetString()}/{r.GetProperty("variant").GetString()}");
        Require(c2Locks.Count == 270, "C2 lock is incomplete.");
        using var consolidation = new TectonicConsolidationDiagnostics(ConsolidationDirectory);
        using var report = new TectonicCalibrationDiagnostics(DirectoryPath, Split);
        using var calibration = new MantleCalibrationChecks(Split);
        using var mantle = new MantleAdjustmentChecks.Evidence(MantleDirectory);
        int count = 0;
        foreach (var (name, seeds) in new[] { ("training", Training), ("reserved", Reserved) })
        {
            if (Split != "all" && Split != name) continue;
            report.VerifyProtocol(name);
            foreach (var type in Types) foreach (var size in Enum.GetValues<MapSize>()) foreach (long seed in seeds)
            {
                var request = new GenerationRequest(seed, new WorldGenerationSettings(type, size));
                var runner = new WorldGenerationOrchestrator(new WorldGenerationLayerRegistry(Enum.GetValues<GenerationStage>().Select(stage => stage switch
                { GenerationStage.Grid => (IWorldGenerationLayer)new HexGridLayer(), GenerationStage.Tectonics => new TectonicPlatesLayer(), GenerationStage.Landmasses => new LandmassLayer(), GenerationStage.Elevation => new ElevationLayer(), _ => new Unavailable(stage) })));
                var context = runner.CreateGeneration(request); runner.RunUntil(context, GenerationStage.Landmasses);
                Require(context.GetProgress().LastCompletedStage == GenerationStage.Landmasses, "C2 upstream generation failed.");
                var inputs = Enumerable.Range(0, 3).Select(i => context.GetLayerData((GenerationStage)i)!).ToArray();
                var hashes = inputs.Select(Digest).ToArray();
                var grid = ((LayerData<HexGridDescriptor>)inputs[0])[0].ToGridData();
                var tectonics = TectonicData.FromLayerData(inputs[1], grid); var landmass = LandmassData.FromLayerData(inputs[2], grid);
                var baseData = ContinentalBase.Create(request, grid, landmass);
                var baseView = Evolve.Engine.WorldGeneration.Layers.Elevation.ContinentalBaseDiagnostics.Create(request, grid, landmass);
                var baseline = TectonicRelief.Create(request, grid, tectonics, landmass, baseData, TectonicReliefProfile.ForVariant(type, TectonicReliefVariant.Baseline));
                var facade = ReliefDiagnostics.Create(request, grid, tectonics, landmass, baseView);

                var selected = TectonicRelief.Create(request, grid, tectonics, landmass, baseData);
                calibration.Check(request, grid, tectonics, landmass, selected, baseline, inputs, hashes);
                if (MantleCalibrationChecks.CalibrationOnly)
                {
                    for (int stage = 0; stage < 3; stage++)
                        Require(ReferenceEquals(inputs[stage], context.GetLayerData((GenerationStage)stage)) && Digest(inputs[stage]) == hashes[stage], "Calibration changed an upstream publication.");
                    continue;
                }
                var oracle = new TectonicReliefOracle(grid, tectonics, seed);
                var baselineValues = Enumerable.Range(0, grid.CellCount).Select(baseline.GetContribution).ToArray();
                var baseValues = Enumerable.Range(0, grid.CellCount).Select(baseData.GetBaseHeight).ToArray();
                if (locks.TryGetValue($"{type}/{size}/{seed}", out var reference))
                {
                    Require(reference.GetProperty("base_sha256").GetString() == TectonicReliefChecks.Hash(baseValues) &&
                        reference.GetProperty("relief_sha256").GetString() == TectonicReliefChecks.Hash(baselineValues) &&
                        reference.GetProperty("combined_sha256").GetString() == TectonicReliefChecks.Hash(Enumerable.Range(0, grid.CellCount).Select(baseline.GetProvisionalHeight).ToArray()), "C2 changed a locked C1 value.");
                }
                var productiveTimer = new Stopwatch(); long productiveBefore = GC.GetAllocatedBytesForCurrentThread(); productiveTimer.Start();
                var productive = ConsolidationDirectory is null ? selected : TectonicRelief.Create(request, grid, tectonics, landmass, baseData); productiveTimer.Stop();
                long productiveBytes = GC.GetAllocatedBytesForCurrentThread() - productiveBefore;
                Require(productive.Profile == TectonicReliefProfile.ForVariant(type, TectonicReliefVariant.Balanced) && facade.Variant == TectonicReliefVariant.Balanced, "Productive selection is not exact C2 BALANCED.");
                CheckLock(productive, c2Locks[$"{type}/{size}/{seed}/Balanced"]);
                if (name == "training") mantle.Check(request, grid, tectonics, landmass, productive, oracle);
                consolidation.Record(request, grid, tectonics, landmass, baseData, productive, oracle, productiveTimer.Elapsed.TotalMilliseconds, productiveBytes);
                report.SourceAnalysis(request, grid, tectonics, landmass, baseData, baseline, oracle);
                foreach (var variant in Enum.GetValues<TectonicReliefVariant>())
                {
                    var profile = TectonicReliefProfile.ForVariant(type, variant); var timer = new Stopwatch();
                    long before = GC.GetAllocatedBytesForCurrentThread(); timer.Start(); var data = baseline.WithProfile(request, profile); timer.Stop();
                    long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
                    var view = facade.WithVariant(variant);
                    for (int cell = 0; cell < grid.CellCount; cell++)
                    {
                        var expected = oracle.Evaluate(cell, profile, baseValues[cell]); var actual = view.GetSample(cell);
                        double raw = data.GetRawContribution(cell), applied = data.GetContribution(cell), height = data.GetProvisionalHeight(cell);
                        Require(double.IsFinite(raw) && double.IsFinite(applied) && double.IsFinite(height), "Nonfinite calibration result.");
                        const double tolerance = 3e-10;
                        Require(Math.Abs(expected.Terms.Raw - raw) <= tolerance && Math.Abs(expected.Applied - applied) <= tolerance &&
                            Math.Abs(expected.Height - height) <= tolerance, "Independent C2 raw/composition oracle mismatch.");
                        Require(Math.Abs(expected.Terms.Uplift - actual.Uplift) <= tolerance && Math.Abs(expected.Terms.Rift - actual.Depression) <= tolerance &&
                            Math.Abs(expected.Terms.Shoulder - actual.Shoulder) <= tolerance && Math.Abs(expected.Terms.Shear - actual.ShearContribution) <= tolerance, "Independent C2 component oracle mismatch.");
                        Require(BitConverter.DoubleToInt64Bits(actual.Applied) == BitConverter.DoubleToInt64Bits(applied) &&
                            (landmass.IsOcean(cell) ? height == 0 && raw == 0 : height >= 1), "Live diagnostic differs or changed geography.");
                        for (int channel = 0; channel < 3; channel++)
                        {
                            var guide = data.Geometry.GetGuide(cell, channel); var independent = oracle.GetGuide(cell, channel);
                            Require(guide.BoundaryIndex == independent.Edge && guide.Distance == independent.Distance, "Independent Dijkstra geometry mismatch.");
                            var field = tectonics.GetInfluence(cell);
                            float value = channel == 0 ? field.Compression : channel == 1 ? field.Extension : field.Shear;
                            Require(BitConverter.SingleToUInt32Bits(value) == BitConverter.SingleToUInt32Bits(oracle.Reconstructed(cell, channel)), "Independent Gaussian provenance reconstruction mismatch.");
                        }
                    }
                    CheckLock(data, c2Locks[$"{type}/{size}/{seed}/{variant}"]);
                    report.Record(request, name, grid, tectonics, landmass, baseValues, baselineValues, data, oracle, timer.Elapsed.TotalMilliseconds, allocated);
                    count++;
                }
                Require(facade.Variant == TectonicReliefVariant.Balanced && baseline.Profile.Variant == TectonicReliefVariant.Baseline, "Historical BASELINE depends on productive selection.");
                for (int stage = 0; stage < 3; stage++) Require(ReferenceEquals(inputs[stage], context.GetLayerData((GenerationStage)stage)) && hashes[stage] == Digest(inputs[stage]), "C2 changed upstream publication.");
                runner.RunNext(context); Require(context.GetLayerData(GenerationStage.Elevation) is LayerData<byte> && context.GetProgress().GetStatus(GenerationStage.Elevation) == GenerationStageStatus.Completed, "Complete Elevation did not publish.");
            }
        }
        calibration.Complete(Split);
        if (MantleCalibrationChecks.CalibrationOnly) return;
        if (Split != "reserved") mantle.Complete();
        Require(count == (Split == "all" ? 270 : Split == "training" ? 81 : 189), "Incomplete C2 matrix.");
        Console.WriteLine($"C3 PRODUCTIVE {count / 3}/{count / 3}: exact frozen C2 BALANCED raw/applied/provisional hashes; historical BASELINE/ALPINE preserved.");
        Console.WriteLine($"C2 MATRIX {Split}: {count}/{count}; independent geometry/noise/terms/composition, Gaussian provenance, C1 locks and upstream preservation PASS.");
    }
}

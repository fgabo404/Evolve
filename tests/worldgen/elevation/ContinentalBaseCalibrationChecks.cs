// Validates the independent B3 oracle, exploratory metrics and 270 shared-engine calibration evaluations.
// Faults, synthetic geography and experimental profiles remain test-only; production selection is never replaced.
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Elevation;
using Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;
using static Evolve.WorldGeneration.Elevation.Checks.ContinentalBaseCalibrationProfiles;

namespace Evolve.WorldGeneration.Elevation.Checks;

internal static class ContinentalBaseCalibrationChecks
{
    internal static string? DiagnosticDirectory { get; set; }
    internal static bool ControlsOnly { get; set; }
    private static readonly WorldType[] Types = [WorldType.Pangea, WorldType.Continents, WorldType.Archipelagos];
    internal static void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
    private static void Reject<T>(Action action) where T : Exception
    { try { action(); } catch (T) { return; } throw new InvalidOperationException($"Expected {typeof(T).Name}."); }

    private static (GenerationRequest Request, HexGridData Grid, LandmassData Landmass) Fixture(WorldType type = WorldType.Pangea,
        MapSize size = MapSize.Small, long seed = 0, Func<int, int, bool>? mask = null)
    {
        var grid = new HexGridData(size); var landmass = ContinentalGeometryChecks.Partition(grid, mask ?? ((c, r) => r < grid.Rows / 2));
        return (new GenerationRequest(seed, new WorldGenerationSettings(type, size)), grid, landmass);
    }

    // No productive composition/noise/geometry function is used to construct these expected terms.
    private static void CheckOracle(ContinentalBase data, ContinentalBaseOracle oracle, ElevationProfile profile, int id)
    {
        var expected = oracle.Evaluate(id, profile); var signals = data.GetRegionalFields(id);
        Require(Math.Abs(signals.Primary - expected.PrimarySignal) <= ContinentalBaseOracle.FieldTolerance &&
            Math.Abs(signals.Secondary - expected.SecondarySignal) <= ContinentalBaseOracle.FieldTolerance, "Independent regional lattice/seed mismatch.");
        Require(data.Geometry.GetCoastalDistance(id) == oracle.Distances[id], "Independent coastal reference mismatch.");
        Require(Math.Abs(data.GetRawBaseHeight(id) - expected.Raw) <= ContinentalBaseOracle.HeightTolerance &&
            Math.Abs(data.GetBaseHeight(id) - expected.Final) <= ContinentalBaseOracle.HeightTolerance, "Independent L0+C+G+R/raw/clamp mismatch.");
    }
    internal static void Composition()
    {
        foreach (var type in Types) foreach (long seed in new[] { 0L, -1L, long.MinValue, long.MaxValue })
        {
            var f = Fixture(type, seed: seed); var oracle = new ContinentalBaseOracle(f.Grid, f.Landmass, seed);
            foreach (var name in Names)
            {
                var p = Get(name, type); var data = ContinentalBase.Create(f.Request, f.Grid, f.Landmass, p);
                for (int id = 0; id < f.Grid.CellCount; id++) CheckOracle(data, oracle, p, id);
                for (int component = 1; component < oracle.Areas.Length; component++)
                    Require(data.Geometry.GetComponent(component).CellCount == oracle.Areas[component], "Independent component area mismatch.");
            }
        }
    }

    internal static void Mutations()
    {
        var f = Fixture(); var reference = new ContinentalBaseOracle(f.Grid, f.Landmass, 0); var p = Get("BASELINE", WorldType.Pangea);
        var detected = new Dictionary<string, bool>();
        foreach (int id in Enumerable.Range(0, f.Grid.CellCount).Where(f.Landmass.IsLand).Where(id => id % 19 == 0))
        {
            var t = reference.Evaluate(id, p);
            var mutations = new Dictionary<string, double>
            {
                ["omit L0"] = t.Raw - t.Initial,
                ["omit C"] = t.Raw - t.Coastal,
                ["omit G"] = t.Raw - t.Geometry,
                ["omit primary"] = t.Raw - t.Primary,
                ["omit secondary"] = t.Raw - t.Secondary,
                ["C sign"] = t.Raw - 2 * t.Coastal,
                ["G sign"] = t.Raw - 2 * t.Geometry,
                ["primary sign"] = t.Raw - 2 * t.Primary,
                ["secondary sign"] = t.Raw - 2 * t.Secondary,
                ["initial coefficient"] = t.Raw + 1,
                ["coast coefficient"] = t.Raw + .1 * t.Coastal,
                ["regional coefficient"] = t.Raw + .1 * t.Primary,
                ["coast scale"] = t.Raw - t.Coastal - p.CoastalAmplitude * Math.Exp(-reference.Distances[id] / (double)f.Grid.Rows / (2 * p.CoastalDecayScale))
            };
            foreach (var (name, raw) in mutations)
                detected[name] = detected.GetValueOrDefault(name) || Math.Abs(Math.Clamp(raw, 1, 40) - t.Final) > ContinentalBaseOracle.HeightTolerance;
        }
        Require(detected.Count == 13 && detected.Values.All(v => v), "An isolated term/sign/coefficient/scale mutation escaped the oracle.");
        // Deliberately forged clamp outputs are detected without editing or replacing production source.
        var lower = Extreme(1, 10, 1e-300, Math.Sqrt(1d / 20000)); var upper = Extreme(40, 1e-300, 10, 1e-10);
        foreach (var p2 in new[] { lower, upper })
        {
            var one = Fixture(mask: (c, r) => c == 10 && r == 20); var oracle = new ContinentalBaseOracle(one.Grid, one.Landmass, 0);
            var data = ContinentalBase.Create(one.Request, one.Grid, one.Landmass, p2); int id = 20 * 200 + 10;
            CheckOracle(data, oracle, p2, id); var expected = oracle.Evaluate(id, p2);
            Require(Math.Abs(expected.Raw - expected.Final) > ContinentalBaseOracle.HeightTolerance &&
                Math.Abs(Math.Clamp(expected.Raw, 0, 99) - expected.Final) > ContinentalBaseOracle.HeightTolerance, "Omitted/widened clamp mutation was not detected.");
        }
        Console.WriteLine("B3 MUTATIONS: 13 independent omissions/signs/coefficients/scales and lower/upper clamp controls detected; no production source mutation.");
    }
    private static ElevationProfile Extreme(double initial, double coast, double component, double scale) =>
        ElevationProfile.CreateExperimental(WorldType.Pangea, initial, coast, .035, component, scale, 2, 5, 1e-300, 1e-300);

    private static JsonElement[] References()
    {
        using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "b2-baseline-lock.json")));
        Require(doc.RootElement.GetProperty("baselineCommit").GetString() == "20222c41e74876eb9aeb612394054d42257cf539", "Wrong B2 lock provenance.");
        return doc.RootElement.GetProperty("worlds").EnumerateArray().Select(v => v.Clone()).ToArray();
    }
    internal static void Baseline()
    {
        var rows = References(); Require(rows.Length == 27, "Incomplete B2 reference lock.");
        Require(rows.Select(Key).Distinct().Count() == 27, "Duplicate B2 reference identity.");
        foreach (var row in rows) foreach (var field in row.EnumerateObject().Where(p => p.Name.EndsWith("_sha256", StringComparison.Ordinal)))
            Require(field.Value.GetString() is string hash && hash.Length == 64 && hash.All(Uri.IsHexDigit), "Malformed B2 digest.");
        foreach (var type in Types)
        {
            Require(!ReferenceEquals(Get("BASELINE", type), ElevationProfile.ForWorldType(type)), "Historical BASELINE follows productive selection.");
            Require(ReferenceEquals(Get("BALANCED", type), ElevationProfile.ForWorldType(type)), "Productive selection is not accepted BALANCED.");
        }
    }
    private static string Key(JsonElement row) => $"{row.GetProperty("world_type").GetString()}/{row.GetProperty("size").GetString()}/{row.GetProperty("seed").GetString()}";

    internal static void Profiles()
    {
        foreach (var type in Types) foreach (var name in Names)
        {
            var p = Get(name, type); Require(p.WorldType == type && typeof(ElevationProfile).GetProperties().All(v => v.SetMethod is null), "Experimental profile is mutable or mismatched.");
        }
        Reject<ArgumentException>(() => ElevationProfile.CreateExperimental(WorldType.Pangea, double.NaN, 3, .03, 3, .18, 2, 5, 18, 7));
        Reject<ArgumentException>(() => ElevationProfile.CreateExperimental(WorldType.Pangea, 18, -3, .03, 3, .18, 2, 5, 18, 7));
        Reject<ArgumentException>(() => ElevationProfile.CreateExperimental(WorldType.Pangea, 18, 3, .03, 3, .18, 5, 2, 18, 7));
        var f = Fixture(); Reject<ArgumentException>(() => ContinentalBase.Create(f.Request, f.Grid, f.Landmass, Get("BALANCED", WorldType.Continents)));
        Reject<ArgumentNullException>(() => ContinentalBase.Create(f.Request, f.Grid, f.Landmass, null!));
    }
    internal static void Isolation()
    {
        var f = Fixture(); var original = ContinentalBase.Create(f.Request, f.Grid, f.Landmass);
        foreach (var name in Names.Reverse())
        {
            _ = ContinentalBase.Create(f.Request, f.Grid, f.Landmass, Get(name, WorldType.Pangea));
            var stream = ElevationGenerator.CreateProcessRandom(f.Request, ElevationProcess.TectonicRelief);
            for (int i = 0; i < 10000; i++) _ = stream.NextUInt64();
        }
        Require(Hash(Values(original)) == Hash(Values(ContinentalBase.Create(f.Request, f.Grid, f.Landmass))), "Alternative order/draws changed baseline.");
        var seeds = ContinentalBaseOracle.Seeds(0); var expected = ElevationGenerator.CreateProcessRandom(f.Request, ElevationProcess.ContinentalBase);
        Require(seeds.Primary == expected.NextUInt64() && seeds.Secondary == expected.NextUInt64(), "Independent ELVBASE1 words disagree.");
    }

    internal static void Saturation()
    {
        var f = Fixture(mask: (c, r) => c == 10 && r == 20); var metrics = new ContinentalBaseCalibrationMetrics(f.Grid, f.Landmass); int id = 4010;
        foreach (double endpoint in new[] { 1d, 40d })
        {
            var p = Extreme(endpoint, 1e-300, 1e-300, Math.Sqrt(1d / 20000)); var data = ContinentalBase.Create(f.Request, f.Grid, f.Landmass, p);
            var raw = Enumerable.Range(0, data.CellCount).Select(data.GetRawBaseHeight).ToArray(); var distances = data.Geometry;
            var a = metrics.Analyze(Values(data), raw, Enumerable.Range(0, data.CellCount).Select(distances.GetCoastalDistance).ToArray());
            Require(raw[id] == endpoint && !a.Low[id] && !a.High[id] && (endpoint == 1 ? a.ExactLow[id] : a.ExactHigh[id]), "An exact endpoint was counted as clipped.");
        }
        var seam = Fixture(mask: (c, r) => r == 50 && (c == 0 || c == 199 || c == 100)); var m = new ContinentalBaseCalibrationMetrics(seam.Grid, seam.Landmass);
        var mask = Enumerable.Range(0, seam.Grid.CellCount).Select(seam.Landmass.IsLand).ToArray(); var regions = m.Regions(mask);
        Require(regions.Length == 2 && regions.Sum(r => r.Cells) == 3 && regions.Max(r => r.Cells) == 2, "Seam saturation connectivity is wrong.");
        foreach (var p in new[] { Extreme(1, 10, 1e-300, .01), Extreme(40, 1e-300, 10, 1e-10) })
        {
            var data = ContinentalBase.Create(f.Request, f.Grid, f.Landmass, p);
            var a = metrics.Analyze(Values(data), Enumerable.Range(0, data.CellCount).Select(data.GetRawBaseHeight).ToArray(), Enumerable.Range(0, data.CellCount).Select(data.Geometry.GetCoastalDistance).ToArray());
            Require((a.Low[id] ? a.LowRegions : a.HighRegions).Single().Cells == 1, "Clipped singleton region is wrong.");
        }
    }
    internal static void LocalMetrics()
    {
        var f = Fixture(); var metrics = new ContinentalBaseCalibrationMetrics(f.Grid, f.Landmass);
        var heights = Enumerable.Range(0, f.Grid.CellCount).Select(id => f.Landmass.IsLand(id) ? 5 + .03 * (id % 200) + .02 * (id / 200) : 0).ToArray();
        foreach (int radius in new[] { 2, 3, 4 })
        {
            var (low, range) = metrics.LocalEnvelope(heights, radius);
            foreach (int start in new[] { 0, 199, 200, 401, 49 * 200 + 199, 25 * 200 + 100 })
            {
                var seen = new HashSet<int> { start }; var pending = new Queue<(int Cell, int Depth)>(); pending.Enqueue((start, 0));
                while (pending.TryDequeue(out var item)) if (item.Depth < radius)
                    foreach (int next in ContinentalBaseOracle.Neighbors(f.Grid, item.Cell))
                        if (f.Landmass.IsLand(next) && seen.Add(next)) pending.Enqueue((next, item.Depth + 1));
                Require(low[start] == seen.Min(id => heights[id]) && range[start] == seen.Max(id => heights[id]) - low[start], "Local envelope differs from independent graph-ball enumeration.");
            }
        }
        var d = new ContinentalBaseCalibrationMetrics.Distribution([1, 2, 3, 4]);
        Require(d.Mean == 2.5 && d.Sd == Math.Sqrt(1.25) && Math.Abs(d.Quantile(.01) - 1.03) < 1e-14 && d.Quantile(.5) == 2.5, "Descriptive statistics disagree with hand-computed values.");
    }
    internal static void Topology()
    {
        var f = Fixture(); foreach (var type in Types) foreach (var name in Names)
        {
            var request = new GenerationRequest(0, new WorldGenerationSettings(type, MapSize.Small));
            var data = ContinentalBase.Create(request, f.Grid, f.Landmass, Get(name, type));
            foreach (double y in new[] { 0d, .2, .7, 1d }) Require(data.SampleRegionalFields(0, y) == data.SampleRegionalFields(1, y), "Experimental field seam is discontinuous.");
            Require(data.SampleRegionalFields(.2, 0) != data.SampleRegionalFields(.2, 1), "Experimental poles were wrapped.");
        }
    }
    internal static void Resolution()
    {
        foreach (var type in Types) foreach (var name in Names)
        {
            (double Primary, double Secondary)? expected = null;
            foreach (var size in Enum.GetValues<MapSize>())
            {
                var f = Fixture(type, size); var data = ContinentalBase.Create(f.Request, f.Grid, f.Landmass, Get(name, type)); var sample = data.SampleRegionalFields(.17, .63);
                Require(expected is null || sample == expected.Value, "Resolution changed normalized experimental fields."); expected = sample;
                Require((int)Math.Round(f.Grid.Rows * RelativeRadius) == (size == MapSize.Small ? 2 : size == MapSize.Medium ? 3 : 4), "Exploratory radius is not resolution-relative.");
            }
        }
    }

    private sealed class Unavailable(GenerationStage stage) : IWorldGenerationLayer
    { public GenerationStage Stage => stage; public LayerExecutionResult Execute(GenerationLayerInputs inputs) => LayerExecutionResult.Failed("Test-only unavailable downstream stage."); }
    internal static void Matrix()
    {
        using var b3Lock = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "b3-calibration-lock.json")));
        var historical = b3Lock.RootElement.GetProperty("worlds").EnumerateArray().ToDictionary(
            r => $"{r.GetProperty("world_type").GetString()}/{r.GetProperty("size").GetString()}/{r.GetProperty("seed").GetString()}/{r.GetProperty("variant").GetString()}",
            r => r.GetProperty("base_sha256").GetString());
        Require(historical.Count == 270, "B3 historical equivalence lock is incomplete.");
        var references = References().ToDictionary(Key);
        using var report = new ContinentalBaseCalibrationDiagnostics(DiagnosticDirectory);
        int evaluations = 0, worlds = 0, locked = 0, initialClip = 0, productiveWorlds = 0;
        // Evaluate all 27 training worlds before any of the 63 reserved worlds; candidates are never retuned.
        foreach (var (split, seeds) in new[] { ("training", TrainingSeeds), ("reserved", ReservedSeeds) })
        {
            foreach (var type in Types) foreach (var size in Enum.GetValues<MapSize>()) foreach (long seed in seeds)
            {
                var request = new GenerationRequest(seed, new WorldGenerationSettings(type, size));
                var runner = new WorldGenerationOrchestrator(new WorldGenerationLayerRegistry(Enum.GetValues<GenerationStage>().Select(stage => stage switch
                { GenerationStage.Grid => (IWorldGenerationLayer)new HexGridLayer(), GenerationStage.Tectonics => new TectonicPlatesLayer(), GenerationStage.Landmasses => new LandmassLayer(), GenerationStage.Elevation => new ElevationLayer(), _ => new Unavailable(stage) })));
                var context = runner.CreateGeneration(request); var progress = runner.RunUntil(context, GenerationStage.Landmasses);
                Require(progress.LastCompletedStage == GenerationStage.Landmasses, $"Upstream failed {type}/{size}/{seed}: {progress.GetFailure(GenerationStage.Landmasses)}");
                var prior = Enum.GetValues<GenerationStage>().Take(3).ToDictionary(s => s, s => context.GetLayerData(s)!); var hashes = prior.ToDictionary(p => p.Key, p => Digest(p.Value));
                var grid = ((LayerData<HexGridDescriptor>)prior[GenerationStage.Grid])[0].ToGridData(); var landmass = LandmassData.FromLayerData(prior[GenerationStage.Landmasses], grid);
                var oracle = new ContinentalBaseOracle(grid, landmass, seed); var metrics = new ContinentalBaseCalibrationMetrics(grid, landmass);
                double[]? baseline = null; int[]? raster = null; int width = 0, height = 0;
                if (DiagnosticDirectory is not null) raster = ContinentalBaseDiagnostics.BuildRaster(grid, out width, out height);
                foreach (string name in Names)
                {
                    var profile = Get(name, type); var timer = new Stopwatch(); long before = GC.GetAllocatedBytesForCurrentThread(); timer.Start();
                    var data = ContinentalBase.Create(request, grid, landmass, profile); timer.Stop(); long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
                    var diagnostic = Evolve.Engine.WorldGeneration.Layers.Elevation.ContinentalBaseDiagnostics.Create(request, grid, landmass,
                        Enum.Parse<ContinentalBaseVariant>(name, true));
                    var productive = name == "BALANCED" ? ContinentalBase.Create(request, grid, landmass) : null;
                    var live = name == "BALANCED" ? Evolve.Engine.WorldGeneration.Layers.Elevation.ContinentalBaseDiagnostics.Create(request, grid, landmass) : null;
                    var heights = Values(data); var raw = new double[grid.CellCount]; var primary = new double[grid.CellCount]; var secondary = new double[grid.CellCount];
                    for (int id = 0; id < grid.CellCount; id++)
                    {
                        CheckOracle(data, oracle, profile, id);
                        var sample = diagnostic.GetSample(id);
                        Require(BitConverter.DoubleToInt64Bits(sample.Final) == BitConverter.DoubleToInt64Bits(data.GetBaseHeight(id)) &&
                            BitConverter.DoubleToInt64Bits(sample.Raw) == BitConverter.DoubleToInt64Bits(data.GetRawBaseHeight(id)) &&
                            sample.CoastalDistance == oracle.Distances[id] && sample.LandmassId == landmass.GetLandmassId(id), "B4 Laboratory/B3 exact equivalence failed.");
                        if (productive is not null && live is not null)
                        {
                            var actual = live.GetSample(id);
                            Require(BitConverter.DoubleToInt64Bits(productive.GetBaseHeight(id)) == BitConverter.DoubleToInt64Bits(sample.Final) &&
                                BitConverter.DoubleToInt64Bits(actual.Final) == BitConverter.DoubleToInt64Bits(sample.Final) &&
                                BitConverter.DoubleToInt64Bits(actual.Raw) == BitConverter.DoubleToInt64Bits(sample.Raw) &&
                                actual.Primary == sample.Primary && actual.Secondary == sample.Secondary && actual.CoastalDistance == sample.CoastalDistance,
                                "B5 productive/Laboratory values differ from historical BALANCED.");
                        }
                        var expectedFields = data.GetRegionalFields(id);
                        Require(sample.Primary == expectedFields.Primary && sample.Secondary == expectedFields.Secondary &&
                            sample.Difference == sample.Final - (baseline is null ? sample.Final : baseline[id]), "B4 fields/difference mismatch.");
                        raw[id] = data.GetRawBaseHeight(id); (primary[id], secondary[id]) = data.GetRegionalFields(id);
                        Require(double.IsFinite(heights[id]) && (landmass.IsOcean(id) ? heights[id] == 0 : heights[id] is >= 1 and <= 40), "Calibration changed range/geography.");
                    }
                    var replay = ContinentalBase.Create(request, grid, landmass, profile);
                    Require(historical[$"{type}/{size}/{seed}/{name}"] == Hash(heights), "B4 changed a historical B3 base hash.");
                    Require(Hash(heights) == Hash(Values(replay)), "Calibration bitwise base replay failed.");
                    for (int id = 0; id < grid.CellCount; id++) { var next = replay.GetRegionalFields(id); Require(BitConverter.DoubleToInt64Bits(primary[id]) == BitConverter.DoubleToInt64Bits(next.Primary) && BitConverter.DoubleToInt64Bits(secondary[id]) == BitConverter.DoubleToInt64Bits(next.Secondary), "Calibration bitwise field replay failed."); }
                    var allHashes = new Dictionary<string, string>{{"coast_sha256",Hash(oracle.Distances)},{"primary_sha256",Hash(primary)},{"secondary_sha256",Hash(secondary)},{"base_sha256",Hash(heights)},
                        {"grid_sha256",hashes[GenerationStage.Grid]},{"tectonics_sha256",hashes[GenerationStage.Tectonics]},{"landmass_sha256",hashes[GenerationStage.Landmasses]}};
                    if (name == "BASELINE")
                    {
                        baseline = heights;
                        if (references.TryGetValue($"{type}/{size}/{seed}", out var reference))
                        { foreach (var (key, value) in allHashes) Require(reference.GetProperty(key).GetString() == value, $"Accepted B2 hash changed: {type}/{size}/{seed}/{key}"); locked++; }
                    }
                    if (productive is not null)
                    {
                        Require(Hash(Values(productive)) == historical[$"{type}/{size}/{seed}/BALANCED"], "B5 historical BALANCED hash changed.");
                        productiveWorlds++;
                    }
                    var analysis = metrics.Analyze(heights, raw, oracle.Distances);
                    if (name == "BASELINE" && type == WorldType.Archipelagos && split == "training") initialClip += metrics.LandIds.Count(id => analysis.Low[id]);
                    report.Record(request, name, split, metrics, analysis, baseline!, timer.Elapsed.TotalMilliseconds, allocated, allHashes, raster, width, height);
                    evaluations++;
                }
                runner.RunNext(context); Require(context.GetLayerData(GenerationStage.Elevation) is LayerData<byte> && context.GetProgress().GetStatus(GenerationStage.Elevation) == GenerationStageStatus.Completed, "Complete Elevation did not publish.");
                foreach (var (stage, data) in prior) Require(ReferenceEquals(data, context.GetLayerData(stage)) && hashes[stage] == Digest(data), "Calibration mutated upstream publication.");
                worlds++;
            }
            report.Checkpoint(split); Console.WriteLine($"B3 SPLIT {split}: cumulative {worlds} worlds / {evaluations} evaluations; no candidate adjustment.");
        }
        Require(worlds == 90 && evaluations == 270 && locked == 27 && initialClip == 1464 && productiveWorlds == 90, "Incomplete matrix, B2 lock coverage or initial Archipelagos saturation mismatch.");
        Console.WriteLine("B5 MATRIX: 90/90 productive BALANCED hashes matched B3; upstream publication identities/hashes preserved.");
        Console.WriteLine("B3 MATRIX: 270/270; 90 shared immutable cohorts; 27/27 B2 locks (189 hashes); 1464 original lower-clipped cells traced; complete oracle/replay/preservation and complete Elevation integration PASS.");
    }

    internal static double[] Values(ContinentalBase data) => Enumerable.Range(0, data.CellCount).Select(data.GetBaseHeight).ToArray();
    internal static string Hash<T>(T[] values) where T : unmanaged => Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(values.AsSpan())));
    private static string Digest(LayerData data) => data switch
    { LayerData<HexGridDescriptor> x => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join(',', x.Select(d => d.Size))))), LayerData<uint> x => Hash(x.ToArray()), LayerData<int> x => Hash(x.ToArray()), _ => throw new InvalidOperationException("Unknown publication type.") };
}

// Exercises the production regional base and provisional profiles without GPU or final Elevation publication.
// Controlled masks stay test-only; the real matrix uses the actual orchestrator and all accepted upstream layers.
using System.Diagnostics;
using System.Security.Cryptography;
using System.Runtime.InteropServices;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Elevation;
using Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

namespace Evolve.WorldGeneration.Elevation.Checks;

internal static class ContinentalBaseChecks
{
    internal static string? DiagnosticDirectory { get; set; }
    private sealed record Fixture(GenerationRequest Request, HexGridData Grid, LandmassData Landmass, ContinentalBase Base);

    private static Fixture Controlled(WorldType type = WorldType.Pangea, MapSize size = MapSize.Small,
        long seed = 0, Func<int, int, bool>? mask = null)
    {
        var grid = new HexGridData(size);
        var landmass = ContinentalGeometryChecks.Partition(grid, mask ?? ((c, r) => r < grid.Rows / 2));
        var request = new GenerationRequest(seed, new WorldGenerationSettings(type, size));
        return new(request, grid, landmass, HistoricalBase(request, grid, landmass));
    }

    // B2 is a historical regression: its explicit original coefficients must not follow B5 defaults.
    private static ContinentalBase HistoricalBase(GenerationRequest request, HexGridData grid, LandmassData landmass)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ContinentalBase.Create(request, grid, landmass,
            ContinentalBaseProfiles.Get(ContinentalBaseVariant.Baseline, request.Settings.WorldType));
    }

    public static void DefensiveHistogram()
    {
        int[] source = [4, 3, 2];
        var component = new ContinentalGeometry.Component(1, 9, .09, .9, 2, 7d / 9, source);
        source[0] = 999; Array.Fill(source, -7);
        Require(component.DistanceFrequencies.SequenceEqual(new[] { 4, 3, 2 }) && component.CoastalCellCount == 4, "Retained source array changed the component histogram.");
        Reject<NotSupportedException>(() => ((IList<int>)component.DistanceFrequencies)[0] = 999);
    }

    public static void Profiles()
    {
        var profiles = ProductiveTypes.Select(ElevationProfile.ForWorldType).ToArray();
        Require(profiles.Select(p => p.WorldType).SequenceEqual(ProductiveTypes), "Incomplete profile dispatch.");
        Require(typeof(ElevationProfile).IsSealed && !typeof(ElevationProfile).IsPublic &&
            typeof(ElevationProfile).GetProperties().All(p => p.SetMethod is null), "Profile exposes mutation or a public layer.");
        foreach (var p in profiles)
        {
            Require(new[] { p.InitialLevel, p.CoastalAmplitude, p.CoastalDecayScale, p.ComponentAmplitude, p.ComponentScale, p.PrimaryAmplitude, p.SecondaryAmplitude }
                .All(x => double.IsFinite(x) && x > 0), "Invalid coefficient.");
            Require(p.PrimaryFrequency > 0 && p.SecondaryFrequency > p.PrimaryFrequency && p.PrimaryAmplitude > p.SecondaryAmplitude, "Regional scale hierarchy lost.");
        }
        Require(profiles[0].PrimaryFrequency < profiles[1].PrimaryFrequency && profiles[1].PrimaryFrequency < profiles[2].PrimaryFrequency &&
            profiles[0].CoastalAmplitude < profiles[1].CoastalAmplitude && profiles[1].CoastalAmplitude < profiles[2].CoastalAmplitude, "World-type scale/coast distinctions lost.");
        Require(ElevationProfile.MinimumBaseHeight == 1 && ElevationProfile.MaximumBaseHeight == 40, "Provisional common base interval changed.");
        Reject<NotSupportedException>(() => ElevationProfile.ForWorldType(WorldType.RealEarth));
        Reject<ArgumentOutOfRangeException>(() => ElevationProfile.ForWorldType((WorldType)99));
    }

    public static void Domain()
    {
        foreach (long seed in new[] { 0L, 1L, -1L, long.MinValue, long.MaxValue })
        {
            var f = Controlled(seed: seed);
            var stream = new DeterministicStageRandom(DeterministicStageRandom.DeriveSeed(seed, GenerationStage.Elevation) ^ 0x3145534142564C45UL);
            ulong primary = stream.NextUInt64(), secondary = stream.NextUInt64();
            foreach (var point in new[] { (.125, .25), (.73, .9), (0d, 0d), (1d, 1d) })
            {
                var actual = f.Base.SampleRegionalFields(point.Item1, point.Item2);
                double x = point.Item1 - Math.Floor(point.Item1);
                Require(actual.Primary == PeriodicTectonicNoise.Sample(x, point.Item2, 1, 1, f.Base.Profile.PrimaryFrequency, primary) &&
                    actual.Secondary == PeriodicTectonicNoise.Sample(x, point.Item2, 1, 1, f.Base.Profile.SecondaryFrequency, secondary), "Base is not derived from the first two ELVBASE1 words.");
            }
            foreach (var process in Enum.GetValues<ElevationProcess>().Where(p => p != ElevationProcess.ContinentalBase))
            {
                var unrelated = ElevationGenerator.CreateProcessRandom(f.Request, process);
                for (int draw = 0; draw < 10000; draw++) _ = unrelated.NextUInt64();
            }
            var repeat = HistoricalBase(f.Request, f.Grid, f.Landmass);
            Require(Enumerable.Range(0, f.Grid.CellCount).All(id => repeat.GetBaseHeight(id) == f.Base.GetBaseHeight(id)), "Other domains shifted Continental Base.");
        }
    }

    public static void Determinism()
    {
        var f = Controlled(); var repeat = HistoricalBase(f.Request, f.Grid, f.Landmass);
        var changed = HistoricalBase(new GenerationRequest(1, f.Request.Settings), f.Grid, f.Landmass);
        Require(BitwiseEqual(Values(f.Base), Values(repeat)) && !BitwiseEqual(Values(f.Base), Values(changed)), "Seed replay or variation failed.");
        double[] copy = Values(f.Base); copy[0] = -100;
        Require(f.Base.GetBaseHeight(0) > 0 && !typeof(ContinentalBase).IsPublic &&
            typeof(ContinentalBase).GetProperties().All(p => p.SetMethod is null), "Mutable base heights escaped.");
        Reject<ArgumentOutOfRangeException>(() => f.Base.GetBaseHeight(-1));
        Reject<ArgumentOutOfRangeException>(() => f.Base.GetBaseHeight(f.Grid.CellCount));
        Reject<ArgumentOutOfRangeException>(() => f.Base.GetRegionalFields(f.Grid.CellCount));
    }

    public static void Periodicity()
    {
        foreach (var type in ProductiveTypes)
        {
            var f = Controlled(type);
            foreach (double y in new[] { 0d, .123, .5, .999, 1d })
            {
                Require(f.Base.SampleRegionalFields(0, y) == f.Base.SampleRegionalFields(1, y), "Exact seam equality failed.");
                foreach (double x in new[] { -.0001, .125, .73, .9999 })
                    foreach (int image in new[] { -1000, -1, 0, 1, 1000 })
                        Near(f.Base.SampleRegionalFields(x, y), f.Base.SampleRegionalFields(x + image, y), 1e-10);
                const double h = 1e-6;
                var left = f.Base.SampleRegionalFields(-h, y); var right = f.Base.SampleRegionalFields(h, y);
                var seam = f.Base.SampleRegionalFields(0, y);
                Near(left, right, 1e-4);
                Require(Math.Abs((right.Primary - seam.Primary) / h - (seam.Primary - left.Primary) / h) < .05 &&
                    Math.Abs((right.Secondary - seam.Secondary) / h - (seam.Secondary - left.Secondary) / h) < .05, "Seam derivative discontinuity.");
            }
        }
    }

    public static void Poles()
    {
        var f = Controlled(mask: (c, r) => r < 5 || r >= 95);
        Require(f.Base.Geometry.GetCoastalDistance(0) == 4 && f.Base.Geometry.GetCoastalDistance(99 * 200) == 4, "Fictitious polar coasts.");
        Require(Enumerable.Range(0, 20).Any(i => f.Base.SampleRegionalFields(i / 20d, 0) != f.Base.SampleRegionalFields(i / 20d, 1)), "North and south were wrapped.");
        foreach (int id in new[] { 0, 199, 19800, 19999 })
        {
            var offset = f.Grid.GetOffset(id);
            Near(f.Base.GetRegionalFields(id), f.Base.SampleRegionalFields((offset.Column + 2d / 3) / f.Grid.Columns,
                (offset.Row + .5 * (offset.Column & 1) + .5) / (f.Grid.Rows + .5)), 0);
        }
        Reject<ArgumentOutOfRangeException>(() => f.Base.SampleRegionalFields(0, -1e-12));
        Reject<ArgumentOutOfRangeException>(() => f.Base.SampleRegionalFields(0, 1 + 1e-12));
        Reject<ArgumentOutOfRangeException>(() => f.Base.SampleRegionalFields(double.NaN, .5));
    }

    public static void Range()
    {
        foreach (var type in ProductiveTypes) Validate(Controlled(type));
        Validate(Controlled(mask: (c, r) => false));
        var f = Controlled();
        Require(Values(f.Base).Any(h => h > 0 && h != Math.Truncate(h)), "Intermediate heights were quantized.");
        Reject<ArgumentNullException>(() => ContinentalBase.Create(null!, f.Grid, f.Landmass));
        Reject<ArgumentNullException>(() => ContinentalBase.Create(f.Request, null!, f.Landmass));
        Reject<ArgumentNullException>(() => ContinentalBase.Create(f.Request, f.Grid, null!));
        Reject<ArgumentException>(() => ContinentalBase.Create(new GenerationRequest(0, new WorldGenerationSettings(WorldType.Pangea, MapSize.Large)), f.Grid, f.Landmass));
        Reject<ArgumentException>(() => ContinentalBase.Create(f.Request, new HexGridData(MapSize.Large), f.Landmass));
        Reject<NotSupportedException>(() => ContinentalBase.Create(new GenerationRequest(0, new WorldGenerationSettings(WorldType.RealEarth, MapSize.Small)), f.Grid, f.Landmass));
    }

    private static void Validate(Fixture f)
    {
        for (int id = 0; id < f.Grid.CellCount; id++)
        {
            double height = f.Base.GetBaseHeight(id); var fields = f.Base.GetRegionalFields(id);
            Require(double.IsFinite(height) && (f.Landmass.IsOcean(id) ? height == 0 : height is >= 1 and <= 40), "Invalid land/ocean base height.");
            Require(double.IsFinite(fields.Primary) && fields.Primary is >= -1 and <= 1 && double.IsFinite(fields.Secondary) && fields.Secondary is >= -1 and <= 1, "Invalid regional fields.");
        }
    }

    public static void Resolution()
    {
        foreach (var type in ProductiveTypes)
        {
            var worlds = Enum.GetValues<MapSize>().Select(size => Controlled(type, size)).ToArray();
            foreach (double x in new[] { 0d, .13, .5, .97 })
                foreach (double y in new[] { 0d, .25, .61, 1d })
                {
                    var expected = worlds[0].Base.SampleRegionalFields(x, y);
                    foreach (var f in worlds) Near(expected, f.Base.SampleRegionalFields(x, y), 0);
                }
            foreach (var f in worlds) Require(ReferenceEquals(f.Base.Profile, worlds[0].Base.Profile), "Resolution changed height coefficients.");
        }
    }

    public static void Geography()
    {
        var f = Controlled();
        var original = ContinentalGeometry.Calculate(f.Grid, f.Landmass);
        for (int id = 0; id < f.Grid.CellCount; id++)
        {
            Require((f.Base.GetBaseHeight(id) > 0) == f.Landmass.IsLand(id) &&
                f.Base.Geometry.GetCoastalDistance(id) == original.GetCoastalDistance(id) &&
                f.Grid.GetCellId(f.Grid.GetOffset(id)) == id, "Base altered geography, distances or CellIds.");
            int component = f.Landmass.GetLandmassId(id);
            if (component > 0) Require(f.Base.Geometry.GetComponent(component).LandmassId == component, "Base relabeled a component.");
        }
    }

    public static void Shapes()
    {
        Func<int, int, bool>[] masks = [(c,r)=>c==10&&r==20, (c,r)=>r==30&&c is >=20 and <=60,
            (c,r)=>(c<5||c>=195)&&r is >=40 and <=50,
            (c,r)=>(c is >=40 and <=52&&r is >=40 and <=50)||(c is >=48 and <=62&&r is >=47 and <=49)];
        foreach (var mask in masks) foreach (var type in ProductiveTypes) Validate(Controlled(type, mask: mask));
    }

    public static void NotDistanceOnly()
    {
        foreach (var type in ProductiveTypes)
        {
            var f = Controlled(type);
            var coast = Enumerable.Range(0, f.Grid.CellCount).Where(id => f.Landmass.IsLand(id) && f.Base.Geometry.GetCoastalDistance(id) == 0).Select(f.Base.GetBaseHeight).ToArray();
            var interior = Enumerable.Range(0, f.Grid.CellCount).Where(id => f.Landmass.IsLand(id) && f.Base.Geometry.GetCoastalDistance(id) >= 10).Select(f.Base.GetBaseHeight).ToArray();
            Require(coast.Max() - coast.Min() > 1e-6 && interior.Min() < coast.Max(), "Distance alone imposed terrain height or prevented low interiors/high coasts.");
        }
    }

    public static void ProfileDifferences()
    {
        var worlds = ProductiveTypes.Select(type => Controlled(type)).ToArray();
        for (int first = 0; first < worlds.Length; first++) for (int second = first + 1; second < worlds.Length; second++)
            Require(!Values(worlds[first].Base).SequenceEqual(Values(worlds[second].Base)), "Profiles have identical outputs under controlled inputs.");
    }

    private sealed class Unavailable(GenerationStage stage) : IWorldGenerationLayer
    {
        public GenerationStage Stage => stage;
        public LayerExecutionResult Execute(GenerationLayerInputs inputs) => LayerExecutionResult.Failed("Test-only unavailable downstream stage.");
    }

    public static void ProductiveMatrix()
    {
        _ = Controlled();
        using var diagnostics = new ContinentalBaseDiagnostics(DiagnosticDirectory);
        int count = 0;
        foreach (var type in ProductiveTypes) foreach (var size in Enum.GetValues<MapSize>()) foreach (long seed in new[] { 0L, 1L, -1L })
        {
            var layers = Enum.GetValues<GenerationStage>().Select(stage => stage switch
            {
                GenerationStage.Grid => (IWorldGenerationLayer)new HexGridLayer(),
                GenerationStage.Tectonics => new TectonicPlatesLayer(),
                GenerationStage.Landmasses => new LandmassLayer(),
                GenerationStage.Elevation => new ElevationLayer(),
                _ => new Unavailable(stage)
            });
            var runner = new WorldGenerationOrchestrator(new WorldGenerationLayerRegistry(layers));
            var request = new GenerationRequest(seed, new WorldGenerationSettings(type, size));
            var context = runner.CreateGeneration(request);
            var progress = runner.RunUntil(context, GenerationStage.Landmasses);
            Require(progress.LastCompletedStage == GenerationStage.Landmasses, $"Real upstream {type}/{size}/{seed} failed: {progress.GetFailure(GenerationStage.Landmasses)}");
            var prior = Enum.GetValues<GenerationStage>().Take(3).ToDictionary(s => s, s => context.GetLayerData(s)!);
            var hashes = prior.ToDictionary(p => p.Key, p => Digest(p.Value));
            var grid = ((LayerData<HexGridDescriptor>)prior[GenerationStage.Grid])[0].ToGridData();
            var landmass = LandmassData.FromLayerData(prior[GenerationStage.Landmasses], grid);
            var timer = new Stopwatch(); long before = GC.GetAllocatedBytesForCurrentThread();
            timer.Start(); var result = HistoricalBase(request, grid, landmass); timer.Stop();
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            var f = new Fixture(request, grid, landmass, result); Validate(f);
            var repeat = HistoricalBase(request, grid, landmass);
            Require(BitwiseEqual(Values(result), Values(repeat)), "Real complete double base replay mismatch.");
            for (int id = 0; id < grid.CellCount; id++)
            {
                var first = result.GetRegionalFields(id); var second = repeat.GetRegionalFields(id);
                Require(BitConverter.DoubleToInt64Bits(first.Primary) == BitConverter.DoubleToInt64Bits(second.Primary) &&
                    BitConverter.DoubleToInt64Bits(first.Secondary) == BitConverter.DoubleToInt64Bits(second.Secondary), "Real regional bitwise replay mismatch.");
            }
            runner.RunNext(context);
            Require(context.GetProgress().GetStatus(GenerationStage.Elevation) == GenerationStageStatus.Completed && context.GetLayerData(GenerationStage.Elevation) is LayerData<byte>, "Complete Elevation did not publish.");
            foreach (var (stage, data) in prior) Require(ReferenceEquals(data, context.GetLayerData(stage)) && Digest(data) == hashes[stage], "Upstream publication changed.");
            diagnostics.Record(request, grid, landmass, result, timer.Elapsed.TotalMilliseconds, allocated, hashes);
            count++;
        }
        Require(count == 27, "Incomplete B2 real matrix.");
        Console.WriteLine("B2-13/B2-14: 27/27 real worlds; exact replay, complete upstream identities/hashes and complete Elevation integration PASS.");
    }

    private static readonly WorldType[] ProductiveTypes = [WorldType.Pangea, WorldType.Continents, WorldType.Archipelagos];
    private static double[] Values(ContinentalBase data) => Enumerable.Range(0, data.CellCount).Select(data.GetBaseHeight).ToArray();
    // Exact replay covers signed zero as well as ordinary finite numeric equality.
    private static bool BitwiseEqual(double[] first, double[] second) =>
        MemoryMarshal.AsBytes(first.AsSpan()).SequenceEqual(MemoryMarshal.AsBytes(second.AsSpan()));
    private static string Digest(LayerData data) => data switch
    {
        LayerData<HexGridDescriptor> grid => Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(string.Join(',', grid.Select(d => d.Size))))),
        LayerData<uint> words => Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(words.ToArray().AsSpan()))),
        LayerData<int> words => Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(words.ToArray().AsSpan()))),
        _ => throw new InvalidOperationException("Unexpected upstream storage.")
    };
    private static void Near((double Primary, double Secondary) a, (double Primary, double Secondary) b, double tolerance) =>
        Require(Math.Abs(a.Primary - b.Primary) <= tolerance && Math.Abs(a.Secondary - b.Secondary) <= tolerance, "Regional field comparison failed.");
    private static void Reject<T>(Action action) where T : Exception
    { try { action(); } catch (T) { return; } throw new InvalidOperationException($"Expected {typeof(T).Name}."); }
    private static void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
}

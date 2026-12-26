// Exercises E1's production reader, independent scalar oracle, deliberate faults and real 27-world matrix.
// Synthetic partitions exist only in these checks; no fake terrain or partial Elevation can enter production.
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Elevation;
using Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

namespace Evolve.WorldGeneration.Elevation.Checks;

internal static class TerrainDetailChecks
{
    internal static string? OutputDirectory { get; set; }
    internal static readonly WorldType[] Types = [WorldType.Pangea, WorldType.Continents, WorldType.Archipelagos];
    internal static void Require(bool pass, string message) { if (!pass) throw new InvalidOperationException(message); }
    internal static void Near(double a, double b, double tolerance = 3e-11) => Require(double.IsFinite(a) && double.IsFinite(b) && Math.Abs(a - b) <= tolerance, $"E1 mismatch: {a:G17} / {b:G17}.");
    private static void Reject<T>(Action action) where T : Exception
    { try { action(); } catch (T) { return; } throw new InvalidOperationException($"Expected {typeof(T).Name}."); }

    private sealed class Unavailable(GenerationStage stage) : IWorldGenerationLayer
    {
        public GenerationStage Stage => stage;
        public LayerExecutionResult Execute(GenerationLayerInputs inputs) => LayerExecutionResult.Failed("Test-only unavailable later stage.");
    }

    internal sealed record World(GenerationRequest Request, HexGridData Grid, TectonicData Tectonics, LandmassData Landmass,
        ContinentalBase Base, TectonicRelief Relief, MantleAdjustment Mantle, GenerationContext Context, LayerData[] Publications)
    {
        internal TerrainDetail Detail() => new(Request, Grid, Tectonics, Landmass, Base, Relief, Mantle, TerrainDetailVariant.Baseline);
    }

    internal static World Create(WorldType type, MapSize size, long seed)
    {
        var request = new GenerationRequest(seed, new WorldGenerationSettings(type, size));
        var runner = new WorldGenerationOrchestrator(new WorldGenerationLayerRegistry(Enum.GetValues<GenerationStage>().Select(stage => stage switch
        {
            GenerationStage.Grid => (IWorldGenerationLayer)new HexGridLayer(), GenerationStage.Tectonics => new TectonicPlatesLayer(),
            GenerationStage.Landmasses => new LandmassLayer(), _ => new Unavailable(stage)
        })));
        var context = runner.CreateGeneration(request); runner.RunUntil(context, GenerationStage.Landmasses);
        Require(context.GetProgress().LastCompletedStage == GenerationStage.Landmasses, "E1 real prerequisites failed.");
        LayerData[] publications = Enumerable.Range(0, 3).Select(i => context.GetLayerData((GenerationStage)i)!).ToArray();
        var grid = ((LayerData<HexGridDescriptor>)publications[0])[0].ToGridData();
        var tectonics = TectonicData.FromLayerData(publications[1], grid); var landmass = LandmassData.FromLayerData(publications[2], grid);
        var baseData = ContinentalBase.Create(request, grid, landmass);
        var relief = TectonicRelief.Create(request, grid, tectonics, landmass, baseData);
        return new(request, grid, tectonics, landmass, baseData, relief,
            new MantleAdjustment(request, grid, tectonics, landmass, relief), context, publications);
    }

    internal static void ProfilesAndDomains()
    {
        foreach (var type in Types)
        {
            var actual = TerrainDetailProfile.ForWorldType(type,TerrainDetailVariant.Baseline); var expected = TerrainDetailOracle.Profile(type);
            Require((actual.RegionalAmplitude, actual.IntermediateAmplitude, actual.LocalAmplitude, actual.RegionalFrequency,
                actual.IntermediateFrequency, actual.LocalFrequency) == expected && actual.WorldType == type, "E1 profile mismatch.");
            Require(typeof(TerrainDetailProfile).GetProperties().All(p => p.SetMethod is null), "Mutable E1 profile.");
            // The highest octave has at least four nearest-center spacings at the smallest supported resolution.
            Require(300d / (4 * actual.LocalFrequency) >= 4 * Math.Sqrt(3), "E1 finest frequency aliases cell spacing.");
        }
        Reject<NotSupportedException>(() => TerrainDetailProfile.ForWorldType(WorldType.RealEarth,TerrainDetailVariant.Baseline));
        Reject<ArgumentOutOfRangeException>(() => TerrainDetailProfile.ForWorldType((WorldType)99,TerrainDetailVariant.Baseline));
        foreach (long seed in new[] { 0L, 1, -1, long.MinValue, long.MaxValue })
        {
            var request = new GenerationRequest(seed, new WorldGenerationSettings(WorldType.Pangea, MapSize.Small));
            var random = ElevationGenerator.CreateProcessRandom(request, ElevationProcess.TerrainDetail);
            var words = TerrainDetail.DrawFieldSeeds(random);
            Require(words == (TerrainDetailOracle.Word(seed, 1), TerrainDetailOracle.Word(seed, 2), TerrainDetailOracle.Word(seed, 3)) &&
                random.NextUInt64() == TerrainDetailOracle.Word(seed, 4) && TerrainDetail.SeedWordCount == 3, "E1 did not consume exactly three ordered words.");
            foreach (var domain in Enum.GetValues<ElevationProcess>())
            {
                var before = ElevationGenerator.CreateProcessRandom(request, domain).NextUInt64();
                _ = TerrainDetail.DrawFieldSeeds(ElevationGenerator.CreateProcessRandom(request, ElevationProcess.TerrainDetail));
                Require(before == ElevationGenerator.CreateProcessRandom(request, domain).NextUInt64(), "E1 altered another domain.");
            }
        }
    }

    internal static void ControlledAndFaults()
    {
        // Smooth plain, plateau, belt, steep slope, depression, low/mountainous coast and small-island coast.
        (string Name, double H, double R, double T, int C)[] cases = [("plain", 5, 0, 0, 10), ("plateau", 50, 0, 0, 10),
            ("mountain", 50, 8, 35, 10), ("slope", 25, 6, 12, 10), ("depression", 1, 1, -8, 10),
            ("low-coast", 3, .1, 0, 0), ("mountain-coast", 50, 8, 35, 0), ("small-island", 35, 0, 20, 0)];
        foreach (var type in Types)
        foreach (var c in cases)
        foreach (var fields in new[] { new TerrainDetailFields(.7, -.4, .2), new(-1, -1, -1), new(1, 1, 1) })
        {
            var profile = TerrainDetailProfile.ForWorldType(type,TerrainDetailVariant.Baseline);
            var actual = TerrainDetail.Evaluate(profile, c.H, c.R, c.T, c.C, 100, fields, true);
            CheckSample(actual, TerrainDetailOracle.Evaluate(type, c.H, c.R, c.T, c.C, 100, fields, true));
            Require(actual.Provisional >= 1 && Math.Abs(actual.Raw) <= profile.MaximumAbsoluteDetail + 1e-12 &&
                actual.RegionalAmplitude <= profile.RegionalAmplitude && actual.IntermediateAmplitude <= profile.IntermediateAmplitude &&
                actual.LocalAmplitude <= profile.LocalAmplitude, "E1 bounds failed.");
        }
        var plateau = TerrainDetail.Adapt(50, 0, 0, 10, 100); var mountain = TerrainDetail.Adapt(50, 8, 35, 10, 100);
        Require(mountain.Local > plateau.Local * 5 && plateau.Regional > plateau.Local, "Plateaus and mountains receive the same morphology.");
        foreach (double boundary in new[] { 8d, 40 }) Near(TerrainDetail.Adapt(boundary - 1e-7, 1, 2, 2, 100).Regional,
            TerrainDetail.Adapt(boundary + 1e-7, 1, 2, 2, 100).Regional, 1e-7);
        foreach (double boundary in new[] { .25, 4 }) Near(TerrainDetail.Adapt(25, boundary - 1e-7, 2, 2, 100).Local,
            TerrainDetail.Adapt(25, boundary + 1e-7, 2, 2, 100).Local, 1e-7);
        Near(TerrainDetail.Roughness(10, []), 0); Near(TerrainDetail.Roughness(10, [10, 10]), 0);
        Near(TerrainDetail.Roughness(10, [8, 12]), 2);
        Reject<ArgumentException>(() => TerrainDetail.Roughness(10, [0]));
        Reject<ArgumentException>(() => TerrainDetail.Adapt(10, double.NaN, 0, 0, 100));
        Reject<ArgumentException>(() => TerrainDetail.Evaluate(TerrainDetailProfile.ForWorldType(WorldType.Pangea,TerrainDetailVariant.Baseline), 0, 0, 0, -1, 100, new(double.NaN, 0, 0), false));
        Reject<ArgumentException>(() => TerrainDetail.Evaluate(TerrainDetailProfile.ForWorldType(WorldType.Pangea,TerrainDetailVariant.Baseline), 1, 0, 0, -1, 100, default, false));
        var p = TerrainDetailProfile.ForWorldType(WorldType.Pangea,TerrainDetailVariant.Baseline);
        var uncapped = TerrainDetail.Evaluate(p, 120, 8, 35, 10, 100, new(1, 1, 1), true);
        Require(uncapped.Provisional > 120, "E1 prematurely capped total height at 99.");
        var ocean = TerrainDetail.Evaluate(p, 0, 0, 0, -1, 100, new(1, -1, 1), false);
        Require(ocean.Raw == 0 && ocean.Applied == 0 && ocean.Provisional == 0, "Nonzero spatial fields elevated an ocean cell.");
        var sample = TerrainDetail.Evaluate(p, 2, 2, 5, 2, 100, new(-.9, -.7, -.3), true);
        Require(sample.FloorActive && sample.Provisional == 1, "Controlled floor was not exercised.");
        TerrainDetailSample[] mutations = [sample with { Regional = sample.Intermediate }, sample with { Intermediate = sample.Intermediate * 2 },
            sample with { Local = 0 }, sample with { Raw = -sample.Raw }, sample with { Applied = sample.Raw },
            sample with { RegionalAmplitude = p.RegionalAmplitude }, sample with { Roughness = sample.Roughness + 1 }];
        var expectedSample = TerrainDetailOracle.Evaluate(WorldType.Pangea, 2, 2, 5, 2, 100, new(-.9, -.7, -.3), true);
        foreach (var mutant in mutations) Reject<InvalidOperationException>(() => CheckSample(mutant, expectedSample));
        Console.WriteLine("E1 synthetic plains/plateaus/mountains/slopes/depressions/coasts/islands, continuous endpoints, bounded scales and deliberate scalar faults PASS.");
    }

    // Compare every exposed value, not only final heights, so cancellation cannot conceal swapped or missing terms.
    internal static void CheckSample(TerrainDetailSample a, TerrainDetailSample b)
    {
        Near(a.Previous, b.Previous); Near(a.Roughness, b.Roughness); Near(a.TectonicContribution, b.TectonicContribution);
        Require(a.CoastalDistance == b.CoastalDistance, "E1 coast differs.");
        double[] left = [a.Fields.Regional, a.Fields.Intermediate, a.Fields.Local, a.Response.Height, a.Response.Roughness,
            a.Response.Tectonics, a.Response.Coast, a.Response.Regional, a.Response.Intermediate, a.Response.Local,
            a.RegionalAmplitude, a.IntermediateAmplitude, a.LocalAmplitude, a.Regional, a.Intermediate, a.Local, a.Raw, a.Applied, a.Provisional];
        double[] right = [b.Fields.Regional, b.Fields.Intermediate, b.Fields.Local, b.Response.Height, b.Response.Roughness,
            b.Response.Tectonics, b.Response.Coast, b.Response.Regional, b.Response.Intermediate, b.Response.Local,
            b.RegionalAmplitude, b.IntermediateAmplitude, b.LocalAmplitude, b.Regional, b.Intermediate, b.Local, b.Raw, b.Applied, b.Provisional];
        for (int i = 0; i < left.Length; i++) Near(left[i], right[i]);
    }

    internal static void IdentityAndTopology()
    {
        var w = Create(WorldType.Pangea, MapSize.Small, 0); var detail = w.Detail();
        Reject<ArgumentException>(() => new TerrainDetail(new GenerationRequest(w.Request.Seed, w.Request.Settings), w.Grid, w.Tectonics, w.Landmass, w.Base, w.Relief, w.Mantle));
        Reject<ArgumentException>(() => new TerrainDetail(w.Request, new HexGridData(MapSize.Small), w.Tectonics, w.Landmass, w.Base, w.Relief, w.Mantle));
        var otherBase = ContinentalBase.Create(w.Request, w.Grid, w.Landmass);
        Reject<ArgumentException>(() => new TerrainDetail(w.Request, w.Grid, w.Tectonics, w.Landmass, otherBase, w.Relief, w.Mantle));
        Reject<ArgumentException>(() => new TerrainDetail(w.Request, w.Grid, TectonicData.FromLayerData(w.Publications[1], w.Grid), w.Landmass, w.Base, w.Relief, w.Mantle));
        Reject<ArgumentException>(() => new TerrainDetail(w.Request, w.Grid, w.Tectonics, LandmassData.FromLayerData(w.Publications[2], w.Grid), w.Base, w.Relief, w.Mantle));
        var otherRelief = TectonicRelief.Create(w.Request, w.Grid, w.Tectonics, w.Landmass, w.Base);
        Reject<ArgumentException>(() => new TerrainDetail(w.Request, w.Grid, w.Tectonics, w.Landmass, w.Base, otherRelief, w.Mantle));
        Reject<ArgumentException>(() => new TerrainDetail(w.Request, w.Grid, w.Tectonics, w.Landmass, w.Base, w.Relief,
            new MantleAdjustment(w.Request, w.Grid, w.Tectonics, w.Landmass, w.Relief, MantleAdjustmentVariant.Baseline)));
        Reject<ArgumentOutOfRangeException>(() => detail.GetSample(-1)); Reject<ArgumentOutOfRangeException>(() => detail.GetSample(w.Grid.CellCount));
        Reject<ArgumentException>(() => detail.SampleFields(double.NaN, 0));
        foreach (double u in new[] { -.37, 0, .13, .999999 }) foreach (double v in new[] { -.01, .01, .4, .59 })
        {
            var a = detail.SampleFields(u, v); var b = detail.SampleFields(u + 7, v);
            var oracle = TerrainDetailOracle.Fields(WorldType.Pangea, 0, u, v);
            Near(a.Regional, b.Regional); Near(a.Intermediate, b.Intermediate); Near(a.Local, b.Local);
            Near(a.Regional, oracle.Regional); Near(a.Intermediate, oracle.Intermediate); Near(a.Local, oracle.Local);
        }
        Require(detail.SampleFields(.13, .01) != detail.SampleFields(.13, 1.01), "E1 noise wraps the poles.");
        var correct = detail.SampleFields(.127, .233);
        var swapped = correct with { Regional = correct.Local, Local = correct.Regional };
        Reject<InvalidOperationException>(() => Near(swapped.Regional, correct.Regional));
        double wrongFrequency = ContinentalBaseOracle.Noise(.127, .233, 3, TerrainDetailOracle.Word(0, 1));
        Reject<InvalidOperationException>(() => Near(wrongFrequency, correct.Regional));
        Reject<InvalidOperationException>(() => Near(-correct.Intermediate, correct.Intermediate));
        Reject<InvalidOperationException>(() => Near(detail.SampleFields(.127, .233 + 1).Local, correct.Local));
        // Synthetic singletons, narrow strips, real cylindrical seam and both polar caps have no fake ocean-neighbor roughness.
        Func<int, int, bool>[] masks = [(c,r) => c == 0 && r == 0, (c,r) => r == 30 && c < 10,
            (c,r) => (c < 2 || c > 197) && r is >= 40 and <= 45, (c,r) => r < 2, (c,r) => r > 97];
        foreach (var mask in masks)
        {
            var land = ContinentalGeometryChecks.Partition(w.Grid, mask);
            var baseData = ContinentalBase.Create(w.Request, w.Grid, land);
            var relief = TectonicRelief.Create(w.Request, w.Grid, w.Tectonics, land, baseData);
            var mantle = new MantleAdjustment(w.Request, w.Grid, w.Tectonics, land, relief);
            var reader = new TerrainDetail(w.Request, w.Grid, w.Tectonics, land, baseData, relief, mantle);
            foreach (int cell in Enumerable.Range(0, w.Grid.CellCount).Where(land.IsLand))
                Near(reader.GetRoughness(cell), TerrainDetailOracle.Roughness(reader.GetPrevious(cell),
                    ContinentalBaseOracle.Neighbors(w.Grid, cell).Where(land.IsLand).Select(reader.GetPrevious)));
        }
    }

    internal static void Matrix()
    {
        using var diagnostics = new TerrainDetailDiagnostics(OutputDirectory);
        int cells = 0, worlds = 0;
        foreach (var type in Types) foreach (var size in Enum.GetValues<MapSize>()) foreach (long seed in new[] { 0L, 1, -1 })
        {
            var w = Create(type, size, seed); var detail = w.Detail(); var replay = w.Detail();
            var hashes = w.Publications.Select(PublicationHash).ToArray();
            var previous = Enumerable.Range(0, w.Grid.CellCount).Select(detail.GetPrevious).ToArray();
            var priorBase = Enumerable.Range(0, w.Grid.CellCount).Select(w.Base.GetBaseHeight).ToArray();
            var priorRelief = Enumerable.Range(0, w.Grid.CellCount).Select(w.Relief.GetContribution).ToArray();
            var coast = new ContinentalBaseOracle(w.Grid, w.Landmass, seed).Distances;
            var samples = new TerrainDetailSample[w.Grid.CellCount];
            for (int cell = 0; cell < samples.Length; cell++)
            {
                bool land = w.Landmass.IsLand(cell);
                double rough = land ? TerrainDetailOracle.Roughness(previous[cell], ContinentalBaseOracle.Neighbors(w.Grid, cell).Where(w.Landmass.IsLand).Select(n => previous[n])) : 0;
                var expected = TerrainDetailOracle.Evaluate(type, previous[cell], rough, land ? priorRelief[cell] : 0,
                    coast[cell], w.Grid.Rows, land ? TerrainDetailOracle.CellFields(type, seed, w.Grid, cell) : default, land);
                var actual = detail.GetSample(cell); CheckSample(actual, expected);
                Require(actual == replay.GetSample(cell), "E1 deterministic replay differs."); samples[cell] = actual;
                Require(actual.Provisional >= (land ? 1 : 0) && (land || (actual.Provisional == 0 && actual.Raw == 0 && actual.Applied == 0)), "E1 land/ocean composition failed.");
            }
            for (int cell = samples.Length - 1; cell >= 0; cell--)
            {
                Require(samples[cell] == detail.GetSample(cell), "E1 sampling order changed results.");
                Require(previous[cell] == detail.GetPrevious(cell) && priorBase[cell] == w.Base.GetBaseHeight(cell) &&
                    priorRelief[cell] == w.Relief.GetContribution(cell), "E1 changed B/T/M.");
            }
            for (int i = 0; i < 3; i++) Require(ReferenceEquals(w.Publications[i], w.Context.GetLayerData((GenerationStage)i)) &&
                PublicationHash(w.Publications[i]) == hashes[i], "E1 changed a previous publication.");
            Require(w.Context.GetLayerData(GenerationStage.Elevation) is null && w.Context.GetProgress().LastCompletedStage == GenerationStage.Landmasses, "E1 published partial Elevation.");
            diagnostics.Record(w, detail, samples);
            worlds++; cells += samples.Length;
            Console.WriteLine($"E1 WORLD {type}/{size}/{seed}: {samples.Length} independent cells, replay/order/cohort PASS.");
        }
        Require(worlds == 27 && cells == 1305000, "Incomplete E1 cohort.");
        Console.WriteLine($"E1 MATRIX: {worlds}/27 worlds; {cells} independent per-cell oracles; B/T/M and publication identity/content preserved.");
    }

    private static string PublicationHash(LayerData data) => data switch
    {
        LayerData<uint> d => TectonicReliefChecks.Hash(d.ToArray()), LayerData<int> d => TectonicReliefChecks.Hash(d.ToArray()),
        LayerData<HexGridDescriptor> d => string.Join(',', d.Select(x => x.Size)), _ => throw new InvalidOperationException("Unexpected E1 publication.")
    };
}

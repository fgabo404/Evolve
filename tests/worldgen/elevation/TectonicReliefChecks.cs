// Tests the production C1 kernel, channel guidance and signed composition with controlled and real inputs.
// Synthetic edges/fields remain test-only; the real matrix executes accepted upstream layers through CORE.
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
using Evolve.Engine.WorldGeneration.Layers.Tectonics;
using Evolve.Engine.WorldGeneration.Layers.Landmass;

namespace Evolve.WorldGeneration.Elevation.Checks;

internal static class TectonicReliefChecks
{
    internal static string? DiagnosticDirectory { get; set; }
    private static readonly WorldType[] Types = [WorldType.Pangea, WorldType.Continents, WorldType.Archipelagos];
    internal static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
    private static void Near(double a, double b, double tolerance = 1e-12) => Require(Math.Abs(a - b) <= tolerance, $"Relief mismatch: {a:G17} / {b:G17}.");
    private static void Reject<T>(Action action) where T : Exception
    { try { action(); } catch (T) { return; } throw new InvalidOperationException($"Expected {typeof(T).Name}."); }
    private static TectonicCellInfluence Field(uint distance, float c = 0, float e = 0, float s = 0) => new(distance, c, e, s);

    internal static void SignedKernel()
    {
        foreach (var type in Types)
        {
            var p = TectonicReliefProfile.ForWorldType(type);
            var zero = TectonicRelief.Evaluate(p, 100, Field(0), 0, .7, -.4);
            Require(zero.Total == 0, "Noise generated relief without tectonic forcing.");
            var c = TectonicRelief.Evaluate(p, 100, Field(0, c: 8), 0, 0, 0);
            Near(c.Total, 42 * (.65 * .5 + .25 * Math.Sqrt(.5) + .10 * Math.Pow(.5, .25)));
            var e = TectonicRelief.Evaluate(p, 100, Field(0, e: 8), 0, 0, 0);
            Near(e.Total, -5); Require(e.Shoulder == 0, "Rift shoulders filled the valley axis.");
            var side = TectonicRelief.Evaluate(p, 100, Field(4, e: .15f), 4, 0, 0);
            Require(side.Total > 0, "Divergent cross-section has no flanking uplift.");
            var s = TectonicRelief.Evaluate(p, 100, Field(0, s: 16), 0, 0, 1);
            Require(s.Uplift == 0 && s.Rift == 0 && s.Total <= 2, "Pure transform generated a major mountain.");
            var mixed = TectonicRelief.Evaluate(p, 100, Field(1, 5, 3, 4), 1, .3, -.2);
            double independent = TectonicRelief.Evaluate(p, 100, Field(1, c: 5), 1, .3, -.2).Total +
                TectonicRelief.Evaluate(p, 100, Field(1, e: 3), 1, .3, -.2).Total +
                TectonicRelief.Evaluate(p, 100, Field(1, s: 4), 1, .3, -.2).Total;
            Near(mixed.Total, independent);
            double previous = 0;
            foreach (float strength in new[] { .1f, 1, 4, 8, 16 })
            {
                double height = TectonicRelief.Evaluate(p, 100, Field(0, c: strength), 0, 0, 0).Total;
                Require(height > previous, "Compression does not control uplift intensity."); previous = height;
            }
            Near(TectonicRelief.Evaluate(p, 100, Field(1, c: 4), 1, 0, 0).Total,
                TectonicRelief.Evaluate(p, 200, Field(2, c: 4), 2, 0, 0).Total);
        }
        Reject<ArgumentException>(() => TectonicRelief.Evaluate(TectonicReliefProfile.ForWorldType(WorldType.Pangea), 100, Field(0, c: -1), 0, 0, 0));
        Reject<ArgumentException>(() => TectonicRelief.Evaluate(TectonicReliefProfile.ForWorldType(WorldType.Pangea), 100, Field(0), 0, double.NaN, 0));
        Reject<NotSupportedException>(() => TectonicReliefProfile.ForWorldType(WorldType.RealEarth));
    }

    private static TectonicBoundary Edge(HexGridData grid, int a, int b, float normal, float shear)
    {
        if (a > b) (a, b) = (b, a);
        return new(a, b, 0, 1, PlateBoundaryBuilder.Normal(grid, a, b), normal, shear, PlateBoundaryBuilder.Classify(normal, shear));
    }

    internal static void GeometryAndTopology()
    {
        foreach (var size in Enum.GetValues<MapSize>())
        {
            var grid = new HexGridData(size);
            int a = grid.GetCellId(new(0, 0));
            int b = grid.GetNeighbors(a).First(n => grid.GetOffset(n).Column == grid.Columns - 1);
            TectonicBoundary[] sources = [Edge(grid, a, b, -8, 0)];
            var geometry = TectonicGeometry.Create(grid, sources, 8);
            var reversed = TectonicGeometry.Create(grid, sources.Reverse(), 8);
            for (int cell = 0; cell < grid.CellCount; cell++)
            {
                int distance = Math.Min(grid.GetDistance(cell, a), grid.GetDistance(cell, b));
                var guide = geometry.GetGuide(cell, 0);
                Require(guide.Distance == (distance <= 8 ? distance : -1) && guide == reversed.GetGuide(cell, 0), "Nearest active-edge guide differs from accepted cylindrical distance.");
                Require(geometry.GetGuide(cell, 1).BoundaryIndex == -1 && geometry.GetGuide(cell, 2).BoundaryIndex == -1, "Inactive channel gained a source.");
            }
            Require(geometry.GetGuide(grid.GetCellId(new(0, grid.Rows - 1)), 0).BoundaryIndex == -1, "Guidance wrapped across poles.");
            sources[0] = Edge(grid, a, b, 8, 0);
            Require(geometry.GetBoundary(0).Convergence == 8, "Input array mutation altered immutable guidance.");
            var empty = TectonicGeometry.Create(grid, [], 8);
            Require(empty.GetGuide(a, 0).BoundaryIndex == -1, "Absent boundaries invented a source.");
            foreach (var pair in new[] { (Normal: 8f, Shear: 0f, Channel: 1), (Normal: 0f, Shear: 8f, Channel: 2) })
            {
                var typed = TectonicGeometry.Create(grid, [Edge(grid, a, b, pair.Normal, pair.Shear)], 8);
                Require(typed.GetGuide(a, pair.Channel).Distance == 0 && typed.GetGuide(a, 0).BoundaryIndex == -1,
                    "Divergent/transform geometry was assigned to the wrong channel.");
            }
            var mixed = TectonicGeometry.Create(grid, [Edge(grid, a, b, -8, 8)], 8);
            Require(mixed.GetGuide(a, 0).Distance == 0 && mixed.GetGuide(a, 2).Distance == 0 &&
                mixed.GetGuide(a, 1).BoundaryIndex == -1, "Mixed projections lost their independent channels.");
            Reject<ArgumentOutOfRangeException>(() => geometry.GetGuide(-1, 0));
            Reject<ArgumentOutOfRangeException>(() => geometry.GetGuide(0, 3));
        }
    }

    internal static void ConnectedBelt()
    {
        var grid = new HexGridData(MapSize.Small); var p = TectonicReliefProfile.ForWorldType(WorldType.Pangea);
        var edges = Enumerable.Range(0, grid.Rows).Select(row => Edge(grid, grid.GetCellId(new(99, row)), grid.GetCellId(new(100, row)), -8, 0)).ToArray();
        var geometry = TectonicGeometry.Create(grid, edges, 6);
        var mask = new bool[grid.CellCount];
        for (int cell = 0; cell < grid.CellCount; cell++)
        {
            int d = geometry.GetGuide(cell, 0).Distance;
            if (d < 0) continue;
            float amplitude = (float)(8 * Math.Exp(-d * d / 4d));
            double value = TectonicRelief.Evaluate(p, grid.Rows, Field((uint)d, c: amplitude), d, 0, 0).Total;
            mask[cell] = value >= 5;
        }
        int first = Array.FindIndex(mask, value => value); var visited = new HashSet<int> { first }; var queue = new Queue<int>(); queue.Enqueue(first);
        while (queue.TryDequeue(out int cell)) foreach (int next in grid.GetNeighbors(cell)) if (mask[next] && visited.Add(next)) queue.Enqueue(next);
        Require(visited.Count == mask.Count(v => v) && visited.Any(c => grid.GetOffset(c).Row == 0) &&
            visited.Any(c => grid.GetOffset(c).Row == grid.Rows - 1), "Controlled compressive belt is disconnected or fails to follow its full boundary.");
        Require(!mask[grid.GetCellId(new(30, 50))], "Belt generated remote independent mountains.");
    }

    internal static void PeriodicNoiseAndDomains()
    {
        foreach (long seed in new[] { 0L, 1L, -1L, long.MinValue, long.MaxValue })
        {
            var request = new GenerationRequest(seed, new WorldGenerationSettings(WorldType.Pangea, MapSize.Small));
            var stream = ElevationGenerator.CreateProcessRandom(request, ElevationProcess.TectonicRelief);
            var oracle = new DeterministicStageRandom(DeterministicStageRandom.DeriveSeed(seed, GenerationStage.Elevation) ^ 0x3154434554564C45UL);
            ulong first = stream.NextUInt64(), second = stream.NextUInt64();
            Require(first == oracle.NextUInt64() && second == oracle.NextUInt64(), "Relief domain is not the first two ELVTECT1 words.");
            foreach (double v in new[] { 0d, .5, 1d })
            {
                var x = TectonicRelief.SampleVariation(0, v, .01, .02, first, second);
                Require(x == TectonicRelief.SampleVariation(1, v, .01, .02, first, second) &&
                    x == TectonicRelief.SampleVariation(0, v, -.01, -.02, first, second), "Relief noise lost periodicity or axial orientation symmetry.");
                foreach (int image in new[] { -1000, -1, 1, 1000 })
                {
                    var sample = TectonicRelief.SampleVariation(.125 + image, v, .01, .02, first, second);
                    var original = TectonicRelief.SampleVariation(.125, v, .01, .02, first, second);
                    Near(sample.Broad, original.Broad, 1e-10); Near(sample.Regional, original.Regional, 1e-10);
                }
            }
            Require(Enumerable.Range(0, 20).Any(i => TectonicRelief.SampleVariation(i / 20d, 0, .01, .02, first, second) !=
                TectonicRelief.SampleVariation(i / 20d, 1, .01, .02, first, second)), "Relief noise wraps the poles.");
        }
    }

    private sealed class Unavailable(GenerationStage stage) : IWorldGenerationLayer
    { public GenerationStage Stage => stage; public LayerExecutionResult Execute(GenerationLayerInputs inputs) => LayerExecutionResult.Failed("Unavailable test-only stage."); }
    private static string Digest(LayerData data) => data switch
    {
        LayerData<HexGridDescriptor> x => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join(',', x.Select(d => d.Size))))),
        LayerData<uint> x => Hash(x.ToArray()), LayerData<int> x => Hash(x.ToArray()), _ => throw new InvalidOperationException("Unexpected publication.")
    };
    internal static string Hash<T>(T[] data) where T : unmanaged => Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(data.AsSpan())));

    internal static void Matrix()
    {
        using var locks = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "b3-calibration-lock.json")));
        var references = locks.RootElement.GetProperty("worlds").EnumerateArray().Where(r => r.GetProperty("variant").GetString() == "BALANCED")
            .ToDictionary(r => $"{r.GetProperty("world_type").GetString()}/{r.GetProperty("size").GetString()}/{r.GetProperty("seed").GetString()}", r => r.GetProperty("base_sha256").GetString());
        using var report = new TectonicReliefDiagnostics(DiagnosticDirectory); int worlds = 0;
        foreach (var type in Types) foreach (var size in Enum.GetValues<MapSize>()) foreach (long seed in new[] { 0L, 1L, -1L })
        {
            var request = new GenerationRequest(seed, new WorldGenerationSettings(type, size));
            var runner = new WorldGenerationOrchestrator(new WorldGenerationLayerRegistry(Enum.GetValues<GenerationStage>().Select(stage => stage switch
            { GenerationStage.Grid => (IWorldGenerationLayer)new HexGridLayer(), GenerationStage.Tectonics => new TectonicPlatesLayer(), GenerationStage.Landmasses => new LandmassLayer(), GenerationStage.Elevation => new ElevationLayer(), _ => new Unavailable(stage) })));
            var context = runner.CreateGeneration(request); var progress = runner.RunUntil(context, GenerationStage.Landmasses);
            Require(progress.LastCompletedStage == GenerationStage.Landmasses, "Real C1 upstream generation failed.");
            var prior = Enumerable.Range(0, 3).ToDictionary(i => (GenerationStage)i, i => context.GetLayerData((GenerationStage)i)!);
            var hashes = prior.ToDictionary(p => p.Key, p => Digest(p.Value));
            var grid = ((LayerData<HexGridDescriptor>)prior[GenerationStage.Grid])[0].ToGridData();
            var tectonics = TectonicData.FromLayerData(prior[GenerationStage.Tectonics], grid);
            var landmass = LandmassData.FromLayerData(prior[GenerationStage.Landmasses], grid);
            var baseData = ContinentalBase.Create(request, grid, landmass);
            if (worlds == 0)
            {
                uint[] full = ((LayerData<uint>)prior[GenerationStage.Tectonics]).ToArray();
                var legacy = full.Take((int)full[13]).ToArray(); legacy[1] = 1; legacy[2] = 7; legacy[15] = (uint)legacy.Length;
                foreach (int index in new[] { 13, 14, 18, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31 }) legacy[index] = 0;
                var historical = TectonicData.FromLayerData(new LayerData<uint>(GenerationStage.Tectonics, legacy), grid);
                Reject<ArgumentException>(() => TectonicRelief.Create(request, grid, historical, landmass, baseData));
                Reject<ArgumentNullException>(() => TectonicRelief.Create(null!, grid, tectonics, landmass, baseData));
                var oldBase = ContinentalBase.Create(request, grid, landmass, ContinentalBaseProfiles.Get(ContinentalBaseVariant.Baseline, type));
                Reject<ArgumentException>(() => TectonicRelief.Create(request, grid, tectonics, landmass, oldBase));
            }
            string baseHash = Hash(Enumerable.Range(0, grid.CellCount).Select(baseData.GetBaseHeight).ToArray());
            Require(baseHash == references[$"{type}/{size}/{seed}"], "C1 changed accepted BALANCED.");
            if (worlds == 0) _ = TectonicRelief.Create(request, grid, tectonics, landmass, baseData, TectonicReliefProfile.ForWorldType(type));
            var timer = new Stopwatch(); long before = GC.GetAllocatedBytesForCurrentThread(); timer.Start();
            var relief = TectonicRelief.Create(request, grid, tectonics, landmass, baseData, TectonicReliefProfile.ForWorldType(type)); timer.Stop();
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            foreach (var process in Enum.GetValues<ElevationProcess>().Where(p => p != ElevationProcess.TectonicRelief))
            { var other = ElevationGenerator.CreateProcessRandom(request, process); for (int draw = 0; draw < 10000; draw++) _ = other.NextUInt64(); }
            var replay = TectonicRelief.Create(request, grid, tectonics, landmass, baseData, TectonicReliefProfile.ForWorldType(type));
            var stream = new DeterministicStageRandom(DeterministicStageRandom.DeriveSeed(seed, GenerationStage.Elevation) ^ 0x3154434554564C45UL);
            ulong broadSeed = stream.NextUInt64(), regionalSeed = stream.NextUInt64();
            for (int cell = 0; cell < grid.CellCount; cell++)
            {
                double applied = relief.GetContribution(cell), combined = relief.GetProvisionalHeight(cell);
                Require(double.IsFinite(applied) && double.IsFinite(combined) &&
                    BitConverter.DoubleToInt64Bits(applied) == BitConverter.DoubleToInt64Bits(replay.GetContribution(cell)), "Relief replay/range/domain failed.");
                Require(landmass.IsOcean(cell) ? applied == 0 && combined == 0 : combined >= 1, "Relief altered land/ocean identity.");
                Near(combined, baseData.GetBaseHeight(cell) + applied, 0);
                if (landmass.IsOcean(cell)) continue;
                double expected = 0;
                for (int channel = 0; channel < 3; channel++)
                {
                    var guide = relief.Geometry.GetGuide(cell, channel);
                    if (guide.BoundaryIndex < 0) continue;
                    var variation = TectonicRelief.SampleVariation(grid, cell, relief.Geometry.GetBoundary(guide.BoundaryIndex).Normal, broadSeed, regionalSeed);
                    var terms = TectonicRelief.Evaluate(relief.Profile, grid.Rows, tectonics.GetInfluence(cell), guide.Distance, variation.Broad, variation.Regional);
                    expected += channel == 0 ? terms.Uplift : channel == 1 ? terms.Shoulder - terms.Rift : terms.Shear;
                }
                Near(expected, relief.GetRawContribution(cell), 0);
            }
            Reject<ArgumentException>(() => TectonicRelief.Create(new GenerationRequest(seed, request.Settings), grid, tectonics, landmass, baseData));
            Reject<ArgumentOutOfRangeException>(() => relief.GetContribution(-1));
            Require(baseHash == Hash(Enumerable.Range(0, grid.CellCount).Select(baseData.GetBaseHeight).ToArray()), "Relief mutated Continental Base.");
            runner.RunNext(context); Require(context.GetLayerData(GenerationStage.Elevation) is LayerData<byte> && context.GetProgress().GetStatus(GenerationStage.Elevation) == GenerationStageStatus.Completed, "Complete Elevation did not publish.");
            foreach (var (stage, data) in prior) Require(ReferenceEquals(data, context.GetLayerData(stage)) && hashes[stage] == Digest(data), "Relief mutated an upstream publication.");
            report.Record(request, grid, landmass, tectonics, baseData, relief, timer.Elapsed.TotalMilliseconds, allocated, hashes);
            worlds++;
        }
        Require(worlds == 27, "Incomplete C1 world matrix.");
        Console.WriteLine("C1 MATRIX 27/27: accepted BALANCED and upstream hashes unchanged; signed relief replay, geometry, raw composition and complete Elevation PASS.");
    }
}

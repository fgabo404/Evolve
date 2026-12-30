// Exercises actual Elevation encoding, validation, seed isolation and CORE lifecycle without GPU dependencies.
// Synthetic elevations and fault executors exist only here; upstream reference worlds use real production layers.
using System.Buffers.Binary;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Elevation;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;
using Evolve.Game;

namespace Evolve.WorldGeneration.Elevation.Checks;

internal static class ElevationContractChecks
{
    private sealed record Fixture(GenerationRequest Request, HexGridData Grid, LandmassData Landmass,
        byte[] Heights, LayerData<byte> Buffer)
    {
        public ElevationData View => ElevationData.FromLayerData(Buffer, Request, Grid, Landmass);
    }

    // A connected two-band partition tests both polar boundaries and canonical east/west adjacency.
    private static Fixture Synthetic(MapSize size = MapSize.Small, WorldType type = WorldType.Pangea)
    {
        var request = new GenerationRequest(0, new WorldGenerationSettings(type, size));
        var grid = new HexGridData(size);
        var labels = Enumerable.Range(0, grid.CellCount).Select(id => grid.GetOffset(id).Column < grid.Columns / 2 ? 1 : -1);
        var landmass = LandmassData.FromLayerData(LandmassData.CreateCandidate(grid, labels), grid);
        var heights = Enumerable.Range(0, grid.CellCount).Select(id => landmass.IsLand(id) ? (byte)(1 + id % 99) : (byte)0).ToArray();
        return new(request, grid, landmass, heights, ElevationData.CreateCandidate(request, grid, landmass, heights));
    }

    public static void Immutable()
    {
        var fixture = Synthetic(); var view = fixture.View;
        byte expected = view.GetElevation(0);
        fixture.Heights[0] = 99;
        Require(view.GetElevation(0) == expected, "Mutable source changed immutable candidate.");
        Require(fixture.Buffer.Values is not byte[] && fixture.Buffer.Values is not IList<byte>, "Writable storage escaped.");
        Require(typeof(ElevationData).GetProperties().All(property => property.SetMethod is null), "Public mutation metadata.");
        var copied = fixture.Buffer.ToArray(); copied[24] = 0;
        Require(view.GetElevation(0) == expected, "Consumer copy changed original.");
    }

    public static void Range()
    {
        var fixture = Synthetic(); var view = fixture.View;
        Require(fixture.Buffer.Count == fixture.Grid.CellCount + 24 &&
            fixture.Buffer.Take(4).SequenceEqual(new byte[] { 69, 76, 69, 86 }), "Wrong header or payload length.");
        Require(view.SchemaVersion == 1 && view.GenerationRevision == ElevationData.SupportedGenerationRevision &&
            BinaryPrimitives.ReadUInt32LittleEndian(fixture.Buffer.ToArray().AsSpan(16, 4)) == fixture.Grid.CellCount, "Metadata encoding.");
        Require(Enumerable.Range(0, view.CellCount).Select(view.GetElevation).Distinct().Order().SequenceEqual(Enumerable.Range(0,100).Select(i => (byte)i)), "Incomplete height domain.");
        foreach (byte invalid in new byte[] { 100, 127, 255 })
        {
            var values = fixture.Heights.ToArray(); values[0] = invalid;
            Reject<ArgumentException>(() => ElevationData.CreateCandidate(fixture.Request, fixture.Grid, fixture.Landmass, values));
        }
    }

    public static void Oceans()
    {
        foreach (var size in Enum.GetValues<MapSize>())
        {
            var fixture = Synthetic(size); var view = fixture.View;
            foreach (int id in Enumerable.Range(0, view.CellCount).Where(fixture.Landmass.IsOcean))
                Require(view.GetElevation(id) == 0 && view.IsOcean(id), "Ocean was assigned land height.");
            var values = fixture.Heights.ToArray(); values[fixture.Grid.Columns - 1] = 1;
            Reject<ArgumentException>(() => ElevationData.CreateCandidate(fixture.Request, fixture.Grid, fixture.Landmass, values));
        }
    }

    public static void Land()
    {
        foreach (var size in Enum.GetValues<MapSize>())
        {
            var fixture = Synthetic(size); var view = fixture.View;
            foreach (int id in Enumerable.Range(0, view.CellCount).Where(fixture.Landmass.IsLand))
                Require(view.GetElevation(id) is >= 1 and <= 99 && view.IsLand(id), "Invalid land elevation.");
            var values = fixture.Heights.ToArray(); values[0] = 0;
            Reject<ArgumentException>(() => ElevationData.CreateCandidate(fixture.Request, fixture.Grid, fixture.Landmass, values));
        }
    }

    public static void Identity()
    {
        foreach (var size in Enum.GetValues<MapSize>())
        foreach (var type in new[] { WorldType.Pangea, WorldType.Continents, WorldType.Archipelagos })
        {
            var fixture = Synthetic(size, type); var view = fixture.View;
            Require(view.Size == size && view.WorldType == type && view.CellCount == fixture.Grid.CellCount, "Grid/request mismatch.");
            for (int id = 0; id < view.CellCount; id++)
                Require(view.GetElevation(fixture.Grid.GetCellId(fixture.Grid.GetOffset(id))) == fixture.Heights[id], "CellId mismatch.");
            Reject<ArgumentOutOfRangeException>(() => view.GetElevation(-1));
            Reject<ArgumentOutOfRangeException>(() => view.GetElevation(view.CellCount));
        }
    }

    public static void Malformed()
    {
        var fixture = Synthetic();
        void Read(LayerData data) => ElevationData.FromLayerData(data, fixture.Request, fixture.Grid, fixture.Landmass);
        for (int offset = 0; offset < 24; offset++)
        {
            byte[] values = fixture.Buffer.ToArray(); values[offset] ^= 128;
            Reject<ArgumentException>(() => Read(new LayerData<byte>(GenerationStage.Elevation, values)));
        }
        foreach (int length in new[] { 0, 23, fixture.Buffer.Count - 1, fixture.Buffer.Count + 1 })
            Reject<ArgumentException>(() => Read(new LayerData<byte>(GenerationStage.Elevation, new byte[length])));
        Reject<ArgumentException>(() => Read(new LayerData<byte>(GenerationStage.Grid, fixture.Buffer)));
        Reject<ArgumentException>(() => Read(new LayerData<int>(GenerationStage.Elevation, new[] { -1 })));
        Reject<ArgumentNullException>(() => Read(null!));
        Reject<ArgumentNullException>(() => ElevationData.CreateCandidate(fixture.Request, fixture.Grid, fixture.Landmass, null!));
        Reject<ArgumentException>(() => ElevationData.CreateCandidate(fixture.Request, fixture.Grid, fixture.Landmass, fixture.Heights.Skip(1)));
        Reject<ArgumentException>(() => ElevationData.CreateCandidate(fixture.Request, fixture.Grid, fixture.Landmass, fixture.Heights.Append((byte)1)));
        var wrongSize = new GenerationRequest(0, new WorldGenerationSettings(WorldType.Pangea, MapSize.Large));
        Reject<ArgumentException>(() => ElevationData.FromLayerData(fixture.Buffer, wrongSize, fixture.Grid, fixture.Landmass));
        var wrongType = new GenerationRequest(0, new WorldGenerationSettings(WorldType.Continents, MapSize.Small));
        Reject<ArgumentException>(() => ElevationData.FromLayerData(fixture.Buffer, wrongType, fixture.Grid, fixture.Landmass));
        var realEarth = new GenerationRequest(0, new WorldGenerationSettings(WorldType.RealEarth, MapSize.Small));
        Reject<ArgumentException>(() => ElevationData.CreateCandidate(realEarth, fixture.Grid, fixture.Landmass, fixture.Heights));
        var ocean = LandmassData.FromLayerData(LandmassData.CreateCandidate(fixture.Grid, Enumerable.Repeat(-1, fixture.Grid.CellCount)), fixture.Grid);
        Reject<ArgumentException>(() => ElevationData.FromLayerData(fixture.Buffer, fixture.Request, fixture.Grid, ocean));
    }

    private sealed record Upstream(GenerationRequest Request, IReadOnlyDictionary<GenerationStage, LayerData> Data);
    private static readonly Dictionary<MapSize, Upstream> Worlds = new();

    // Build each upstream world once using the real executors; no reference fixture is regenerated or exported.
    private static Upstream World(MapSize size)
    {
        if (Worlds.TryGetValue(size, out var existing)) return existing;
        var orchestrator = new WorldGenerationOrchestrator(new WorldGenerationLayerRegistry(Enum.GetValues<GenerationStage>().Select(stage => stage switch
        {
            GenerationStage.Grid => (IWorldGenerationLayer)new HexGridLayer(),
            GenerationStage.Tectonics => new TectonicPlatesLayer(),
            GenerationStage.Landmasses => new LandmassLayer(),
            _ => new Probe(stage, _ => LayerExecutionResult.Failed("Test-only unavailable stage."))
        })));
        var request = new GenerationRequest(0, new WorldGenerationSettings(WorldType.Pangea, size));
        var context = orchestrator.CreateGeneration(request);
        var progress = orchestrator.RunUntil(context, GenerationStage.Landmasses);
        Require(progress.LastCompletedStage == GenerationStage.Landmasses, progress.GetFailure(GenerationStage.Landmasses) ?? "Real upstream failed.");
        var world = new Upstream(request, Enum.GetValues<GenerationStage>().Take(3).ToDictionary(stage => stage, stage => context.GetLayerData(stage)!));
        Worlds.Add(size, world); return world;
    }

    private sealed class Probe(GenerationStage stage, Func<GenerationLayerInputs, LayerExecutionResult> execute) : IWorldGenerationLayer
    {
        public GenerationStage Stage => stage;
        public LayerExecutionResult Execute(GenerationLayerInputs inputs) => execute(inputs);
    }

    // All substitution and fault injection stays in tests, using the actual orchestrator and owned stage buffers.
    private static WorldGenerationOrchestrator Runner(Upstream world, IWorldGenerationLayer elevation,
        GenerationStage? replaceStage = null, LayerData? replacement = null)
    {
        var layers = Enum.GetValues<GenerationStage>().Select(stage => stage == GenerationStage.Elevation ? elevation :
            new Probe(stage, _ => LayerExecutionResult.Success(stage == replaceStage ? replacement! :
                world.Data.TryGetValue(stage, out var data) ? data : new LayerData<byte>(stage, new byte[] { 1 }))));
        return new WorldGenerationOrchestrator(new WorldGenerationLayerRegistry(layers));
    }

    private static LayerData<byte> Candidate(GenerationLayerInputs inputs)
    {
        var grid = ((LayerData<HexGridDescriptor>)inputs.GetLayerData(GenerationStage.Grid))[0].ToGridData();
        var landmass = LandmassData.FromLayerData(inputs.GetLayerData(GenerationStage.Landmasses), grid);
        return ElevationData.CreateCandidate(inputs.Request, grid, landmass,
            Enumerable.Range(0, grid.CellCount).Select(id => landmass.IsLand(id) ? (byte)(1 + id % 99) : (byte)0));
    }

    public static void Prerequisites()
    {
        var world = World(MapSize.Small);
        void Fails(GenerationStage stage, LayerData data, string expected)
        {
            var runner = Runner(world, new ElevationLayer(), stage, data); var context = runner.CreateGeneration(world.Request);
            var progress = runner.RunUntil(context, GenerationStage.Elevation);
            Require(progress.GetStatus(GenerationStage.Elevation) == GenerationStageStatus.Failed &&
                progress.GetFailure(GenerationStage.Elevation)!.Contains(expected) && context.GetLayerData(GenerationStage.Elevation) is null, "Missing prerequisite acceptance guard.");
        }
        Fails(GenerationStage.Grid, new LayerData<byte>(GenerationStage.Grid, new byte[] { 0 }), "Grid");
        Fails(GenerationStage.Grid, new LayerData<HexGridDescriptor>(GenerationStage.Grid, new[] { new HexGridDescriptor(MapSize.Large) }), "Grid");
        Fails(GenerationStage.Tectonics, new LayerData<uint>(GenerationStage.Tectonics, new uint[] { 0 }), "Tectonics");
        var full = (LayerData<uint>)world.Data[GenerationStage.Tectonics];
        foreach (bool motion in new[] { false, true })
        {
            var legacy = full.Take(motion ? (int)full[13] : 144 + 20000 / 4).ToArray();
            legacy[1] = 1; legacy[2] = motion ? 7u : 1u; legacy[15] = (uint)legacy.Length;
            foreach (int index in new[] {13,14,18,21,22,23,24,25,26,27,28,29,30,31}) legacy[index] = 0;
            if (!motion)
            {
                legacy[11] = legacy[17] = legacy[19] = legacy[20] = 0;
                for (int plate = 0; plate < 14; plate++) Array.Clear(legacy, 32 + plate * 8 + 3, 4);
            }
            var data = new LayerData<uint>(GenerationStage.Tectonics, legacy);
            _ = TectonicData.FromLayerData(data, new HexGridData(MapSize.Small));
            Fails(GenerationStage.Tectonics, data, "requires regions");
        }
        Fails(GenerationStage.Landmasses, new LayerData<int>(GenerationStage.Landmasses, new int[] { 0 }), "Landmass");
        int calls = 0;
        var waiting = Runner(world, new Probe(GenerationStage.Elevation, input => { calls++; return LayerExecutionResult.Success(Candidate(input)); }));
        var pending = waiting.CreateGeneration(world.Request); waiting.RunNext(pending);
        Require(calls == 0 && pending.GetProgress().NextStage == GenerationStage.Tectonics, "Skipped prerequisites.");
        Reject<ArgumentNullException>(() => new ElevationLayer().Execute(null!));
    }

    public static void Preservation()
    {
        foreach (var size in Enum.GetValues<MapSize>())
        {
            var world = World(size); var snapshots = world.Data.ToDictionary(pair => pair.Key, pair => Digest(pair.Value));
            var runner = Runner(world, new ElevationLayer()); var context = runner.CreateGeneration(world.Request);
            runner.RunAll(context);
            foreach (var (stage, original) in world.Data)
                Require(ReferenceEquals(original, context.GetLayerData(stage)) && snapshots[stage] == Digest(original), "Upstream data changed.");
        }
    }

    public static void Atomic()
    {
        var world = World(MapSize.Small); int attempts = 0;
        var layer = new Probe(GenerationStage.Elevation, input =>
        {
            var candidate = Candidate(input); attempts++;
            if (attempts == 1) return LayerExecutionResult.Failed("Test-only explicit failure after private construction.");
            if (attempts == 2) throw new InvalidOperationException("Test-only exception after private construction.");
            if (attempts == 3)
            {
                byte[] invalid = candidate.ToArray(); invalid[0] ^= 128;
                var grid = new HexGridData(input.Request.Settings.MapSize);
                var land = LandmassData.FromLayerData(input.GetLayerData(GenerationStage.Landmasses), grid);
                _ = ElevationData.FromLayerData(new LayerData<byte>(GenerationStage.Elevation, invalid), input.Request, grid, land);
            }
            return LayerExecutionResult.Success(candidate);
        });
        var runner = Runner(world, layer); var context = runner.CreateGeneration(world.Request);
        for (int failure = 0; failure < 3; failure++)
        {
            var progress = runner.RunUntil(context, GenerationStage.Biomes);
            Require(progress.GetStatus(GenerationStage.Elevation) == GenerationStageStatus.Failed &&
                context.GetLayerData(GenerationStage.Elevation) is null && progress.GetStatus(GenerationStage.Landforms) == GenerationStageStatus.Pending, "Partial/future publication.");
        }
        runner.RunNext(context); var published = context.GetLayerData(GenerationStage.Elevation);
        Require(published is LayerData<byte> && context.GetProgress().LastCompletedStage == GenerationStage.Elevation && attempts == 4, "Retry did not publish once.");
        runner.RunUntil(context, GenerationStage.Elevation);
        Require(attempts == 4 && ReferenceEquals(published, context.GetLayerData(GenerationStage.Elevation)), "Completed stage reran.");
    }

    public static void Rebuild()
    {
        foreach (var size in Enum.GetValues<MapSize>())
        {
            var world = World(size); var runner = Runner(world, new Probe(GenerationStage.Elevation, input => LayerExecutionResult.Success(Candidate(input))));
            var context = runner.CreateGeneration(world.Request); runner.RunAll(context);
            var history = runner.FinalizeWorld(context); var original = (LayerData<byte>)history.GetLayerData(GenerationStage.Elevation);
            var values = original.ToArray(); runner.RebuildFrom(context, GenerationStage.Elevation);
            foreach (var stage in Enum.GetValues<GenerationStage>().Skip(3))
                Require(context.GetLayerData(stage) is null && context.GetProgress().GetStatus(stage) == GenerationStageStatus.Invalidated, "Suffix not invalidated.");
            foreach (var (stage, data) in world.Data) Require(ReferenceEquals(data, context.GetLayerData(stage)), "Predecessor rebuilt unexpectedly.");
            runner.RunUntil(context, GenerationStage.Elevation);
            Require(values.SequenceEqual((LayerData<byte>)context.GetLayerData(GenerationStage.Elevation)!) && values.SequenceEqual(original), "Replay/history changed.");
            runner.RebuildFrom(context, GenerationStage.Landmasses);
            Require(context.GetLayerData(GenerationStage.Elevation) is null && values.SequenceEqual(original), "Upstream rebuild mutated history.");
        }
    }

    public static void RandomDomains()
    {
        ulong[] tags = [0x3145534142564C45UL,0x3154434554564C45UL,0x31544E414D564C45UL,0x314C544544564C45UL,0x31544E4D58564C45UL,0x3154534F43564C45UL];
        foreach (long seed in new[] { 0L, -1L, long.MinValue, long.MaxValue })
        {
            var request = new GenerationRequest(seed, new WorldGenerationSettings(WorldType.Pangea, MapSize.Small));
            var first = new List<ulong>();
            foreach (var process in Enum.GetValues<ElevationProcess>())
            {
                var stream = ElevationGenerator.CreateProcessRandom(request, process);
                var expected = new DeterministicStageRandom(DeterministicStageRandom.DeriveSeed(seed, GenerationStage.Elevation) ^ tags[(int)process]);
                first.Add(stream.NextUInt64()); Require(first[^1] == expected.NextUInt64(), "Domain identity changed.");
                for (int draw = 0; draw < 1000; draw++) _ = stream.NextUInt64();
                foreach (var other in Enum.GetValues<ElevationProcess>())
                    Require(ElevationGenerator.CreateProcessRandom(request, other).NextUInt64() ==
                        new DeterministicStageRandom(DeterministicStageRandom.DeriveSeed(seed, GenerationStage.Elevation) ^ tags[(int)other]).NextUInt64(), "Process draw coupling.");
            }
            Require(first.Distinct().Count() == 6, "Duplicate process state.");
            var live = Enum.GetValues<ElevationProcess>().Select(process => ElevationGenerator.CreateProcessRandom(request, process)).ToArray();
            for (int draw = 0; draw < 10000; draw++) _ = live[0].NextUInt64();
            for (int process = 1; process < live.Length; process++)
                Require(live[process].NextUInt64() == first[process], "Advancing a live process shifted another live stream.");
            Reject<ArgumentOutOfRangeException>(() => ElevationGenerator.CreateProcessRandom(request, (ElevationProcess)99));
        }
    }

    public static void Presentation()
    {
        foreach (var size in Enum.GetValues<MapSize>())
        {
            var fixture = Synthetic(size); var data = fixture.View;
            Require(ElevationVisualGeometry.Minimum == 0 && ElevationVisualGeometry.Maximum == 99, "Unstable legend scale.");
            for (int id = 0; id < data.CellCount; id++)
            {
                var color = ElevationVisualGeometry.Color(data, id);
                Require(float.IsFinite(color.X) && color.X is >= 0 and <= 1 && color.Y is >= 0 and <= 1 && color.Z is >= 0 and <= 1, "Invalid topographic color.");
                if (data.IsOcean(id)) Require(color == ElevationVisualGeometry.Ocean, "Ocean palette changed.");
                else if (data.GetElevation(id) == 1) Require(color == ElevationVisualGeometry.LowLand, "Low endpoint changed.");
                else if (data.GetElevation(id) == 99) Require(color == ElevationVisualGeometry.HighLand, "High endpoint changed.");
            }
            var byHeight = Enumerable.Range(0, data.CellCount).Where(data.IsLand)
                .GroupBy(data.GetElevation).ToDictionary(group => group.Key, group => ElevationVisualGeometry.Color(data, group.First()));
            for (byte height = 2; height <= 99; height++)
                Require(byHeight[height].X > byHeight[(byte)(height - 1)].X &&
                    byHeight[height].Y > byHeight[(byte)(height - 1)].Y &&
                    byHeight[height].Z > byHeight[(byte)(height - 1)].Z, "Land gradient is not continuous and strictly ordered.");
            Require(System.Numerics.Vector3.Distance(byHeight[50], new(.61f, .795f, .67f)) < 0.000001f, "Fixed-scale midpoint changed.");
            var camera = new GridCamera(); camera.SetViewport(new(0,0,1280,720));
            camera.SetBounds(GridVisualGeometry.Bounds(fixture.Grid), GridVisualGeometry.PeriodWidth(fixture.Grid));
            foreach (int id in new[] { 0, fixture.Grid.Columns - 1, fixture.Grid.CellCount / 2 })
            {
                var center = FlatHexGeometry.Center(fixture.Grid.GetOffset(id));
                string text = ElevationVisualGeometry.DescribeCell(data, id);
                Require(text.Contains($"ELEVACION: {data.GetElevation(id)}") && text.Contains(data.IsLand(id) ? "TIERRA" : "OCEANO"), "Invented inspection values.");
                foreach (int image in new[] {-1000,-1,0,1,1000})
                {
                    var pixel = camera.ToScreen(center.X + image * camera.HorizontalPeriod, center.Y); var point = camera.ToWorld(pixel.X, pixel.Y);
                    int? picked = GridVisualGeometry.Pick(fixture.Grid, point.X, point.Y);
                    Require(picked == id && ElevationVisualGeometry.DescribeCell(data, picked.Value) == text, "Periodic inspection changed CellId/value.");
                }
            }
        }
    }

    public static void Availability()
    {
        foreach (var size in Enum.GetValues<MapSize>())
        {
            var world = World(size); var layer = new ElevationLayer();
            var runner = Runner(world, new Probe(GenerationStage.Elevation, input =>
            {
                var result = layer.Execute(input);
                var expected = new DeterministicStageRandom(DeterministicStageRandom.DeriveSeed(input.Request.Seed, GenerationStage.Elevation));
                Require(input.Random.NextUInt64() == expected.NextUInt64(), "Layer consumed the shared random stream instead of isolated process streams.");
                Require(result.Candidate is LayerData<byte> && result.Failure is null, "Complete Elevation did not produce a candidate.");
                return result;
            }));
            var context = runner.CreateGeneration(world.Request); runner.RunAll(context);
            Require(context.GetProgress().GetStatus(GenerationStage.Elevation) == GenerationStageStatus.Completed &&
                context.GetLayerData(GenerationStage.Elevation) is LayerData<byte>, "Complete Elevation did not publish.");
        }
        var small = World(MapSize.Small);
        var earthRunner = Runner(small, new ElevationLayer());
        var earth = earthRunner.CreateGeneration(new GenerationRequest(0, new WorldGenerationSettings(WorldType.RealEarth, MapSize.Small)));
        var progress = earthRunner.RunUntil(earth, GenerationStage.Elevation);
        Require(progress.GetFailure(GenerationStage.Elevation)!.Contains("RealEarth") && earth.GetLayerData(GenerationStage.Elevation) is null,
            "RealEarth published unsupported elevations.");
        Require(!typeof(ElevationLayer).Assembly.GetReferencedAssemblies().Any(a => a.Name!.Contains("OpenTK")), "GPU dependency.");
    }

    private static string Digest(LayerData data) => data switch
    {
        LayerData<HexGridDescriptor> grid => string.Join(',', grid.Select(x => x.Size)),
        LayerData<uint> words => Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Runtime.InteropServices.MemoryMarshal.AsBytes(words.ToArray().AsSpan()))),
        LayerData<int> words => Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Runtime.InteropServices.MemoryMarshal.AsBytes(words.ToArray().AsSpan()))),
        _ => throw new InvalidOperationException("Unexpected upstream type.")
    };

    private static void Reject<T>(Action action) where T : Exception
    {
        try { action(); } catch (T) { return; }
        throw new InvalidOperationException($"Expected {typeof(T).Name}.");
    }
    private static void Require(bool valid, string diagnostic) { if (!valid) throw new InvalidOperationException(diagnostic); }
}

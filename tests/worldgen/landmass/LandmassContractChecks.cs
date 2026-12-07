// Builds synthetic component fixtures only in tests and verifies the real immutable Landmass codec.
// Exercises prerequisites, unavailable selectors and atomic lifecycle through the production WG-CORE runner.
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

namespace Evolve.WorldGeneration.Landmass.Checks;

internal static class LandmassContractChecks
{
    internal static readonly (string Name, Action Check)[] All =
    [
        ("all approved sizes, exact layout, exhaustive identities and coverage", Sizes),
        ("canonical separate land and ocean components", Components),
        ("horizontal seam connectivity and polar coastline semantics", SeamAndPoles),
        ("all-land and all-ocean contracts", Extremes),
        ("defensive ownership and immutable views", Immutable),
        ("malformed layout, labels, counts and topology rejected", InvalidData),
        ("invalid cell and coordinate queries rejected", InvalidQueries),
        ("WorldType dispatch never publishes fictional geography", Selectors),
        ("prerequisites, input bounds and deterministic stream ownership", Prerequisites),
        ("malformed prerequisite results fail atomically", InvalidPrerequisites),
        ("valid historical tectonic results lacking required fields fail atomically", HistoricalPrerequisites),
        ("synthetic publication, rebuild and historical immutable views", Lifecycle),
        ("invalid candidates, exceptions and retry preserve earlier outputs", AtomicFailure),
        ("headless dependencies and public mutability boundaries", Boundaries)
    ];

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    private static void Reject<T>(Action action) where T : Exception
    {
        try { action(); }
        catch (T) { return; }
        throw new InvalidOperationException($"Expected {typeof(T).Name}.");
    }

    // These fixtures describe simple test partitions, not a production world-type generator.
    private static int[] Half(HexGridData grid) => Enumerable.Range(0, grid.CellCount)
        .Select(id => grid.GetOffset(id).Row < grid.Rows / 2 ? 1 : -1).ToArray();

    private static void Sizes()
    {
        foreach (var size in Enum.GetValues<MapSize>())
        {
            var grid = new HexGridData(size);
            int[] labels = Half(grid);
            var packed = LandmassData.CreateCandidate(grid, labels);
            var data = LandmassData.FromLayerData(packed, grid);
            Require(packed.Count == grid.CellCount + 4 && packed[0] == 0x4C4D4153 && packed[1] == 1 &&
                packed[2] == (int)size && packed[3] == grid.CellCount, "Wire words differ.");
            Require(data.Size == size && data.CellCount == grid.CellCount && data.SchemaVersion == 1 &&
                data.LandmassCount == 1 && data.OceanCount == 1 && data.LandCellCount == grid.CellCount / 2 &&
                data.OceanCellCount == grid.CellCount / 2 && data.LandCoveragePercentage == 50d, "Metadata or coverage differs.");
            Require(packed.SequenceEqual(LandmassData.CreateCandidate(new(size), labels)), "Equivalent grids differ.");
            for (int id = 0; id < grid.CellCount; id++)
            {
                Require(data.GetCellId(grid.GetOffset(id)) == id && packed[4 + id] == labels[id], "CellId mapping differs.");
                Require(data.IsLand(id) == (labels[id] > 0) && data.IsOcean(id) == (labels[id] < 0), "Land/ocean classification differs.");
                Require(data.GetLandmassId(id) == (labels[id] > 0 ? 1 : 0) && data.GetOceanId(id) == (labels[id] < 0 ? 1 : 0), "Absent ID differs.");
                bool coast = grid.GetNeighbors(id).Any(other => (labels[id] > 0) != (labels[other] > 0));
                Require(data.IsCoastal(id) == coast, "Coast does not follow real opposite-kind neighbors.");
            }
            Console.WriteLine($"LAYOUT {size}: {grid.CellCount} cells; {(grid.CellCount + 4) * 4} bytes; exhaustive IDs/flags/coasts passed.");
        }
    }

    private static void Components()
    {
        var grid = new HexGridData(MapSize.Small);
        int first = grid.GetCellId(new(10, 10)), second = grid.GetCellId(new(100, 50));
        var labels = Enumerable.Repeat(-1, grid.CellCount).ToArray();
        labels[first] = 1; labels[second] = 2;
        var islands = LandmassData.FromLayerData(LandmassData.CreateCandidate(grid, labels), grid);
        Require(islands.LandmassCount == 2 && islands.OceanCount == 1 && islands.GetLandmassId(second) == 2, "Independent islands lost canonical IDs.");
        labels = Enumerable.Repeat(1, grid.CellCount).ToArray();
        labels[first] = -1; labels[second] = -2;
        var lakes = LandmassData.FromLayerData(LandmassData.CreateCandidate(grid, labels), grid);
        Require(lakes.LandmassCount == 1 && lakes.OceanCount == 2 && lakes.GetOceanId(second) == 2, "Ocean components were not independently numbered.");
    }

    private static void SeamAndPoles()
    {
        var grid = new HexGridData(MapSize.Small);
        int first = grid.GetCellId(new(0, 40));
        int last = grid.GetNeighbors(first).First(id => grid.GetOffset(id).Column == grid.Columns - 1);
        var labels = Enumerable.Repeat(-1, grid.CellCount).ToArray();
        labels[first] = labels[last] = 1;
        var data = LandmassData.FromLayerData(LandmassData.CreateCandidate(grid, labels), grid);
        Require(data.LandmassCount == 1 && data.GetLandmassId(last) == 1 && data.IsCoastal(first), "Seam component was split.");
        labels[last] = 2;
        Reject<ArgumentException>(() => LandmassData.CreateCandidate(grid, labels));
        labels = Enumerable.Repeat(1, grid.CellCount).ToArray();
        data = LandmassData.FromLayerData(LandmassData.CreateCandidate(grid, labels), grid);
        Require(!data.IsCoastal(0) && !data.IsCoastal(grid.CellCount - 1), "Missing polar neighbor became fictitious ocean.");
    }

    private static void Extremes()
    {
        var grid = new HexGridData(MapSize.Small);
        foreach (int label in new[] { 1, -1 })
        {
            var data = LandmassData.FromLayerData(LandmassData.CreateCandidate(grid, Enumerable.Repeat(label, grid.CellCount)), grid);
            Require(data.LandmassCount == (label > 0 ? 1 : 0) && data.OceanCount == (label < 0 ? 1 : 0) &&
                data.LandCoveragePercentage == (label > 0 ? 100d : 0d), "Contract invented a coverage quota.");
        }
    }

    private static void Immutable()
    {
        var grid = new HexGridData(MapSize.Small);
        int[] source = Half(grid);
        var packed = LandmassData.CreateCandidate(grid, source);
        var data = LandmassData.FromLayerData(packed, grid);
        source[0] = int.MinValue;
        var copy = packed.ToArray(); copy[4] = -20;
        Require(data.IsLand(0) && packed[4] == 1 && data.LandCellCount == grid.CellCount / 2, "Mutable source escaped.");
        Require(packed.Values is not int[] && packed.Values is not IList<int>, "Published data exposes a mutable collection.");
        Require(typeof(LandmassData).GetConstructors().Length == 0 && typeof(LandmassData).GetProperties().All(property => property.SetMethod?.IsPublic != true), "Public mutation exists.");
    }

    private static void InvalidData()
    {
        var grid = new HexGridData(MapSize.Small);
        int[] good = LandmassData.CreateCandidate(grid, Half(grid)).ToArray();
        foreach ((int index, int value) in new[] { (0, 0), (1, 2), (2, 99), (2, (int)MapSize.Medium), (3, 1), (4, 0), (4, int.MinValue), (4, int.MaxValue), (4, 3) })
        {
            int[] bad = (int[])good.Clone(); bad[index] = value;
            Reject<ArgumentException>(() => LandmassData.FromLayerData(new LayerData<int>(GenerationStage.Landmasses, bad), grid));
        }
        foreach (var bad in new[] { Array.Empty<int>(), good[..^1], good.Concat(new[] { 1 }).ToArray() })
            Reject<ArgumentException>(() => LandmassData.FromLayerData(new LayerData<int>(GenerationStage.Landmasses, bad), grid));
        Reject<ArgumentException>(() => LandmassData.CreateCandidate(grid, Half(grid)[..^1]));
        Reject<ArgumentException>(() => LandmassData.CreateCandidate(grid, Half(grid).Append(-1)));
        Reject<ArgumentException>(() => LandmassData.CreateCandidate(grid, Enumerable.Repeat(1, int.MaxValue)));
        foreach (int sign in new[] { 1, -1 })
        foreach (var identities in new[] { (First: 1, Second: 3), (First: 2, Second: 1) })
        {
            var badIds = Enumerable.Repeat(-sign, grid.CellCount).ToArray();
            badIds[grid.GetCellId(new(10, 10))] = sign * identities.First;
            badIds[grid.GetCellId(new(100, 50))] = sign * identities.Second;
            Reject<ArgumentException>(() => LandmassData.CreateCandidate(grid, badIds));
        }
        var split = Enumerable.Repeat(-1, grid.CellCount).ToArray();
        split[grid.GetCellId(new(10, 10))] = split[grid.GetCellId(new(100, 50))] = 1;
        Reject<ArgumentException>(() => LandmassData.CreateCandidate(grid, split));
        split = Enumerable.Repeat(1, grid.CellCount).ToArray(); split[1] = 2;
        Reject<ArgumentException>(() => LandmassData.CreateCandidate(grid, split));
        split = Enumerable.Repeat(1, grid.CellCount).ToArray(); split[100] = split[10000] = -1;
        Reject<ArgumentException>(() => LandmassData.CreateCandidate(grid, split));
        split = Enumerable.Repeat(-1, grid.CellCount).ToArray(); split[1] = -2;
        Reject<ArgumentException>(() => LandmassData.CreateCandidate(grid, split));
        Reject<ArgumentException>(() => LandmassData.FromLayerData(new LayerData<int>(GenerationStage.Grid, good), grid));
        Reject<ArgumentException>(() => LandmassData.FromLayerData(new LayerData<uint>(GenerationStage.Landmasses, [1u]), grid));
        Reject<ArgumentException>(() => LandmassData.FromLayerData(new LayerData<int>(GenerationStage.Landmasses, good), new(MapSize.Medium)));
        Reject<ArgumentNullException>(() => LandmassData.CreateCandidate(null!, []));
        Reject<ArgumentNullException>(() => LandmassData.CreateCandidate(grid, null!));
        Reject<ArgumentNullException>(() => LandmassData.FromLayerData(null!, grid));
        Reject<ArgumentNullException>(() => LandmassData.FromLayerData(new LayerData<int>(GenerationStage.Landmasses, good), null!));
    }

    private static void InvalidQueries()
    {
        var grid = new HexGridData(MapSize.Small);
        var data = LandmassData.FromLayerData(LandmassData.CreateCandidate(grid, Half(grid)), grid);
        foreach (int bad in new[] { -1, grid.CellCount, int.MinValue, int.MaxValue })
        {
            Reject<ArgumentOutOfRangeException>(() => data.IsLand(bad));
            Reject<ArgumentOutOfRangeException>(() => data.IsOcean(bad));
            Reject<ArgumentOutOfRangeException>(() => data.GetLandmassId(bad));
            Reject<ArgumentOutOfRangeException>(() => data.GetOceanId(bad));
            Reject<ArgumentOutOfRangeException>(() => data.IsCoastal(bad));
        }
        Reject<ArgumentOutOfRangeException>(() => data.GetCellId(new(-1, 0)));
        Reject<ArgumentOutOfRangeException>(() => data.GetCellId(new(0, grid.Rows)));
    }

    // Remaining stages are test fixtures only; dispatch enables the authorized Pangea, Continents and Archipelagos generators.
    private sealed class FixtureLayer(GenerationStage stage, Func<GenerationLayerInputs, LayerExecutionResult> execute) : IWorldGenerationLayer
    {
        public GenerationStage Stage => stage;
        public LayerExecutionResult Execute(GenerationLayerInputs inputs) => execute(inputs);
    }

    private static WorldGenerationOrchestrator Runner(IWorldGenerationLayer? land = null, IWorldGenerationLayer? grid = null, IWorldGenerationLayer? tectonics = null) =>
        new(new WorldGenerationLayerRegistry(Enum.GetValues<GenerationStage>().Select(stage => stage switch
        {
            GenerationStage.Grid => grid ?? new HexGridLayer(),
            GenerationStage.Tectonics => tectonics ?? new TectonicPlatesLayer(),
            GenerationStage.Landmasses => land ?? new LandmassLayer(),
            _ => (IWorldGenerationLayer)new FixtureLayer(stage, _ => LayerExecutionResult.Success(new LayerData<int>(stage, [1])))
        })));

    private static GenerationRequest Request(WorldType type = WorldType.Pangea, MapSize size = MapSize.Small, long seed = 0) => new(seed, new(type, size));

    private static void Selectors()
    {
        foreach (var type in Enum.GetValues<WorldType>())
        {
            var runner = Runner(); var context = runner.CreateGeneration(Request(type));
            runner.RunUntil(context, GenerationStage.Tectonics);
            var previous = context.GetLayerData(GenerationStage.Tectonics);
            Require(previous is not null, "Real prerequisite failed.");
            runner.RunUntil(context, GenerationStage.Landmasses);
            var progress = context.GetProgress();
            if (type is WorldType.Pangea or WorldType.Continents or WorldType.Archipelagos)
            {
                Require(progress.GetStatus(GenerationStage.Landmasses) == GenerationStageStatus.Completed &&
                    context.GetLayerData(GenerationStage.Landmasses) is LayerData<int> &&
                    ReferenceEquals(previous, context.GetLayerData(GenerationStage.Tectonics)) &&
                    progress.GetStatus(GenerationStage.Elevation) == GenerationStageStatus.Pending, "Real Landmass dispatch failed.");
                continue;
            }
            Require(progress.GetStatus(GenerationStage.Landmasses) == GenerationStageStatus.Failed &&
                context.GetLayerData(GenerationStage.Landmasses) is null && ReferenceEquals(previous, context.GetLayerData(GenerationStage.Tectonics)) &&
                progress.GetStatus(GenerationStage.Elevation) == GenerationStageStatus.Pending, "Unavailable selector published or advanced.");
            Require(progress.GetFailure(GenerationStage.Landmasses)?.Contains(type.ToString(), StringComparison.Ordinal) == true, "Wrong selector diagnostic.");
            runner.RunNext(context);
            Require(context.GetLayerData(GenerationStage.Landmasses) is null, "Retry created fictitious data.");
        }
    }

    private static void Prerequisites()
    {
        var layer = new LandmassLayer();
        Reject<ArgumentNullException>(() => layer.Execute(null!));
        GenerationLayerInputs? first = null;
        var grid = new FixtureLayer(GenerationStage.Grid, inputs => { first = inputs; return new HexGridLayer().Execute(inputs); });
        var land = new FixtureLayer(GenerationStage.Landmasses, inputs =>
        {
            Reject<InvalidOperationException>(() => inputs.GetLayerData(GenerationStage.Landmasses));
            var expected = new DeterministicStageRandom(DeterministicStageRandom.DeriveSeed(inputs.Request.Seed, GenerationStage.Landmasses));
            var result = layer.Execute(inputs);
            Require(inputs.Random.NextUInt64() == expected.NextUInt64(), "Unavailable dispatch consumed or replaced the CORE stream.");
            return result;
        });
        var runner = Runner(land, grid); var context = runner.CreateGeneration(Request(WorldType.Archipelagos, seed: long.MinValue));
        Require(context.GetProgress().NextStage == GenerationStage.Grid, "Prerequisites skipped.");
        runner.RunNext(context);
        Require(context.GetProgress().NextStage == GenerationStage.Tectonics, "Landmass ran before Tectonics.");
        Reject<ArgumentException>(() => layer.Execute(first!));
        runner.RunUntil(context, GenerationStage.Landmasses);
        Require(context.GetProgress().GetStatus(GenerationStage.Tectonics) == GenerationStageStatus.Completed &&
            context.GetProgress().GetStatus(GenerationStage.Landmasses) == GenerationStageStatus.Failed, "Restricted forward ordering failed.");
        Reject<ArgumentOutOfRangeException>(() => new WorldGenerationSettings((WorldType)99, MapSize.Small));
    }

    private static void InvalidPrerequisites()
    {
        var normal = Runner(); var complete = normal.CreateGeneration(Request());
        normal.RunUntil(complete, GenerationStage.Tectonics);
        var tectonic = complete.GetLayerData(GenerationStage.Tectonics)!;
        foreach (var malformed in new LayerData[]
        {
            new LayerData<HexGridDescriptor>(GenerationStage.Grid, []),
            new LayerData<HexGridDescriptor>(GenerationStage.Grid, [new(MapSize.Medium)]),
            new LayerData<int>(GenerationStage.Grid, [1])
        })
        {
            var runner = Runner(grid: new FixtureLayer(GenerationStage.Grid, _ => LayerExecutionResult.Success(malformed)),
                tectonics: new FixtureLayer(GenerationStage.Tectonics, _ => LayerExecutionResult.Success(tectonic)));
            var context = runner.CreateGeneration(Request()); runner.RunAll(context);
            Require(context.GetProgress().GetStatus(GenerationStage.Landmasses) == GenerationStageStatus.Failed &&
                context.GetLayerData(GenerationStage.Landmasses) is null && ReferenceEquals(context.GetLayerData(GenerationStage.Grid), malformed), "Malformed Grid did not fail atomically.");
        }
        var badRunner = Runner(tectonics: new FixtureLayer(GenerationStage.Tectonics,
            _ => LayerExecutionResult.Success(new LayerData<uint>(GenerationStage.Tectonics, [0u]))));
        var badContext = badRunner.CreateGeneration(Request()); badRunner.RunAll(badContext);
        Require(badContext.GetProgress().GetStatus(GenerationStage.Landmasses) == GenerationStageStatus.Failed &&
            badContext.GetLayerData(GenerationStage.Landmasses) is null, "Malformed Tectonics accepted.");
    }

    // Reuse original frozen bytes to distinguish valid historical codecs from insufficient Landmass prerequisites.
    private static void HistoricalPrerequisites()
    {
        var grid = new HexGridData(MapSize.Small);
        foreach (string file in new[] { "historical-r.words", "historical-m.words" })
        {
            byte[] bytes = File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, file));
            var values = new uint[bytes.Length / sizeof(uint)];
            for (int index = 0; index < values.Length; index++)
                values[index] = System.Buffers.Binary.BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(index * sizeof(uint), sizeof(uint)));
            var historical = new LayerData<uint>(GenerationStage.Tectonics, values);
            var view = TectonicData.FromLayerData(historical, grid);
            Require(view.SchemaVersion == 1 && view.CellCount == grid.CellCount && view.PlateCount == 14 &&
                !view.HasInfluence && !view.HasMantle, "Fixture is not valid insufficient historical data.");
            Require(view.HasMotion == (file == "historical-m.words") && view.HasBoundaries == view.HasMotion,
                "Historical field availability differs.");
            foreach (var worldType in Enum.GetValues<WorldType>())
            {
                var runner = Runner(tectonics: new FixtureLayer(GenerationStage.Tectonics, _ => LayerExecutionResult.Success(historical)));
                var context = runner.CreateGeneration(Request(worldType));
                runner.RunUntil(context, GenerationStage.Tectonics);
                var priorGrid = context.GetLayerData(GenerationStage.Grid);
                Require(ReferenceEquals(historical, context.GetLayerData(GenerationStage.Tectonics)), "Fixture was not published by CORE.");
                for (int attempt = 0; attempt < 3; attempt++)
                {
                    if (attempt == 0) runner.RunNext(context);
                    else if (attempt == 1) runner.RunAll(context);
                    else runner.RunUntil(context, GenerationStage.Landmasses);
                    var progress = context.GetProgress();
                    string failure = progress.GetFailure(GenerationStage.Landmasses) ?? "";
                    Require(progress.GetStatus(GenerationStage.Landmasses) == GenerationStageStatus.Failed &&
                        context.GetLayerData(GenerationStage.Landmasses) is null &&
                        progress.GetStatus(GenerationStage.Elevation) == GenerationStageStatus.Pending,
                        "Insufficient history published or advanced a stage.");
                    Require(failure.Contains("requires valid tectonic regions, motion, boundaries, Influence and Mantle", StringComparison.Ordinal) &&
                        !failure.Contains("not implemented", StringComparison.Ordinal), "Prerequisite rejection did not precede generator selection.");
                    Require(ReferenceEquals(priorGrid, context.GetLayerData(GenerationStage.Grid)) &&
                        ReferenceEquals(historical, context.GetLayerData(GenerationStage.Tectonics)) && historical.SequenceEqual(values) &&
                        progress.GetStatus(GenerationStage.Grid) == GenerationStageStatus.Completed &&
                        progress.GetStatus(GenerationStage.Tectonics) == GenerationStageStatus.Completed,
                        "Rejected history corrupted preceding immutable results.");
                }
            }
        }
    }

    private static void Lifecycle()
    {
        var grid = new HexGridData(MapSize.Small); int calls = 0;
        var fixture = new FixtureLayer(GenerationStage.Landmasses, inputs =>
        {
            Require(inputs.GetLayerData(GenerationStage.Grid) is LayerData<HexGridDescriptor> &&
                inputs.GetLayerData(GenerationStage.Tectonics) is LayerData<uint>, "Prerequisite inputs unavailable.");
            calls++; return LayerExecutionResult.Success(LandmassData.CreateCandidate(grid, Half(grid)));
        });
        var runner = Runner(fixture); var context = runner.CreateGeneration(Request()); runner.RunAll(context);
        var old = context.GetLayerData(GenerationStage.Landmasses)!;
        var view = LandmassData.FromLayerData(old, grid); var snapshot = runner.FinalizeWorld(context);
        runner.RunAll(context); Require(calls == 1, "Completed layer reran.");
        var previous = context.GetLayerData(GenerationStage.Tectonics);
        runner.RebuildFrom(context, GenerationStage.Landmasses);
        Require(context.GetLayerData(GenerationStage.Landmasses) is null &&
            context.GetProgress().GetStatus(GenerationStage.Elevation) == GenerationStageStatus.Invalidated &&
            ReferenceEquals(previous, context.GetLayerData(GenerationStage.Tectonics)), "Rebuild invalidation changed prerequisites.");
        runner.RunUntil(context, GenerationStage.Landmasses);
        Require(calls == 2 && view.IsLand(0) && ReferenceEquals(snapshot.GetLayerData(GenerationStage.Landmasses), old) &&
            ((LayerData<int>)old).SequenceEqual((LayerData<int>)context.GetLayerData(GenerationStage.Landmasses)!), "Historical view or replay changed.");
    }

    private static void AtomicFailure()
    {
        var grid = new HexGridData(MapSize.Small); int mode = 0;
        var fixture = new FixtureLayer(GenerationStage.Landmasses, _ => mode switch
        {
            0 => LayerExecutionResult.Success(LandmassData.CreateCandidate(grid, new int[grid.CellCount])),
            1 => throw new InvalidOperationException("Test-only execution failure."),
            2 => LayerExecutionResult.Success(new LayerData<int>(GenerationStage.Elevation, [1])),
            _ => LayerExecutionResult.Success(LandmassData.CreateCandidate(grid, Half(grid)))
        });
        var runner = Runner(fixture); var context = runner.CreateGeneration(Request());
        runner.RunUntil(context, GenerationStage.Tectonics); var previous = context.GetLayerData(GenerationStage.Tectonics);
        for (; mode < 3; mode++)
        {
            runner.RunAll(context);
            Require(context.GetProgress().GetStatus(GenerationStage.Landmasses) == GenerationStageStatus.Failed &&
                context.GetLayerData(GenerationStage.Landmasses) is null && ReferenceEquals(previous, context.GetLayerData(GenerationStage.Tectonics)) &&
                context.GetProgress().GetStatus(GenerationStage.Elevation) == GenerationStageStatus.Pending, "Failure exposed partial output.");
        }
        runner.RunNext(context);
        Require(context.GetProgress().GetStatus(GenerationStage.Landmasses) == GenerationStageStatus.Completed, "Synthetic test candidate could not retry.");
    }

    private static void Boundaries()
    {
        Require(typeof(LandmassData).Assembly.GetReferencedAssemblies().All(name => !name.Name!.StartsWith("OpenTK", StringComparison.Ordinal)), "Graphics dependency entered Engine.");
        Require(typeof(LandmassLayer).GetInterfaces().Contains(typeof(IWorldGenerationLayer)) && new LandmassLayer().Stage == GenerationStage.Landmasses,
            "Executor contract changed.");
        Require(typeof(GenerationContext).GetMethods().All(method => method.Name != "Publish"), "Public publication mutator appeared.");
    }
}

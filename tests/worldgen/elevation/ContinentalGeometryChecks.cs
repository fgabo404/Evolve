// Verifies actual ContinentalGeometry with independent offset-graph oracles and real upstream generation.
// Synthetic geography and optional diagnostic exports remain test-only; no heights or references are regenerated.
using System.Diagnostics;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Elevation;
using Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

namespace Evolve.WorldGeneration.Elevation.Checks;

internal static class ContinentalGeometryChecks
{
    internal static string? DiagnosticDirectory { get; set; }
    private sealed record Case(HexGridData Grid, LandmassData Landmass, ContinentalGeometry Geometry);
    private static readonly List<Case> Cases = BuildCases();

    // This test-only graph uses explicit odd-column offset neighbors, not production geometry or distance code.
    private static IEnumerable<int> Neighbors(HexGridData grid, int cell)
    {
        int column = cell % grid.Columns, row = cell / grid.Columns, parity = column & 1;
        (int Column, int Row)[] offsets = [(column, row - 1), (column, row + 1),
            (column - 1, row + parity - 1), (column - 1, row + parity),
            (column + 1, row + parity - 1), (column + 1, row + parity)];
        foreach (var (c, r) in offsets)
            if (r >= 0 && r < grid.Rows) yield return r * grid.Columns + (c + grid.Columns) % grid.Columns;
    }

    // Assign canonical labels only when constructing controlled fixtures, never when analyzing production data.
    internal static LandmassData Partition(HexGridData grid, Func<int, int, bool> mask)
    {
        var labels = new int[grid.CellCount]; int land = 0, ocean = 0;
        for (int start = 0; start < labels.Length; start++)
        {
            if (labels[start] != 0) continue;
            bool kind = mask(start % grid.Columns, start / grid.Columns);
            int id = kind ? ++land : -++ocean;
            var queue = new Queue<int>(); queue.Enqueue(start); labels[start] = id;
            while (queue.TryDequeue(out int cell))
                foreach (int neighbor in Neighbors(grid, cell))
                    if (labels[neighbor] == 0 && mask(neighbor % grid.Columns, neighbor / grid.Columns) == kind)
                    { labels[neighbor] = id; queue.Enqueue(neighbor); }
        }
        return LandmassData.FromLayerData(LandmassData.CreateCandidate(grid, labels), grid);
    }

    private static List<Case> BuildCases()
    {
        var grid = new HexGridData(MapSize.Small);
        Func<int, int, bool>[] masks = [
            (c,r) => c == 10 && r == 20,
            (c,r) => r == 30 && c is >= 20 and <= 60,
            (c,r) => (c is >= 40 and <= 52 && r is >= 40 and <= 50) || (c is >= 48 and <= 62 && r is >= 47 and <= 49),
            (c,r) => (c < 5 || c >= grid.Columns - 5) && r is >= 40 and <= 50,
            (c,r) => r < 5,
            (c,r) => r >= grid.Rows - 5,
            (c,r) => (c is >= 10 and <= 20 && r is >= 10 and <= 20) || (c is >= 40 and <= 44 && r is >= 40 and <= 44),
            (c,r) => false];
        return masks.Select(mask => { var landmass = Partition(grid, mask); return new Case(grid, landmass, ContinentalGeometry.Calculate(grid, landmass)); }).ToList();
    }

    private static bool Coastal(HexGridData grid, LandmassData landmass, int cell) =>
        landmass.IsLand(cell) && Neighbors(grid, cell).Any(landmass.IsOcean);

    // Per-cell searches are deliberately confined to the small controlled test fixtures, unlike production's single BFS.
    public static void ExactOracle()
    {
        foreach (var item in Cases)
            for (int start = 0; start < item.Grid.CellCount; start++)
            {
                if (!item.Landmass.IsLand(start)) continue;
                var seen = new HashSet<int> { start }; var queue = new Queue<(int Cell, int Distance)>(); queue.Enqueue((start, 0));
                int found = -1;
                while (queue.TryDequeue(out var current))
                {
                    if (Coastal(item.Grid, item.Landmass, current.Cell)) { found = current.Distance; break; }
                    foreach (int neighbor in Neighbors(item.Grid, current.Cell))
                        if (item.Landmass.GetLandmassId(neighbor) == item.Landmass.GetLandmassId(start) && seen.Add(neighbor))
                            queue.Enqueue((neighbor, current.Distance + 1));
                }
                Require(item.Geometry.GetCoastalDistance(start) == found, "Independent per-cell shortest-path oracle mismatch.");
            }
    }

    public static void Coasts() { foreach (var item in Cases) CheckDistances(item, 0); }
    public static void Oceans() { foreach (var item in Cases) CheckDistances(item, 1); }
    public static void ShortestPaths() { foreach (var item in Cases) CheckDistances(item, 2); }

    private static void CheckDistances(Case item, int mode)
    {
        for (int cell = 0; cell < item.Grid.CellCount; cell++)
        {
            int distance = item.Geometry.GetCoastalDistance(cell);
            if (mode == 0 && Coastal(item.Grid, item.Landmass, cell)) Require(distance == 0, "Nonzero coast.");
            if (mode == 1 && item.Landmass.IsOcean(cell)) Require(distance == -1 && item.Geometry.GetRelativeCoastalDistance(cell) == -1, "Ocean sentinel lost.");
            if (mode == 2 && item.Landmass.IsLand(cell) && !Coastal(item.Grid, item.Landmass, cell))
                Require(distance == 1 + Neighbors(item.Grid, cell).Where(item.Landmass.IsLand).Min(item.Geometry.GetCoastalDistance), "Shortest-path recurrence failed.");
        }
    }

    public static void Seam()
    {
        var seam = Cases[3];
        for (int row = 40; row <= 50; row++)
        {
            int left = row * seam.Grid.Columns, right = left + seam.Grid.Columns - 1;
            Require(seam.Landmass.GetLandmassId(left) == seam.Landmass.GetLandmassId(right) &&
                Math.Abs(seam.Geometry.GetCoastalDistance(left) - seam.Geometry.GetCoastalDistance(right)) <= 1, "Seam split a component.");
        }
        Require(seam.Geometry.GetCoastalDistance(45 * seam.Grid.Columns) > 0, "Artificial seam coast.");
        // Translation across the seam preserves the entire field, not only the two boundary columns.
        var shifted = Partition(seam.Grid, (c,r) => ((c - 40 + seam.Grid.Columns) % seam.Grid.Columns < 5 ||
            (c - 40 + seam.Grid.Columns) % seam.Grid.Columns >= seam.Grid.Columns - 5) && r is >= 40 and <= 50);
        var geometry = ContinentalGeometry.Calculate(seam.Grid, shifted);
        for (int cell = 0; cell < seam.Grid.CellCount; cell++)
            Require(seam.Geometry.GetCoastalDistance(cell) == geometry.GetCoastalDistance(cell / seam.Grid.Columns * seam.Grid.Columns + (cell % seam.Grid.Columns + 40) % seam.Grid.Columns), "Periodic translation changed distances.");
    }

    public static void Poles()
    {
        Require(Cases[4].Geometry.GetCoastalDistance(0) == 4 && Cases[4].Geometry.GetCoastalDistance(4 * 200) == 0, "North polar boundary counted as ocean.");
        Require(Cases[5].Geometry.GetCoastalDistance(99 * 200) == 4 && Cases[5].Geometry.GetCoastalDistance(95 * 200) == 0, "South polar boundary counted as ocean.");
    }

    public static void Components()
    {
        var item = Cases[6]; Require(item.Geometry.ComponentCount == 2, "Component identities lost.");
        for (int cell = 0; cell < item.Grid.CellCount; cell++)
        {
            int id = item.Landmass.GetLandmassId(cell);
            if (id == 0) continue;
            Require(item.Geometry.GetComponent(id).LandmassId == id, "Canonical LandmassId changed.");
            if (item.Geometry.GetCoastalDistance(cell) > 0)
                Require(Neighbors(item.Grid, cell).Any(n => item.Landmass.GetLandmassId(n) == id &&
                    item.Geometry.GetCoastalDistance(n) == item.Geometry.GetCoastalDistance(cell) - 1), "Distance propagated from another component.");
        }
    }

    public static void Statistics() { foreach (var item in Cases) CheckStatistics(item); }

    private static void CheckStatistics(Case item)
    {
        int total = 0;
        for (int id = 1; id <= item.Landmass.LandmassCount; id++)
        {
            int[] cells = Enumerable.Range(0, item.Grid.CellCount).Where(c => item.Landmass.GetLandmassId(c) == id).ToArray();
            int[] values = cells.Select(item.Geometry.GetCoastalDistance).ToArray();
            var statistics = item.Geometry.GetComponent(id); total += statistics.CellCount;
            Require(statistics.LandmassId == id && statistics.CellCount == cells.Length &&
                statistics.MapShare == (double)cells.Length / item.Grid.CellCount && statistics.LandShare == (double)cells.Length / item.Landmass.LandCellCount &&
                statistics.CoastalCellCount == cells.Count(c => Coastal(item.Grid, item.Landmass, c)) &&
                statistics.MaximumCoastalDistance == values.Max() && statistics.MeanCoastalDistance == values.Average(), "Component statistics mismatch.");
            for (int distance = 0; distance <= statistics.MaximumCoastalDistance; distance++)
                Require(statistics.DistanceFrequencies[distance] == values.Count(value => value == distance), "Histogram mismatch.");
            Require(statistics.DistanceFrequencies.Sum() == cells.Length, "Histogram lost cells.");
        }
        Require(total == item.Landmass.LandCellCount, "Component coverage mismatch.");
    }

    public static void EdgeCases()
    {
        Require(Cases[0].Geometry.GetComponent(1).CellCount == 1 && Cases[0].Geometry.GetComponent(1).MeanCoastalDistance == 0, "Singleton unsupported.");
        Require(Cases[1].Geometry.GetComponent(1).MaximumCoastalDistance == 0, "Narrow component not entirely coastal.");
        Require(Cases[7].Geometry.ComponentCount == 0, "Ocean-only map gained land.");
        var grid = Cases[0].Grid;
        var allLand = Partition(grid, (c,r) => true);
        try { _ = ContinentalGeometry.Calculate(grid, allLand); throw new InvalidOperationException("Coastless component accepted."); }
        catch (ArgumentException exception) { Require(exception.Message.Contains("Landmass 1") && exception.Message.Contains("coastal"), "Unclear coastless diagnostic."); }
        Reject<ArgumentNullException>(() => ContinentalGeometry.Calculate(null!, allLand));
        Reject<ArgumentNullException>(() => ContinentalGeometry.Calculate(grid, null!));
        Reject<ArgumentException>(() => ContinentalGeometry.Calculate(new HexGridData(MapSize.Large), allLand));
        Reject<ArgumentOutOfRangeException>(() => Cases[0].Geometry.GetCoastalDistance(-1));
        Reject<ArgumentOutOfRangeException>(() => Cases[0].Geometry.GetCoastalDistance(grid.CellCount));
        Reject<ArgumentOutOfRangeException>(() => Cases[0].Geometry.GetRelativeCoastalDistance(grid.CellCount));
        Reject<ArgumentOutOfRangeException>(() => Cases[0].Geometry.GetComponent(0));
        Reject<ArgumentOutOfRangeException>(() => Cases[0].Geometry.GetComponent(2));
    }

    public static void RelativeScale()
    {
        foreach (var size in Enum.GetValues<MapSize>())
        {
            var grid = new HexGridData(size); int depth = grid.Rows / 10;
            var landmass = Partition(grid, (c,r) => r <= depth);
            var geometry = ContinentalGeometry.Calculate(grid, landmass);
            Require(geometry.GetCoastalDistance(0) == depth && geometry.GetRelativeCoastalDistance(0) == .1, "Resolution-relative distance changed with map size.");
            for (int cell = 0; cell < grid.CellCount; cell++)
                Require(geometry.GetRelativeCoastalDistance(cell) == (landmass.IsOcean(cell) ? -1 : (double)geometry.GetCoastalDistance(cell) / grid.Rows), "Unexpected relative scaling.");
        }
    }

    public static void Immutable()
    {
        foreach (var item in Cases)
        {
            var repeat = ContinentalGeometry.Calculate(item.Grid, item.Landmass);
            for (int cell = 0; cell < item.Grid.CellCount; cell++)
                Require(item.Geometry.GetCoastalDistance(cell) == repeat.GetCoastalDistance(cell), "Nondeterministic distances.");
            for (int id = 1; id <= repeat.ComponentCount; id++)
            {
                var first = item.Geometry.GetComponent(id); var second = repeat.GetComponent(id);
                Require(first.MeanCoastalDistance == second.MeanCoastalDistance && first.DistanceFrequencies.SequenceEqual(second.DistanceFrequencies), "Nondeterministic statistics.");
                Reject<NotSupportedException>(() => ((IList<int>)first.DistanceFrequencies)[0] = -1);
                Require(first.DistanceFrequencies.SequenceEqual(second.DistanceFrequencies), "Histogram mutation escaped.");
            }
        }
        Require(!typeof(ContinentalGeometry).IsPublic && !typeof(ContinentalGeometry).Assembly.GetReferencedAssemblies().Any(a => a.Name!.Contains("OpenTK")), "Geometry exposed outside Engine or depends on GPU.");
        Require(typeof(ContinentalGeometry).GetProperties().All(p => p.SetMethod is null) && typeof(ContinentalGeometry.Component).GetProperties().All(p => p.SetMethod is null), "Writable geometry metadata.");
    }

    private sealed class Unavailable(GenerationStage stage) : IWorldGenerationLayer
    {
        public GenerationStage Stage => stage;
        public LayerExecutionResult Execute(GenerationLayerInputs inputs) => LayerExecutionResult.Failed("Test-only unavailable downstream stage.");
    }

    // Priority-queue Dijkstra on the independent graph supplies a full-field oracle for every real map.
    private static int[] Oracle(HexGridData grid, LandmassData landmass)
    {
        var result = Enumerable.Repeat(int.MaxValue, grid.CellCount).ToArray(); var queue = new PriorityQueue<int, int>();
        for (int cell = 0; cell < result.Length; cell++)
        {
            if (landmass.IsOcean(cell)) result[cell] = -1;
            else if (Coastal(grid, landmass, cell)) { result[cell] = 0; queue.Enqueue(cell, 0); }
        }
        while (queue.TryDequeue(out int cell, out int distance))
        {
            if (result[cell] != distance) continue;
            foreach (int neighbor in Neighbors(grid, cell))
                if (landmass.GetLandmassId(neighbor) == landmass.GetLandmassId(cell) && result[neighbor] > distance + 1)
                { result[neighbor] = distance + 1; queue.Enqueue(neighbor, distance + 1); }
        }
        return result;
    }

    public static void ProductiveMatrix()
    {
        // Warm up only the measured geometry operation; upstream generation and oracle allocations are excluded.
        _ = ContinentalGeometry.Calculate(Cases[2].Grid, Cases[2].Landmass);
        if (DiagnosticDirectory is not null) Directory.CreateDirectory(DiagnosticDirectory);
        var rows = new List<string> { "world_type,size,seed,cells,components,coastal_cells,max_distance,mean_distance,geometry_ms,geometry_allocated_bytes,distance_sha256,grid_sha256,tectonics_sha256,landmass_sha256" };
        int worlds = 0;
        foreach (var type in new[] { WorldType.Pangea, WorldType.Continents, WorldType.Archipelagos })
        foreach (var size in Enum.GetValues<MapSize>())
        foreach (long seed in new[] { 0L, 1L, -1L })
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
            var context = runner.CreateGeneration(new GenerationRequest(seed, new WorldGenerationSettings(type, size)));
            var progress = runner.RunUntil(context, GenerationStage.Landmasses);
            Require(progress.LastCompletedStage == GenerationStage.Landmasses, $"Real upstream {type}/{size}/{seed} failed: {progress.GetFailure(GenerationStage.Landmasses)}");
            var prior = Enum.GetValues<GenerationStage>().Take(3).ToDictionary(s => s, s => context.GetLayerData(s)!);
            var digests = prior.ToDictionary(p => p.Key, p => Digest(p.Value));
            var grid = ((LayerData<HexGridDescriptor>)prior[GenerationStage.Grid])[0].ToGridData();
            var landmass = LandmassData.FromLayerData(prior[GenerationStage.Landmasses], grid);
            var timer = new Stopwatch(); long before = GC.GetAllocatedBytesForCurrentThread();
            timer.Start(); var geometry = ContinentalGeometry.Calculate(grid, landmass); timer.Stop();
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            var expected = Oracle(grid, landmass);
            for (int cell = 0; cell < grid.CellCount; cell++) Require(geometry.GetCoastalDistance(cell) == expected[cell], "Real full-field Dijkstra mismatch.");
            CheckStatistics(new(grid, landmass, geometry));
            var repeat = ContinentalGeometry.Calculate(grid, landmass);
            for (int cell = 0; cell < grid.CellCount; cell++) Require(geometry.GetCoastalDistance(cell) == repeat.GetCoastalDistance(cell), "Real geometry replay mismatch.");
            runner.RunNext(context);
            Require(context.GetProgress().GetStatus(GenerationStage.Elevation) == GenerationStageStatus.Completed && context.GetLayerData(GenerationStage.Elevation) is LayerData<byte>, "Complete Elevation did not publish.");
            foreach (var (stage, data) in prior)
                Require(ReferenceEquals(data, context.GetLayerData(stage)) && Digest(data) == digests[stage], "B1 changed an upstream publication.");
            var components = Enumerable.Range(1, geometry.ComponentCount).Select(geometry.GetComponent).ToArray();
            string hash = Convert.ToHexString(SHA256.HashData(System.Runtime.InteropServices.MemoryMarshal.AsBytes(expected.AsSpan())));
            string row = FormattableString.Invariant($"{type},{size},{seed},{grid.CellCount},{components.Length},{components.Sum(c => c.CoastalCellCount)},{components.Max(c => c.MaximumCoastalDistance)},{components.Sum(c => c.MeanCoastalDistance * c.CellCount) / landmass.LandCellCount:G17},{timer.Elapsed.TotalMilliseconds:F4},{allocated},{hash},{digests[GenerationStage.Grid]},{digests[GenerationStage.Tectonics]},{digests[GenerationStage.Landmasses]}");
            rows.Add(row); Console.WriteLine("B1-WORLD " + row);
            if (DiagnosticDirectory is not null) Export(grid, landmass, geometry, $"{type}-{size}-{seed}");
            worlds++;
        }
        Require(worlds == 27, "Incomplete real matrix.");
        if (DiagnosticDirectory is not null) File.WriteAllLines(Path.Combine(DiagnosticDirectory, "worlds.csv"), rows);
        Console.WriteLine($"B1-12/B1-13/B1-14: {worlds}/27 real worlds; all cell distances, statistics, upstream identities/hashes and complete Elevation integration PASS.");
    }

    // Diagnostics sample the actual geometry; colored cells show depth, not provisional elevations or a live Lab view.
    private static void Export(HexGridData grid, LandmassData landmass, ContinentalGeometry geometry, string name)
    {
        var svg = new StringBuilder(FormattableString.Invariant($"<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 {grid.Columns * 1.5 + .5} {Math.Sqrt(3) * (grid.Rows + .5)}\"><title>{name}: coastal distance in hex steps; ocean blue; coast green; interior lighter</title><rect width=\"100%\" height=\"100%\" fill=\"#173655\"/>"));
        for (int cell = 0; cell < grid.CellCount; cell++)
        {
            if (landmass.IsOcean(cell)) continue;
            var center = Evolve.Engine.WorldGeneration.Layers.Grid.Geometry.FlatHexGeometry.Center(grid.GetOffset(cell));
            int distance = geometry.GetCoastalDistance(cell), light = 60 + (int)(180d * distance / Math.Max(1, grid.Rows / 4));
            light = Math.Min(240, light);
            string points = string.Join(" ", Enumerable.Range(0, 6).Select(corner => FormattableString.Invariant($"{center.X + Math.Cos(corner * Math.PI / 3):F3},{center.Y + Math.Sin(corner * Math.PI / 3):F3}")));
            svg.Append(CultureInfo.InvariantCulture, $"<polygon points=\"{points}\" fill=\"rgb({light},190,{light})\"><title>CellId {cell}; LandmassId {landmass.GetLandmassId(cell)}; coastal distance {distance}; relative {geometry.GetRelativeCoastalDistance(cell):G17}</title></polygon>");
        }
        svg.Append("</svg>"); File.WriteAllText(Path.Combine(DiagnosticDirectory!, name + ".svg"), svg.ToString());
    }

    private static string Digest(LayerData data) => data switch
    {
        LayerData<HexGridDescriptor> grid => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join(',', grid.Select(d => d.Size))))),
        LayerData<uint> words => Convert.ToHexString(SHA256.HashData(System.Runtime.InteropServices.MemoryMarshal.AsBytes(words.ToArray().AsSpan()))),
        LayerData<int> words => Convert.ToHexString(SHA256.HashData(System.Runtime.InteropServices.MemoryMarshal.AsBytes(words.ToArray().AsSpan()))),
        _ => throw new InvalidOperationException("Unexpected upstream storage.")
    };

    private static void Reject<T>(Action action) where T : Exception
    {
        try { action(); } catch (T) { return; }
        throw new InvalidOperationException($"Expected {typeof(T).Name}.");
    }
    private static void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
}

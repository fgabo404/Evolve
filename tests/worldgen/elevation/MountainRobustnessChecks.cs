// Exercises quantized mountain recovery and exports complete provisional payload/Landmass pairs.
// Uses independent graph floods for plateaus, saddles and high regions; synthetic inputs remain test-only.
using System.Buffers.Binary;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Elevation;
using Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
namespace Evolve.WorldGeneration.Elevation.Checks;

internal static class MountainRobustnessChecks
{
    private static void Require(bool ok, string message) => TerrainDetailChecks.Require(ok, message);
    private static string Hash(byte[] data) => Convert.ToHexString(SHA256.HashData(data));
    private sealed record Entry(string type, string size, string seed, string payload, int length, string sha256,
        string landmass, int landmassLength, string landmassSha256);
    internal static void Controls()
    {
        var request = new GenerationRequest(0, new WorldGenerationSettings(WorldType.Pangea, MapSize.Small));
        var grid = new HexGridData(MapSize.Small); int n = grid.CellCount;
        var heights = new double[n]; var zeros = new double[n];
        MountainBuild Build() => ExceptionalMountainBuilder.Build(request, grid, heights, zeros, zeros, _ => null);
        var empty = Build();
        Require(empty.Requested == 1 && empty.Summits.Length == 0 && empty.Adjustments.Count == 0 && empty.Recovery[^1].Level == 3,
            "Insufficient natural candidates must explicitly reduce, never invent a summit or fail.");
        int peak = grid.GetCellId(new(40, 40)); heights[peak] = 5;
        // One land cell cannot support a coherent >=60 region; local adaptations must be attempted before reduction.
        var isolated = Build();
        Require(isolated.Summits.Length == 0 && isolated.Recovery.Any(x => x.Level == 2 && x.CandidatesTried > 0), "Missing local recovery/reduction.");
        for (int i = 0; i < n; i++) heights[i] = 4;
        heights[peak] = 5;
        var expanded = Build();
        Require(expanded.Summits.Length == 1 && expanded.Summits[0].RecoveryLevel == 1 && expanded.Summits[0].HighMountainCells >= 3,
            "Expanded low natural maximum did not recover a coherent system.");
        Require(Build().Summits.SequenceEqual(expanded.Summits), "Recovery is nondeterministic.");
        Array.Fill(heights, 50); heights[peak] = 80;
        int reserveCell = grid.GetCellId(new(120, 70));
        heights[reserveCell] = 4; foreach (int cell in grid.GetNeighbors(reserveCell)) heights[cell] = 4;
        var preferredOnly = Build();
        Require(preferredOnly.Summits.Length == 1 && preferredOnly.Summits[0].RecoveryLevel == 0, "Preferred-stream control needs a feasible preferred summit.");
        heights[reserveCell] = 5;
        var withReserve = Build();
        Require(preferredOnly.Summits.SequenceEqual(withReserve.Summits), "Reserve candidates changed the original preferred PRNG/target stream.");
        bool adapted = false;
        // Vary only this synthetic three-cell shoulder to exercise acceptance at the final envelope level.
        for (int shoulder = 8; shoulder <= 28 && !adapted; shoulder++)
        {
            Array.Clear(heights); heights[peak] = 80;
            foreach (int cell in grid.GetNeighbors(peak).Take(2)) heights[cell] = shoulder;
            var trial = Build(); adapted = trial.Summits.Length == 1 && trial.Summits[0].RecoveryLevel == 2;
            if (adapted) Require(Build().Summits.SequenceEqual(trial.Summits), "Adapted recovery changed on replay.");
        }
        Require(adapted, "No controlled localized envelope recovery was exercised.");
        heights[0] = double.NaN; bool rejected = false;
        try { Build(); } catch (ArgumentException) { rejected = true; }
        Require(rejected, "Data corruption was hidden as candidate reduction."); heights[0] = 4;
        rejected = false;
        try { ExceptionalMountainBuilder.Build(request, grid, heights, zeros, zeros, _ => new(double.NaN, 0)); }
        catch (ArgumentException) { rejected = true; }
        Require(rejected, "Invalid compression guide was hidden as reduction.");
        var integer = new double[n]; int adjacent = grid.GetNeighbors(peak).First();
        integer[peak] = integer[adjacent] = 90;
        var plateau = Plateau(grid, integer, peak);
        Require(plateau.Count == 2 && plateau.Maximum && plateau.First == Math.Min(peak, adjacent), "Quantized plateau canonical identity.");
        Require(Saddle(grid, integer, plateau.First) == 0, "Shared plateau must have one canonical summit.");
        integer[grid.GetNeighbors(adjacent).First(x => x != peak)] = 91;
        Require(!Plateau(grid, integer, peak).Maximum, "Accidental higher neighbor was ignored.");
        Array.Clear(integer);
        int middle = grid.GetCellId(new(41, 40)), second = grid.GetCellId(new(42, 40));
        integer[peak] = 90; integer[middle] = 75; integer[second] = 80;
        Require(Regions(grid, integer)[peak] == Regions(grid, integer)[second] && Saddle(grid, integer, second) == 75,
            "Grouped summits lost their shared high region or separating saddle.");
        InsufficientLifecycle();
        Console.WriteLine("PASS FIX01 reduction/expanded/adapted recovery, deterministic replay, corrupted input rejection and quantized plateau controls.");
    }

    // Synthetic prerequisites are confined to this check; the executor and CORE publication path are real.
    private static void InsufficientLifecycle()
    {
        var w = TerrainDetailChecks.Create(WorldType.Pangea, MapSize.Small, 0);
        var ocean = LandmassData.CreateCandidate(w.Grid, Enumerable.Repeat(-1, w.Grid.CellCount));
        var controlled = w with { Publications = [w.Publications[0], w.Publications[1], ocean] };
        var runner = ElevationGenerationChecks.Runner(controlled, new ElevationLayer());
        var context = runner.CreateGeneration(w.Request); runner.RunUntil(context, GenerationStage.Elevation);
        Require(context.GetProgress().GetStatus(GenerationStage.Elevation) == GenerationStageStatus.Completed,
            "Insufficient natural maxima prevented actual Elevation completion.");
        var published = (LayerData<byte>)context.GetLayerData(GenerationStage.Elevation)!;
        var landmass = LandmassData.FromLayerData(ocean, w.Grid);
        var view = ElevationData.FromLayerData(published, w.Request, w.Grid, landmass);
        Require(Enumerable.Range(0, view.CellCount).All(i => view.GetElevation(i) == 0), "Reduction invented terrain.");
        byte[] snapshot = published.ToArray(); runner.RebuildFrom(context, GenerationStage.Elevation); runner.RunNext(context);
        Require(published.SequenceEqual(snapshot) && published.SequenceEqual((LayerData<byte>)context.GetLayerData(GenerationStage.Elevation)!),
            "Reduced result lost deterministic immutable rebuilding.");
        var malformed = controlled with { Publications = [w.Publications[0], new LayerData<uint>(GenerationStage.Tectonics, [0u]), ocean] };
        var failedRunner = ElevationGenerationChecks.Runner(malformed, new ElevationLayer());
        var failed = failedRunner.CreateGeneration(w.Request); failedRunner.RunUntil(failed, GenerationStage.Elevation);
        Require(failed.GetProgress().GetStatus(GenerationStage.Elevation) == GenerationStageStatus.Failed && failed.GetLayerData(GenerationStage.Elevation) is null,
            "A real malformed prerequisite was hidden as a successful peak-count reduction.");
    }

    // This oracle follows connected equal-height cells rather than reusing production plateau analysis.
    private static (int First, int Count, bool Maximum) Plateau(HexGridData grid, double[] h, int peak)
    {
        var seen = new HashSet<int> { peak }; var pending = new Queue<int>(); pending.Enqueue(peak); bool maximum = true;
        while (pending.TryDequeue(out int cell)) foreach (int next in grid.GetNeighbors(cell))
        {
            if (h[next] > h[peak]) maximum = false;
            if (h[next] == h[peak] && seen.Add(next)) pending.Enqueue(next);
        }
        return (seen.Min(), seen.Count, maximum);
    }
    internal static double Saddle(HexGridData grid, double[] h, int peak)
    {
        var best = new double[h.Length]; Array.Fill(best, -1); best[peak] = h[peak];
        var q = new PriorityQueue<int, (double, int)>(); q.Enqueue(peak, (-h[peak], peak));
        while (q.TryDequeue(out int cell, out var p))
        {
            double level = -p.Item1; if (level != best[cell]) continue;
            if (h[cell] > h[peak] || h[cell] == h[peak] && cell < peak) return level;
            foreach (int next in grid.GetNeighbors(cell)) if (h[next] > 0)
            {
                double reach = Math.Min(level, h[next]);
                if (reach > best[next]) { best[next] = reach; q.Enqueue(next, (-reach, next)); }
            }
        }
        return 0;
    }
    private static int[] Regions(HexGridData grid, double[] heights)
    {
        var labels = new int[heights.Length]; int count = 0; var pending = new Queue<int>();
        for (int first = 0; first < labels.Length; first++)
        {
            if (heights[first] < 60 || labels[first] != 0) continue;
            labels[first] = ++count; pending.Enqueue(first);
            while (pending.TryDequeue(out int cell)) foreach (int next in grid.GetNeighbors(cell))
                if (heights[next] >= 60 && labels[next] == 0) { labels[next] = count; pending.Enqueue(next); }
        }
        return labels;
    }

    internal static void Matrix(string directory)
    {
        Controls();
        if (Directory.Exists(directory) && Directory.EnumerateFileSystemEntries(directory).Any()) throw new IOException("Preserve prior evidence; choose a fresh directory.");
        Directory.CreateDirectory(directory);
        long[] historical = TerrainDetailReferences.Training.Concat(TerrainDetailReferences.Reserved).ToArray();
        long[] seeds = historical.Concat(ElevationFinalValidationChecks.NewSeeds()).Append(4).ToArray();
        Require(seeds.Distinct().Count() == 41, "Expected 40 F1 seeds and one preregistered upper-count adverse control.");
        File.WriteAllText(Path.Combine(directory, "registered-seeds.json"), JsonSerializer.Serialize(seeds.Select(x => x.ToString(CultureInfo.InvariantCulture))));
        File.WriteAllText(Path.Combine(directory, "environment.json"), JsonSerializer.Serialize(new { runtime = System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription,
            os = System.Runtime.InteropServices.RuntimeInformation.OSDescription, processor = Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER"), algorithm = ExceptionalMountainSystems.AlgorithmRevision,
            notes = "Sequential correctness matrix, not a controlled performance benchmark. GC sampling reports managed memory, never physical GPU memory." }));
        using var metrics = new StreamWriter(Path.Combine(directory, "worlds.csv"));
        using var peaks = new StreamWriter(Path.Combine(directory, "peaks.csv"));
        using var recovery = new StreamWriter(Path.Combine(directory, "recovery.csv"));
        using var memory = new StreamWriter(Path.Combine(directory, "diagnostic-memory.csv"));
        metrics.WriteLine("type,size,seed,land,requested,selected,reduced,high_before,high_after,regions_before,regions_after,grouped_peaks,affected,mean_before,mean_after,slope_mean_before,slope_mean_after,slope_max_before,slope_max_after,compression_land,compression_affected,plateau_max,accidental_high_maxima,generation_ms,generation_thread_bytes");
        peaks.WriteLine("type,size,seed,rank,cell,target,published,saddle,prominence,plateau,high_region_cells,recovery_level,envelope_scale");
        recovery.WriteLine("type,size,seed,rank,level,tried,accepted,reason");
        memory.WriteLine("type,size,construction_ms,thread_bytes,managed_retained_delta,affected,selected,cached_reference_same");
        var entries = new List<Entry>(); long cells = 0; int failures = 0;
        var gallery = new StringBuilder("<!doctype html><meta charset=utf-8><title>Mountain robustness</title><style>body{background:#102035;color:white;font:15px sans-serif}article{margin:24px}.maps{display:flex}figure{width:33%;margin:4px}img{width:100%}</style><h1>FIX01 provisional mountain systems</h1><p>Fixed 0-99 height scales; CPU hex raster, not native captures. Before: unchanged B+T+M+D. After: localized P. Yellow support, magenta selected peaks. Group counts describe connected >=60 regions, not a physical geological classification.</p>");
        foreach (var type in TerrainDetailChecks.Types) foreach (var size in Enum.GetValues<MapSize>()) foreach (long seed in seeds)
        {
            string name = $"{type}-{size}-{seed}";
            try
            {
                var w = TerrainDetailChecks.Create(type, size, seed);
                string[] prior = w.Publications.Select(TerrainDetailReferences.Publication).ToArray();
                var detail = new TerrainDetail(w.Request, w.Grid, w.Tectonics, w.Landmass, w.Base, w.Relief, w.Mantle);
                var p = new ExceptionalMountainSystems(w.Request, w.Grid, w.Tectonics, w.Landmass, detail, w.Relief);
                int n = w.Grid.CellCount;
                var before = new double[n]; var after = new double[n]; var uplift = new double[n]; var previous = new double[n];
                for (int i = 0; i < n; i++) { previous[i] = p.GetPreviousHeight(i); before[i] = ElevationGenerator.Quantize(previous[i], w.Landmass.IsOcean(i)); after[i] = ElevationGenerator.Quantize(p.GetAdjustedHeight(i), w.Landmass.IsOcean(i)); uplift[i] = p.GetAdjustment(i); }
                MountainSnapshotChecks.Write(directory, name, p, previous);
                long start = Stopwatch.GetTimestamp(), allocated = GC.GetAllocatedBytesForCurrentThread();
                var candidate = ElevationGenerator.GenerateMountainHistorical(w.Request, w.Grid, w.Tectonics, w.Landmass);
                double elapsed = Stopwatch.GetElapsedTime(start).TotalMilliseconds; long bytes = GC.GetAllocatedBytesForCurrentThread() - allocated;
                var repeat = ElevationGenerator.GenerateMountainHistorical(w.Request, w.Grid, w.Tectonics, w.Landmass);
                Require(candidate.SequenceEqual(repeat), "Nondeterministic complete candidate.");
                Require(prior.SequenceEqual(w.Publications.Select(TerrainDetailReferences.Publication)), "Mutated upstream publication.");
                var view = ElevationData.FromLayerData(candidate, w.Request, w.Grid, w.Landmass);
                for (int cell = 0; cell < n; cell++)
                {
                    Require(view.GetElevation(cell) == after[cell] && (after[cell] > 0) == w.Landmass.IsLand(cell), "Cell-wise Landmass/composition mismatch.");
                    if (uplift[cell] == 0) Require(before[cell] == after[cell], "Changed outside support.");
                }
                var regionsBefore = Regions(w.Grid, before); var regionsAfter = Regions(w.Grid, after);
                int maxPlateau = 0;
                foreach (var peak in p.Summits)
                {
                    var a = Plateau(w.Grid, after, peak.CellId); double saddle = Saddle(w.Grid, after, a.First);
                    int low = peak.Rank == 1 ? 88 : peak.Rank == 2 ? 78 : 70, high = peak.Rank == 1 ? 99 : peak.Rank == 2 ? 87 : 77;
                    Require(a.Maximum && after[peak.CellId] >= low && after[peak.CellId] <= high && after[peak.CellId] - saddle >= 1, "Post-quantization maximum/band/prominence violation.");
                    int component = regionsAfter[peak.CellId], highCells = regionsAfter.Count(x => x == component && x > 0);
                    Require(highCells >= 3 && highCells == peak.HighMountainCells && peak.PublishedProminence == after[peak.CellId] - saddle, "Isolated peak or inconsistent diagnostic.");
                    maxPlateau = Math.Max(maxPlateau, a.Count);
                    peaks.WriteLine(FormattableString.Invariant($"{type},{size},{seed},{peak.Rank},{peak.CellId},{peak.TargetHeight},{after[peak.CellId]},{saddle},{peak.PublishedProminence},{a.Count},{highCells},{peak.RecoveryLevel},{peak.EnvelopeScale:R}"));
                    uplift[peak.CellId] = -1;
                }
                Require(p.Summits.Count <= p.RequestedSummitCount && (p.ReductionCount == 0 || p.Recovery.Any(x => x.Level == 3)), "Unreported summit reduction.");
                foreach (var r in p.Recovery) recovery.WriteLine($"{type},{size},{seed},{r.Rank},{r.Level},{r.CandidatesTried},{r.Accepted},{r.Reason}");
                int[] land = Enumerable.Range(0, n).Where(w.Landmass.IsLand).ToArray();
                var edges = land.SelectMany(i => w.Grid.GetNeighbors(i).Where(j => j > i && w.Landmass.IsLand(j)).Select(j => (i, j))).ToArray();
                var slopesBefore = edges.Select(e => Math.Abs(before[e.i] - before[e.j])).ToArray();
                var slopesAfter = edges.Select(e => Math.Abs(after[e.i] - after[e.j])).ToArray();
                int accidental = 0; var visited = new HashSet<int>();
                foreach (int cell in land.Where(i => after[i] >= 60 && p.GetAdjustment(i) > 0))
                {
                    if (visited.Contains(cell)) continue;
                    var a = Plateau(w.Grid, after, cell); visited.Add(a.First);
                    if (a.First != cell || !a.Maximum || p.Summits.Any(s => Plateau(w.Grid, after, s.CellId).First == a.First)) continue;
                    if (!Plateau(w.Grid, before, cell).Maximum) accidental++;
                }
                int grouped = p.Summits.GroupBy(s => regionsAfter[s.CellId]).Where(g => g.Count() > 1).Sum(g => g.Count());
                double compressedAffected = land.Where(i => p.GetAdjustment(i) > 0).Select(i => (double)w.Tectonics.GetInfluence(i).Compression).DefaultIfEmpty().Average();
                metrics.WriteLine(FormattableString.Invariant($"{type},{size},{seed},{land.Length},{p.RequestedSummitCount},{p.Summits.Count},{p.ReductionCount},{before.Count(x => x >= 60)},{after.Count(x => x >= 60)},{regionsBefore.Max()},{regionsAfter.Max()},{grouped},{p.AffectedCellCount},{land.Average(i => before[i]):R},{land.Average(i => after[i]):R},{slopesBefore.Average():R},{slopesAfter.Average():R},{slopesBefore.Max():R},{slopesAfter.Max():R},{land.Average(i => (double)w.Tectonics.GetInfluence(i).Compression):R},{compressedAffected:R},{maxPlateau},{accidental},{elapsed:R},{bytes}"));
                string payload = name + ".elevation-candidate", landfile = name + ".landmass";
                byte[] packed = candidate.ToArray(); var words = (LayerData<int>)w.Publications[2]; byte[] landbytes = new byte[words.Count * 4];
                for (int i = 0; i < words.Count; i++) BinaryPrimitives.WriteInt32LittleEndian(landbytes.AsSpan(i * 4, 4), words[i]);
                File.WriteAllBytes(Path.Combine(directory, payload), packed); File.WriteAllBytes(Path.Combine(directory, landfile), landbytes);
                entries.Add(new(type.ToString(), size.ToString(), seed.ToString(CultureInfo.InvariantCulture), payload, packed.Length, Hash(packed), landfile, landbytes.Length, Hash(landbytes)));
                if (seed is 0 or 4)
                {
                    Gallery(directory, name, w.Grid, before, after, uplift, gallery, grouped);
                    if (seed == 0) DiagnosticMemory(w, memory);
                }
                cells += n; Console.WriteLine($"PASS FIX01 {name}: {p.Summits.Count}/{p.RequestedSummitCount} peaks; grouped={grouped}; SHA256={Hash(packed)}");
            }
            catch (Exception error) { failures++; File.AppendAllText(Path.Combine(directory, "failures.txt"), name + "\n" + error + "\n"); Console.Error.WriteLine($"FAIL FIX01 {name}: {error}"); }
            metrics.Flush(); peaks.Flush(); recovery.Flush(); memory.Flush();
        }
        File.WriteAllText(Path.Combine(directory, "manifest.json"), JsonSerializer.Serialize(new { schema = 1, generationRevision = 2,
            algorithm = ExceptionalMountainSystems.AlgorithmRevision, expectedWorlds = 369, historicalF1 = 90, newF1 = 270, upperCountControls = 9,
            entries }, new JsonSerializerOptions { WriteIndented = true }));
        File.WriteAllText(Path.Combine(directory, "index.html"), gallery.ToString());
        Console.WriteLine($"FIX01 matrix: {entries.Count}/369, cells={cells}, failures={failures}. Complete F1 subset is 360 worlds/17,400,000 cells.");
        Require(failures == 0 && entries.Count == 369 && cells == 17835000, "Matrix incomplete; unfavorable cases remain in failures.txt.");
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void DiagnosticMemory(TerrainDetailChecks.World w, StreamWriter output)
    {
        var detail = new Evolve.Engine.WorldGeneration.Layers.Elevation.TerrainDetailDiagnostics(w.Request, w.Grid, w.Tectonics, w.Landmass, w.Base, w.Relief);
        GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect(); long before = GC.GetTotalMemory(true);
        long bytes = GC.GetAllocatedBytesForCurrentThread(), start = Stopwatch.GetTimestamp();
        var p = detail.ExceptionalMountains;
        double ms = Stopwatch.GetElapsedTime(start).TotalMilliseconds; long allocated = GC.GetAllocatedBytesForCurrentThread() - bytes;
        long retained = GC.GetTotalMemory(true) - before;
        bool same = ReferenceEquals(p, detail.ExceptionalMountains);
        Require(same, "Diagnostic P cache rebuilt unexpectedly.");
        output.WriteLine(FormattableString.Invariant($"{w.Request.Settings.WorldType},{w.Request.Settings.MapSize},{ms:R},{allocated},{retained},{p.AffectedCellCount},{p.Summits.Count},{same}"));
        GC.KeepAlive(p); GC.KeepAlive(detail);
    }
    internal static void Memory(string directory)
    {
        Directory.CreateDirectory(directory);
        string path = Path.Combine(directory, "diagnostic-memory.csv");
        if (File.Exists(path)) throw new IOException("Preserve prior diagnostic measurements.");
        using var writer = new StreamWriter(path);
        writer.WriteLine("type,size,construction_ms,thread_bytes,managed_retained_delta,affected,selected,cached_reference_same");
        foreach (var type in TerrainDetailChecks.Types) foreach (var size in Enum.GetValues<MapSize>())
            DiagnosticMemory(TerrainDetailChecks.Create(type, size, 0), writer);
        Console.WriteLine("PASS actual diagnostic P facade construction/retention/cache: nine real cohorts; GC deltas are sampled managed memory, not exact object ownership.");
    }
    internal static void Adverse(string matrix, string directory)
    {
        Directory.CreateDirectory(directory);
        string summary = Path.Combine(directory, "maxima.csv");
        if (File.Exists(summary)) throw new IOException("Preserve prior adverse evidence.");
        var lines = File.ReadAllLines(Path.Combine(matrix, "worlds.csv")); var header = lines[0].Split(',');
        var selected = lines.Skip(1).Select(line => header.Zip(line.Split(',')).ToDictionary(x => x.First, x => x.Second))
            .Where(row => int.Parse(row["grouped_peaks"], CultureInfo.InvariantCulture) > 0 || int.Parse(row["accidental_high_maxima"], CultureInfo.InvariantCulture) > 0).ToArray();
        using var writer = new StreamWriter(summary); writer.WriteLine("type,size,seed,cell,height,saddle,prominence,plateau,selected,was_maximum,grouped_peaks");
        var html = new StringBuilder("<!doctype html><meta charset=utf-8><title>Grouped and adverse mountains</title><style>body{background:#102035;color:white;font:15px sans-serif}.maps{display:flex}figure{width:33%}img{width:100%}</style><h1>Grouped systems and accidental high maxima</h1><p>Cases selected by recorded morphology, without changing production or coefficients.</p>");
        foreach (var row in selected)
        {
            var type = Enum.Parse<WorldType>(row["type"]); var size = Enum.Parse<MapSize>(row["size"]); long seed = long.Parse(row["seed"], CultureInfo.InvariantCulture);
            var w = TerrainDetailChecks.Create(type, size, seed);
            var detail = new TerrainDetail(w.Request, w.Grid, w.Tectonics, w.Landmass, w.Base, w.Relief, w.Mantle);
            var p = new ExceptionalMountainSystems(w.Request, w.Grid, w.Tectonics, w.Landmass, detail, w.Relief);
            var before = Enumerable.Range(0, w.Grid.CellCount).Select(i => (double)ElevationGenerator.Quantize(p.GetPreviousHeight(i), w.Landmass.IsOcean(i))).ToArray();
            var after = Enumerable.Range(0, w.Grid.CellCount).Select(i => (double)ElevationGenerator.Quantize(p.GetAdjustedHeight(i), w.Landmass.IsOcean(i))).ToArray();
            foreach (int cell in Enumerable.Range(0, w.Grid.CellCount).Where(i => after[i] >= 60 && p.GetAdjustment(i) > 0))
            {
                var plateau = Plateau(w.Grid, after, cell);
                if (plateau.First != cell || !plateau.Maximum) continue;
                bool chosen = p.Summits.Any(s => Plateau(w.Grid, after, s.CellId).First == cell);
                writer.WriteLine(FormattableString.Invariant($"{type},{size},{seed},{cell},{after[cell]},{Saddle(w.Grid, after, cell)},{after[cell]-Saddle(w.Grid, after, cell)},{plateau.Count},{chosen},{Plateau(w.Grid, before, cell).Maximum},{row["grouped_peaks"]}"));
            }
            var support = Enumerable.Range(0, w.Grid.CellCount).Select(p.GetAdjustment).ToArray(); foreach (var summit in p.Summits) support[summit.CellId] = -1;
            Gallery(directory, $"{type}-{size}-{seed}", w.Grid, before, after, support, html, int.Parse(row["grouped_peaks"], CultureInfo.InvariantCulture));
        }
        File.WriteAllText(Path.Combine(directory, "index.html"), html.ToString());
        Console.WriteLine($"PASS adverse/grouped follow-up: {selected.Length} unchanged real worlds; all high maxima and integer saddle/prominence retained.");
    }
    private static void Gallery(string directory, string name, HexGridData grid, double[] before, double[] after, double[] p, StringBuilder gallery, int grouped)
    {
        int[] raster = ContinentalBaseDiagnostics.BuildRaster(grid, out int width, out int height);
        (byte, byte, byte) Palette(double value)
        {
            var c = value == 0 ? Evolve.Game.ElevationVisualGeometry.Ocean : Evolve.Game.TectonicReliefDisplay.HeightColor((byte)value);
            return ((byte)(255 * c.X), (byte)(255 * c.Y), (byte)(255 * c.Z));
        }
        ContinentalBaseDiagnostics.WritePng(Path.Combine(directory, name + "-before.png"), width, height, raster, before, "base", Palette);
        ContinentalBaseDiagnostics.WritePng(Path.Combine(directory, name + "-after.png"), width, height, raster, after, "base", Palette);
        ContinentalBaseDiagnostics.WritePng(Path.Combine(directory, name + "-P.png"), width, height, raster, p, "P", v => v < 0 ? ((byte)255, (byte)40, (byte)210) : ((byte)(30 + Math.Clamp(v / 70, 0, 1) * 225), (byte)(40 + Math.Clamp(v / 70, 0, 1) * 170), (byte)35));
        gallery.Append($"<article><h2>{name}; {grouped} selected peaks share a high region</h2><div class=maps>");
        foreach (string suffix in new[] { "before", "after", "P" }) gallery.Append($"<figure><a href='{name}-{suffix}.png'><img loading=lazy src='{name}-{suffix}.png'></a><figcaption>{suffix}</figcaption></figure>");
        gallery.Append("</div></article>");
    }
}

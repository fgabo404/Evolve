// Validates exceptional peaks with independent graph flooding, exact outside-support equality and historical revision separation.
// Exports fixed-scale CPU hex maps and raw measurements from real worlds; no synthetic geography enters production.
using System.Diagnostics;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Elevation;
using Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;
using Evolve.Game;
namespace Evolve.WorldGeneration.Elevation.Checks;

internal static class ExceptionalMountainChecks
{
    private static void Require(bool ok, string message) => TerrainDetailChecks.Require(ok, message);
    internal static void Controls()
    {
        var grid = new HexGridData(MapSize.Small); var heights = new double[grid.CellCount];
        int a = grid.GetCellId(new(10, 10)), saddle = grid.GetCellId(new(11, 10)), b = grid.GetCellId(new(12, 10));
        heights[a] = 10; heights[saddle] = 4; heights[b] = 8;
        var keys = MountainProminence.Saddles(grid, heights);
        Require(keys[a] == 0 && keys[b] == 4 && keys[saddle] == 4, "Controlled key saddle/prominence is incorrect.");
        Require(FloodSaddle(grid, heights, b) == 4, "Independent flood control failed.");
        int seam = grid.GetCellId(new(0, 50)); int other = grid.GetNeighbors(seam).First(i => grid.GetOffset(i).Column == grid.Columns - 1);
        Array.Clear(heights); heights[seam] = 10; heights[other] = 8;
        Require(MountainProminence.Saddles(grid, heights)[other] == 8, "Prominence ignored the periodic seam.");
        CheckWorld(WorldType.Pangea, MapSize.Small, 0, null, null, null);
    }

    // Widest-path flooding is independent of the descending union/elder algorithm used by production.
    private static double FloodSaddle(HexGridData grid, double[] heights, int peak)
    {
        var best = new double[heights.Length]; Array.Fill(best, -1); best[peak] = heights[peak];
        var q = new PriorityQueue<int, (double, int)>(); q.Enqueue(peak, (-heights[peak], peak));
        while (q.TryDequeue(out int cell, out var priority))
        {
            double level = -priority.Item1; if (level != best[cell]) continue;
            if (heights[cell] > heights[peak] || heights[cell] == heights[peak] && cell < peak) return level;
            foreach (int next in grid.GetNeighbors(cell))
            {
                if (heights[next] == 0) continue;
                double reach = Math.Min(level, heights[next]);
                if (reach > best[next]) { best[next] = reach; q.Enqueue(next, (-reach, next)); }
            }
        }
        return 0;
    }

    internal static void Matrix(string directory)
    {
        if (Directory.Exists(directory) && Directory.EnumerateFileSystemEntries(directory).Any())
            throw new IOException("Use a fresh mountain evidence directory; preserve earlier results.");
        Directory.CreateDirectory(directory);
        // This seed exercises the upper count using the PRNG alone, before inspecting or generating any geography.
        long coverageSeed = Enumerable.Range(1, 64).Select(i => (long)i).First(seed =>
            (ElevationGenerator.CreateProcessRandom(new GenerationRequest(seed, new WorldGenerationSettings(WorldType.Pangea, MapSize.Medium)),
                ElevationProcess.ExceptionalMountains).NextUInt64() & 1) == 1);
        long[] seeds = [0, 17, -1, coverageSeed];
        File.WriteAllText(Path.Combine(directory, "registered-seeds.txt"), string.Join("\n", seeds) + "\nFourth seed exercises 2/3 summits, selected before terrain generation.\n");
        File.WriteAllText(Path.Combine(directory, "environment.txt"),
            $"{System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription}\n{System.Runtime.InteropServices.RuntimeInformation.OSDescription}\n{System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture}\n{Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER")}\nlogical processors={Environment.ProcessorCount}\nOne P warm-up; three measured batches. Thread allocations include P, excluding harness arrays/CSV/images; total generation measured separately. No GPU or physical-memory inference.\n");
        using var worlds = new StreamWriter(Path.Combine(directory, "worlds.csv"));
        using var peaks = new StreamWriter(Path.Combine(directory, "peaks.csv"));
        using var hist = new StreamWriter(Path.Combine(directory, "histograms.csv"));
        worlds.WriteLine("type,size,seed,land,peaks,affected,affected_percent,mean_before,mean_after,p50_before,p50_after,p95_before,p95_after,p99_before,p99_after,edge_mean_before,edge_mean_after,edge_max_before,edge_max_after,seam_max_after,coast_max_after,compression_land_mean,compression_affected_mean,p_median_ms,p_p95_ms,p_max_ms,p_mean_thread_bytes,generation_ms,generation_thread_bytes,new_sha256");
        peaks.WriteLine("type,size,seed,rank,cell,target,previous,key_saddle_before,prominence_before,height,key_saddle_after,prominence_after,integer_prominence,compression");
        hist.WriteLine("type,size,seed,height,before,after");
        var gallery = new StringBuilder("<!doctype html><meta charset=utf-8><title>Exceptional Mountain Systems</title><style>body{background:#102035;color:white;font:15px sans-serif}article{margin:24px 0}.maps{display:flex}figure{margin:4px;width:33%}img{width:100%;image-rendering:pixelated}</style><h1>HOTFIX-02: B+T+M+D versus B+T+M+D+P</h1><p>Real production data; CPU hex raster, not native OpenGL captures. Height scales fixed 0–99. P regions yellow; selected summits magenta. 40 m/unit is conceptual only. Results pending visual acceptance.</p>");
        foreach (var type in TerrainDetailChecks.Types) foreach (var size in Enum.GetValues<MapSize>()) foreach (long seed in seeds)
            CheckWorld(type, size, seed, directory, (worlds, peaks, hist), gallery);
        File.WriteAllText(Path.Combine(directory, "index.html"), gallery.ToString());
        Console.WriteLine("PASS exceptional mountain matrix: 36/36 real worlds; independent saddle floods, bands/counts, deterministic support and bytes; new references remain provisional.");
    }

    private static void CheckWorld(WorldType type, MapSize size, long seed, string? directory,
        (StreamWriter Worlds, StreamWriter Peaks, StreamWriter Hist)? output, StringBuilder? gallery)
    {
        var w = TerrainDetailChecks.Create(type, size, seed);
        var detail = new TerrainDetail(w.Request, w.Grid, w.Tectonics, w.Landmass, w.Base, w.Relief, w.Mantle);
        ExceptionalMountainSystems Make() => new(w.Request, w.Grid, w.Tectonics, w.Landmass, detail, w.Relief);
        var mountains = Make(); var times = new double[3]; var allocations = new long[3];
        if (directory is not null) for (int batch = 0; batch < 3; batch++)
        {
            long bytes = GC.GetAllocatedBytesForCurrentThread(), start = Stopwatch.GetTimestamp();
            var repeat = Make(); times[batch] = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
            allocations[batch] = GC.GetAllocatedBytesForCurrentThread() - bytes;
            Require(repeat.Summits.SequenceEqual(mountains.Summits), "Selected peaks are nondeterministic.");
            for (int i = 0; i < w.Grid.CellCount; i++) Require(repeat.GetAdjustment(i) == mountains.GetAdjustment(i), "P is nondeterministic.");
        }
        int count = mountains.Summits.Count;
        Require(size == MapSize.Small ? mountains.RequestedSummitCount == 1 : size == MapSize.Medium ? mountains.RequestedSummitCount is 1 or 2 : mountains.RequestedSummitCount is 2 or 3, "Wrong requested summit count.");
        Require(count <= mountains.RequestedSummitCount && (count == mountains.RequestedSummitCount || mountains.Recovery.Any(x => x.Level == 3)), "Missing explicit reduction record.");
        Require(mountains.Summits is not ExceptionalSummit[], "Writable summit array escaped.");
        var before = Enumerable.Range(0, w.Grid.CellCount).Select(i => detail.GetSample(i).Provisional).ToArray();
        var after = Enumerable.Range(0, w.Grid.CellCount).Select(mountains.GetAdjustedHeight).ToArray();
        long startGeneration = Stopwatch.GetTimestamp(), allocatedGeneration = GC.GetAllocatedBytesForCurrentThread();
        var candidate = ElevationGenerator.GenerateMountainHistorical(w.Request, w.Grid, w.Tectonics, w.Landmass);
        double generationMs = Stopwatch.GetElapsedTime(startGeneration).TotalMilliseconds;
        long generationBytes = GC.GetAllocatedBytesForCurrentThread() - allocatedGeneration;
        var view = ElevationData.FromLayerData(candidate, w.Request, w.Grid, w.Landmass);
        Require(view.GenerationRevision == 2 && view.SchemaVersion == 1, "New producer must emit revision 2 with schema 1.");
        int[] beforeHist = new int[100], afterHist = new int[100]; int affected = 0;
        foreach (int cell in Enumerable.Range(0, w.Grid.CellCount))
        {
            double p = mountains.GetAdjustment(cell);
            Require(double.IsFinite(p) && p >= 0 && after[cell] == before[cell] + p, "Invalid localized composition.");
            byte oldByte = ElevationGenerator.Quantize(before[cell], w.Landmass.IsOcean(cell));
            Require(view.GetElevation(cell) == ElevationGenerator.Quantize(after[cell], w.Landmass.IsOcean(cell)), "P publication differs from diagnostic kernel.");
            if (p == 0) Require(before[cell] == after[cell] && view.GetElevation(cell) == oldByte, "Outside-support terrain changed.");
            else { affected++; Require(w.Landmass.IsLand(cell), "P entered an ocean."); }
            beforeHist[oldByte]++; afterHist[view.GetElevation(cell)]++;
        }
        Require(affected == mountains.AffectedCellCount && (count == 0 || affected > 0), "Missing or inconsistent support.");
        var integers = Enumerable.Range(0, w.Grid.CellCount).Select(i => (double)view.GetElevation(i)).ToArray();
        string key = $"{type},{size},{seed}";
        foreach (var peak in mountains.Summits)
        {
            byte height = view.GetElevation(peak.CellId);
            Require(peak.Rank == 1 ? height is >= 88 and <= 99 : peak.Rank == 2 ? height is >= 78 and <= 87 : height is >= 70 and <= 77, "Summit band violated.");
            Require(height == peak.TargetHeight, "Selected peak missed its published target.");
            Require(w.Grid.GetNeighbors(peak.CellId).All(n => before[n] <= before[peak.CellId]), "Peak was not a natural original maximum.");
            Require(Math.Abs(FloodSaddle(w.Grid, before, peak.CellId) - peak.PreviousSaddle) < 1e-10 &&
                Math.Abs(FloodSaddle(w.Grid, after, peak.CellId) - peak.FinalSaddle) < 1e-10, "Independent key-saddle flood disagrees.");
            var plateau = MountainPeakAnalysis.Analyse(w.Grid, integers, peak.CellId);
            double integerProminence = height - FloodSaddle(w.Grid, integers, plateau.Representative);
            Require(plateau.IsMaximum && plateau.HighCells >= 3 && peak.PublishedHeight == height && peak.PublishedProminence == integerProminence, "Published peak validation differs from final bytes.");
            Require(integerProminence >= 1, "Quantization erased summit prominence.");
            output?.Peaks.WriteLine(FormattableString.Invariant($"{key},{peak.Rank},{peak.CellId},{peak.TargetHeight},{peak.PreviousHeight:R},{peak.PreviousSaddle:R},{peak.PreviousProminence:R},{height},{peak.FinalSaddle:R},{peak.FinalProminence:R},{integerProminence:R},{w.Tectonics.GetInfluence(peak.CellId).Compression:R}"));
        }
        if (directory is null) return;
        int[] land = Enumerable.Range(0, w.Grid.CellCount).Where(w.Landmass.IsLand).ToArray();
        double[] oldLand = land.Select(i => before[i]).Order().ToArray(), newLand = land.Select(i => after[i]).Order().ToArray();
        var edges = land.SelectMany(i => w.Grid.GetNeighbors(i).Where(n => n > i && w.Landmass.IsLand(n)).Select(n => (A: i, B: n))).ToArray();
        double[] oldSlopes = edges.Select(e => Math.Abs(before[e.A] - before[e.B])).ToArray(), newSlopes = edges.Select(e => Math.Abs(after[e.A] - after[e.B])).ToArray();
        double MaxWhere(Func<(int A, int B), bool> filter) => edges.Where(filter).Select(e => Math.Abs(after[e.A] - after[e.B])).DefaultIfEmpty().Max();
        string digest = Convert.ToHexString(SHA256.HashData(candidate.ToArray()));
        output!.Value.Worlds.WriteLine(FormattableString.Invariant($"{key},{land.Length},{count},{affected},{100d*affected/land.Length:R},{oldLand.Average():R},{newLand.Average():R},{Quantile(oldLand,.5):R},{Quantile(newLand,.5):R},{Quantile(oldLand,.95):R},{Quantile(newLand,.95):R},{Quantile(oldLand,.99):R},{Quantile(newLand,.99):R},{oldSlopes.Average():R},{newSlopes.Average():R},{oldSlopes.Max():R},{newSlopes.Max():R},{MaxWhere(e=>Math.Abs(w.Grid.GetOffset(e.A).Column-w.Grid.GetOffset(e.B).Column)>1):R},{MaxWhere(e=>w.Landmass.IsCoastal(e.A)||w.Landmass.IsCoastal(e.B)):R},{land.Average(i=>(double)w.Tectonics.GetInfluence(i).Compression):R},{land.Where(i=>mountains.GetAdjustment(i)>0).Average(i=>(double)w.Tectonics.GetInfluence(i).Compression):R},{Quantile(times.Order().ToArray(),.5):R},{Quantile(times.Order().ToArray(),.95):R},{times.Max():R},{allocations.Average():R},{generationMs:R},{generationBytes},{digest}"));
        for(int h=0;h<100;h++) output.Value.Hist.WriteLine($"{key},{h},{beforeHist[h]},{afterHist[h]}");
        File.WriteAllBytes(Path.Combine(directory,$"{type}-{size}-{seed}.elevation-candidate"),candidate.ToArray());
        // All three seeds are shown; exact Grid rasterization and fixed scales permit fair before/after inspection.
        int[] raster = ContinentalBaseDiagnostics.BuildRaster(w.Grid, out int width, out int pixelHeight);
        var uplift = Enumerable.Range(0,w.Grid.CellCount).Select(mountains.GetAdjustment).ToArray(); foreach(var peak in mountains.Summits) uplift[peak.CellId]=-1;
        string name=$"{type}-{size}-{seed}";
        (byte,byte,byte) Palette(double value)
        {
            var color=value==0?ElevationVisualGeometry.Ocean:TectonicReliefDisplay.HeightColor(ElevationGenerator.Quantize(value,false));
            return ((byte)(255*color.X),(byte)(255*color.Y),(byte)(255*color.Z));
        }
        ContinentalBaseDiagnostics.WritePng(Path.Combine(directory,name+"-before.png"),width,pixelHeight,raster,before,"base",Palette);
        ContinentalBaseDiagnostics.WritePng(Path.Combine(directory,name+"-after.png"),width,pixelHeight,raster,after,"base",Palette);
        ContinentalBaseDiagnostics.WritePng(Path.Combine(directory,name+"-P.png"),width,pixelHeight,raster,uplift,"P",v=>v<0?((byte)255,(byte)40,(byte)210):((byte)(30+Math.Clamp(v/70,0,1)*225),(byte)(40+Math.Clamp(v/70,0,1)*170),(byte)35));
        gallery!.Append($"<article><h2>{name}</h2><div class=maps>");foreach(string suffix in new[]{"before","after","P"})gallery.Append($"<figure><a href='{name}-{suffix}.png'><img loading=lazy src='{name}-{suffix}.png'></a><figcaption>{suffix}</figcaption></figure>");gallery.Append("</div></article>");
        output.Value.Worlds.Flush();output.Value.Peaks.Flush();Console.WriteLine($"PASS P {name}: {count} selected summits, {affected}/{land.Length} land cells affected, SHA256={digest}");
    }
    private static double Quantile(double[] sorted,double p){double x=(sorted.Length-1)*p;int i=(int)x;return sorted[i]+(sorted[Math.Min(i+1,sorted.Length-1)]-sorted[i])*(x-i);}
}

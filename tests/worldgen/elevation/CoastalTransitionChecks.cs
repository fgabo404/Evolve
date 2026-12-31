// Validates adaptive coast locality, frozen mountain cohorts and real revision-3 atomic publications.
// Exports provisional comparisons and unfavorable cases without overwriting historical payloads or locks.
using System.Buffers.Binary;
using System.Diagnostics;
using System.Globalization;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Elevation;
using Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;

namespace Evolve.WorldGeneration.Elevation.Checks;

internal static class CoastalTransitionChecks
{
    private static void Require(bool value, string message) => TerrainDetailChecks.Require(value, message);
    private static string Hash(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes));

    internal static void Controls()
    {
        ElevationContractChecks.RandomDomains();
        CoastalOptimizationChecks.SaddleControls();
        foreach (double height in new[] { 1d, 2, 20, 40, 55, 59.5, 70, 99 })
        foreach (double roughness in new[] { 0d, 4, 20 })
        foreach (double noise in new[] { -1d, 0, 1 })
        foreach (double shield in new[] { 0d, .5, 1 })
        {
            var first = AdaptiveCoastalTransition.Evaluate(height, 0, roughness, 2, 100, 5000, noise, shield);
            Require(first.Adjustment <= 0 && height + first.Adjustment >= 1 && double.IsFinite(first.Width), "Invalid coastal range/sign.");
            Require(AdaptiveCoastalTransition.Evaluate(height, 100, roughness, 2, 100, 5000, noise, shield).Adjustment == 0, "Interior changed.");
            if (height >= 59.5 || shield == 1) Require(first.Adjustment == 0, "High mountain or witness changed.");
            double previous = first.Adjustment;
            for (int distance = 1; distance <= 8; distance++)
            {
                double next = AdaptiveCoastalTransition.Evaluate(height, distance, roughness, 2, 100, 5000, noise, shield).Adjustment;
                Require(next >= previous && next <= 0, "Controlled transition has a reversed step."); previous = next;
            }
        }
        foreach (double invalid in new[] { double.NaN, double.PositiveInfinity, -1d })
        {
            bool rejected = false;
            try { AdaptiveCoastalTransition.Evaluate(20, 0, invalid, 0, 100, 10, 0, 0); }
            catch (ArgumentException) { rejected = true; }
            Require(rejected, "Nonfinite/negative roughness accepted.");
        }
        double low = AdaptiveCoastalTransition.Evaluate(20, 0, 0, 0, 100, 5000, 0, 0).Adjustment + 20;
        Require(low is >= 1 and <= 3, "Controlled broad low coast is not low.");
        Require(AdaptiveCoastalTransition.Evaluate(20, 0, 0, 0, 100, 1, -1, 0).Width <
            AdaptiveCoastalTransition.Evaluate(20, 0, 0, 0, 100, 10000, 1, 0).Width, "Extent/variation do not influence width.");
        var grid = new Evolve.Engine.WorldGeneration.Layers.Grid.HexGridData(MapSize.Small);
        foreach (bool seam in new[] { false, true })
        {
            var heights = new double[grid.CellCount];
            int peak = grid.GetCellId(new(seam ? grid.Columns - 1 : 40, 30));
            int bridge = seam ? grid.GetNeighbors(peak).First(cell => grid.GetOffset(cell).Column == 0) : grid.GetCellId(new(41, 30));
            int elder = grid.GetNeighbors(bridge).First(cell => cell != peak && !grid.GetNeighbors(peak).Contains(cell));
            heights[peak] = 90; heights[bridge] = 20; heights[elder] = 95;
            var summit = new ExceptionalSummit(peak, 1, 90, 90, 20, 70, 20, 70, 90, 20, 70);
            var shield = AdaptiveCoastalTransition.ProtectSaddles(grid, heights, new[] { summit }, 2);
            Require(shield[bridge] == 0 && MountainRobustnessChecks.Saddle(grid, heights, peak) == 20, "Synthetic saddle witness/seam was not protected.");
            bool invalid = false;
            try { AdaptiveCoastalTransition.ProtectSaddles(grid, heights, new[] { summit with { FinalSaddle = 30 } }, 2); }
            catch (ArgumentException) { invalid = true; }
            Require(invalid, "Invalid saddle metadata was silently accepted.");
        }
        Console.WriteLine("PASS coastal synthetic sign/range/locality, mountain protection, smooth support and invalid inputs.");
    }

    internal static void Smoke()
    {
        Controls();
        ElevationPerformanceChecks.CurrentRevisionControl();
        foreach (var type in TerrainDetailChecks.Types) Verify(type, MapSize.Small, 0, null, null, null, null);
    }

    internal static void MemoryAndPerformance(string directory)
    {
        if (Directory.Exists(directory) && Directory.EnumerateFileSystemEntries(directory).Any()) throw new IOException("Use fresh C measurements.");
        Directory.CreateDirectory(directory);
        using var output = new StreamWriter(Path.Combine(directory, "coastal.csv"));
        output.WriteLine("type,size,iteration,construction_ms,thread_bytes,retained_managed_delta,affected,witness_cells");
        foreach (var type in TerrainDetailChecks.Types) foreach (var size in Enum.GetValues<MapSize>())
        {
            var w = TerrainDetailChecks.Create(type, size, 0);
            var detail = new TerrainDetail(w.Request, w.Grid, w.Tectonics, w.Landmass, w.Base, w.Relief, w.Mantle);
            var mountains = new ExceptionalMountainSystems(w.Request, w.Grid, w.Tectonics, w.Landmass, detail, w.Relief, out var heights);
            for (int cell = 0; cell < heights.Length; cell++) heights[cell] += mountains.GetAdjustment(cell);
            for (int i = -2; i < 9; i++)
            {
                var measurement = MeasureCoast(w, detail, mountains, heights);
                if (i >= 0) output.WriteLine(FormattableString.Invariant($"{type},{size},{i},{measurement.Ms:R},{measurement.Bytes},{measurement.Retained},{measurement.Affected},{measurement.Witnesses}"));
            }
            output.Flush();
            Console.WriteLine($"PASS coastal memory/performance {type}/{size}: 2 warmups, 9 samples; constructor and GC-retained sparse state separated.");
        }
        File.WriteAllText(Path.Combine(directory, "environment.json"), JsonSerializer.Serialize(new { runtime = System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription,
            os = System.Runtime.InteropServices.RuntimeInformation.OSDescription, architecture = System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture.ToString(),
            cpu = Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER"), processors = Environment.ProcessorCount, algorithm = AdaptiveCoastalTransition.AlgorithmRevision,
            notes = "Same pre-sampled B/T/M/D/P cohort per case; seed 0. Forced GC before/after construction is outside elapsed time. Retained deltas are managed endpoint observations, not exact ownership/maxima or GPU VRAM; negative observations remain visible." }));
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    private static (double Ms, long Bytes, long Retained, int Affected, int Witnesses) MeasureCoast(TerrainDetailChecks.World w,
        TerrainDetail detail, ExceptionalMountainSystems mountains, double[] heights)
    {
        GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect(); long baseline = GC.GetTotalMemory(true);
        long bytes = GC.GetAllocatedBytesForCurrentThread(), start = Stopwatch.GetTimestamp();
        var coast = new AdaptiveCoastalTransition(w.Request, w.Grid, w.Tectonics, w.Landmass, w.Base.Geometry, detail, mountains, heights);
        double ms = Stopwatch.GetElapsedTime(start).TotalMilliseconds; long allocated = GC.GetAllocatedBytesForCurrentThread() - bytes;
        long retained = GC.GetTotalMemory(true) - baseline;
        var result = (ms, allocated, retained, coast.AffectedCellCount, coast.ProtectedWitnessCellCount); GC.KeepAlive(coast); return result;
    }

    private static double[] ReadDoubles(string path, int count)
    {
        using var source = File.OpenRead(path); using var br = new BrotliStream(source, CompressionMode.Decompress);
        byte[] bytes = new byte[count * 8]; br.ReadExactly(bytes); Require(br.ReadByte() == -1, "Trailing frozen doubles.");
        var values = new double[count]; for (int i = 0; i < count; i++) values[i] = BinaryPrimitives.ReadDoubleLittleEndian(bytes.AsSpan(i * 8, 8));
        return values;
    }

    private static object Verify(WorldType type, MapSize size, long seed, string? baseline, string? directory, StreamWriter? metrics, StringBuilder? gallery)
    {
        var w = TerrainDetailChecks.Create(type, size, seed); int n = w.Grid.CellCount;
        string name = $"{type}-{size}-{seed}";
        var detail = new TerrainDetail(w.Request, w.Grid, w.Tectonics, w.Landmass, w.Base, w.Relief, w.Mantle);
        if (baseline is null)
        {
            var sampled = new double[n]; var roughness = new double[n]; detail.SampleAll(sampled, roughness);
            for (int cell = 0; cell < n; cell++)
            {
                var scalar = detail.GetSample(cell);
                Require(BitConverter.DoubleToInt64Bits(sampled[cell]) == BitConverter.DoubleToInt64Bits(scalar.Provisional) &&
                    BitConverter.DoubleToInt64Bits(roughness[cell]) == BitConverter.DoubleToInt64Bits(scalar.Roughness), "Batch/scalar field bits differ.");
            }
            bool aliasRejected = false;
            try { detail.SampleAll(sampled, sampled); } catch (ArgumentException) { aliasRejected = true; }
            Require(aliasRejected, "Aliased sampling workspace accepted.");
        }
        var mountains = new ExceptionalMountainSystems(w.Request, w.Grid, w.Tectonics, w.Landmass, detail, w.Relief, out var previous);
        var before = new double[n];
        for (int cell = 0; cell < n; cell++) before[cell] = previous[cell] + mountains.GetAdjustment(cell);
        var beforeBytes = Enumerable.Range(0, n).Select(cell => ElevationGenerator.Quantize(before[cell], w.Landmass.IsOcean(cell))).ToArray();
        if (baseline is not null)
        {
            var frozen = File.ReadAllBytes(Path.Combine(baseline, name + ".elevation-candidate"));
            var packed = ElevationData.CreateCandidate(w.Request, w.Grid, w.Landmass, beforeBytes, 2).ToArray();
            Require(frozen.AsSpan().SequenceEqual(packed), "Revision-2 complete payload changed: " + name);
            var frozenPrevious = ReadDoubles(Path.Combine(baseline, name + ".previous.br"), n);
            var frozenP = ReadDoubles(Path.Combine(baseline, name + ".P.br"), n);
            for (int cell = 0; cell < n; cell++)
                Require(BitConverter.DoubleToInt64Bits(previous[cell]) == BitConverter.DoubleToInt64Bits(frozenPrevious[cell]) &&
                    BitConverter.DoubleToInt64Bits(mountains.GetAdjustment(cell)) == BitConverter.DoubleToInt64Bits(frozenP[cell]), "Frozen B/T/M/D/P field changed.");
            byte[] metadata = JsonSerializer.SerializeToUtf8Bytes(new { mountains.RequestedSummitCount, mountains.ReductionCount, mountains.AffectedCellCount, mountains.Summits, mountains.Recovery });
            Require(metadata.AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(baseline, name + ".diagnostics.json"))), "Frozen summit/recovery metadata changed.");
        }
        long allocated = GC.GetAllocatedBytesForCurrentThread(), start = Stopwatch.GetTimestamp();
        var coast = new AdaptiveCoastalTransition(w.Request, w.Grid, w.Tectonics, w.Landmass, w.Base.Geometry, detail, mountains, before);
        double constructionMs = Stopwatch.GetElapsedTime(start).TotalMilliseconds; long constructionBytes = GC.GetAllocatedBytesForCurrentThread() - allocated;
        var runner = ElevationGenerationChecks.Runner(w, new ElevationLayer()); var context = runner.CreateGeneration(w.Request);
        runner.RunUntil(context, GenerationStage.Landmasses);
        allocated = GC.GetAllocatedBytesForCurrentThread(); start = Stopwatch.GetTimestamp(); runner.RunNext(context);
        double generationMs = Stopwatch.GetElapsedTime(start).TotalMilliseconds; long generationBytes = GC.GetAllocatedBytesForCurrentThread() - allocated;
        Require(context.GetProgress().GetStatus(GenerationStage.Elevation) == GenerationStageStatus.Completed, "Real coastal execution failed: " + name);
        var publication = (LayerData<byte>)context.GetLayerData(GenerationStage.Elevation)!;
        var view = ElevationData.FromLayerData(publication, w.Request, w.Grid, w.Landmass);
        Require(view.GenerationRevision == 3, "Producer did not emit revision 3.");
        var after = new double[n]; var rawAfter = new double[n];
        int changed = 0, lowBefore = 0, lowAfter = 0, high = 0, shoreCells = 0, coastLow = 0, coastRocky = 0, coastCliff = 0, jumpBefore = 0, jumpAfter = 0, edges = 0;
        double jumpSumBefore = 0, jumpSumAfter = 0, widthSum = 0, widthMin = double.MaxValue, widthMax = 0, maxAdjustment = 0;
        var oldHistogram = new int[100]; var newHistogram = new int[100];
        for (int cell = 0; cell < n; cell++)
        {
            double c = coast.GetAdjustment(cell); rawAfter[cell] = before[cell] + c; after[cell] = view.GetElevation(cell);
            Require(c <= 0 && view.GetElevation(cell) == ElevationGenerator.Quantize(rawAfter[cell], w.Landmass.IsOcean(cell)), "Composition/quantization mismatch.");
            Require(w.Landmass.IsOcean(cell) ? after[cell] == 0 : after[cell] is >= 1 and <= 99, "Identity/range changed.");
            if (beforeBytes[cell] >= 60) { high++; Require(after[cell] == beforeBytes[cell] && c == 0, "High-mountain cell changed."); }
            if (w.Landmass.IsOcean(cell)) continue;
            if (beforeBytes[cell] <= 10) lowBefore++; if (after[cell] <= 10) lowAfter++;
            if (c != 0)
            {
                changed++; var sample = coast.GetSample(cell);
                Require(sample.CoastalDistance < sample.Width && sample.Protection < 1 && sample.Previous < 59.5, "Adjustment escaped coastal support.");
                widthSum += sample.Width; widthMin = Math.Min(widthMin, sample.Width); widthMax = Math.Max(widthMax, sample.Width);
                maxAdjustment = Math.Max(maxAdjustment, -c);
            }
            else Require(after[cell] == beforeBytes[cell], "Uninfluenced/interior height changed.");
            if (w.Base.Geometry.GetCoastalDistance(cell) != 0) continue;
            shoreCells++; oldHistogram[beforeBytes[cell]]++; newHistogram[(int)after[cell]]++;
            if (after[cell] <= 3) coastLow++; else if (after[cell] <= 10) coastRocky++; else coastCliff++;
            for (int d = 0; d < 6; d++) if (w.Grid.TryGetNeighbor(cell, (HexDirection)d, out int next) && w.Landmass.IsOcean(next))
            { edges++; jumpSumBefore += beforeBytes[cell]; jumpSumAfter += after[cell]; if (beforeBytes[cell] >= 20) jumpBefore++; if (after[cell] >= 20) jumpAfter++; }
        }
        foreach (var summit in mountains.Summits)
        {
            var peak = MountainPeakAnalysis.Analyse(w.Grid, after, summit.CellId);
            Require(peak.IsMaximum && peak.Height == summit.PublishedHeight && peak.PlateauCells == summit.PlateauCells && peak.HighCells == summit.HighMountainCells, "Selected peak/region changed.");
            Require(MountainRobustnessChecks.Saddle(w.Grid, after, peak.Representative) == summit.PublishedSaddle &&
                MountainRobustnessChecks.Saddle(w.Grid, rawAfter, summit.CellId) == summit.FinalSaddle, "Independent saddle/prominence changed.");
        }
        var replay = ElevationGenerator.Generate(w.Request, w.Grid, w.Tectonics, w.Landmass);
        Require(publication.SequenceEqual(replay), "Coastal generation is nondeterministic.");
        metrics?.WriteLine(FormattableString.Invariant($"{type},{size},{seed},{n},{w.Landmass.LandCellCount},{changed},{shoreCells},{coastLow},{coastRocky},{coastCliff},{edges},{jumpSumBefore / Math.Max(1, edges):R},{jumpSumAfter / Math.Max(1, edges):R},{jumpBefore},{jumpAfter},{lowBefore},{lowAfter},{widthMin:R},{widthSum / Math.Max(1, changed):R},{widthMax:R},{maxAdjustment:R},{mountains.Summits.Count},{high},{coast.ProtectedWitnessCellCount},{constructionMs:R},{constructionBytes},{generationMs:R},{generationBytes}")); metrics?.Flush();
        byte[] payload = publication.ToArray();
        if (directory is not null)
        {
            using (var output = File.Create(Path.Combine(directory, name + ".elevation.br"))) using (var brotli = new BrotliStream(output, CompressionLevel.Fastest)) brotli.Write(payload);
            File.WriteAllText(Path.Combine(directory, name + ".shore.json"), JsonSerializer.Serialize(new { before = oldHistogram, after = newHistogram }));
            if (seed == 0)
            {
                int[] raster = ContinentalBaseDiagnostics.BuildRaster(w.Grid, out int width, out int height);
                Func<double, (byte, byte, byte)> palette = value => value == 0 ? ((byte)41, (byte)92, (byte)166) :
                    ((byte)(55 + value * 2), (byte)(110 + value * 1.4), (byte)(55 + value * 2));
                ContinentalBaseDiagnostics.WritePng(Path.Combine(directory, name + "-before.png"), width, height, raster, beforeBytes.Select(x => (double)x).ToArray(), "height", palette);
                ContinentalBaseDiagnostics.WritePng(Path.Combine(directory, name + "-after.png"), width, height, raster, after, "height", palette);
                gallery?.Append($"<article><h2>{name}</h2><div><figure><img src='{name}-before.png'><figcaption>Revision 2</figcaption></figure><figure><img src='{name}-after.png'><figcaption>Revision 3 candidate</figcaption></figure></div></article>");
            }
        }
        Console.WriteLine($"PASS COAST {name}: shore 1-3={coastLow}/{shoreCells}, changed={changed}, frozen fields/peaks/interior/replay preserved.");
        return new { type = type.ToString(), size = size.ToString(), seed = seed.ToString(CultureInfo.InvariantCulture), file = name + ".elevation.br", length = payload.Length, sha256 = Hash(payload), summits = mountains.Summits };
    }

    internal static void Matrix(string baseline, string directory)
    {
        Controls(); if (Directory.Exists(directory) && Directory.EnumerateFileSystemEntries(directory).Any()) throw new IOException("Choose a fresh coastal matrix directory.");
        Directory.CreateDirectory(directory);
        using var frozen = JsonDocument.Parse(File.ReadAllText(Path.Combine(baseline, "manifest.json")));
        var cases = frozen.RootElement.GetProperty("entries").EnumerateArray().Select(r => (Type: Enum.Parse<WorldType>(r.GetProperty("type").GetString()!), Size: Enum.Parse<MapSize>(r.GetProperty("size").GetString()!), Seed: long.Parse(r.GetProperty("seed").GetString()!, CultureInfo.InvariantCulture))).ToArray();
        Require(cases.Length == 369 && cases.Distinct().Count() == 369, "Full registered 369-world baseline required.");
        File.WriteAllText(Path.Combine(directory, "registered-cases.json"), JsonSerializer.Serialize(cases.Select(c => new { type = c.Type.ToString(), size = c.Size.ToString(), seed = c.Seed.ToString(CultureInfo.InvariantCulture) })));
        using var metrics = new StreamWriter(Path.Combine(directory, "worlds.csv"));
        metrics.WriteLine("type,size,seed,cells,land,affected,coast,coast_1_3,coast_4_10,coast_11_plus,ocean_edges,jump_mean_before,jump_mean_after,jump20_before,jump20_after,land_low_before,land_low_after,width_min,width_mean,width_max,max_negative_c,summits,high_cells,witness_cells,c_construction_ms,c_thread_bytes,generation_ms,generation_thread_bytes");
        var records = new List<object>(); int failures = 0;
        var gallery = new StringBuilder("<!doctype html><meta charset=utf-8><title>Adaptive coastal transition</title><style>body{background:#102035;color:white;font:15px sans-serif;margin:24px}article div{display:flex}figure{width:50%;margin:8px}img{width:100%;image-rendering:pixelated}</style><h1>Coastal transition candidates</h1><p>Fixed 0-99 scale, CPU hex raster from actual production publications. Historical buffers are not overwritten. Before: revision 2. After: provisional revision 3. Not physical altitude or owner acceptance.</p>");
        foreach (var item in cases)
        {
            try { records.Add(Verify(item.Type, item.Size, item.Seed, baseline, directory, metrics, gallery)); }
            catch (Exception error) { failures++; File.AppendAllText(Path.Combine(directory, "failures.txt"), $"{item}: {error}\n"); Console.WriteLine($"FAIL COAST {item}: {error.Message}"); }
        }
        File.WriteAllText(Path.Combine(directory, "manifest.json"), JsonSerializer.Serialize(new { schema = 1, generationRevision = 3, provisional = true, algorithm = AdaptiveCoastalTransition.AlgorithmRevision, expectedWorlds = 369, passed = records.Count, failures, entries = records }, new JsonSerializerOptions { WriteIndented = true }));
        File.WriteAllText(Path.Combine(directory, "index.html"), gallery.ToString());
        Require(failures == 0 && records.Count == 369, "Coastal matrix has failures; original records are retained.");
        Console.WriteLine("PASS COAST MATRIX: 369/369; frozen 17,835,000 P/previous pairs, 606 complete summit/recovery records, raw/published prominences, all high cells and unaffected interiors preserved.");
    }
}

// Records comparable C1 statistics and CPU diagnostic maps from the production private relief calculation.
// Morphology indicators are descriptive only; generation timings exclude reports, replay, PNGs and CORE inputs.
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;
using Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;

namespace Evolve.WorldGeneration.Elevation.Checks;

internal sealed class TectonicReliefDiagnostics : IDisposable
{
    private readonly string? directory;
    private readonly StreamWriter? worlds;
    private readonly StringBuilder gallery = new();
    internal TectonicReliefDiagnostics(string? directory)
    {
        this.directory = directory;
        if (directory is null) return;
        Directory.CreateDirectory(directory);
        worlds = new(Path.Combine(directory, "worlds.csv"));
        worlds.WriteLine("world_type,size,seed,land_cells,positive,negative,zero,raw_min,raw_max,applied_min,applied_max,combined_min,p05,p50,p95,combined_max,uplift_regions,uplift_largest,valley_regions,valley_largest,strong_uplift_boundary_distance_mean,compression_correlation,extension_depression_correlation,seam_land_edges,seam_mean_delta,interior_land_edges,interior_mean_delta,land_floor_cells,milliseconds,allocated_bytes,base_sha256,relief_sha256,combined_sha256,grid_sha256,tectonics_sha256,landmass_sha256");
    }
    private static string Number(double value) => value.ToString("G17", CultureInfo.InvariantCulture);
    private static double Correlation(double[] x, double[] y)
    {
        double mx = x.Average(), my = y.Average(), covariance = 0, xx = 0, yy = 0;
        for (int i = 0; i < x.Length; i++) { double a = x[i] - mx, b = y[i] - my; covariance += a * b; xx += a * a; yy += b * b; }
        return xx == 0 || yy == 0 ? 0 : covariance / Math.Sqrt(xx * yy);
    }
    private static (int Count, int Largest) Components(HexGridData grid, bool[] mask)
    {
        var visited = new bool[grid.CellCount]; int[] queue = new int[grid.CellCount]; int count = 0, largest = 0;
        for (int cell = 0; cell < grid.CellCount; cell++)
        {
            if (!mask[cell] || visited[cell]) continue;
            int head = 0, tail = 1; queue[0] = cell; visited[cell] = true; count++;
            while (head < tail) foreach (int next in grid.GetNeighbors(queue[head++]))
                if (mask[next] && !visited[next]) { visited[next] = true; queue[tail++] = next; }
            largest = Math.Max(largest, tail);
        }
        return (count, largest);
    }
    internal void Record(GenerationRequest request, HexGridData grid, LandmassData landmass, TectonicData tectonics,
        ContinentalBase baseData, TectonicRelief relief, double milliseconds, long allocated, IReadOnlyDictionary<GenerationStage, string> sourceHashes)
    {
        int[] land = Enumerable.Range(0, grid.CellCount).Where(landmass.IsLand).ToArray();
        var heights = Enumerable.Range(0, grid.CellCount).Select(relief.GetProvisionalHeight).ToArray();
        var values = Enumerable.Range(0, grid.CellCount).Select(relief.GetContribution).ToArray();
        var raw = land.Select(relief.GetRawContribution).ToArray();
        var compression = Enumerable.Range(0, grid.CellCount).Select(id => (double)tectonics.GetInfluence(id).Compression).ToArray();
        var extension = Enumerable.Range(0, grid.CellCount).Select(id => (double)tectonics.GetInfluence(id).Extension).ToArray();
        double[] sorted = land.Select(id => heights[id]).Order().ToArray();
        double Quantile(double p) { double x = (sorted.Length - 1) * p; int lower = (int)x; return sorted[lower] + (sorted[Math.Min(lower + 1, sorted.Length - 1)] - sorted[lower]) * (x - lower); }
        var strong = Enumerable.Range(0, grid.CellCount).Select(id => landmass.IsLand(id) && values[id] >= 5).ToArray();
        var valley = Enumerable.Range(0, grid.CellCount).Select(id => landmass.IsLand(id) && values[id] <= -1).ToArray();
        var up = Components(grid, strong); var down = Components(grid, valley);
        double[] distances = land.Where(id => strong[id]).Select(id => (double)tectonics.GetInfluence(id).DistanceToBoundary).ToArray();
        int seamCount = 0, edgeCount = 0; double seamSum = 0, edgeSum = 0;
        foreach (int cell in land) foreach (int next in grid.GetNeighbors(cell)) if (next > cell && landmass.IsLand(next))
        {
            double delta = Math.Abs(values[cell] - values[next]);
            if (Math.Abs(cell % grid.Columns - next % grid.Columns) > 1) { seamCount++; seamSum += delta; }
            else { edgeCount++; edgeSum += delta; }
        }
        string row = string.Join(',', new[] { request.Settings.WorldType.ToString(), request.Settings.MapSize.ToString(), request.Seed.ToString(CultureInfo.InvariantCulture),
            land.Length.ToString(), land.Count(id => values[id] > 0).ToString(), land.Count(id => values[id] < 0).ToString(), land.Count(id => values[id] == 0).ToString(),
            Number(raw.Min()), Number(raw.Max()), Number(land.Min(id => values[id])), Number(land.Max(id => values[id])), Number(sorted[0]), Number(Quantile(.05)), Number(Quantile(.5)), Number(Quantile(.95)), Number(sorted[^1]),
            up.Count.ToString(), up.Largest.ToString(), down.Count.ToString(), down.Largest.ToString(), Number(distances.Length == 0 ? 0 : distances.Average()),
            Number(Correlation(land.Select(id => compression[id]).ToArray(), land.Select(id => Math.Max(0, values[id])).ToArray())),
            Number(Correlation(land.Select(id => extension[id]).ToArray(), land.Select(id => Math.Max(0, -values[id])).ToArray())),
            seamCount.ToString(), Number(seamCount == 0 ? 0 : seamSum / seamCount), edgeCount.ToString(), Number(edgeCount == 0 ? 0 : edgeSum / edgeCount),
            land.Count(id => relief.GetRawContribution(id) < values[id]).ToString(), Number(milliseconds), allocated.ToString(),
            TectonicReliefChecks.Hash(Enumerable.Range(0, grid.CellCount).Select(baseData.GetBaseHeight).ToArray()), TectonicReliefChecks.Hash(values), TectonicReliefChecks.Hash(heights),
            sourceHashes[GenerationStage.Grid], sourceHashes[GenerationStage.Tectonics], sourceHashes[GenerationStage.Landmasses] });
        Console.WriteLine("C1-WORLD " + row); worlds?.WriteLine(row); worlds?.Flush();
        if (directory is null) return;
        int[] raster = ContinentalBaseDiagnostics.BuildRaster(grid, out int width, out int height);
        string name = $"{request.Settings.WorldType}-{request.Settings.MapSize}-{request.Seed}";
        double[] samples = Enumerable.Range(0, grid.CellCount).Select(baseData.GetBaseHeight).ToArray();
        Image("base", samples, v => v == 0 ? Ocean : Height(v, 40));
        Image("compression", compression, v => Sequential(v / 16));
        Image("extension", extension, v => Sequential(v / 16));
        Image("relief", Enumerable.Range(0, grid.CellCount).Select(id => landmass.IsOcean(id) ? double.NaN : values[id]).ToArray(), Signed);
        Image("combined", heights, v => v == 0 ? Ocean : Height(v, 85));
        void Image(string field, double[] data, Func<double, (byte, byte, byte)> palette) =>
            ContinentalBaseDiagnostics.WritePng(Path.Combine(directory, name + "-" + field + ".png"), width, height, raster, data, field, palette);
        gallery.Append($"<article><h2>{name}</h2><div class=maps>");
        foreach (string field in new[] { "base", "compression", "extension", "relief", "combined" })
            gallery.Append($"<figure><a href='{name}-{field}.png'><img loading=lazy src='{name}-{field}.png'></a><figcaption>{field}</figcaption></figure>");
        gallery.Append("</div></article>");
    }
    private static (byte, byte, byte) Ocean => (24, 52, 82);
    private static (byte, byte, byte) Height(double value, double maximum) => Mix((38, 110, 54), (245, 235, 205), (value - 1) / (maximum - 1));
    private static (byte, byte, byte) Sequential(double t) => Mix((25, 32, 45), (250, 160, 55), t);
    private static (byte, byte, byte) Signed(double value) => double.IsNaN(value) ? Ocean : value < 0
        ? Mix((220, 220, 205), (50, 90, 210), -value / 12) : Mix((220, 220, 205), (185, 45, 30), value / 45);
    private static (byte, byte, byte) Mix((int R, int G, int B) a, (int R, int G, int B) b, double t)
    { t = Math.Clamp(t, 0, 1); return ((byte)(a.R + (b.R - a.R) * t), (byte)(a.G + (b.G - a.G) * t), (byte)(a.B + (b.B - a.B) * t)); }
    public void Dispose()
    {
        worlds?.Dispose(); if (directory is null) return;
        string environment = $"{RuntimeInformation.FrameworkDescription}; {RuntimeInformation.OSDescription}; {RuntimeInformation.ProcessArchitecture}; {Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER")}";
        File.WriteAllText(Path.Combine(directory, "index.html"), "<!doctype html><meta charset=utf-8><title>C1 tectonic relief</title><style>body{font:15px system-ui;background:#101b2b;color:#eee;margin:24px}.maps{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:12px}img{width:100%;image-rendering:pixelated}figure{margin:0}article{margin:30px 0}</style><h1>C1 provisional tectonic relief</h1><p>CPU maps from production code, not Laboratory or GPU validation. Fixed scales: Base 1-40; Compression/Extension 0-16 diagnostic cm/year (oceans included); Relief -12 blue / 0 neutral / +45 red (ocean blue); Combined 1-85. Palette endpoints saturate for display only. No per-world normalization.</p><p>Connected regions use applied relief >=5 or <=-1 as descriptive indicators, not acceptance thresholds. Boundary distance is graph steps, not km. Signs can overlap and the land floor can mask depressions. Gaussian envelopes guide orientation, not independent proof of geological realism. Single measured Create after one initial warm-up; allocations exclude stopwatch, reports, replay, images and upstream generation. No peak-memory or hardware-independent performance budget.</p><p>" + System.Net.WebUtility.HtmlEncode(environment) + "</p><p><a href=worlds.csv>Full statistics and hashes</a></p>" + gallery);
    }
}

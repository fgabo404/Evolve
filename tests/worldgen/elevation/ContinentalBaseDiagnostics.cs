// Reports descriptive B2 statistics and optional fixed-scale CPU diagnostics from actual production results.
// Writes only test evidence, using accepted Grid centers/corners and framework PNG compression; no GPU or fixtures.
using System.Buffers.Binary;
using System.Globalization;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Game;

namespace Evolve.WorldGeneration.Elevation.Checks;

internal sealed class ContinentalBaseDiagnostics : IDisposable
{
    private readonly string? directory;
    private readonly StreamWriter? worlds;
    private readonly StreamWriter? components;
    private readonly StreamWriter? histograms;
    private readonly StringBuilder gallery = new();
    private const string StatisticsHeader = "minimum,maximum,mean,stddev,p05,p25,p50,p75,p95";

    public ContinentalBaseDiagnostics(string? directory)
    {
        this.directory = directory;
        if (directory is null) return;
        Directory.CreateDirectory(directory);
        worlds = new StreamWriter(Path.Combine(directory, "worlds.csv"));
        components = new StreamWriter(Path.Combine(directory, "components.csv"));
        histograms = new StreamWriter(Path.Combine(directory, "histograms.csv"));
        worlds.WriteLine("world_type,size,seed,land_cells," + StatisticsHeader + ",coastal_correlation,edge_count,edge_mean,edge_max,land_edge_count,land_edge_mean,land_edge_max,seam_count,seam_mean,seam_max,land_seam_count,land_seam_mean,land_seam_max,primary_edge_mean,primary_edge_max,secondary_edge_mean,secondary_edge_max,at_minimum,at_maximum,base_ms,allocated_bytes,coast_sha256,primary_sha256,secondary_sha256,base_sha256,grid_sha256,tectonics_sha256,landmass_sha256");
        components.WriteLine("world_type,size,seed,landmass_id,cells,map_share,land_share,coastal_cells," + StatisticsHeader + ",coastal_correlation");
        histograms.WriteLine("world_type,size,seed,lower_height,upper_height,count");
    }

    // Population standard deviation and linear interpolated quantiles are descriptive, not B3 acceptance thresholds.
    private sealed record Summary(double Minimum, double Maximum, double Mean, double StdDev, double[] Quantiles)
    {
        public string Csv => string.Join(',', new[] { Minimum, Maximum, Mean, StdDev }.Concat(Quantiles).Select(Number));
    }
    private static Summary Summarize(double[] values)
    {
        var sorted = (double[])values.Clone(); Array.Sort(sorted);
        double mean = values.Average(), variance = values.Sum(value => (value - mean) * (value - mean)) / values.Length;
        double Quantile(double fraction)
        {
            double index = (sorted.Length - 1) * fraction; int lower = (int)index, upper = Math.Min(lower + 1, sorted.Length - 1);
            return sorted[lower] + (sorted[upper] - sorted[lower]) * (index - lower);
        }
        return new(sorted[0], sorted[^1], mean, Math.Sqrt(variance), new[] { .05, .25, .5, .75, .95 }.Select(Quantile).ToArray());
    }

    private static string Correlation(double[] heights, double[] distances)
    {
        double mh = heights.Average(), md = distances.Average(), covariance = 0, vh = 0, vd = 0;
        for (int i = 0; i < heights.Length; i++)
        { double h = heights[i] - mh, d = distances[i] - md; covariance += h * d; vh += h * h; vd += d * d; }
        return vh == 0 || vd == 0 ? "" : Number(covariance / Math.Sqrt(vh * vd));
    }

    private sealed class EdgeSummary
    {
        private int count;
        private double sum, maximum;
        public void Add(double value) { count++; sum += value; maximum = Math.Max(maximum, value); }
        public string Csv => $"{count},{(count == 0 ? "" : Number(sum / count))},{(count == 0 ? "" : Number(maximum))}";
        public string MeanMaximum => $"{(count == 0 ? "" : Number(sum / count))},{(count == 0 ? "" : Number(maximum))}";
    }

    public void Record(GenerationRequest request, HexGridData grid, LandmassData landmass, ContinentalBase data,
        double milliseconds, long allocated, IReadOnlyDictionary<GenerationStage, string> sourceHashes)
    {
        string key = $"{request.Settings.WorldType},{request.Settings.MapSize},{request.Seed}";
        var primary = new double[grid.CellCount]; var secondary = new double[grid.CellCount];
        var values = new double[grid.CellCount]; var coast = new int[grid.CellCount];
        for (int cell = 0; cell < grid.CellCount; cell++)
        { (primary[cell], secondary[cell]) = data.GetRegionalFields(cell); values[cell] = data.GetBaseHeight(cell); coast[cell] = data.Geometry.GetCoastalDistance(cell); }
        int[] land = Enumerable.Range(0, grid.CellCount).Where(landmass.IsLand).ToArray();
        var landHeights = land.Select(id => values[id]).ToArray(); var summary = Summarize(landHeights);
        var allEdges = new EdgeSummary(); var landEdges = new EdgeSummary(); var seam = new EdgeSummary(); var landSeam = new EdgeSummary();
        var primaryEdges = new EdgeSummary(); var secondaryEdges = new EdgeSummary();
        foreach (int cell in Enumerable.Range(0, grid.CellCount)) foreach (int neighbor in grid.GetNeighbors(cell))
        {
            if (neighbor <= cell) continue;
            double delta = Math.Abs(values[cell] - values[neighbor]); bool bothLand = landmass.IsLand(cell) && landmass.IsLand(neighbor);
            allEdges.Add(delta); if (bothLand) landEdges.Add(delta);
            primaryEdges.Add(Math.Abs(primary[cell] - primary[neighbor])); secondaryEdges.Add(Math.Abs(secondary[cell] - secondary[neighbor]));
            if (Math.Abs(cell % grid.Columns - neighbor % grid.Columns) > 1) { seam.Add(delta); if (bothLand) landSeam.Add(delta); }
        }
        string correlation = Correlation(landHeights, land.Select(id => (double)coast[id]).ToArray());
        string row = $"{key},{land.Length},{summary.Csv},{correlation},{allEdges.Csv},{landEdges.Csv},{seam.Csv},{landSeam.Csv},{primaryEdges.MeanMaximum},{secondaryEdges.MeanMaximum},{landHeights.Count(h => h == 1)},{landHeights.Count(h => h == 40)},{Number(milliseconds)},{allocated},{Hash(coast)},{Hash(primary)},{Hash(secondary)},{Hash(values)},{sourceHashes[GenerationStage.Grid]},{sourceHashes[GenerationStage.Tectonics]},{sourceHashes[GenerationStage.Landmasses]}";
        Console.WriteLine("B2-WORLD " + row); worlds?.WriteLine(row);
        if (directory is null) return;
        foreach (var group in land.GroupBy(landmass.GetLandmassId))
        {
            int[] ids = group.ToArray(); var component = data.Geometry.GetComponent(group.Key); var heights = ids.Select(id => values[id]).ToArray();
            components!.WriteLine($"{key},{group.Key},{ids.Length},{Number(component.MapShare)},{Number(component.LandShare)},{component.CoastalCellCount},{Summarize(heights).Csv},{Correlation(heights, ids.Select(id => (double)coast[id]).ToArray())}");
        }
        for (int bin = 1; bin <= 40; bin++) histograms!.WriteLine($"{key},{bin},{Math.Min(bin + 1, 40)},{landHeights.Count(h => Math.Min(40, (int)Math.Floor(h)) == bin)}");
        string name = $"{request.Settings.WorldType}-{request.Settings.MapSize}-{request.Seed}";
        int[] raster = BuildRaster(grid, out int width, out int height);
        var fields = new[] { ("coast", coast.Select(d => d < 0 ? -1 : d / (double)grid.Rows).ToArray()), ("primary", primary), ("secondary", secondary), ("base", values) };
        gallery.Append(CultureInfo.InvariantCulture, $"<article><h2>{name}</h2><p>Land mean {summary.Mean:F3}; SD {summary.StdDev:F3}; range {summary.Minimum:F3}–{summary.Maximum:F3}; coastal correlation {correlation}</p><div class=maps>");
        foreach (var (field, samples) in fields)
        {
            WritePng(Path.Combine(directory, name + "-" + field + ".png"), width, height, raster, samples, field);
            gallery.Append($"<figure><a href=\"{name}-{field}.png\"><img loading=lazy src=\"{name}-{field}.png\" alt=\"{name} {field}\"></a><figcaption>{field}</figcaption></figure>");
        }
        gallery.Append("</div></article>");
    }

    // Rasterize the approved presentation corners; colors encode production samples, never a second terrain algorithm.
    internal static int[] BuildRaster(HexGridData grid, out int width, out int height)
    {
        const float radius = 2;
        width = 3 * grid.Columns + 1; height = (int)Math.Ceiling(FlatHexGeometry.MapHeight(grid.Rows, radius));
        var ids = new int[width * height]; Array.Fill(ids, -1);
        Span<System.Numerics.Vector2> corners = stackalloc System.Numerics.Vector2[6];
        for (int id = 0; id < grid.CellCount; id++)
        {
            var center = FlatHexGeometry.Center(grid.GetOffset(id), radius);
            for (int edge = 0; edge < 6; edge++) corners[edge] = center + radius * GridVisualGeometry.Corner(edge);
            for (int y = Math.Max(0, (int)Math.Floor(center.Y - radius)); y < Math.Min(height, (int)Math.Ceiling(center.Y + radius)); y++)
                for (int x = Math.Max(0, (int)Math.Floor(center.X - radius)); x < Math.Min(width, (int)Math.Ceiling(center.X + radius)); x++)
                {
                    bool inside = true;
                    for (int edge = 0; edge < 6; edge++)
                    {
                        var a = corners[edge]; var b = corners[(edge + 1) % 6];
                        if ((b.X - a.X) * (y + .5 - a.Y) - (b.Y - a.Y) * (x + .5 - a.X) < -1e-5) { inside = false; break; }
                    }
                    if (inside) ids[y * width + x] = id;
                }
        }
        return ids;
    }

    private static (byte R, byte G, byte B) Color(double value, string field)
    {
        if ((field == "base" && value == 0) || (field == "coast" && value < 0)) return (24, 52, 82);
        double t = field == "base" ? (value - 1) / 39 : field == "coast" ? value / .5 : (value + 1) / 2; t = Math.Clamp(t, 0, 1);
        (double R, double G, double B) low = field is "base" or "coast" ? (45, 120, 60) : (40, 80, 155);
        (double R, double G, double B) high = (235, 220, 170);
        if (field is "primary" or "secondary")
        { if (t < .5) { high = (245, 245, 225); t *= 2; } else { low = (245, 245, 225); high = (180, 75, 30); t = 2 * t - 1; } }
        return ((byte)Math.Round(low.R + (high.R - low.R) * t), (byte)Math.Round(low.G + (high.G - low.G) * t), (byte)Math.Round(low.B + (high.B - low.B) * t));
    }

    // Minimal framework-only RGB PNG writer keeps diagnostic evidence compact without graphics packages.
    internal static void WritePng(string path, int width, int height, int[] raster, double[] samples, string field,
        Func<double, (byte R, byte G, byte B)>? palette = null)
    {
        using var stream = File.Create(path); stream.Write(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 });
        var header = new byte[13]; BinaryPrimitives.WriteInt32BigEndian(header, width); BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(4), height); header[8] = 8; header[9] = 2;
        Chunk(stream, "IHDR", header);
        using var compressed = new MemoryStream();
        using (var zlib = new ZLibStream(compressed, CompressionLevel.Fastest, true))
        {
            var row = new byte[1 + 3 * width];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int id = raster[y * width + x]; var color = id < 0 ? ((byte)15, (byte)25, (byte)38) :
                        palette is null ? Color(samples[id], field) : palette(samples[id]);
                    row[1 + 3 * x] = color.Item1; row[2 + 3 * x] = color.Item2; row[3 + 3 * x] = color.Item3;
                }
                zlib.Write(row);
            }
        }
        Chunk(stream, "IDAT", compressed.ToArray()); Chunk(stream, "IEND", []);
    }

    private static void Chunk(Stream target, string kind, byte[] data)
    {
        Span<byte> word = stackalloc byte[4]; BinaryPrimitives.WriteInt32BigEndian(word, data.Length); target.Write(word);
        byte[] type = Encoding.ASCII.GetBytes(kind); target.Write(type); target.Write(data);
        uint crc = uint.MaxValue;
        foreach (byte value in type) crc = Update(crc, value);
        foreach (byte value in data) crc = Update(crc, value);
        BinaryPrimitives.WriteUInt32BigEndian(word, ~crc); target.Write(word);
        static uint Update(uint crc, byte value)
        { crc ^= value; for (int bit = 0; bit < 8; bit++) crc = (crc >> 1) ^ ((crc & 1) != 0 ? 0xEDB88320u : 0); return crc; }
    }

    private static string Number(double value) => value.ToString("G17", CultureInfo.InvariantCulture);
    private static string Hash<T>(T[] values) where T : unmanaged => Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(values.AsSpan())));
    public void Dispose()
    {
        worlds?.Dispose(); components?.Dispose(); histograms?.Dispose();
        if (directory is null) return;
        string environment = $"{RuntimeInformation.FrameworkDescription}; {RuntimeInformation.OSDescription}; {RuntimeInformation.ProcessArchitecture}; {Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER")}";
        File.WriteAllText(Path.Combine(directory, "index.html"), "<!doctype html><html lang=en><meta charset=utf-8><title>Elevation B2 diagnostics</title><style>body{font:15px system-ui;background:#101b2b;color:#e7edf5;margin:24px}a{color:#a8d4ff}.maps{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:12px}figure{margin:0}img{width:100%;image-rendering:pixelated}article{margin:32px 0;border-top:1px solid #567;padding-top:12px}figcaption{font-weight:bold}</style><h1>WG-03-B2 regional Continental Base</h1><p>CPU diagnostics from production code; provisional base, no final Elevation publication or GPU capture.</p><p>Fixed scales: coast 0–0.5 map rows (ocean blue); primary/secondary −1–1; base ocean 0, land 1–40. No per-world rescaling. Shapes use actual Grid centers/corners.</p><p>Warm geometry/base call before matrix; one measured Create per world (includes geometry); GC thread allocations exclude reports, oracle/replay and images. No peak-memory or universal performance claim. Quantiles use linear interpolation at (n−1)p; population SD; Pearson correlation is blank if undefined. Edges are undirected and counted once; all edges include coast/ocean transitions, land edges contain land only; seam edges cross the canonical column cut.</p><p>" + System.Net.WebUtility.HtmlEncode(environment) + "</p><p><a href=worlds.csv>World statistics/hashes</a> · <a href=components.csv>Component statistics</a> · <a href=histograms.csv>Height histograms</a></p><p>Reproduce from repository root: dotnet run --project tests/worldgen/elevation/Evolve.WorldGeneration.Elevation.Checks.csproj --configuration Release -- --regional-diagnostics output/elevation-b2</p>" + gallery + "</html>");
    }
}

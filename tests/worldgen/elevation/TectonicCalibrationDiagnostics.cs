// Exports fixed-scale C2 comparisons and preregisters candidates before reserved-seed evaluation.
// Source and orientation counterfactuals use the independent test oracle, never production provenance arrays.
using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Elevation;
using Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;
using Evolve.Game;

namespace Evolve.WorldGeneration.Elevation.Checks;

internal sealed class TectonicCalibrationDiagnostics : IDisposable
{
    private readonly string? directory;
    private readonly StreamWriter? worlds, sources, morphology;
    private static string Number(double value) => value.ToString("G17", CultureInfo.InvariantCulture);
    internal static string Configuration() => JsonSerializer.Serialize(
        new[] { WorldType.Pangea, WorldType.Continents, WorldType.Archipelagos }.SelectMany(type => Enum.GetValues<TectonicReliefVariant>().Select(variant =>
        { var p = TectonicReliefProfile.ForVariant(type, variant); return new { Type = type.ToString(), Variant = variant.ToString(), p.CoreWidth, p.FoothillWidth, p.RegionalWidth, Parameters = p.Parameters }; })),
        new JsonSerializerOptions { IncludeFields = true, WriteIndented = true });
    internal static void Register(string directory)
    {
        if (!File.Exists(Path.Combine(directory, "training-worlds.csv"))) throw new InvalidOperationException("Run training before registration.");
        string path = Path.Combine(directory, "protocol.json");
        if (File.Exists(path)) throw new InvalidOperationException("Registration already exists; do not overwrite holdout provenance.");
        File.WriteAllText(path, JsonSerializer.Serialize(new { RegisteredUtc = DateTimeOffset.UtcNow, Configuration = Configuration(),
            TrainingSha256 = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(directory, "training-worlds.csv")))) }, new JsonSerializerOptions { WriteIndented = true }));
        Console.WriteLine("Registered immutable C2 candidate configuration before reserved evaluation.");
    }
    internal TectonicCalibrationDiagnostics(string? directory, string split)
    {
        this.directory = directory;
        if (directory is null) return;
        Directory.CreateDirectory(directory);
        worlds = new(Path.Combine(directory, split + "-worlds.csv"));
        worlds.WriteLine("type,size,seed,variant,land_cells,raw_min,raw_max,height_min,height_max,mean,p95,p99,above60,above80,above99,floor_cells,mean_neighbor_change,max_neighbor_change,positive_cells,negative_cells,zero_cells,ms,allocated_bytes,raw_sha256,applied_sha256,height_sha256");
        morphology = new(Path.Combine(directory, split + "-morphology.csv"));
        morphology.WriteLine("type,size,seed,variant,high_threshold,high_cells,high_components,largest_high_component,compression_high_mean,compression_land_mean,boundary_high_mean,boundary_land_mean,longitudinal_edges,longitudinal_mean,transverse_edges,transverse_mean,seam_edges,seam_mean,seam_max,uplift_sum,rift_sum,shoulder_sum,shear_sum,raw_positive_sum,raw_negative_sum");
        sources = new(Path.Combine(directory, split + "-sources.csv"));
        sources.WriteLine("type,size,seed,channel,active_land,mismatches,missing_nearest,mean_distance_gap,max_raw_effect,rms_raw_effect,normal_transitions,max_orientation_effect,mean_orientation_effect");
    }
    internal void VerifyProtocol(string split)
    {
        if (split == "training") return;
        string path = directory is null ? Path.Combine(AppContext.BaseDirectory, "c2-calibration-protocol.json") : Path.Combine(directory, "protocol.json");
        using var document = JsonDocument.Parse(File.ReadAllText(path));
        using var registered = JsonDocument.Parse(document.RootElement.GetProperty("Configuration").GetString()!);
        using var current = JsonDocument.Parse(Configuration());
        // Compare exact scalar JSON values without tying the protocol to operating-system line endings.
        if (!JsonElement.DeepEquals(registered.RootElement, current.RootElement)) throw new InvalidOperationException("Reserved candidate differs from preregistration.");
        if (directory is not null)
        {
            string training = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(directory, "training-worlds.csv"))));
            if (training != document.RootElement.GetProperty("TrainingSha256").GetString()) throw new InvalidOperationException("Training evidence changed after registration.");
            string start = Path.Combine(directory, "reserved-started.txt");
            if (!File.Exists(start)) File.WriteAllText(start, DateTimeOffset.UtcNow.ToString("O"));
        }
    }
    internal void SourceAnalysis(GenerationRequest request, HexGridData grid, TectonicData tectonics, LandmassData landmass,
        ContinentalBase baseData, TectonicRelief baseline, TectonicReliefOracle oracle)
    {
        if (sources is null) return;
        for (int channel = 0; channel < 3; channel++)
        {
            int active = 0, mismatch = 0, missing = 0, transitions = 0; double gap = 0, square = 0, maximum = 0, normalMaximum = 0, normalSum = 0;
            for (int cell = 0; cell < grid.CellCount; cell++)
            {
                if (landmass.IsOcean(cell) || oracle.Reconstructed(cell, channel) == 0) continue;
                active++; var a = oracle.GetGuide(cell, channel); var b = oracle.GetGuide(cell, channel, true);
                if (a.Edge != b.Edge)
                {
                    mismatch++; if (a.Edge < 0) missing++; else gap += b.Distance - a.Distance;
                    double effect = oracle.Evaluate(cell, baseline.Profile, baseData.GetBaseHeight(cell), true, weightedChannel: channel).Terms.Raw - baseline.GetRawContribution(cell);
                    maximum = Math.Max(maximum, Math.Abs(effect)); square += effect * effect;
                }
                if (a.Edge < 0) continue;
                var normal = oracle.Normal(a.Edge);
                foreach (int next in oracle.Neighbors(cell))
                {
                    if (next <= cell || landmass.IsOcean(next)) continue;
                    var other = oracle.GetGuide(next, channel); if (other.Edge < 0 || other.Edge == a.Edge) continue;
                    var n = oracle.Normal(other.Edge); if (Math.Abs(normal.X * n.X + normal.Y * n.Y) > .999999) continue;
                    transitions++;
                    double effect = Math.Abs(oracle.Evaluate(cell, baseline.Profile, baseData.GetBaseHeight(cell), false, other.Edge, channel).Terms.Raw - baseline.GetRawContribution(cell));
                    normalSum += effect; normalMaximum = Math.Max(normalMaximum, effect);
                }
            }
            sources.WriteLine($"{request.Settings.WorldType},{request.Settings.MapSize},{request.Seed},{channel},{active},{mismatch},{missing},{Number(mismatch == 0 ? 0 : gap / mismatch)},{Number(maximum)},{Number(active == 0 ? 0 : Math.Sqrt(square / active))},{transitions},{Number(normalMaximum)},{Number(transitions == 0 ? 0 : normalSum / transitions)}");
        }
        sources.Flush();
    }
    internal void Record(GenerationRequest request, string split, HexGridData grid, TectonicData tectonics, LandmassData landmass,
        double[] bases, double[] baseline, TectonicRelief data, TectonicReliefOracle oracle, double ms, long allocated)
    {
        if (worlds is null || directory is null) return;
        var raw = Enumerable.Range(0, grid.CellCount).Select(data.GetRawContribution).ToArray();
        var applied = Enumerable.Range(0, grid.CellCount).Select(data.GetContribution).ToArray();
        var heights = Enumerable.Range(0, grid.CellCount).Select(data.GetProvisionalHeight).ToArray();
        var land = Enumerable.Range(0, grid.CellCount).Where(landmass.IsLand).ToArray();
        var ordered = land.Select(i => heights[i]).Order().ToArray();
        double change = 0, maximum = 0; int edges = 0;
        foreach (int cell in land) foreach (int next in oracle.Neighbors(cell)) if (next > cell && landmass.IsLand(next))
        { double d = Math.Abs(heights[cell] - heights[next]); change += d; maximum = Math.Max(maximum, d); edges++; }
        worlds.WriteLine(string.Join(',', new object[] { request.Settings.WorldType, request.Settings.MapSize, request.Seed, data.Profile.Variant, land.Length,
            Number(land.Min(i => raw[i])), Number(land.Max(i => raw[i])), Number(ordered[0]), Number(ordered[^1]), Number(ordered.Average()),
            Number(ordered[(int)((ordered.Length - 1) * .95)]), Number(ordered[(int)((ordered.Length - 1) * .99)]), ordered.Count(x => x > 60), ordered.Count(x => x > 80), ordered.Count(x => x > 99),
            land.Count(i => applied[i] != raw[i]), Number(change / edges), Number(maximum), land.Count(i => applied[i] > 0), land.Count(i => applied[i] < 0), land.Count(i => applied[i] == 0),
            Number(ms), allocated, TectonicReliefChecks.Hash(raw), TectonicReliefChecks.Hash(applied), TectonicReliefChecks.Hash(heights) }));
        worlds.Flush();
        // A fixed provisional >=40 region is a descriptive diagnostic, not a Landforms classification.
        var seen = new bool[grid.CellCount]; int highCount = 0, components = 0, largest = 0;
        foreach (int cell in land) if (heights[cell] >= 40 && !seen[cell])
        {
            components++; int count = 0; var pending = new Queue<int>(); pending.Enqueue(cell); seen[cell] = true;
            while (pending.TryDequeue(out int current)) { count++; foreach (int next in oracle.Neighbors(current)) if (!seen[next] && heights[next] >= 40) { seen[next] = true; pending.Enqueue(next); } }
            highCount += count; largest = Math.Max(largest, count);
        }
        int longitudinal = 0, transverse = 0, seams = 0; double along = 0, across = 0, seamSum = 0, seamMax = 0;
        double uplift = 0, rift = 0, shoulder = 0, shear = 0;
        foreach (int cell in land)
        {
            var terms = data.GetTerms(cell); uplift += terms.Uplift; rift += terms.Rift; shoulder += terms.Shoulder; shear += terms.Shear;
            var guide = oracle.GetGuide(cell, 0);
            foreach (int next in oracle.Neighbors(cell)) if (next > cell && landmass.IsLand(next))
            {
                double delta = Math.Abs(heights[cell] - heights[next]);
                if (Math.Abs(cell % grid.Columns - next % grid.Columns) > 1) { seams++; seamSum += delta; seamMax = Math.Max(seamMax, delta); }
                if (guide.Edge < 0) continue;
                var normal = oracle.Normal(guide.Edge);
                double dx = 1.5 * (next % grid.Columns - cell % grid.Columns), period = 1.5 * grid.Columns;
                if (dx > period / 2) dx -= period; if (dx < -period / 2) dx += period;
                double dy = Math.Sqrt(3) * (next / grid.Columns - cell / grid.Columns + .5 * ((next % grid.Columns & 1) - (cell % grid.Columns & 1)));
                double projection = Math.Abs((dx * normal.X + dy * normal.Y) / Math.Sqrt(dx * dx + dy * dy));
                if (projection < .7071) { longitudinal++; along += delta; } else { transverse++; across += delta; }
            }
        }
        var high = land.Where(i => heights[i] >= 40).ToArray();
        double Mean(int[] cells, Func<int,double> value) => cells.Length == 0 ? 0 : cells.Average(value);
        morphology!.WriteLine(string.Join(',', new object[] { request.Settings.WorldType, request.Settings.MapSize, request.Seed, data.Profile.Variant, 40, highCount, components, largest,
            Number(Mean(high, i => tectonics.GetInfluence(i).Compression)), Number(Mean(land, i => tectonics.GetInfluence(i).Compression)),
            Number(Mean(high, i => tectonics.GetInfluence(i).DistanceToBoundary)), Number(Mean(land, i => tectonics.GetInfluence(i).DistanceToBoundary)),
            longitudinal, Number(longitudinal == 0 ? 0 : along / longitudinal), transverse, Number(transverse == 0 ? 0 : across / transverse), seams, Number(seams == 0 ? 0 : seamSum / seams), Number(seamMax),
            Number(uplift), Number(rift), Number(shoulder), Number(shear), Number(land.Sum(i => Math.Max(0, raw[i]))), Number(land.Sum(i => Math.Min(0, raw[i]))) })); morphology.Flush();
        string prefix = $"{request.Settings.WorldType}-{request.Settings.MapSize}-{request.Seed}-{data.Profile.Variant}";
        int[] raster = ContinentalBaseDiagnostics.BuildRaster(grid, out int width, out int height);
        foreach (var mode in new[] { TectonicReliefView.Relief, TectonicReliefView.Provisional, TectonicReliefView.Difference })
        {
            var values = Enumerable.Range(0, grid.CellCount).Select(i => landmass.IsOcean(i) ? double.NaN : mode == TectonicReliefView.Relief ? applied[i] : mode == TectonicReliefView.Difference ? applied[i] - baseline[i] : heights[i]).ToArray();
            ContinentalBaseDiagnostics.WritePng(Path.Combine(directory, prefix + "-" + mode + ".png"), width, height, raster, values, "relief", value =>
            {
                var color = double.IsNaN(value) ? ElevationVisualGeometry.Ocean : mode == TectonicReliefView.Provisional ? TectonicReliefDisplay.HeightColor(value) : TectonicReliefDisplay.Signed(value, mode == TectonicReliefView.Difference ? 30 : 60);
                return ((byte)(color.X * 255), (byte)(color.Y * 255), (byte)(color.Z * 255));
            });
        }
        Console.WriteLine($"C2 {split} {prefix}: height {ordered[0]:G5}..{ordered[^1]:G5}; {ms:F3} ms; {allocated} bytes.");
    }
    public void Dispose()
    {
        worlds?.Dispose(); sources?.Dispose(); morphology?.Dispose();
        if (directory is null) return;
        var html = "<!doctype html><meta charset='utf-8'><title>C2 relief calibration</title><style>body{background:#18232c;color:white;font:14px monospace}img{width:32%}section{margin:2em 0}</style><h1>C2 fixed scales: relief +/-60; provisional 0-99; difference +/-30</h1><p>CPU diagnostics, not native Laboratory captures. Candidates require owner selection in C3.</p>";
        foreach (string file in Directory.GetFiles(directory, "*-Relief.png").Order())
        { string name = Path.GetFileName(file)[..^11]; html += $"<section><h2>{name}</h2>"; foreach (string view in new[] { "Relief", "Provisional", "Difference" }) html += $"<a href='{name}-{view}.png'><img alt='{view}' src='{name}-{view}.png'></a>"; html += "</section>"; }
        html += "<h1>Native OpenGL Laboratory evidence (programmatic routes)</h1>";
        foreach (string file in Directory.GetFiles(directory, "native-*.png").Order()) { string name = Path.GetFileName(file); html += $"<a href='{name}'><img alt='{name}' src='{name}'></a>"; }
        File.WriteAllText(Path.Combine(directory, "index.html"), html);
    }
}

// Measures selected BALANCED results and independent nearest-versus-weighted provenance counterfactuals.
// Keeps reconstruction and descriptive regional metrics exclusively in headless diagnostics, outside the productive engine.
using System.Globalization;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;
using Evolve.Game;

namespace Evolve.WorldGeneration.Elevation.Checks;

internal sealed class TectonicConsolidationDiagnostics : IDisposable
{
    private readonly string? directory;
    private readonly StreamWriter? worlds, channels, components;
    private static string N(double x) => x.ToString("G17", CultureInfo.InvariantCulture);
    internal TectonicConsolidationDiagnostics(string? directory)
    {
        this.directory = directory; if (directory is null) return;
        Directory.CreateDirectory(directory);
        worlds = new(Path.Combine(directory, "worlds.csv"));
        worlds.WriteLine("type,size,seed,cells,land,height_min,height_max,height_mean,floor,over99,ms,allocated,raw_sha256,applied_sha256,height_sha256,affected_above1,affected_regions,largest_affected_region,high_cells,high_components,largest_high,weighted_high_cells,weighted_high_components,weighted_largest_high,actual_edge_mean,weighted_edge_mean,actual_seam_max,weighted_seam_max,junction_cells,junction_max_delta,combined_max_delta");
        channels = new(Path.Combine(directory, "sources.csv"));
        channels.WriteLine("type,size,seed,channel,active_land,edge_mismatch,distance_mismatch,seam_mismatch,junction_mismatch,min_delta,p05,p50,p95,p99,max_delta,abs_p50,abs_p95,abs_p99,max_abs,rms,above1,above5,above10");
        components = new(Path.Combine(directory, "landmass-components.csv"));
        components.WriteLine("type,size,seed,landmass_id,cells,affected_above1,mean_abs_delta,max_abs_delta");
    }
    private static (int Cells, int Components, int Largest) Regions(bool[] mask, TectonicReliefOracle graph)
    {
        var seen = new bool[mask.Length]; var queue = new Queue<int>(); int total = 0, count = 0, largest = 0;
        for (int first = 0; first < mask.Length; first++) if (mask[first] && !seen[first])
        {
            count++; int size = 0; seen[first] = true; queue.Enqueue(first);
            while (queue.TryDequeue(out int cell)) { size++; foreach (int next in graph.Neighbors(cell)) if (mask[next] && !seen[next]) { seen[next] = true; queue.Enqueue(next); } }
            total += size; largest = Math.Max(largest, size);
        }
        return (total, count, largest);
    }
    internal void Record(GenerationRequest request, HexGridData grid, TectonicData tectonics, LandmassData landmass,
        ContinentalBase baseData, TectonicRelief actual, TectonicReliefOracle oracle, double ms, long allocated)
    {
        if (directory is null || worlds is null) return;
        int count = grid.CellCount; string cohort = $"{request.Settings.WorldType},{request.Settings.MapSize},{request.Seed}";
        var height = Enumerable.Range(0, count).Select(actual.GetProvisionalHeight).ToArray();
        var raw = Enumerable.Range(0, count).Select(actual.GetRawContribution).ToArray();
        var applied = Enumerable.Range(0, count).Select(actual.GetContribution).ToArray();
        var land = Enumerable.Range(0, count).Where(landmass.IsLand).ToArray();
        var weighted = new double[count]; var differences = new double[count]; var junction = new bool[count];
        // Junction classification is diagnostic only: neighboring compression guides with distinct axial normals.
        foreach (int cell in land)
        {
            var guide = oracle.GetGuide(cell, 0); if (guide.Edge < 0) continue;
            var normal = oracle.Normal(guide.Edge);
            foreach (int next in oracle.Neighbors(cell))
            {
                var other = oracle.GetGuide(next, 0); if (other.Edge < 0 || other.Edge == guide.Edge) continue;
                var n = oracle.Normal(other.Edge);
                if (Math.Abs(normal.X * n.X + normal.Y * n.Y) < .999999) { junction[cell] = true; break; }
            }
        }
        foreach (int cell in land)
        {
            var candidate = oracle.Evaluate(cell, actual.Profile, baseData.GetBaseHeight(cell), true);
            weighted[cell] = candidate.Height; differences[cell] = candidate.Applied - applied[cell];
            if (!double.IsFinite(candidate.Height) || candidate.Height < 1) throw new InvalidOperationException("Invalid diagnostic counterfactual.");
        }
        for (int channel = 0; channel < 3; channel++)
        {
            var delta = new List<double>(); int mismatches = 0, distanceMismatch = 0, seamMismatch = 0, junctionMismatch = 0;
            foreach (int cell in land)
            {
                if (oracle.Reconstructed(cell, channel) == 0) continue;
                var near = oracle.GetGuide(cell, channel); var dominant = oracle.GetGuide(cell, channel, true);
                bool different = near.Edge != dominant.Edge || near.Distance != dominant.Distance;
                if (near.Edge != dominant.Edge) mismatches++;
                if (near.Distance != dominant.Distance) distanceMismatch++;
                if (different && (cell % grid.Columns == 0 || cell % grid.Columns == grid.Columns - 1)) seamMismatch++;
                if (different && junction[cell]) junctionMismatch++;
                // Evaluate every active target, including equal edge identities with different source distances.
                double effect = oracle.Evaluate(cell, actual.Profile, baseData.GetBaseHeight(cell), true, weightedChannel: channel).Terms.Raw - raw[cell];
                delta.Add(effect);
            }
            var sorted = delta.Order().ToArray(); var absolute = delta.Select(Math.Abs).Order().ToArray();
            double Q(double[] values, double q) { if (values.Length == 0) return 0; double i = (values.Length - 1) * q; int lo = (int)i; return values[lo] + (values[Math.Min(lo + 1, values.Length - 1)] - values[lo]) * (i - lo); }
            channels!.WriteLine(string.Join(',', new object[] { cohort, channel, delta.Count, mismatches, distanceMismatch, seamMismatch, junctionMismatch,
                N(Q(sorted, 0)), N(Q(sorted, .05)), N(Q(sorted, .5)), N(Q(sorted, .95)), N(Q(sorted, .99)), N(Q(sorted, 1)),
                N(Q(absolute, .5)), N(Q(absolute, .95)), N(Q(absolute, .99)), N(Q(absolute, 1)), N(delta.Count == 0 ? 0 : Math.Sqrt(delta.Sum(x => x * x) / delta.Count)),
                absolute.Count(x => x > 1), absolute.Count(x => x > 5), absolute.Count(x => x > 10) }));
        }
        var affected = Regions(Enumerable.Range(0, count).Select(i => Math.Abs(differences[i]) > 1).ToArray(), oracle);
        var high = Regions(height.Select(x => x >= 40).ToArray(), oracle); var weightedHigh = Regions(weighted.Select(x => x >= 40).ToArray(), oracle);
        double edge = 0, weightedEdge = 0, seamMax = 0, weightedSeam = 0; int edges = 0;
        foreach (int cell in land) foreach (int next in oracle.Neighbors(cell)) if (next > cell && landmass.IsLand(next))
        {
            double a = Math.Abs(height[cell] - height[next]), b = Math.Abs(weighted[cell] - weighted[next]); edge += a; weightedEdge += b; edges++;
            if (Math.Abs(next % grid.Columns - cell % grid.Columns) > 1) { seamMax = Math.Max(seamMax, a); weightedSeam = Math.Max(weightedSeam, b); }
        }
        foreach (var region in land.GroupBy(landmass.GetLandmassId))
            components!.WriteLine($"{cohort},{region.Key},{region.Count()},{region.Count(i => Math.Abs(differences[i]) > 1)},{N(region.Average(i => Math.Abs(differences[i])))},{N(region.Max(i => Math.Abs(differences[i])))}");
        worlds.WriteLine(string.Join(',', new object[] { cohort, count, land.Length, N(land.Min(i => height[i])), N(land.Max(i => height[i])), N(land.Average(i => height[i])), land.Count(i => applied[i] != raw[i]), land.Count(i => height[i] > 99), N(ms), allocated,
            TectonicReliefChecks.Hash(raw), TectonicReliefChecks.Hash(applied), TectonicReliefChecks.Hash(height), affected.Cells, affected.Components, affected.Largest,
            high.Cells, high.Components, high.Largest, weightedHigh.Cells, weightedHigh.Components, weightedHigh.Largest,
            N(edge / edges), N(weightedEdge / edges), N(seamMax), N(weightedSeam), land.Count(i => junction[i]), N(land.Where(i => junction[i]).Select(i => Math.Abs(differences[i])).DefaultIfEmpty().Max()), N(land.Max(i => Math.Abs(differences[i]))) }));
        worlds.Flush(); channels!.Flush(); components!.Flush();
        // Nine representative cohorts retain complete fixed-scale maps, rather than hundreds of redundant images.
        if (request.Seed == 0)
        {
            int[] raster = ContinentalBaseDiagnostics.BuildRaster(grid, out int width, out int h);
            string name = $"{request.Settings.WorldType}-{request.Settings.MapSize}";
            foreach (string field in new[] { "selected", "weighted", "difference" })
            {
                var values = field == "selected" ? height : field == "weighted" ? weighted : differences;
                var indexes = Enumerable.Range(0, count).Select(i => landmass.IsOcean(i) ? double.NaN : values[i]).ToArray();
                ContinentalBaseDiagnostics.WritePng(Path.Combine(directory, name + "-" + field + ".png"), width, h, raster, indexes, field, value =>
                {
                    var color = double.IsNaN(value) ? ElevationVisualGeometry.Ocean : field == "difference" ? TectonicReliefDisplay.Signed(value, 30) : TectonicReliefDisplay.HeightColor(value);
                    return ((byte)(color.X * 255), (byte)(color.Y * 255), (byte)(color.Z * 255));
                });
            }
        }
        Console.WriteLine($"C3 {cohort}: exact C2 BALANCED; {ms:F3} ms; {allocated} bytes; diagnostic affected>1={affected.Cells}.");
    }
    public void Dispose()
    {
        worlds?.Dispose(); channels?.Dispose(); components?.Dispose(); if (directory is null) return;
        string html = "<!doctype html><meta charset='utf-8'><title>C3 BALANCED consolidation</title><style>body{background:#18232c;color:white;font:14px monospace}img{width:32%}section{margin:2em 0}</style><h1>BALANCED: selected / weighted counterfactual / difference</h1><p>Fixed height 0-99; difference +/-30. Counterfactuals are diagnostics, not proposed replacements.</p>";
        foreach (string file in Directory.GetFiles(directory, "*-selected.png").Order())
        { string prefix = Path.GetFileName(file)[..^13]; html += $"<section><h2>{prefix}</h2>"; foreach (string field in new[] { "selected", "weighted", "difference" }) html += $"<a href='{prefix}-{field}.png'><img alt='{field}' src='{prefix}-{field}.png'></a>"; html += "</section>"; }
        html += "<h1>Native Laboratory views</h1>";
        foreach (string file in Directory.GetFiles(directory, "native-*.png").Order()) { string name = Path.GetFileName(file); html += $"<a href='{name}'><img alt='{name}' src='{name}'></a>"; }
        File.WriteAllText(Path.Combine(directory, "index.html"), html);
    }
}

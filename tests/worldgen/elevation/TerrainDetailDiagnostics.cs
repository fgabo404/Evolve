// Measures actual E1/E2 production operations and exports fixed-scale CPU maps plus descriptive morphology metrics.
// Arrays, rasters and component traversals belong only to this disposable diagnostic, never to the production reader.
using System.Diagnostics;
using System.Globalization;
using Evolve.Engine.WorldGeneration.Layers.Elevation;
using Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;
using Evolve.Game;

namespace Evolve.WorldGeneration.Elevation.Checks;

internal sealed class TerrainDetailDiagnostics : IDisposable
{
    private readonly string? directory;
    private readonly bool calibration;
    private readonly StreamWriter? metrics, distributions, contexts, performance, scales;
    private readonly List<string> images = [];
    private static double sink;
    internal TerrainDetailDiagnostics(string? directory, bool calibration = false)
    {
        this.directory = directory; this.calibration=calibration;
        if (directory is null) return;
        Directory.CreateDirectory(directory);
        metrics = new(Path.Combine(directory, "worlds.csv"));
        distributions = new(Path.Combine(directory, "distributions.csv"));
        contexts = new(Path.Combine(directory, "contexts.csv"));
        performance = new(Path.Combine(directory, "performance.csv"));
        scales = new(Path.Combine(directory, "scales.csv"));
        metrics.WriteLine((calibration?"type,size,seed,variant,":"type,size,seed,")+"cells,land,floors,over99,abs_ge1,ge1_regions,ge1_largest,abs_ge2,ge2_regions,ge2_largest,abs_ge5,ge5_regions,ge5_largest,previous_high,previous_high_regions,previous_high_largest,high,high_regions,high_largest,previous_high_retained,smooth_before,smooth_before_regions,smooth_before_largest,smooth_after,smooth_after_regions,smooth_after_largest,contrast_before,contrast_after,max_contrast_before,max_contrast_after,seam_detail_mean,seam_detail_max,pole_detail_mean,coastal_detail_mean,positive,negative");
        distributions.WriteLine((calibration?"type,size,seed,variant,":"type,size,seed,")+"field,min,p05,p50,p95,max,mean,abs_mean");
        contexts.WriteLine((calibration?"type,size,seed,variant,":"type,size,seed,")+"context,cells,rough_before_mean,rough_after_mean,detail_abs_mean,contrast_before_mean,contrast_after_mean,contrast_before_max,contrast_after_max");
        performance.WriteLine((calibration?"type,size,seed,variant,":"type,size,seed,")+"operation,batch,operations,ms,allocated_bytes,checksum");
        scales.WriteLine((calibration?"type,size,seed,variant,":"type,size,seed,")+"pair,correlation,first_field_neighbor_contrast,second_field_neighbor_contrast");
    }

    private static string Csv(params double[] values) => string.Join(',', values.Select(x => x.ToString("G17", CultureInfo.InvariantCulture)));

    internal void Record(TerrainDetailChecks.World w, TerrainDetail reader, TerrainDetailSample[] samples, TerrainDetailSample[]? baselineComparison = null, string? label = null)
    {
        if (directory is null) return;
        string key = FormattableString.Invariant($"{w.Request.Settings.WorldType},{w.Request.Settings.MapSize},{w.Request.Seed}")+(calibration?","+(label??reader.Profile.Variant.ToString()):"");
        var grid = w.Grid; int[] land = Enumerable.Range(0, grid.CellCount).Where(w.Landmass.IsLand).ToArray();
        long before = GC.GetAllocatedBytesForCurrentThread(), start = Stopwatch.GetTimestamp();
        var u = new double[grid.CellCount]; var v = new double[grid.CellCount]; var postRough = new double[grid.CellCount];
        for (int cell = 0; cell < grid.CellCount; cell++)
        {
            var center = FlatHexGeometry.Center(grid.GetOffset(cell)); double period = FlatHexGeometry.PeriodWidth(grid.Columns);
            u[cell] = center.X / period; v[cell] = center.Y / period;
            if (w.Landmass.IsOcean(cell)) continue;
            double sum = 0; int count = 0;
            for (int direction = 0; direction < 6; direction++)
                if (grid.TryGetNeighbor(cell, (HexDirection)direction, out int n) && w.Landmass.IsLand(n))
                { double delta = samples[n].Provisional - samples[cell].Provisional; sum += delta * delta; count++; }
            postRough[cell] = count == 0 ? 0 : Math.Sqrt(sum / count);
        }
        double prepMs = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
        long prepBytes = GC.GetAllocatedBytesForCurrentThread() - before;
        performance!.WriteLine(key + ",diagnostic-coordinate-and-postrough-preparation,0," + grid.CellCount + "," + Csv(prepMs, prepBytes, 0));

        var fields = new (string Name, Func<TerrainDetailSample, double> Read)[]
        {
            ("previous",s=>s.Previous),("roughness",s=>s.Roughness),("tectonic",s=>s.TectonicContribution),
            ("height-factor",s=>s.Response.Height),("rough-factor",s=>s.Response.Roughness),("tectonic-factor",s=>s.Response.Tectonics),
            ("coast-factor",s=>s.Response.Coast),("regional-factor",s=>s.Response.Regional),("intermediate-factor",s=>s.Response.Intermediate),("local-factor",s=>s.Response.Local),
            ("regional-field",s=>s.Fields.Regional),("intermediate-field",s=>s.Fields.Intermediate),("local-field",s=>s.Fields.Local),
            ("regional-amplitude",s=>s.RegionalAmplitude),("intermediate-amplitude",s=>s.IntermediateAmplitude),("local-amplitude",s=>s.LocalAmplitude),
            ("regional",s=>s.Regional),("intermediate",s=>s.Intermediate),("local",s=>s.Local),
            ("raw",s=>s.Raw),("applied",s=>s.Applied),("provisional",s=>s.Provisional),
            ("regional-nominal",s=>reader.Profile.RegionalAmplitude),("intermediate-nominal",s=>reader.Profile.IntermediateAmplitude),("local-nominal",s=>reader.Profile.LocalAmplitude)
        };
        foreach (var field in fields)
        {
            var sorted = land.Select(i => field.Read(samples[i])).Order().ToArray();
            distributions!.WriteLine(key + "," + field.Name + "," + Csv(sorted[0], sorted[(int)(.05 * (sorted.Length - 1))],
                sorted[(sorted.Length - 1) / 2], sorted[(int)(.95 * (sorted.Length - 1))], sorted[^1], sorted.Average(), sorted.Average(Math.Abs)));
        }
        (int Cells, int Regions, int Largest) Regions(Func<int, bool> predicate)
        {
            var marked = new bool[grid.CellCount]; foreach (int i in land) marked[i] = predicate(i);
            int total = 0, regions = 0, largest = 0; var queue = new Queue<int>();
            foreach (int root in land)
            {
                if (!marked[root]) continue;
                regions++; int count = 0; marked[root] = false; queue.Enqueue(root);
                while (queue.TryDequeue(out int cell))
                {
                    count++;
                    for (int d = 0; d < 6; d++)
                        if (grid.TryGetNeighbor(cell, (HexDirection)d, out int n) && marked[n]) { marked[n] = false; queue.Enqueue(n); }
                }
                total += count; largest = Math.Max(largest, count);
            }
            return (total, regions, largest);
        }
        var one = Regions(i => Math.Abs(samples[i].Applied) >= 1); var two = Regions(i => Math.Abs(samples[i].Applied) >= 2);
        var five = Regions(i => Math.Abs(samples[i].Applied) >= 5); var previousHigh = Regions(i => samples[i].Previous >= 40);
        var high = Regions(i => samples[i].Provisional >= 40); var smoothBefore = Regions(i => samples[i].Roughness <= .25);
        var smoothAfter = Regions(i => postRough[i] <= .25);
        int edges = 0; double contrastBefore = 0, contrastAfter = 0, maxBefore = 0, maxAfter = 0;
        var seam = new List<double>();
        foreach (int cell in land) for (int d = 0; d < 6; d++)
            if (grid.TryGetNeighbor(cell, (HexDirection)d, out int n) && n > cell && w.Landmass.IsLand(n))
            {
                double a = Math.Abs(samples[n].Previous - samples[cell].Previous), b = Math.Abs(samples[n].Provisional - samples[cell].Provisional);
                edges++; contrastBefore += a; contrastAfter += b; maxBefore = Math.Max(maxBefore, a); maxAfter = Math.Max(maxAfter, b);
                if (Math.Abs(cell % grid.Columns - n % grid.Columns) > 1) seam.Add(Math.Abs(samples[n].Applied - samples[cell].Applied));
            }
        double Mean(IEnumerable<double> values) => values.DefaultIfEmpty().Average();
        metrics!.WriteLine(key + "," + Csv(grid.CellCount, land.Length, land.Count(i => samples[i].FloorActive), land.Count(i => samples[i].Provisional > 99),
            one.Cells, one.Regions, one.Largest, two.Cells, two.Regions, two.Largest, five.Cells, five.Regions, five.Largest,
            previousHigh.Cells, previousHigh.Regions, previousHigh.Largest, high.Cells, high.Regions, high.Largest,
            land.Count(i => samples[i].Previous >= 40 && samples[i].Provisional >= 40),
            smoothBefore.Cells, smoothBefore.Regions, smoothBefore.Largest, smoothAfter.Cells, smoothAfter.Regions, smoothAfter.Largest,
            contrastBefore / Math.Max(1, edges), contrastAfter / Math.Max(1, edges), maxBefore, maxAfter, Mean(seam), seam.DefaultIfEmpty().Max(),
            Mean(land.Where(i => i / grid.Columns < 3 || i / grid.Columns >= grid.Rows - 3).Select(i => Math.Abs(samples[i].Applied))),
            Mean(land.Where(i => samples[i].CoastalDistance == 0).Select(i => Math.Abs(samples[i].Applied))),
            land.Count(i => samples[i].Applied > 0), land.Count(i => samples[i].Applied < 0)));
        foreach (string context in new[] { "low-smooth", "high-smooth", "rough-tectonic", "other" })
        {
            string Context(int cell) => samples[cell].Roughness <= .25 && samples[cell].Previous < 8 ? "low-smooth" :
                samples[cell].Roughness <= .25 && samples[cell].Previous >= 40 ? "high-smooth" :
                samples[cell].Roughness >= 4 && Math.Abs(samples[cell].TectonicContribution) >= 12 ? "rough-tectonic" : "other";
            int[] subset = land.Where(i => Context(i) == context).ToArray();
            double oldContrast = 0, newContrast = 0, oldMaximum = 0, newMaximum = 0; int pairs = 0;
            foreach (int cell in subset) for (int d = 0; d < 6; d++)
                if (grid.TryGetNeighbor(cell, (HexDirection)d, out int n) && w.Landmass.IsLand(n))
                {
                    double a = Math.Abs(samples[n].Previous - samples[cell].Previous), b = Math.Abs(samples[n].Provisional - samples[cell].Provisional);
                    pairs++; oldContrast += a; newContrast += b; oldMaximum = Math.Max(oldMaximum, a); newMaximum = Math.Max(newMaximum, b);
                }
            contexts!.WriteLine(key + "," + context + "," + Csv(subset.Length, Mean(subset.Select(i => samples[i].Roughness)),
                Mean(subset.Select(i => postRough[i])), Mean(subset.Select(i => Math.Abs(samples[i].Applied))),
                oldContrast / Math.Max(1, pairs), newContrast / Math.Max(1, pairs), oldMaximum, newMaximum));
        }

        // Delegates and scratch inputs are prepared outside measurement; checksums make every operation observable.
        void Bench(string name, int count, Func<int, double> operation)
        {
            for (int warm = 0; warm < Math.Min(4096, count); warm++) sink = operation(warm);
            for (int batch = 0; batch < 3; batch++)
            {
                long allocated = GC.GetAllocatedBytesForCurrentThread(), started = Stopwatch.GetTimestamp(); double checksum = 0;
                for (int i = 0; i < count; i++) checksum += operation(i);
                double ms = Stopwatch.GetElapsedTime(started).TotalMilliseconds;
                allocated = GC.GetAllocatedBytesForCurrentThread() - allocated;
                sink = checksum;
                performance.WriteLine(key + "," + name + "," + batch + "," + count + "," + Csv(ms, allocated, checksum));
            }
        }
        Bench("creation-no-world-preparation", 1000, i =>
        {
            var created = w.Detail();
            double checksum = created.Profile.RegionalAmplitude + (created.Seeds.Regional & 65535) +
                (created.Seeds.Intermediate & 65535) + (created.Seeds.Local & 65535);
            GC.KeepAlive(created);
            return checksum;
        });
        Bench("regional-primitive", grid.CellCount, i => PeriodicTectonicNoise.Sample(u[i], v[i], 1, 1, reader.Profile.RegionalFrequency, reader.Seeds.Regional));
        Bench("intermediate-primitive", grid.CellCount, i => PeriodicTectonicNoise.Sample(u[i], v[i], 1, 1, reader.Profile.IntermediateFrequency, reader.Seeds.Intermediate));
        Bench("local-primitive", grid.CellCount, i => PeriodicTectonicNoise.Sample(u[i], v[i], 1, 1, reader.Profile.LocalFrequency, reader.Seeds.Local));
        Bench("previous-BTM-reevaluation", grid.CellCount, i => reader.GetPrevious(i));
        Bench("roughness-including-BTM-reevaluations", grid.CellCount, i => reader.GetRoughness(i));
        Bench("adaptation-prepared-land-inputs", land.Length, i =>
        {
            var s = samples[land[i]]; var r = TerrainDetail.Adapt(s.Previous, s.Roughness, s.TectonicContribution, s.CoastalDistance, grid.Rows);
            return r.Height + r.Roughness + r.Tectonics + r.Coast + r.Regional + r.Intermediate + r.Local;
        });
        Bench("full-on-demand-including-BTM-and-geometry", grid.CellCount, i => reader.GetSample(i).Provisional);

        var maps = new (string Name, Func<TerrainDetailSample, double> Read, double Limit, bool Height)[]
        {
            ("previous",s=>s.Previous,99,true),("regional",s=>s.Regional,5,false),("intermediate",s=>s.Intermediate,4,false),
            ("local",s=>s.Local,calibration?3:1.5,false),("roughness",s=>s.Roughness,10,false),
            ("morphology",s=>calibration?(s.RegionalAmplitude+s.IntermediateAmplitude+s.LocalAmplitude)/reader.Profile.MaximumAbsoluteDetail:(s.Response.Regional+s.Response.Intermediate+s.Response.Local)/3,1,false),
            ("coastal",s=>s.Response.Coast,1,false),("applied",s=>s.Applied,calibration?10:9.5,false),("provisional",s=>s.Provisional,99,true)
        };
        foreach (var pair in new (string Name, Func<TerrainDetailSample,double> A, Func<TerrainDetailSample,double> B)[]
        {
            ("regional-intermediate",s=>s.Fields.Regional,s=>s.Fields.Intermediate),
            ("intermediate-local",s=>s.Fields.Intermediate,s=>s.Fields.Local),
            ("regional-local",s=>s.Fields.Regional,s=>s.Fields.Local)
        })
        {
            double ma = land.Average(i => pair.A(samples[i])), mb = land.Average(i => pair.B(samples[i]));
            double covariance = 0, va = 0, vb = 0, da = 0, db = 0; int count = 0;
            foreach (int cell in land)
            {
                double a = pair.A(samples[cell]) - ma, b = pair.B(samples[cell]) - mb;
                covariance += a * b; va += a * a; vb += b * b;
                for (int d = 0; d < 6; d++)
                    if (grid.TryGetNeighbor(cell, (HexDirection)d, out int n) && n > cell && w.Landmass.IsLand(n))
                    { da += Math.Abs(pair.A(samples[cell]) - pair.A(samples[n])); db += Math.Abs(pair.B(samples[cell]) - pair.B(samples[n])); count++; }
            }
            scales!.WriteLine(key + "," + pair.Name + "," + Csv(covariance / Math.Sqrt(va * vb), da / Math.Max(1, count), db / Math.Max(1, count)));
        }
        if(calibration && (w.Request.Seed!=0 || label is not null)) { metrics.Flush(); distributions!.Flush(); contexts!.Flush(); performance.Flush(); scales!.Flush(); return; }
        int[] raster = ContinentalBaseDiagnostics.BuildRaster(grid, out int width, out int height);
        foreach (var map in maps)
        {
            string file = key.Replace(',', '-') + "-" + map.Name + ".png";
            var values = Enumerable.Range(0, grid.CellCount).Select(i => w.Landmass.IsOcean(i) ? double.NaN : map.Read(samples[i])).ToArray();
            ContinentalBaseDiagnostics.WritePng(Path.Combine(directory, file), width, height, raster, values, map.Name, x =>
            {
                var color = double.IsNaN(x) ? ElevationVisualGeometry.Ocean : map.Height ? TectonicReliefDisplay.HeightColor(x) : TectonicReliefDisplay.Signed(x, map.Limit);
                return ((byte)(color.X * 255), (byte)(color.Y * 255), (byte)(color.Z * 255));
            });
            images.Add(file);
        }
        if(calibration && baselineComparison is not null)
        {
            string file=key.Replace(',','-')+"-difference.png";
            double[] values=Enumerable.Range(0,grid.CellCount).Select(i=>w.Landmass.IsOcean(i)?double.NaN:samples[i].Applied-baselineComparison[i].Applied).ToArray();
            ContinentalBaseDiagnostics.WritePng(Path.Combine(directory,file),width,height,raster,values,"difference",x=>
            {var color=double.IsNaN(x)?ElevationVisualGeometry.Ocean:TectonicReliefDisplay.Signed(x,20);return((byte)(color.X*255),(byte)(color.Y*255),(byte)(color.Z*255));});
            images.Add(file);
        }
        metrics.Flush(); distributions!.Flush(); contexts!.Flush(); performance.Flush(); scales!.Flush();
    }

    public void Dispose()
    {
        metrics?.Dispose(); distributions?.Dispose(); contexts?.Dispose(); performance?.Dispose(); scales?.Dispose();
        if (directory is null) return;
        File.WriteAllText(Path.Combine(directory, "index.html"),
            "<!doctype html><meta charset='utf-8'><title>Terrain Detail CPU diagnostics</title><style>body{font:16px system-ui}figure{display:inline-block;width:30%;margin:1%}img{width:100%}</style>" +
            "<h1>Provisional Terrain Detail</h1><p>CPU diagnostic maps, not Laboratory screenshots. Oceans are blue; neutral terrestrial detail is light. Height uses fixed 0-99 display only; raw data is not clamped or quantized. Roughness scale 10; factors 1. </p>" +
            (calibration ? "<p>E2 contributions 5/4/3; total 10; difference 20; same fixed scales for every variant.</p>" : "<p>E1 contributions 5/4/1.5; total 9.5.</p>") +
            string.Concat(images.Select(file => $"<figure><a href='{file}'><img loading='lazy' alt='{file}' src='{file}'></a><figcaption>{file}</figcaption></figure>")));
    }
}

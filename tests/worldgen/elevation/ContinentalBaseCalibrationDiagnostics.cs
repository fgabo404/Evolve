// Exports B3 comparison tables, fixed-scale maps and one selectable local gallery from shared-engine results.
// Registers candidates/criteria before holdout execution; outputs are temporary diagnostics, never final Elevation.
using System.Globalization;
using System.Text.Json;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Elevation;
using static Evolve.WorldGeneration.Elevation.Checks.ContinentalBaseCalibrationMetrics;

namespace Evolve.WorldGeneration.Elevation.Checks;

internal sealed class ContinentalBaseCalibrationDiagnostics : IDisposable
{
    private readonly string? directory;
    private readonly List<Dictionary<string, object?>> rows = new();
    private readonly List<Dictionary<string, object?>> componentRows = new(), bandRows = new(), histogramRows = new();
    private readonly string protocol;
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    internal ContinentalBaseCalibrationDiagnostics(string? directory)
    {
        this.directory = directory;
        var profiles = new List<Dictionary<string, object?>>();
        foreach (var type in new[] { WorldType.Pangea, WorldType.Continents, WorldType.Archipelagos }) foreach (var name in ContinentalBaseCalibrationProfiles.Names)
        {
            var p = ContinentalBaseCalibrationProfiles.Get(name, type);
            profiles.Add(new(){{"variant",name},{"world_type",type.ToString()},{"initial",p.InitialLevel},{"coast_amplitude",p.CoastalAmplitude},{"coast_scale",p.CoastalDecayScale},
                {"component_amplitude",p.ComponentAmplitude},{"component_scale",p.ComponentScale},{"primary_frequency",p.PrimaryFrequency},{"secondary_frequency",p.SecondaryFrequency},
                {"primary_amplitude",p.PrimaryAmplitude},{"secondary_amplitude",p.SecondaryAmplitude}});
        }
        protocol = JsonSerializer.Serialize(new
        {
            baselineCommit = "20222c41e74876eb9aeb612394054d42257cf539",
            profiles,
            trainingSeeds = ContinentalBaseCalibrationProfiles.TrainingSeeds.Select(v => v.ToString(CultureInfo.InvariantCulture)),
            reservedSeeds = ContinentalBaseCalibrationProfiles.ReservedSeeds.Select(v => v.ToString(CultureInfo.InvariantCulture)),
            fixedBeforeHoldout = true,
            adaptiveTuning = false,
            criteria = new
            {
                relativeLandPathRadius = .02,
                lowReliefMaximumRange = 2,
                coastalBandMaximum = .02,
                interiorBandMinimum = .05,
                coastalPlainMaximumHeight = 10,
                interiorPlainMaximumHeight = 20,
                preliminaryPlateauMinimumHeight = 25,
                lowRegionMaximumHeight = 15,
                lowerEnvelopeMaximumFraction = .25,
                lowerEnvelopeMinimumRange = 2,
                comparison = "Report training/reserved separately. Prefer fewer clipped cells/regions without increasing neighbor P95. Compare coherent low-relief interior coverage, component diversity and seam differences. All directions are tradeoffs, not acceptance thresholds.",
                domeProxy = "Dome score = positive coastal Pearson r times the ascending fraction of nonempty coastal-band means. This proxy alone cannot prove or exclude a continental dome.",
                interpretation = "Exploratory indicators, not Landforms or definitive geological thresholds; no automatic visual acceptance. No world-extrema normalization."
            },
            environment = new
            {
                framework = System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription,
                os = System.Runtime.InteropServices.RuntimeInformation.OSDescription,
                architecture = System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture.ToString(),
                processor = Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER")
            }
        }, JsonOptions);
        if (directory is not null) { Directory.CreateDirectory(directory); File.WriteAllText(Path.Combine(directory, "protocol.json"), protocol); WriteCsv("profiles.csv", profiles); }
    }

    internal void Record(GenerationRequest request, string variant, string split, ContinentalBaseCalibrationMetrics metrics,
        Analysis a, double[] baseline, double milliseconds, long allocated, Dictionary<string, string> hashes, int[]? raster, int width, int height)
    {
        var ids = metrics.LandIds; string prefix = $"{request.Settings.WorldType}-{request.Settings.MapSize}-{request.Seed}-{variant}";
        var row = Identity(request, variant, split); row["prefix"] = prefix; row["land_cells"] = ids.Length; row["component_count"] = metrics.Components.Count; row["radius"] = a.Radius;
        AddDistribution(row, "", ids.Select(id => a.Height[id]).ToArray()); AddDistribution(row, "raw_", ids.Select(id => a.Raw[id]).ToArray());
        row["coastal_r"] = NullableNumber(Correlation(ids.Select(id => a.Height[id]).ToArray(), ids.Select(id => (double)a.Coast[id]).ToArray()));
        AddDistribution(row, "edge_", a.EdgeDifferences); AddDistribution(row, "seam_", a.SeamDifferences);
        row["edge_count"] = a.EdgeDifferences.Length; row["seam_count"] = a.SeamDifferences.Length;
        AddDistribution(row, "local_", ids.Select(id => a.LocalRange[id]).ToArray());
        AddSaturation(row, metrics, a, ids);
        double Share(bool[] mask) => ids.Count(id => mask[id]) / (double)ids.Length;
        int coastBand = ids.Count(id => a.Coast[id] / (double)metrics.Grid.Rows <= .02), interiorBand = ids.Count(id => a.Coast[id] / (double)metrics.Grid.Rows >= .05);
        row["coastal_band_cells"] = coastBand; row["interior_band_cells"] = interiorBand;
        row["coastal_plain_share"] = coastBand == 0 ? null : ids.Count(id => a.CoastalPlain[id]) / (double)coastBand;
        row["interior_plain_share"] = interiorBand == 0 ? null : ids.Count(id => a.InteriorPlain[id]) / (double)interiorBand;
        row["low_relief_share"] = Share(a.LowRelief); row["plateau_share"] = Share(a.Plateau); row["low_region_share"] = Share(a.LowRegion); row["lower_envelope_share"] = Share(a.LowerEnvelope);
        row["elevated_share"] = ids.Count(id => a.Height[id] >= 25 && !a.LowRelief[id]) / (double)ids.Length;
        row["clipped_low_relief_cells"] = ids.Count(id => (a.Low[id] || a.High[id]) && a.LowRelief[id]);
        AddRegions(row, "flat", a.FlatRegions, ids.Length); AddRegions(row, "coastal_plain", a.CoastalRegions, ids.Length); AddRegions(row, "interior_plain", a.InteriorRegions, ids.Length); AddRegions(row, "plateau", a.PlateauRegions, ids.Length);
        var bandMeans = new List<double>();
        for (int band = 0; band < 7; band++)
        {
            int[] cells = ids.Where(id => Band(a.Coast[id], metrics.Grid.Rows) == band).ToArray(); if (cells.Length == 0) continue;
            var b = Identity(request, variant, split); b["band"] = band; b["cells"] = cells.Length; AddDistribution(b, "", cells.Select(id => a.Height[id]).ToArray()); bandRows.Add(b); bandMeans.Add(cells.Average(id => a.Height[id]));
        }
        double ascent = bandMeans.Count < 2 ? 0 : Enumerable.Range(1, bandMeans.Count - 1).Count(i => bandMeans[i] >= bandMeans[i - 1]) / (double)(bandMeans.Count - 1);
        row["dome_proxy"] = Math.Max(0, (double?)row["coastal_r"] ?? 0) * ascent;
        row["base_ms"] = milliseconds; row["allocated_bytes"] = allocated;
        AddDistribution(row, "delta_", ids.Select(id => a.Height[id] - baseline[id]).ToArray());
        foreach (var (key, value) in hashes) row[key] = value;
        var means = metrics.Components.Values.Select(c => (Count: c.Length, Mean: c.Average(id => a.Height[id]))).ToArray(); double global = (double)row["mean"]!;
        row["between_component_sd"] = Math.Sqrt(means.Sum(c => c.Count * (c.Mean - global) * (c.Mean - global)) / ids.Length);
        row["component_mean_range"] = means.Max(c => c.Mean) - means.Min(c => c.Mean);
        rows.Add(row);
        foreach (var (component, cells) in metrics.Components)
        {
            var c = Identity(request, variant, split); c["landmass_id"] = component; c["cells"] = cells.Length;
            AddDistribution(c, "", cells.Select(id => a.Height[id]).ToArray()); AddDistribution(c, "raw_", cells.Select(id => a.Raw[id]).ToArray());
            c["coastal_r"] = NullableNumber(Correlation(cells.Select(id => a.Height[id]).ToArray(), cells.Select(id => (double)a.Coast[id]).ToArray()));
            AddSaturation(c, metrics, a, cells, component); c["low_relief_share"] = cells.Count(id => a.LowRelief[id]) / (double)cells.Length; componentRows.Add(c);
        }
        for (int bin = 1; bin <= 40; bin++)
        { var h = Identity(request, variant, split); h["lower"] = bin; h["upper"] = Math.Min(40, bin + 1); h["cells"] = ids.Count(id => Math.Min(40, (int)Math.Floor(a.Height[id])) == bin); histogramRows.Add(h); }
        Console.WriteLine(FormattableString.Invariant($"B3-WORLD {split}/{request.Settings.WorldType}/{request.Settings.MapSize}/{request.Seed}/{variant}: mean={row["mean"]}; clip={row["clip_low"]}/{row["clip_high"]}; flat={row["low_relief_share"]}; baseSHA={hashes["base_sha256"]}"));
        if (directory is null) return;
        var difference = new double[a.Height.Length]; var saturation = new double[a.Height.Length]; var relief = (double[])a.LocalRange.Clone();
        for (int id = 0; id < a.Height.Length; id++)
        {
            if (metrics.Landmass.IsOcean(id)) { difference[id] = saturation[id] = relief[id] = double.NaN; continue; }
            difference[id] = a.Height[id] - baseline[id]; saturation[id] = a.Low[id] ? 1 : a.High[id] ? 2 : a.ExactLow[id] ? 3 : a.ExactHigh[id] ? 4 : 0;
        }
        ContinentalBaseDiagnostics.WritePng(Path.Combine(directory, prefix + "-base.png"), width, height, raster!, a.Height, "base");
        ContinentalBaseDiagnostics.WritePng(Path.Combine(directory, prefix + "-difference.png"), width, height, raster!, difference, "difference", DifferenceColor);
        ContinentalBaseDiagnostics.WritePng(Path.Combine(directory, prefix + "-saturation.png"), width, height, raster!, saturation, "saturation", SaturationColor);
        ContinentalBaseDiagnostics.WritePng(Path.Combine(directory, prefix + "-local.png"), width, height, raster!, relief, "local", ReliefColor);
    }

    private static Dictionary<string, object?> Identity(GenerationRequest request, string variant, string split) => new()
    {{"world_type",request.Settings.WorldType.ToString()},{"size",request.Settings.MapSize.ToString()},{"seed",request.Seed.ToString(CultureInfo.InvariantCulture)},{"variant",variant},{"split",split}};
    private static double? NullableNumber(string value) => value.Length == 0 ? null : double.Parse(value, CultureInfo.InvariantCulture);
    private static void AddDistribution(Dictionary<string, object?> row, string prefix, double[] values)
    {
        var d = new Distribution(values); var fields = d.Csv.Split(','); var names = StatisticsHeader.Split(',');
        for (int i = 0; i < fields.Length; i++) row[prefix + names[i]] = NullableNumber(fields[i]);
    }
    private static void AddSaturation(Dictionary<string, object?> row, ContinentalBaseCalibrationMetrics metrics, Analysis a, int[] ids, int component = 0)
    {
        string[] names = SaturationHeader.Split(','), values = metrics.SaturationCsv(a, ids, component).Split(',');
        for (int i = 0; i < names.Length; i++) row[names[i]] = NullableNumber(values[i]);
        row["saturated_percent"] = 100d * ids.Count(id => a.Low[id] || a.High[id]) / ids.Length;
    }
    private static void AddRegions(Dictionary<string, object?> row, string prefix, Region[] regions, int landCount)
    { row[prefix + "_regions"] = regions.Length; row[prefix + "_largest"] = regions.Select(r => r.Cells).DefaultIfEmpty().Max(); row[prefix + "_largest_share"] = (int)row[prefix + "_largest"]! / (double)landCount; }

    private void WriteCsv(string file, List<Dictionary<string, object?>> data)
    {
        if (directory is null || data.Count == 0) return; var keys = data.SelectMany(r => r.Keys).Distinct().ToArray();
        using var writer = new StreamWriter(Path.Combine(directory, file)); writer.WriteLine(string.Join(',', keys));
        foreach (var row in data) writer.WriteLine(string.Join(',', keys.Select(key => Csv(row.GetValueOrDefault(key)))));
    }
    private static string Csv(object? value)
    {
        string text = value is IFormattable number ? number.ToString(null, CultureInfo.InvariantCulture) ?? "" : value?.ToString() ?? "";
        return text.Contains(',') || text.Contains('"') ? "\"" + text.Replace("\"", "\"\"") + "\"" : text;
    }
    internal void Checkpoint(string split)
    {
        if (directory is null) return;
        if (File.ReadAllText(Path.Combine(directory, "protocol.json")) != protocol) throw new InvalidOperationException("Calibration protocol changed after candidate registration.");
        WriteCsv("worlds.csv", rows); WriteCsv("components.csv", componentRows); WriteCsv("distance-bands.csv", bandRows); WriteCsv("histograms.csv", histogramRows);
        var summaries = new List<Dictionary<string, object?>>();
        foreach (var group in rows.GroupBy(r => $"{r["world_type"]}/{r["variant"]}/{r["split"]}/{r["size"]}"))
        {
            var first = group.First(); var summary = new Dictionary<string, object?>(); foreach (string k in new[] { "world_type", "variant", "split", "size" }) summary[k] = first[k];
            summary["worlds"] = group.Count(); summary["clipped_cells"] = group.Sum(r => Convert.ToDouble(r["clip_low"]) + Convert.ToDouble(r["clip_high"]));
            summary["clipped_percent"] = 100 * Convert.ToDouble(summary["clipped_cells"]) / group.Sum(r => Convert.ToDouble(r["land_cells"]));
            foreach (string key in new[] { "mean", "sd", "edge_p95", "local_p50", "low_relief_share", "interior_plain_share", "coastal_plain_share", "plateau_share", "between_component_sd", "dome_proxy", "base_ms", "allocated_bytes" })
            { var values = group.Where(r => r[key] is not null).Select(r => Convert.ToDouble(r[key])).ToArray(); summary[key + "_median"] = values.Length == 0 ? null : new Distribution(values).Quantile(.5); }
            summaries.Add(summary);
        }
        WriteCsv("summary.csv", summaries);
        string json = JsonSerializer.Serialize(rows);
        string html = """
<!doctype html><html lang=en><meta charset=utf-8><title>WG-03-B3 Continental Base comparison</title>
<style>body{font:15px system-ui;background:#102032;color:#e3edf5;margin:22px}a{color:#aed7ff}select{margin:6px;padding:7px}#cards{display:grid;grid-template-columns:repeat(auto-fit,minmax(380px,1fr));gap:18px}img{width:100%;image-rendering:pixelated}article{background:#192d43;padding:12px}figure{margin:10px 0}h2{font-size:19px}details{margin:14px 0}pre{white-space:pre-wrap}</style>
<h1>WG-03-B3 Continental Base calibration</h1><p>Exploratory CPU diagnostics from one production engine. Candidates are not selected or frozen. Complete Elevation and Laboratory integration remain unavailable.</p>
<p>Fixed legends: base ocean 0 / land green 1 to beige 40; difference blue −10 to white 0 to brown +10; saturation gray none, red clipped below 1, orange clipped above 40, purple exact 1, yellow exact 40; local land-path relief green 0 to beige ≥10. Ocean is blue. Color endpoints are fixed, never world extrema.</p>
<p><a href=protocol.json>Preregistered candidates/criteria/environment</a> · <a href=profiles.csv>Coefficients</a> · <a href=worlds.csv>Worlds/hashes</a> · <a href=components.csv>Components</a> · <a href=distance-bands.csv>Coastal bands</a> · <a href=histograms.csv>Histograms</a> · <a href=summary.csv>Training/reserved summaries</a></p>
<details><summary>Method and limitations</summary><p>Training seeds 0,1,−1 are evaluated before seven reserved seeds. All coefficients/criteria are fixed before reserved execution; no adaptive retuning. Local range is the exact max−min over a land-path ball of radius round(0.02 Rows): 2/3/4 steps. Low relief means range ≤2; coastal low-relief indicator uses distance/Rows ≤0.02 and height ≤10, interior indicator distance/Rows ≥0.05 and height ≤20. Plateau indicator requires low relief and height ≥25. These are exploratory conjunctions, not height-only Landforms. Lower local-envelope position means bottom quarter of a range ≥2; it does not establish a drainage basin. Coastal bands: exact zero, then (0,.01],(.01,.025],(.025,.05],(.05,.1],(.1,.2],(.2,infinity) in distance/Rows. Saturation coast means exact distance zero; interior is any positive distance. SD is population; quantiles interpolate at (n−1)p. Empty denominators/correlations stay blank. Timings include Create only, allocations are current-thread totals, not peak memory. Native/GPU appearance and owner morphological acceptance are not claimed.</p><pre>dotnet run --project tests/worldgen/elevation/Evolve.WorldGeneration.Elevation.Checks.csproj --configuration Release -- --continental-calibration output/elevation-b3</pre></details>
<label>World type <select id=type></select></label><label>Size <select id=size></select></label><label>Seed <select id=seed></select></label><label>Alternative <select id=variant></select></label><div id=cards></div>
<script>const data=DATA;const ids=['type','size','seed','variant'];const values=[['Pangea','Continents','Archipelagos'],['Small','Medium','Large'],[...new Set(data.map(r=>r.seed))],['ALL','BASELINE','BALANCED','REGIONAL']];ids.forEach((id,i)=>{const e=document.getElementById(id);values[i].forEach(v=>e.add(new Option(v,v)));e.onchange=draw});function num(v){return v===null?'n/a':Number(v).toFixed(3)}function draw(){const type=document.getElementById('type'),size=document.getElementById('size'),seed=document.getElementById('seed'),variant=document.getElementById('variant'),cards=document.getElementById('cards');const selected=data.filter(r=>r.world_type===type.value&&r.size===size.value&&r.seed===seed.value&&(variant.value==='ALL'||r.variant===variant.value));cards.innerHTML=selected.map(r=>`<article><h2>${r.variant} · ${r.split}</h2><p>Mean ${num(r.mean)}; SD ${num(r.sd)}; clip ${num(r.saturated_percent)}%; low relief ${num(100*r.low_relief_share)}%; interior indicator ${r.interior_plain_share===null?'n/a':num(100*r.interior_plain_share)}%; dome proxy ${num(r.dome_proxy)}</p>`+['base','difference','saturation','local'].map(field=>`<figure><a href="${r.prefix}-${field}.png"><img loading=lazy src="${r.prefix}-${field}.png" alt="${r.prefix} ${field}"></a><figcaption>${field}</figcaption></figure>`).join('')+'</article>').join('')}draw();</script></html>
""";
        File.WriteAllText(Path.Combine(directory, "index.html"), html.Replace("DATA", json, StringComparison.Ordinal));
        File.WriteAllText(Path.Combine(directory, "status.txt"), $"Completed split: {split}; evaluations: {rows.Count}; technical checks are not morphological acceptance.");
    }
    private static (byte R, byte G, byte B) DifferenceColor(double value)
    {
        if (double.IsNaN(value)) return (24, 52, 82); double t = Math.Clamp(value / 10, -1, 1);
        return t < 0 ? Blend((50, 90, 175), (245, 245, 225), t + 1) : Blend((245, 245, 225), (175, 65, 25), t);
    }
    private static (byte R, byte G, byte B) ReliefColor(double value)
    {
        if (double.IsNaN(value)) return (24, 52, 82);
        return Blend((45, 120, 60), (235, 220, 170), Math.Clamp(value / 10, 0, 1));
    }
    private static (byte R, byte G, byte B) SaturationColor(double value)
    {
        if (double.IsNaN(value)) return (24, 52, 82);
        return (int)value switch { 1 => (220, 45, 45), 2 => (240, 145, 30), 3 => (160, 90, 210), 4 => (245, 230, 70), _ => (160, 175, 165) };
    }
    private static (byte R, byte G, byte B) Blend((byte R, byte G, byte B) a, (byte R, byte G, byte B) b, double t) =>
        ((byte)Math.Round(a.R + (b.R - a.R) * t), (byte)Math.Round(a.G + (b.G - a.G) * t), (byte)Math.Round(a.B + (b.B - a.B) * t));
    public void Dispose() { if (directory is not null && rows.Count > 0) Checkpoint(rows.Count == 270 ? "complete" : "incomplete"); }
}

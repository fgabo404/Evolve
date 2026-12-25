// Verifies exact D1/D2 references and the selected BALANCED result over shared CORE cohorts.
// Writes descriptive calibration metrics and fixed-scale CPU maps without publishing Elevation.
using System.Diagnostics;
using System.Globalization;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Elevation;
using Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;
using Evolve.Game;

namespace Evolve.WorldGeneration.Elevation.Checks;

internal sealed class MantleCalibrationChecks : IDisposable
{
    internal static string? ExportDirectory { get; set; }
    internal static bool CalibrationOnly { get; set; }
    private readonly Dictionary<string, string[]> locks;
    private readonly Dictionary<string, string[]> d2Locks;
    private readonly StreamWriter? metrics, distributions;
    private readonly List<string> images = [];
    private readonly string? directory;
    private int worlds;
    private static void Require(bool condition, string message) => TectonicReliefChecks.Require(condition, message);

    internal MantleCalibrationChecks(string split)
    {
        var lines = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "d1-mantle-lock.csv"));
        Require(lines[0] == "# 68fe996c419b8416f61a287445b4dbe6efb58998" && lines.Length == 92, "Incomplete D1 provenance.");
        locks = lines.Skip(2).Select(line => line.Split(',')).ToDictionary(row => string.Join(',', row.Take(3)));
        d2Locks = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "d2-mantle-lock.csv")).Skip(2)
            .Select(line => line.Split(',')).ToDictionary(row => string.Join(',', row.Take(4)));
        Require(d2Locks.Count == 270, "Incomplete D2 lock.");
        directory = ExportDirectory;
        if (directory is null) return;
        Directory.CreateDirectory(directory);
        if (split == "reserved")
            Require(File.ReadAllText(Path.Combine(directory, "registered.txt")).Trim() == "gains=1,8,16; caps=8/12,7/10,5/8",
                "The reserved set requires the registered training configuration.");
        metrics = new(Path.Combine(directory, split + "-metrics.csv"));
        distributions = new(Path.Combine(directory, split + "-distributions.csv"));
        metrics.WriteLine("type,size,seed,variant,land,up,down,neutral,capped,floor,over99,abs_mean,quant_changed,quant_up,quant_down,quant_abs_mean,quant_retained_ratio,floor_round_changed,up_regions,up_largest,down_regions,down_largest,ge1,ge1_regions,ge1_largest,ge2,ge2_regions,ge2_largest,ge5,ge5_regions,ge5_largest,quant_regions,quant_largest,high_previous,high_now,high_regions_previous,high_regions_now,high_largest_previous,high_largest_now,mean_edge,max_edge,mean_seam,max_seam,mean_pole,max_pole,previous_contrast,new_contrast,near_abs,far_abs,compressed_relief,compressed_mantle,ms,bytes");
        distributions.WriteLine("type,size,seed,variant,field,min,p05,p50,p95,max,mean");
    }

    private static MantleAdjustmentSample Expected(WorldType type, int gain, float vertical, double prior, bool land)
    {
        (double down, double up) = type switch
        {
            WorldType.Pangea => (8, 12), WorldType.Continents => (7, 10), WorldType.Archipelagos => (5, 8),
            _ => throw new ArgumentOutOfRangeException(nameof(type))
        };
        double normalized = vertical < -12 ? -1 : vertical > 12 ? 1 : (double)vertical / 12;
        if (!land) return new(vertical, normalized, 0, 0, 0, 0);
        double basic = normalized * (vertical < 0 ? down : up);
        double scaled = basic * gain;
        double raw = scaled < -down ? -down : scaled > up ? up : scaled;
        double applied = prior + raw < 1 ? 1 - prior : raw;
        return new(vertical, normalized, prior, raw, applied, prior + applied, basic, scaled);
    }

    private static void Reject(Action action)
    {
        try { action(); } catch (ArgumentException) { return; }
        throw new InvalidOperationException("An invalid Mantle configuration or cohort was accepted.");
    }

    internal static void Controls()
    {
        foreach (double bad in new[] { -1, double.NaN, double.PositiveInfinity, double.NegativeInfinity, 13 })
        {
            Reject(() => new MantleAdjustmentProfile(bad, 1));
            Reject(() => new MantleAdjustmentProfile(1, bad));
            Reject(() => new MantleAdjustmentProfile(1, 1, bad));
        }
        Require(new MantleAdjustmentProfile(0, 0).Gain == 1, "Valid zero amplitude was rejected.");
        foreach (var type in new[] { WorldType.Pangea, WorldType.Continents, WorldType.Archipelagos })
        foreach (var variant in Enum.GetValues<MantleAdjustmentVariant>())
        {
            int gain = new[] { 1, 8, 16 }[(int)variant];
            var profile = MantleAdjustmentProfile.ForWorldType(type, variant);
            double previous = double.NegativeInfinity;
            foreach (float vertical in new[] { -12f, -2f, -.25f, 0f, .25f, 2f, 12f })
            {
                var result = MantleAdjustment.Compose(profile, vertical, 5.25, true);
                Require(result == Expected(type, gain, vertical, 5.25, true) && result.Raw >= previous, "Candidate selection, cap or monotonicity mismatch.");
                previous = result.Raw;
            }
            var positive = Expected(type, gain, .25f, 5.25, true);
            var capped = Expected(type, gain, 12, 5.25, true);
            Require((positive with { Normalized = .25 }) != positive &&
                (positive with { Scaled = positive.Scaled * 2 }) != positive &&
                (positive with { Raw = -positive.Raw }) != positive &&
                (positive with { Provisional = positive.Applied }) != positive &&
                (gain == 1 || (capped with { Raw = capped.Scaled }) != capped), "Oracle failed a deliberate mutation.");
        }
    }

    internal void Check(GenerationRequest request, HexGridData grid, TectonicData tectonics, LandmassData landmass,
        TectonicRelief relief, TectonicRelief historical, LayerData[] inputs, string[] hashes)
    {
        string key = FormattableString.Invariant($"{request.Settings.WorldType},{request.Settings.MapSize},{request.Seed}");
        var baseline = new MantleAdjustment(request, grid, tectonics, landmass, relief, MantleAdjustmentVariant.Baseline);
        if (worlds == 0)
        {
            var otherTectonics = TectonicData.FromLayerData(inputs[1], grid);
            var otherLandmass = LandmassData.FromLayerData(inputs[2], grid);
            Reject(() => new MantleAdjustment(new GenerationRequest(request.Seed, request.Settings), grid, tectonics, landmass, relief));
            Reject(() => new MantleAdjustment(request, new HexGridData(request.Settings.MapSize), tectonics, landmass, relief));
            Reject(() => new MantleAdjustment(request, grid, otherTectonics, landmass, relief));
            Reject(() => new MantleAdjustment(request, grid, tectonics, otherLandmass, relief));
            Reject(() => new MantleAdjustment(request, grid, otherTectonics, otherLandmass, relief));
            Reject(() => new MantleAdjustment(request, grid, tectonics, landmass, historical));
            Reject(() => new MantleAdjustment(request, grid, tectonics, landmass, historical.WithProfile(request,
                TectonicReliefProfile.ForVariant(request.Settings.WorldType, TectonicReliefVariant.Alpine))));
            var full = ((LayerData<uint>)inputs[1]).ToArray();
            var legacy = full.Take((int)full[13]).ToArray(); legacy[1] = 1; legacy[2] = 7; legacy[15] = (uint)legacy.Length;
            foreach (int index in new[] { 13, 14, 18, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31 }) legacy[index] = 0;
            var withoutMantle = TectonicData.FromLayerData(new LayerData<uint>(GenerationStage.Tectonics, legacy), grid);
            Require(!withoutMantle.HasMantle, "Historical fixture unexpectedly has Mantle.");
            Reject(() => new MantleAdjustment(request, grid, withoutMantle, landmass, relief));
        }
        var cells = Enumerable.Range(0, grid.CellCount).ToArray();
        var reference = cells.Select(baseline.GetSample).ToArray();
        string Hash(Func<MantleAdjustmentSample, double> f) => TectonicReliefChecks.Hash(reference.Select(f).ToArray());
        string[] digest = [TectonicReliefChecks.Hash(reference.Select(x => (float)x.SignedVertical).ToArray()), Hash(x => x.Normalized),
            Hash(x => x.Previous), Hash(x => x.Raw), Hash(x => x.Applied), Hash(x => x.Provisional), .. hashes];
        Require(digest.SequenceEqual(locks[key].Skip(3)), "D1 binary reference differs: " + key);
        var values = new MantleAdjustmentSample[cells.Length];
        foreach (var variant in Enum.GetValues<MantleAdjustmentVariant>())
        {
            int gain = new[] { 1, 8, 16 }[(int)variant];
            long bytes = GC.GetAllocatedBytesForCurrentThread(), started = Stopwatch.GetTimestamp();
            // Hash the automatic production selection itself for BALANCED, not only record equality.
            var model = variant == MantleAdjustmentVariant.Balanced
                ? new MantleAdjustment(request, grid, tectonics, landmass, relief)
                : new MantleAdjustment(request, grid, tectonics, landmass, relief, variant);
            foreach (int i in cells) values[i] = model.GetSample(i);
            double ms = Stopwatch.GetElapsedTime(started).TotalMilliseconds;
            bytes = GC.GetAllocatedBytesForCurrentThread() - bytes;
            var replay = new MantleAdjustment(request, grid, tectonics, landmass, relief, variant);
            foreach (int i in cells)
            {
                var s = values[i];
                Require(s == Expected(request.Settings.WorldType, gain, tectonics.GetMantle(i).SignedVertical, relief.GetProvisionalHeight(i), landmass.IsLand(i)) &&
                    s == replay.GetSample(i), "Mantle oracle or replay mismatch: " + key);
            }
            string Digest(Func<MantleAdjustmentSample,double> read) => Canonical(values.Select(read));
            string[] exact = [Digest(x => x.SignedVertical), Digest(x => x.Normalized), Digest(x => x.Previous),
                Digest(x => x.Base), Digest(x => x.Scaled), Digest(x => x.Raw), Digest(x => x.Applied), Digest(x => x.Provisional), .. hashes];
            Require(exact.SequenceEqual(d2Locks[key + "," + variant].Skip(4)), "D2 bitwise reference mismatch.");
            if (variant == MantleAdjustmentVariant.Balanced)
            {
                var selected = new MantleAdjustment(request, grid, tectonics, landmass, relief);
                Require(selected.Gain == 8, "Automatic Mantle selection is not BALANCED.");
                foreach (int i in cells) Require(selected.GetSample(i) == values[i], "Automatic BALANCED differs.");
            }
            if (metrics is not null) Export(key + "," + variant, request.Seed == 0, grid, tectonics, relief, values, reference, ms, bytes);
        }
        Require(cells.All(i => reference[i] == baseline.GetSample(i)), "Variant order changed BASELINE.");
        worlds++;
    }

    // New scalar locks encode exact double bits independently of the host byte order.
    private static string Canonical(IEnumerable<double> values)
    {
        using var bytes = new MemoryStream();
        Span<byte> word = stackalloc byte[8];
        foreach (double value in values)
        {
            System.Buffers.Binary.BinaryPrimitives.WriteInt64LittleEndian(word, BitConverter.DoubleToInt64Bits(value));
            bytes.Write(word);
        }
        return Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes.ToArray()));
    }

    private static string Csv(params double[] values) => string.Join(',', values.Select(x => x.ToString("G17", CultureInfo.InvariantCulture)));

    private void Export(string key, bool maps, HexGridData grid, TectonicData tectonics, TectonicRelief relief,
        MantleAdjustmentSample[] values, MantleAdjustmentSample[] baseline, double ms, long bytes)
    {
        int[] land = Enumerable.Range(0, values.Length).Where(i => values[i].Previous != 0).ToArray();
        var samples = land.Select(i => values[i]).ToArray();
        int Round(double x) => (int)Math.Round(x, MidpointRounding.AwayFromZero);
        int Quant(int i) => Round(values[i].Provisional) - Round(values[i].Previous);
        var fields = new (string Name, Func<MantleAdjustmentSample, double> Read)[]
        {
            ("signed", x => x.SignedVertical), ("normalized", x => x.Normalized), ("base", x => x.Base), ("scaled", x => x.Scaled),
            ("raw", x => x.Raw), ("applied", x => x.Applied), ("previous", x => x.Previous), ("provisional", x => x.Provisional)
        };
        foreach (var field in fields)
        {
            var sorted = (field.Name is "signed" or "normalized" ? values : samples).Select(field.Read).Order().ToArray();
            double Q(double p) => sorted[(int)((sorted.Length - 1) * p)];
            distributions!.WriteLine(key + "," + field.Name + "," + Csv(sorted[0], Q(.05), Q(.5), Q(.95), sorted[^1], sorted.Average()));
        }
        (int Total, int Count, int Largest) Regions(Func<int, bool> qualifies)
        {
            var remaining = new bool[values.Length];
            foreach (int i in land) remaining[i] = qualifies(i);
            var queue = new Queue<int>();
            int total = 0, regions = 0, largest = 0;
            foreach (int i in land)
            {
                if (!remaining[i]) continue;
                remaining[i] = false; queue.Enqueue(i);
                int size = 0;
                while (queue.TryDequeue(out int cell))
                {
                    size++;
                    for (int d = 0; d < 6; d++)
                        if (grid.TryGetNeighbor(cell, (HexDirection)d, out int next) && remaining[next])
                        { remaining[next] = false; queue.Enqueue(next); }
                }
                total += size; regions++; largest = Math.Max(largest, size);
            }
            return (total, regions, largest);
        }
        var up = Regions(i => values[i].Applied > 0); var down = Regions(i => values[i].Applied < 0);
        var one = Regions(i => Math.Abs(values[i].Applied) >= 1); var two = Regions(i => Math.Abs(values[i].Applied) >= 2);
        var five = Regions(i => Math.Abs(values[i].Applied) >= 5); var quant = Regions(i => Quant(i) != 0);
        var previousHigh = Regions(i => values[i].Previous >= 40); var high = Regions(i => values[i].Provisional >= 40);
        var edges = new List<double>(); var seam = new List<double>(); var poles = new List<double>();
        double before = 0, after = 0;
        foreach (int i in land)
        for (int d = 0; d < 6; d++)
        {
            if (!grid.TryGetNeighbor(i, (HexDirection)d, out int j) || j <= i || values[j].Previous == 0) continue;
            var a = values[i]; var b = values[j];
            double delta = Math.Abs(a.Applied - b.Applied);
            edges.Add(delta); before += Math.Abs(a.Previous - b.Previous); after += Math.Abs(a.Provisional - b.Provisional);
            if (Math.Abs(i % grid.Columns - j % grid.Columns) > 1) seam.Add(delta);
            if (i / grid.Columns < 3 || j / grid.Columns >= grid.Rows - 3) poles.Add(delta);
        }
        double Mean(IEnumerable<double> x) => x.DefaultIfEmpty().Average();
        double Max(IEnumerable<double> x) => x.DefaultIfEmpty().Max();
        double abs = samples.Average(s => Math.Abs(s.Applied)), quantAbs = land.Average(i => Math.Abs(Quant(i)));
        var compressed = land.Where(i => tectonics.GetInfluence(i).Compression >= 4).ToArray();
        metrics!.WriteLine(key + "," + Csv(land.Length, up.Total, down.Total, land.Length - up.Total - down.Total,
            samples.Count(s => s.Scaled != s.Raw), samples.Count(s => s.Raw != s.Applied), samples.Count(s => s.Provisional > 99),
            abs, quant.Total, land.Count(i => Quant(i) > 0), land.Count(i => Quant(i) < 0), quantAbs, abs == 0 ? 0 : quantAbs / abs,
            samples.Count(s => Math.Floor(s.Previous) != Math.Floor(s.Provisional)), up.Count, up.Largest, down.Count, down.Largest,
            one.Total, one.Count, one.Largest, two.Total, two.Count, two.Largest, five.Total, five.Count, five.Largest,
            quant.Count, quant.Largest, previousHigh.Total, high.Total, previousHigh.Count, high.Count, previousHigh.Largest, high.Largest,
            Mean(edges), Max(edges), Mean(seam), Max(seam), Mean(poles), Max(poles), before / Math.Max(1, edges.Count), after / Math.Max(1, edges.Count),
            Mean(land.Where(i => tectonics.GetInfluence(i).DistanceToBoundary <= 2).Select(i => Math.Abs(values[i].Applied))),
            Mean(land.Where(i => tectonics.GetInfluence(i).DistanceToBoundary >= 8).Select(i => Math.Abs(values[i].Applied))),
            Mean(compressed.Select(relief.GetContribution)), Mean(compressed.Select(i => Math.Abs(values[i].Applied))), ms, bytes));
        metrics.Flush(); distributions!.Flush();
        if (!maps) return;
        int[] raster = ContinentalBaseDiagnostics.BuildRaster(grid, out int width, out int height);
        var mapsToWrite = new (string Name, double Limit, Func<int, double> Read)[]
        {
            ("signed", 1, i => values[i].SignedVertical), ("raw", 12, i => values[i].Raw), ("applied", 12, i => values[i].Applied),
            ("provisional", 99, i => values[i].Provisional), ("difference", 12, i => values[i].Provisional - baseline[i].Provisional),
            ("quantized-delta", 12, i => Quant(i))
        };
        foreach (var map in mapsToWrite)
        {
            string name = key.Replace(',', '-') + "-" + map.Name + ".png";
            var pixels = Enumerable.Range(0, values.Length).Select(i => values[i].Previous == 0 ? double.NaN : map.Read(i)).ToArray();
            ContinentalBaseDiagnostics.WritePng(Path.Combine(directory!, name), width, height, raster, pixels, map.Name, x =>
            {
                var c = double.IsNaN(x) ? ElevationVisualGeometry.Ocean : map.Name == "provisional" ? TectonicReliefDisplay.HeightColor(x) : TectonicReliefDisplay.Signed(x, map.Limit);
                return ((byte)(c.X * 255), (byte)(c.Y * 255), (byte)(c.Z * 255));
            });
            images.Add(name);
        }
    }

    internal void Complete(string split)
    {
        Require(worlds == (split == "all" ? 90 : split == "training" ? 27 : 63), "Incomplete D2 worlds.");
        Console.WriteLine($"D2 {split}: {worlds} frozen BASELINE cohorts and {worlds * 3} independent variant evaluations.");
    }

    public void Dispose()
    {
        metrics?.Dispose(); distributions?.Dispose();
        if (directory is null || images.Count == 0) return;
        File.WriteAllText(Path.Combine(directory, "index.html"),
            "<!doctype html><title>D2 Mantle calibration</title><style>img{width:32%}</style><h1>CPU diagnostics, seed 0</h1>" +
            string.Concat(images.Select(x => $"<figure style='display:inline'><a href='{x}'><img loading='lazy' alt='{x}' src='{x}'></a></figure>")));
    }
}

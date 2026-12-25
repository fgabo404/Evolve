// Checks D1 against a separate scalar oracle and exports real CORE cohort diagnostics.
// Reuses the accepted relief matrix so upstream generation and historical assertions run once.
using System.Diagnostics;
using System.Globalization;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;
using Evolve.Game;

namespace Evolve.WorldGeneration.Elevation.Checks;

internal static class MantleAdjustmentChecks
{
    private static void Require(bool condition, string message) => TectonicReliefChecks.Require(condition, message);

    private static MantleAdjustmentSample Expected(WorldType type, float vertical, double height, bool land)
    {
        double s = vertical < -12 ? -1 : vertical > 12 ? 1 : (double)vertical / 12;
        (double down, double up) = type switch
        {
            WorldType.Pangea => (8, 12),
            WorldType.Continents => (7, 10),
            WorldType.Archipelagos => (5, 8),
            _ => throw new ArgumentOutOfRangeException(nameof(type))
        };
        if (!land) return new(vertical, s, 0, 0, 0, 0);
        double raw = s * (vertical < 0 ? down : up);
        double applied = height + raw < 1 ? 1 - height : raw;
        return new(vertical, s, height, raw, applied, height + applied, raw, raw);
    }

    private static void Reject(Action action)
    {
        try { action(); } catch (ArgumentException) { return; }
        throw new InvalidOperationException("Invalid input was accepted.");
    }

    internal static void Controls()
    {
        foreach (var type in new[] { WorldType.Pangea, WorldType.Continents, WorldType.Archipelagos })
        {
            var profile = MantleAdjustmentProfile.ForWorldType(type);
            double prior = double.NegativeInfinity;
            foreach (float v in new[] { -MathF.BitIncrement(12), -12, -5.25f, 0, 3.25f, 12, MathF.BitIncrement(12) })
            {
                var sample = MantleAdjustment.Compose(profile, v, 100.125, true);
                Require(sample == Expected(type, v, 100.125, true) && sample.Raw >= prior &&
                    Math.Sign(sample.Raw) == Math.Sign(v) && sample.Provisional > 0, "SignedVertical oracle or monotonicity mismatch.");
                prior = sample.Raw;
                Require(MantleAdjustment.Compose(profile, v, 0, false) == Expected(type, v, 0, false), "Ocean changed.");
            }
            var floor = Expected(type, -12, 1.25, true);
            var positive = Expected(type, 6, 100.125, true);
            var ocean = Expected(type, 12, 0, false);
            Require(MantleAdjustment.Compose(profile, -12, 1.25, true) == floor && floor.Raw < floor.Applied && floor.Provisional == 1 &&
                positive.Provisional > 99, "Floor or upper-range contract changed.");
            Require(MantleAdjustment.Compose(profile, -6, 100.125, true) != positive &&
                MantleAdjustment.Compose(new MantleAdjustmentProfile(profile.SubsidenceAmplitude, 1), 6, 100.125, true) != positive &&
                MantleAdjustment.Compose(MantleAdjustmentProfile.ForWorldType(type == WorldType.Pangea ? WorldType.Continents : WorldType.Pangea), 6, 100.125, true) != positive &&
                (floor with { Applied = floor.Raw, Provisional = floor.Previous + floor.Raw }) != floor &&
                MantleAdjustment.Compose(profile, 12, 1, true) != ocean, "Oracle did not detect a deliberate fault.");
        }
        var p = MantleAdjustmentProfile.ForWorldType(WorldType.Pangea);
        Reject(() => MantleAdjustment.Compose(p, float.NaN, 1, true));
        Reject(() => MantleAdjustment.Compose(p, 13, 1, true));
        Reject(() => MantleAdjustment.Compose(p, 0, .5, true));
        Reject(() => MantleAdjustment.Compose(p, 0, 1, false));
        Reject(() => MantleAdjustment.Compose(p, 0, double.PositiveInfinity, true));
    }

    internal sealed class Evidence : IDisposable
    {
        private readonly string? directory;
        private readonly StreamWriter? distributions, worlds;
        private readonly List<string> gallery = [];
        private int count;

        internal Evidence(string? directory)
        {
            this.directory = directory;
            if (directory is null) return;
            Directory.CreateDirectory(directory);
            distributions = new(Path.Combine(directory, "distributions.csv"));
            distributions.WriteLine("type,size,seed,field,count,min,p05,p50,p95,max,mean");
            worlds = new(Path.Combine(directory, "worlds.csv"));
            worlds.WriteLine("type,size,seed,land,uplift_pct,subsidence_pct,neutral_pct,floor,over99,uplift_regions,largest_uplift,subsidence_regions,largest_subsidence,mean_adjustment_edge,max_adjustment_edge,mean_adjustment_seam,max_adjustment_seam,mean_previous_edge,mean_new_edge,compression_relief_mean,compression_adjustment_abs_mean,ms,allocated");
        }

        internal void Check(GenerationRequest request, HexGridData grid, TectonicData tectonics, LandmassData landmass,
            TectonicRelief relief, TectonicReliefOracle graph)
        {
            var type = request.Settings.WorldType;
            Reject(() => new MantleAdjustment(new GenerationRequest(request.Seed, request.Settings), grid, tectonics, landmass, relief));
            Reject(() => new MantleAdjustment(request, new HexGridData(request.Settings.MapSize), tectonics, landmass, relief));
            var timer = new Stopwatch();
            var values = new MantleAdjustmentSample[grid.CellCount];
            long before = GC.GetAllocatedBytesForCurrentThread();
            timer.Start();
            var adjustment = new MantleAdjustment(request, grid, tectonics, landmass, relief, Evolve.Engine.WorldGeneration.Layers.Elevation.MantleAdjustmentVariant.Baseline);
            for (int cell = 0; cell < values.Length; cell++) values[cell] = adjustment.GetSample(cell);
            timer.Stop();
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            var replay = new MantleAdjustment(request, grid, tectonics, landmass, relief, Evolve.Engine.WorldGeneration.Layers.Elevation.MantleAdjustmentVariant.Baseline);
            for (int cell = 0; cell < values.Length; cell++)
            {
                double height = relief.GetProvisionalHeight(cell);
                var expected = Expected(type, tectonics.GetMantle(cell).SignedVertical, height, landmass.IsLand(cell));
                Require(values[cell] == expected && values[cell] == replay.GetSample(cell), "Real-world Mantle oracle or replay differs.");
            }
            count++;
            if (worlds is null || directory is null) return;
            string key = FormattableString.Invariant($"{type},{request.Settings.MapSize},{request.Seed}");
            int[] land = Enumerable.Range(0, values.Length).Where(landmass.IsLand).ToArray();
            var fields = new (string Name, Func<MantleAdjustmentSample, double> Read)[]
            {
                ("signed", x => x.SignedVertical), ("normalized", x => x.Normalized), ("raw", x => x.Raw),
                ("applied", x => x.Applied), ("previous", x => x.Previous), ("provisional", x => x.Provisional),
                ("difference", x => x.Provisional - x.Previous)
            };
            foreach (var field in fields)
            {
                var data = (field.Name is "signed" or "normalized" ? values.Select(field.Read) : land.Select(i => field.Read(values[i]))).Order().ToArray();
                double Quantile(double p) => data[(int)((data.Length - 1) * p)];
                distributions!.WriteLine(key + "," + field.Name + "," + Csv(data.Length, data[0], Quantile(.05), Quantile(.5), Quantile(.95), data[^1], data.Average()));
            }
            (int Count, int Largest) Regions(int sign)
            {
                var seen = new bool[values.Length];
                var queue = new Queue<int>();
                int regions = 0, largest = 0;
                foreach (int cell in land)
                {
                    if (seen[cell] || Math.Sign(values[cell].Applied) != sign) continue;
                    int size = 0;
                    regions++;
                    seen[cell] = true;
                    queue.Enqueue(cell);
                    while (queue.TryDequeue(out int current))
                    {
                        size++;
                        foreach (int next in graph.Neighbors(current))
                            if (!seen[next] && Math.Sign(values[next].Applied) == sign) { seen[next] = true; queue.Enqueue(next); }
                    }
                    largest = Math.Max(largest, size);
                }
                return (regions, largest);
            }
            var up = Regions(1);
            var down = Regions(-1);
            int edges = 0, seams = 0;
            double sum = 0, max = 0, seamSum = 0, seamMax = 0, priorSum = 0, heightSum = 0;
            foreach (int cell in land)
            foreach (int next in graph.Neighbors(cell))
            {
                if (next <= cell || !landmass.IsLand(next)) continue;
                var a = values[cell]; var b = values[next];
                double delta = Math.Abs(a.Applied - b.Applied);
                edges++; sum += delta; max = Math.Max(max, delta);
                priorSum += Math.Abs(a.Previous - b.Previous);
                heightSum += Math.Abs(a.Provisional - b.Provisional);
                if (Math.Abs(cell % grid.Columns - next % grid.Columns) > 1)
                { seams++; seamSum += delta; seamMax = Math.Max(seamMax, delta); }
            }
            double Share(int sign) => 100d * land.Count(i => Math.Sign(values[i].Applied) == sign) / land.Length;
            var compressed = land.Where(i => tectonics.GetInfluence(i).Compression >= 4).ToArray();
            worlds.WriteLine(key + "," + Csv(land.Length, Share(1), Share(-1), Share(0),
                land.Count(i => values[i].Raw != values[i].Applied), land.Count(i => values[i].Provisional > 99),
                up.Count, up.Largest, down.Count, down.Largest, sum / Math.Max(1, edges), max,
                seamSum / Math.Max(1, seams), seamMax, priorSum / Math.Max(1, edges), heightSum / Math.Max(1, edges),
                compressed.Select(relief.GetContribution).DefaultIfEmpty().Average(),
                compressed.Select(i => Math.Abs(values[i].Applied)).DefaultIfEmpty().Average(), timer.Elapsed.TotalMilliseconds, allocated));
            worlds.Flush();
            distributions!.Flush();
            WriteMaps(grid, landmass, values, fields, key.Replace(',', '-'));
        }

        private void WriteMaps(HexGridData grid, LandmassData landmass, MantleAdjustmentSample[] values,
            (string Name, Func<MantleAdjustmentSample, double> Read)[] fields, string prefix)
        {
            int[] raster = ContinentalBaseDiagnostics.BuildRaster(grid, out int width, out int height);
            gallery.Add($"<h2>{prefix}</h2>");
            foreach (var field in fields)
            {
                if (field.Name == "normalized") continue;
                string name = prefix + "-" + field.Name + ".png";
                var samples = values.Select((value, cell) => landmass.IsOcean(cell) ? double.NaN : field.Read(value)).ToArray();
                ContinentalBaseDiagnostics.WritePng(Path.Combine(directory!, name), width, height, raster, samples, field.Name, value =>
                {
                    var color = double.IsNaN(value) ? ElevationVisualGeometry.Ocean :
                        field.Name is "previous" or "provisional" ? TectonicReliefDisplay.HeightColor(value) : TectonicReliefDisplay.Signed(value, 12);
                    return ((byte)(255 * color.X), (byte)(255 * color.Y), (byte)(255 * color.Z));
                });
                gallery.Add($"<a href='{name}'><img loading='lazy' alt='{field.Name}' src='{name}'></a>");
            }
        }

        private static string Csv(params double[] numbers) =>
            string.Join(',', numbers.Select(x => x.ToString("G17", CultureInfo.InvariantCulture)));

        internal void Complete()
        {
            Require(count == 27, "Incomplete real D1 matrix.");
            Console.WriteLine("D1 MATRIX: 27/27 real worlds; independent per-cell oracle, replay and mismatched inputs PASS.");
        }

        public void Dispose()
        {
            distributions?.Dispose();
            worlds?.Dispose();
            if (directory is not null)
                File.WriteAllText(Path.Combine(directory, "index.html"),
                    "<!doctype html><meta charset='utf-8'><title>D1 Mantle adjustment</title><style>img{width:32%}</style>" +
                    "<h1>D1 Mantle adjustment</h1><p>CPU diagnostics. Signed fields use +/-12. Heights use 0-99. Oceans are blue, neutral land is cream. CSV includes the complete published SignedVertical field distribution.</p>" +
                    string.Join('\n', gallery));
        }
    }
}

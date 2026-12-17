// Measures provisional B3 saturation and regional morphology without changing geographic data.
// Temporary topology tables accelerate graph statistics only; local envelopes use real land paths and open poles.
using System.Globalization;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;
using Evolve.Engine.WorldGeneration.Layers.Landmass;

namespace Evolve.WorldGeneration.Elevation.Checks;

internal sealed class ContinentalBaseCalibrationMetrics
{
    internal readonly HexGridData Grid;
    internal readonly LandmassData Landmass;
    internal readonly int[] Adjacent, LandIds;
    internal readonly Dictionary<int, int[]> Components;
    internal readonly record struct Region(int Component, int Cells);
    internal const string StatisticsHeader = "min,max,mean,sd,p01,p05,p25,p50,p75,p95,p99";

    internal ContinentalBaseCalibrationMetrics(HexGridData grid, LandmassData landmass)
    {
        Grid = grid; Landmass = landmass;
        LandIds = Enumerable.Range(0, grid.CellCount).Where(landmass.IsLand).ToArray();
        Components = LandIds.GroupBy(landmass.GetLandmassId).ToDictionary(g => g.Key, g => g.ToArray());
        Adjacent = new int[grid.CellCount * 6]; Array.Fill(Adjacent, -1);
        for (int id = 0; id < grid.CellCount; id++) for (int direction = 0; direction < 6; direction++)
            if (grid.TryGetNeighbor(id, (HexDirection)direction, out int neighbor)) Adjacent[id * 6 + direction] = neighbor;
    }

    internal sealed record Distribution(double[] Values)
    {
        internal double Mean => Values.Average();
        internal double Sd { get { double mean = Mean; return Math.Sqrt(Values.Average(v => (v - mean) * (v - mean))); } }
        internal double Quantile(double p)
        {
            var sorted = (double[])Values.Clone(); Array.Sort(sorted); double index = (sorted.Length - 1) * p;
            int first = (int)index; return sorted[first] + (sorted[Math.Min(first + 1, sorted.Length - 1)] - sorted[first]) * (index - first);
        }
        internal string Csv
        {
            get
            {
                if (Values.Length == 0) return string.Join(',', Enumerable.Repeat("", 11));
                var sorted = (double[])Values.Clone(); Array.Sort(sorted); double mean = Mean;
                var result = new List<double> { sorted[0], sorted[^1], mean, Sd };
                foreach (double p in new[] { .01, .05, .25, .5, .75, .95, .99 })
                { double at = (sorted.Length - 1) * p; int low = (int)at; result.Add(sorted[low] + (sorted[Math.Min(low + 1, sorted.Length - 1)] - sorted[low]) * (at - low)); }
                return string.Join(',', result.Select(Number));
            }
        }
    }

    internal sealed record Analysis(double[] Height, double[] Raw, int[] Coast, double[] LocalRange, double[] LocalMinimum,
        bool[] Low, bool[] High, bool[] ExactLow, bool[] ExactHigh, bool[] LowRelief, bool[] CoastalPlain, bool[] InteriorPlain,
        bool[] Plateau, bool[] LowRegion, bool[] LowerEnvelope, Region[] LowRegions, Region[] HighRegions,
        Region[] FlatRegions, Region[] CoastalRegions, Region[] InteriorRegions, Region[] PlateauRegions,
        double[] EdgeDifferences, double[] SeamDifferences, int Radius);

    // Repeated graph min/max propagation computes an exact radius-r land-ball envelope in O(r * E).
    // Unlike repeated averaging, min/max are insensitive to duplicate paths and need no per-cell BFS.
    internal (double[] Minimum, double[] Range) LocalEnvelope(double[] heights, int radius)
    {
        var minimum = (double[])heights.Clone(); var maximum = (double[])heights.Clone();
        var nextMin = new double[heights.Length]; var nextMax = new double[heights.Length];
        for (int step = 0; step < radius; step++)
        {
            foreach (int id in LandIds)
            {
                double lo = minimum[id], hi = maximum[id];
                for (int direction = 0; direction < 6; direction++)
                {
                    int neighbor = Adjacent[id * 6 + direction];
                    if (neighbor < 0 || Landmass.IsOcean(neighbor)) continue;
                    lo = Math.Min(lo, minimum[neighbor]); hi = Math.Max(hi, maximum[neighbor]);
                }
                nextMin[id] = lo; nextMax[id] = hi;
            }
            (minimum, nextMin) = (nextMin, minimum); (maximum, nextMax) = (nextMax, maximum);
        }
        var ranges = new double[heights.Length]; foreach (int id in LandIds) ranges[id] = maximum[id] - minimum[id];
        return (minimum, ranges);
    }

    internal Region[] Regions(bool[] mask)
    {
        var seen = new bool[Grid.CellCount]; var queue = new int[LandIds.Length]; var regions = new List<Region>();
        foreach (int start in LandIds)
        {
            if (!mask[start] || seen[start]) continue; int head = 0, tail = 0; queue[tail++] = start; seen[start] = true;
            while (head < tail)
            {
                int id = queue[head++]; for (int d = 0; d < 6; d++)
                {
                    int next = Adjacent[id * 6 + d]; if (next < 0 || !mask[next] || seen[next] || Landmass.IsOcean(next)) continue;
                    seen[next] = true; queue[tail++] = next;
                }
            }
            regions.Add(new(Landmass.GetLandmassId(start), tail));
        }
        return regions.ToArray();
    }

    internal Analysis Analyze(double[] height, double[] raw, int[] coast)
    {
        int n = Grid.CellCount, radius = Math.Max(1, (int)Math.Round(Grid.Rows * ContinentalBaseCalibrationProfiles.RelativeRadius));
        var (localMinimum, localRange) = LocalEnvelope(height, radius);
        bool[] Mask(Func<int, bool> predicate) { var a = new bool[n]; foreach (int id in LandIds) a[id] = predicate(id); return a; }
        var low = Mask(id => raw[id] < 1); var high = Mask(id => raw[id] > 40);
        var exactLow = Mask(id => raw[id] == 1); var exactHigh = Mask(id => raw[id] == 40);
        var flat = Mask(id => localRange[id] <= ContinentalBaseCalibrationProfiles.LowReliefRange);
        var coastal = Mask(id => flat[id] && coast[id] / (double)Grid.Rows <= .02 && height[id] <= 10);
        var interior = Mask(id => flat[id] && coast[id] / (double)Grid.Rows >= .05 && height[id] <= 20);
        var plateau = Mask(id => flat[id] && height[id] >= 25);
        var lowRegion = Mask(id => flat[id] && height[id] <= 15);
        var lower = Mask(id => localRange[id] >= 2 && (height[id] - localMinimum[id]) / localRange[id] <= .25);
        var edges = new List<double>(); var seam = new List<double>();
        foreach (int id in LandIds) for (int direction = 0; direction < 6; direction++)
        {
            int next = Adjacent[id * 6 + direction]; if (next <= id || Landmass.IsOcean(next)) continue;
            double difference = Math.Abs(height[id] - height[next]); edges.Add(difference);
            if (Math.Abs(id % Grid.Columns - next % Grid.Columns) > 1) seam.Add(difference);
        }
        return new(height, raw, coast, localRange, localMinimum, low, high, exactLow, exactHigh, flat, coastal, interior, plateau,
            lowRegion, lower, Regions(low), Regions(high), Regions(flat), Regions(coastal), Regions(interior), Regions(plateau),
            edges.ToArray(), seam.ToArray(), radius);
    }

    internal string SaturationCsv(Analysis a, int[] ids, int component = 0)
    {
        int Count(bool[] mask) => ids.Count(id => mask[id]);
        var low = a.LowRegions.Where(r => component == 0 || r.Component == component).ToArray();
        var high = a.HighRegions.Where(r => component == 0 || r.Component == component).ToArray();
        return string.Join(',', Count(a.Low), Count(a.High), Count(a.ExactLow), Count(a.ExactHigh),
            Number(100d * Count(a.Low) / ids.Length), Number(100d * Count(a.High) / ids.Length), low.Length, high.Length,
            low.Select(r => r.Cells).DefaultIfEmpty().Max(), high.Select(r => r.Cells).DefaultIfEmpty().Max(),
            ids.Count(id => (a.Low[id] || a.High[id]) && a.Coast[id] == 0), ids.Count(id => (a.Low[id] || a.High[id]) && a.Coast[id] > 0));
    }
    internal const string SaturationHeader = "clip_low,clip_high,exact_low,exact_high,clip_low_percent,clip_high_percent,low_regions,high_regions,largest_low,largest_high,clip_coast,clip_interior";

    internal static string Correlation(double[] x, double[] y)
    {
        if (x.Length == 0) return ""; double mx = x.Average(), my = y.Average(), xx = 0, yy = 0, xy = 0;
        for (int i = 0; i < x.Length; i++) { double a = x[i] - mx, b = y[i] - my; xx += a * a; yy += b * b; xy += a * b; }
        return xx == 0 || yy == 0 ? "" : Number(xy / Math.Sqrt(xx * yy));
    }
    internal static int Band(int distance, int rows) => distance == 0 ? 0 : distance / (double)rows switch
    { <= .01 => 1, <= .025 => 2, <= .05 => 3, <= .1 => 4, <= .2 => 5, _ => 6 };
    internal static string Number(double value) => value.ToString("G17", CultureInfo.InvariantCulture);
}

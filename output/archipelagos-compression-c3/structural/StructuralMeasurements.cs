// Measures actual immutable island geometry using physical hex centers and cylindrical distances.
// Reports descriptive shape/branch/strait proxies without inventing geographic acceptance thresholds.
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;
using Evolve.Engine.WorldGeneration.Layers.Landmass;

namespace Evolve.Experimental.Structural;

internal sealed record IslandMeasurement(int Id, int Cells, bool Major, double Elongation, double DiameterArea,
    double Compactness, double CoastHull, double HullDeficit, bool AllColumns, bool SpanOverHalfPeriod);
internal sealed record StructuralMeasurements(int LandCells, double LandPct, int Islands, double LargestShare,
    int MinimumCells, double MedianCells, double P90Cells, int TinyUnder8, double TinyLandShare,
    double ElongationMean, double ElongationMedian, double ElongationP90, double MajorElongationWeighted,
    double MajorElongationMedian, double MajorElongationP90, double DiameterAreaWeighted, double Compactness,
    double CoastHull, double HullDeficit, double ThinArmShare, double ThinChainP90, int NarrowOceanCells,
    int EnclosedOceans, double CompressionEnrichment, IslandMeasurement[] Components)
{
    internal static double Quantile(IEnumerable<double> values, double q)
    {
        double[] sorted = values.Order().ToArray();
        if (sorted.Length == 0) return 0;
        double position = (sorted.Length - 1) * q; int lower = (int)Math.Floor(position), upper = (int)Math.Ceiling(position);
        return sorted[lower] + (position - lower) * (sorted[upper] - sorted[lower]);
    }
    internal static StructuralMeasurements Measure(HexGridData grid, LandmassData data, double[] compression)
    {
        double period = FlatHexGeometry.PeriodWidth(grid.Columns), cellArea = 3 * Math.Sqrt(3) / 2;
        var groups = Enumerable.Range(0, grid.CellCount).Where(data.IsLand).GroupBy(data.GetLandmassId).ToArray();
        var shapes = new List<IslandMeasurement>(); var thin = new bool[grid.CellCount];
        foreach (var group in groups)
        {
            int[] cells = group.ToArray(); var raw = cells.Select(cell => FlatHexGeometry.Center(grid.GetOffset(cell))).ToArray();
            double[] columns = raw.Select(p => (double)p.X).Distinct().Order().ToArray();
            double gap = -1, origin = columns[0];
            for (int i = 0; i < columns.Length; i++)
            {
                double next = i + 1 == columns.Length ? columns[0] + period : columns[i + 1];
                if (next - columns[i] > gap) { gap = next - columns[i]; origin = next % period; }
            }
            var points = raw.Select(p => (X: ((p.X - origin) % period + period) % period, Y: (double)p.Y)).ToArray();
            double x = points.Average(p => p.X), y = points.Average(p => p.Y);
            double xx = points.Average(p => (p.X - x) * (p.X - x)), yy = points.Average(p => (p.Y - y) * (p.Y - y)), xy = points.Average(p => (p.X - x) * (p.Y - y));
            double split = Math.Sqrt((xx - yy) * (xx - yy) + 4 * xy * xy);
            double elongation = Math.Sqrt(((xx + yy + split) / 2 + 5d / 24) / (Math.Max(0, (xx + yy - split) / 2) + 5d / 24));
            // Diameter is exact over the unwrapped physical hex-polygon hull, not between cell centers.
            double maximum = 0;
            var hull = Hull(Hull(points).SelectMany(p => Enumerable.Range(0, 6).Select(i =>
                (p.X + Math.Cos(i * Math.PI / 3), p.Y + Math.Sin(i * Math.PI / 3)))).ToArray());
            double hullArea = 0, hullPerimeter = 0; int outline = 0;
            for (int i = 0; i < hull.Length; i++)
            {
                var a = hull[i]; var b = hull[(i + 1) % hull.Length]; hullArea += a.X * b.Y - a.Y * b.X;
                hullPerimeter += Math.Sqrt((b.X - a.X) * (b.X - a.X) + (b.Y - a.Y) * (b.Y - a.Y));
                for (int j = i + 1; j < hull.Length; j++)
                {
                    double dx = hull[j].X - a.X, dy = hull[j].Y - a.Y;
                    maximum = Math.Max(maximum, dx * dx + dy * dy);
                }
            }
            foreach (int cell in cells)
            {
                int degree = grid.GetNeighbors(cell).Count(data.IsLand);
                thin[cell] = cells.Length >= 64 && degree <= 2;
                for (int direction = 0; direction < 6; direction++)
                    if (!grid.TryGetNeighbor(cell, (HexDirection)direction, out int next) || data.IsOcean(next)) outline++;
            }
            double area = cells.Length * cellArea;
            shapes.Add(new(group.Key, cells.Length, cells.Length >= Math.Ceiling(.01 * data.LandCellCount), elongation,
                Math.Sqrt(maximum) / Math.Sqrt(area), 4 * Math.PI * area / (outline * (double)outline),
                outline / hullPerimeter, 1 - area / (Math.Abs(hullArea) / 2), columns.Length == grid.Columns,
                points.Max(p => p.X) - points.Min(p => p.X) >= period / 2));
        }
        var queue = new Queue<int>(); var seen = new bool[grid.CellCount]; var chains = new List<double>();
        for (int start = 0; start < grid.CellCount; start++)
        {
            if (!thin[start] || seen[start]) continue;
            int count = 0, degreeSum = 0; seen[start] = true; queue.Enqueue(start);
            while (queue.TryDequeue(out int cell))
            {
                count++; foreach (int next in grid.GetNeighbors(cell)) if (thin[next])
                { degreeSum++; if (!seen[next]) { seen[next] = true; queue.Enqueue(next); } }
            }
            if (count >= 2 && degreeSum / 2 == count - 1) chains.Add((count - 1) * Math.Sqrt(3));
        }
        int narrow = 0; var ids = new int[6];
        foreach (int cell in Enumerable.Range(0, grid.CellCount).Where(data.IsOcean))
        {
            int count = 0; foreach (int next in grid.GetNeighbors(cell)) if (data.IsLand(next))
            { int id = data.GetLandmassId(next); if (!ids.AsSpan(0, count).Contains(id)) ids[count++] = id; }
            if (count >= 2) narrow++;
        }
        var oceans = Enumerable.Range(0, grid.CellCount).Where(data.IsOcean).GroupBy(data.GetOceanId).OrderByDescending(group => group.Count()).ToArray();
        int enclosed = oceans.Skip(1).Count(group => group.All(cell => grid.GetOffset(cell).Row > 0 && grid.GetOffset(cell).Row < grid.Rows - 1));
        double Weighted(Func<IslandMeasurement, double> value) => shapes.Sum(s => value(s) * s.Cells) / data.LandCellCount;
        var major = shapes.Where(s => s.Major).ToArray();
        int land = data.LandCellCount;
        return new(land, data.LandCoveragePercentage, shapes.Count, shapes.Max(s => s.Cells) / (double)land,
            shapes.Min(s => s.Cells), Quantile(shapes.Select(s => (double)s.Cells), .5), Quantile(shapes.Select(s => (double)s.Cells), .9),
            shapes.Count(s => s.Cells < 8), shapes.Where(s => s.Cells < 8).Sum(s => s.Cells) / (double)land,
            shapes.Average(s => s.Elongation), Quantile(shapes.Select(s => s.Elongation), .5), Quantile(shapes.Select(s => s.Elongation), .9),
            major.Sum(s => s.Elongation * s.Cells) / major.Sum(s => s.Cells), Quantile(major.Select(s => s.Elongation), .5), Quantile(major.Select(s => s.Elongation), .9),
            Weighted(s => s.DiameterArea), Weighted(s => s.Compactness), Weighted(s => s.CoastHull), Weighted(s => s.HullDeficit),
            thin.Count(value => value) / (double)land, Quantile(chains, .9), narrow, enclosed,
            Enumerable.Range(0, grid.CellCount).Where(data.IsLand).Average(cell => compression[cell]) / compression.Average(), shapes.ToArray());
    }
    private static (double X, double Y)[] Hull((double X, double Y)[] points)
    {
        var sorted = points.Distinct().OrderBy(p => p.X).ThenBy(p => p.Y).ToArray(); if (sorted.Length < 3) return sorted;
        var lower = new List<(double X, double Y)>(); var upper = new List<(double X, double Y)>();
        foreach (var point in sorted) Append(lower, point); foreach (var point in sorted.Reverse()) Append(upper, point);
        lower.RemoveAt(lower.Count - 1); upper.RemoveAt(upper.Count - 1); return lower.Concat(upper).ToArray();
        static void Append(List<(double X, double Y)> list, (double X, double Y) point)
        {
            while (list.Count >= 2)
            { var a = list[^2]; var b = list[^1]; if ((b.X - a.X) * (point.Y - a.Y) - (b.Y - a.Y) * (point.X - a.X) > 0) break; list.RemoveAt(list.Count - 1); }
            list.Add(point);
        }
    }
}

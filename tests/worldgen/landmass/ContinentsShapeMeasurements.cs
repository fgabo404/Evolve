// Measures canonical component geometry independently from continental growth for calibration reports.
// Uses true Grid centers and neighbors; periodic unwrapping affects diagnostics only, never published geography.
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;
using Evolve.Engine.WorldGeneration.Layers.Landmass;

namespace Evolve.WorldGeneration.Landmass.Checks;

internal sealed record ContinentShape(int ComponentId, int Cells, bool Main, int CoastEdges, int OutlineEdges,
    double Compactness, double? Elongation, double HullPerimeter, double OutlineToHullRatio, double HullFill,
    bool AllColumnsOccupied);

internal static class ContinentsShapeMeasurements
{
    internal static ContinentShape[] Measure(HexGridData grid, LandmassData data)
    {
        var result = new List<ContinentShape>();
        var groups = Enumerable.Range(0, grid.CellCount).Where(data.IsLand).GroupBy(data.GetLandmassId);
        double period = FlatHexGeometry.PeriodWidth(grid.Columns);
        foreach (var group in groups)
        {
            int[] cells = group.ToArray();
            var raw = cells.Select(cell => FlatHexGeometry.Center(grid.GetOffset(cell))).ToArray();
            double[] columns = raw.Select(p => (double)p.X).Distinct().Order().ToArray();
            double gap = -1, origin = columns[0];
            for (int i = 0; i < columns.Length; i++)
            {
                double next = i + 1 == columns.Length ? columns[0] + period : columns[i + 1];
                if (next - columns[i] > gap) { gap = next - columns[i]; origin = next % period; }
            }
            // Place the cut in the largest unoccupied longitude interval, avoiding false seam elongation.
            // A component occupying every column has no natural planar cut; report that limitation explicitly.
            var points = raw.Select(p => (X: ((p.X - origin) % period + period) % period, Y: (double)p.Y)).ToArray();
            double meanX = points.Average(p => p.X), meanY = points.Average(p => p.Y);
            double xx = points.Average(p => (p.X - meanX) * (p.X - meanX));
            double yy = points.Average(p => (p.Y - meanY) * (p.Y - meanY));
            double xy = points.Average(p => (p.X - meanX) * (p.Y - meanY));
            double split = Math.Sqrt((xx - yy) * (xx - yy) + 4 * xy * xy);
            double major = (xx + yy + split) / 2, minor = (xx + yy - split) / 2;
            int coast = 0, outline = 0;
            foreach (int cell in cells)
                for (int direction = 0; direction < 6; direction++)
                    if (!grid.TryGetNeighbor(cell, (HexDirection)direction, out int next)) outline++;
                    else if (data.IsOcean(next)) { coast++; outline++; }
            // Convex hull of the true cell polygons, via the hull of centers expanded by six unit corners.
            var hull = Hull(Hull(points).SelectMany(p => Enumerable.Range(0, 6).Select(i =>
                (p.X + Math.Cos(i * Math.PI / 3), p.Y + Math.Sin(i * Math.PI / 3)))).ToArray());
            double hullArea = 0, perimeter = 0;
            for (int i = 0; i < hull.Length; i++)
            {
                var a = hull[i]; var b = hull[(i + 1) % hull.Length];
                hullArea += a.X * b.Y - a.Y * b.X;
                perimeter += Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y));
            }
            hullArea = Math.Abs(hullArea) / 2;
            double area = cells.Length * 3 * Math.Sqrt(3) / 2;
            result.Add(new(group.Key, cells.Length, cells.Length >= Math.Ceiling(data.LandCellCount * new ContinentsProfile().MinimumContinentShare),
                coast, outline, 4 * Math.PI * area / (outline * (double)outline), minor <= 1e-12 ? null : Math.Sqrt(major / minor),
                perimeter, outline / perimeter, area / hullArea, columns.Length == grid.Columns));
        }
        return result.ToArray();
    }

    // Monotone-chain hull is a diagnostic envelope, not a mask or geographic growth constraint.
    private static (double X, double Y)[] Hull((double X, double Y)[] points)
    {
        var sorted = points.Distinct().OrderBy(p => p.X).ThenBy(p => p.Y).ToArray();
        if (sorted.Length < 3) return sorted;
        var lower = new List<(double X, double Y)>(); var upper = new List<(double X, double Y)>();
        foreach (var p in sorted) Append(lower, p);
        foreach (var p in sorted.Reverse()) Append(upper, p);
        lower.RemoveAt(lower.Count - 1); upper.RemoveAt(upper.Count - 1); return lower.Concat(upper).ToArray();
        static void Append(List<(double X, double Y)> list, (double X, double Y) p)
        {
            while (list.Count >= 2)
            {
                var a = list[^2]; var b = list[^1];
                if ((b.X - a.X) * (p.Y - a.Y) - (b.Y - a.Y) * (p.X - a.X) > 0) break;
                list.RemoveAt(list.Count - 1);
            }
            list.Add(p);
        }
    }
}

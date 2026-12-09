// Tracks physical component moments with periodic translations for soft prospective growth costs.
// Does not change Grid topology, cut land, impose shape acceptance thresholds or publish data.
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;

namespace Evolve.Experimental.Structural;

internal readonly record struct ShapeMoments(int Count, double X, double Y, double XX, double YY, double XY)
{
    internal static ShapeMoments Point(double x, double y) => new(1, x, y, x * x, y * y, x * y);
    internal ShapeMoments Combine(ShapeMoments other, double period)
    {
        if (Count == 0) return other;
        if (other.Count == 0) return this;
        double shift = period * Math.Round((X / Count - other.X / other.Count) / period);
        return new(Count + other.Count, X + other.X + shift * other.Count, Y + other.Y,
            XX + other.XX + 2 * shift * other.X + shift * shift * other.Count, YY + other.YY,
            XY + other.XY + shift * other.Y);
    }
    internal (double Major, double Minor) Variance()
    {
        if (Count == 0) return (0, 0);
        double xx = Math.Max(0, XX / Count - X * X / (Count * (double)Count));
        double yy = Math.Max(0, YY / Count - Y * Y / (Count * (double)Count));
        double xy = XY / Count - X * Y / (Count * (double)Count);
        double split = Math.Sqrt((xx - yy) * (xx - yy) + 4 * xy * xy);
        return (Math.Max(0, (xx + yy + split) / 2), Math.Max(0, (xx + yy - split) / 2));
    }
    internal double Penalty()
    {
        var (major, minor) = Variance();
        double elongation = Math.Sqrt((major + 5d / 24) / (minor + 5d / 24));
        double diameterProxy = 4 * Math.Sqrt(major + 5d / 24) / Math.Sqrt(Count * 3 * Math.Sqrt(3) / 2);
        double ramp = 1 - Math.Exp(-Count / 24d);
        double excess = .12 * Math.Pow(Math.Max(0, elongation - 2.4), 2) + .08 * Math.Pow(Math.Max(0, diameterProxy - 1.8), 2);
        return 1 + 2 * Math.Tanh(ramp * excess / 2);
    }
    internal static (double X, double Y) Tangent(HexGridData grid, double[] compression, int source)
    {
        var center = FlatHexGeometry.Center(grid.GetOffset(source)); double period = FlatHexGeometry.PeriodWidth(grid.Columns);
        double gx = 0, gy = 0;
        for (int direction = 0; direction < 6; direction++)
        {
            if (!grid.TryGetNeighbor(source, (HexDirection)direction, out int next)) continue;
            var point = FlatHexGeometry.Center(grid.GetOffset(next)); double dx = point.X - center.X;
            dx -= period * Math.Round(dx / period);
            double difference = compression[next] - compression[source];
            gx += difference * dx; gy += difference * (point.Y - center.Y);
        }
        double length = Math.Sqrt(gx * gx + gy * gy);
        return length > 1e-12 ? (-gy / length, gx / length) : (1, 0);
    }
}

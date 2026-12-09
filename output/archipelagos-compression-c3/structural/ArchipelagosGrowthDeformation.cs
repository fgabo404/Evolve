// Builds finite reciprocal edge costs for coherent deformation of the existing connected front.
// Samples periodic intermediate-scale fields and real compression gradients without changing Grid or published data.
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Landmass;

namespace Evolve.Experimental.Structural;

internal static class ArchipelagosGrowthDeformation
{
    internal static double[] Create(HexGridData grid, double[] compression, double strength, ulong seed, ArchipelagosProfile profile)
    {
        int count = grid.CellCount;
        var warpX = new double[count]; var warpY = new double[count];
        var tensorX = new double[count]; var tensorCross = new double[count]; var tensorY = new double[count];
        var structural = new double[count];
        double maximum = compression.Max(), amplitude = grid.Rows * .045 * strength;
        double period = FlatHexGeometry.PeriodWidth(grid.Columns), unit = Math.Sqrt(3);
        var directions = new (double X, double Y)[] { (0, -1), (unit / 2, -.5), (unit / 2, .5), (0, 1), (-unit / 2, .5), (-unit / 2, -.5) };
        for (int cell = 0; cell < count; cell++)
        {
            var offset = grid.GetOffset(cell); double u = offset.Column, v = offset.Row + .5 * (offset.Column & 1);
            double Noise(double x, double y, int frequency, ulong salt) => PeriodicTectonicNoise.Sample(x, y, grid.Columns, grid.Rows, frequency, seed ^ salt);
            // Continuous domain warping moves cost samples only; hexagons and CellIds remain untouched.
            double dx = amplitude * (.65 * Noise(u, v, 3, 0x61A1UL) + .35 * Noise(u, v, 9, 0x61A2UL));
            double dy = amplitude * (.65 * Noise(u, v, 3, 0x71B1UL) + .35 * Noise(u, v, 9, 0x71B2UL));
            warpX[cell] = 1.5 * dx; warpY[cell] = unit * dy;
            double x = u + dx, y = v + dy;
            double field = .65 * Noise(x, y, 5, 0x81C1UL) + .35 * Noise(x, y, 13, 0x81C2UL);
            structural[cell] = Math.Clamp(Math.Exp(2 * strength * field), .5, 2.5);
            double gx = 0, gy = 0;
            for (int direction = 0; direction < 6; direction++)
                if (grid.TryGetNeighbor(cell, (HexDirection)direction, out int next))
                {
                    double difference = (compression[next] - compression[cell]) / maximum;
                    gx += difference * directions[direction].X; gy += difference * directions[direction].Y;
                }
            double angle = gx * gx + gy * gy > 1e-16 ? Math.Atan2(gx, -gy) : Math.PI * Noise(x, y, 4, 0x91D1UL);
            angle += .5 * strength * Noise(x, y, 7, 0x91D2UL);
            if (profile.AngularVariation > 0) angle += profile.AngularVariation * Noise(x, y, 11, 0xA731UL);
            double parallel = Math.Exp(-.9 * strength);
            if (profile.AnisotropyRetention != 1)
                parallel = 1 / Math.Sqrt(1 + profile.AnisotropyRetention * (1 / (parallel * parallel) - 1));
            double cosine = Math.Cos(angle), sine = Math.Sin(angle), across = 1 / parallel;
            tensorX[cell] = parallel * cosine * cosine + across * sine * sine;
            tensorY[cell] = parallel * sine * sine + across * cosine * cosine;
            tensorCross[cell] = (parallel - across) * cosine * sine;
        }
        // These are transient metric coefficients, not neighbor identities or a second topology.
        // Construct each undirected edge once to guarantee exact reciprocal costs, including the seam.
        var factors = new double[count * 6];
        for (int cell = 0; cell < count; cell++)
            for (int direction = 0; direction < 6; direction++)
            {
                if (!grid.TryGetNeighbor(cell, (HexDirection)direction, out int next) || next < cell) continue;
                var a = FlatHexGeometry.Center(grid.GetOffset(cell)); var b = FlatHexGeometry.Center(grid.GetOffset(next));
                double dx = b.X - a.X; dx -= period * Math.Round(dx / period);
                dx += warpX[next] - warpX[cell]; double dy = b.Y - a.Y + warpY[next] - warpY[cell];
                double Quadratic(int i) => tensorX[i] * dx * dx + 2 * tensorCross[i] * dx * dy + tensorY[i] * dy * dy;
                double length = Math.Sqrt(Math.Max(0, .5 * (Quadratic(cell) + Quadratic(next)))) / unit;
                double factor = Math.Clamp(length, .35, 3.5) * Math.Sqrt(structural[cell] * structural[next]);
                if (!double.IsFinite(factor) || factor <= 0) throw new InvalidOperationException("Invalid coherent growth metric.");
                factors[cell * 6 + direction] = factors[next * 6 + (direction + 3) % 6] = factor;
            }
        return factors;
    }
}

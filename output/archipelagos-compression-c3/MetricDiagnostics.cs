// Checks actual Grid metric anisotropy and the deformation implementation used by the front.
// Uses no published synthetic geography and verifies positive reciprocal costs and periodic sampling.
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;
using Evolve.Experimental.Archipelagos;
internal static class MetricDiagnostics
{
    internal static object Measure(HexGridData grid, TectonicData tectonics)
    {
        int source = grid.GetCellId(new(grid.Columns / 2, grid.Rows / 2)), radius = grid.Rows * 12 / 100;
        var origin = FlatHexGeometry.Center(grid.GetOffset(source));
        var radii = Enumerable.Range(0, grid.CellCount).Where(cell => grid.GetDistance(source, cell) == radius)
            .Select(cell => { var p = FlatHexGeometry.Center(grid.GetOffset(cell)); return Math.Sqrt(Math.Pow(p.X - origin.X, 2) + Math.Pow(p.Y - origin.Y, 2)); }).ToArray();
        double ratio = radii.Max() / radii.Min(), theory = 2 / Math.Sqrt(3);
        if (radii.Length != 6 * radius || Math.Abs(ratio - theory) > 1e-4) throw new Exception("Uniform graph metric ring oracle failed");
        foreach (int center in new[] { source, grid.GetCellId(new(0, grid.Rows / 2)) })
        {
            int[] ring = grid.GetNeighbors(center).ToArray(); var empty = new bool[grid.CellCount];
            var guard = new ProspectiveOceanTopology(grid, empty, cell => cell);
            if (!guard.ClosesPerforation(ring) || guard.ClosesPerforation(ring.Append(center).ToArray())) throw new Exception("Ring/fill topology oracle failed");
            var existing = new bool[grid.CellCount]; existing[ring[0]] = existing[ring[3]] = true;
            if (new ProspectiveOceanTopology(grid, existing, cell => cell).ClosesPerforation(new[] { center })) throw new Exception("Natural merger was rejected");
        }
        var compression = Enumerable.Range(0, grid.CellCount).Select(cell => (double)tectonics.GetInfluence(cell).Compression).ToArray();
        var coefficients = new List<object>();
        foreach (var entry in CalibrationProfiles.All.Where(pair => pair.Value.DeformationStrength > 0))
        {
            var factors = GrowthDeformation.Create(grid, compression, entry.Value.DeformationStrength, 0x71A59UL);
            int edges = 0, seam = 0; double minimum = double.PositiveInfinity, maximum = 0;
            for (int cell = 0; cell < grid.CellCount; cell++) for (int d = 0; d < 6; d++)
                if (grid.TryGetNeighbor(cell, (HexDirection)d, out int next))
                {
                    double factor = factors[cell * 6 + d];
                    if (!double.IsFinite(factor) || factor <= 0 || factor != factors[next * 6 + (d + 3) % 6]) throw new Exception("Invalid reciprocal edge");
                    minimum = Math.Min(minimum, factor); maximum = Math.Max(maximum, factor); edges++;
                    if (Math.Abs(grid.GetOffset(cell).Column - grid.GetOffset(next).Column) > 1) seam++;
                }
            coefficients.Add(new { Profile = entry.Key, DirectedEdges = edges, DirectedSeamEdges = seam, Minimum = minimum, Maximum = maximum, TransientCoefficientBytes = factors.Length * sizeof(double) });
        }
        double periodicError = 0;
        foreach (int frequency in new[] { 3, 4, 5, 7, 9, 13 })
            foreach (double u in new[] { .37, grid.Columns * .3, grid.Columns - .23 })
            {
                double a = PeriodicTectonicNoise.Sample(u, grid.Rows * .41, grid.Columns, grid.Rows, frequency, 0x71A59UL);
                double b = PeriodicTectonicNoise.Sample(u + grid.Columns, grid.Rows * .41, grid.Columns, grid.Rows, frequency, 0x71A59UL);
                periodicError = Math.Max(periodicError, Math.Abs(a - b));
            }
        if (periodicError > 1e-10) throw new Exception("Periodic cost sampling failed");
        return new { Size = grid.Columns + "x" + grid.Rows, Radius = radius, RingCells = radii.Length, ObservedUniformRingRadialRatio = ratio, TheoreticalRatio = theory, PeriodicSamplingMaximumError = periodicError, Coefficients = coefficients };
    }
}

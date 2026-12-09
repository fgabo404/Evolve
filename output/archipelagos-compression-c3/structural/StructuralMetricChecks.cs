// Checks physical shape measurements and periodic component moments against analytic fixtures.
// Uses synthetic data only for diagnostic verification, never as production or experiment geography.
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Landmass;

namespace Evolve.Experimental.Structural;

internal static class StructuralMetricChecks
{
    internal static void Run()
    {
        static void Require(bool value) { if (!value) throw new InvalidOperationException("Structural metric analytic oracle failed."); }
        Require(StructuralMeasurements.Quantile([1, 2, 3, 4], .5) == 2.5 &&
            Math.Abs(StructuralMeasurements.Quantile([1, 2, 3, 4], .9) - 3.7) < 1e-12);
        var grid = new HexGridData(MapSize.Small); int cell = grid.GetCellId(new(50, 50));
        var labels = Enumerable.Repeat(-1, grid.CellCount).ToArray(); labels[cell] = 1;
        var data = LandmassData.FromLayerData(LandmassData.CreateCandidate(grid, labels), grid);
        var measured = StructuralMeasurements.Measure(grid, data, Enumerable.Repeat(1d, grid.CellCount).ToArray());
        double area = 3 * Math.Sqrt(3) / 2;
        Require(Math.Abs(measured.ElongationMean - 1) < 1e-10 && Math.Abs(measured.DiameterAreaWeighted - 2 / Math.Sqrt(area)) < 1e-10 &&
            Math.Abs(measured.Compactness - Math.PI * Math.Sqrt(3) / 6) < 1e-10 && Math.Abs(measured.HullDeficit) < 1e-10);
        var seam = ShapeMoments.Point(299, 4).Combine(ShapeMoments.Point(1, 4), 300).Variance();
        var interior = ShapeMoments.Point(-1, 4).Combine(ShapeMoments.Point(1, 4), 300).Variance();
        Require(Math.Abs(seam.Major - interior.Major) < 1e-10 && Math.Abs(seam.Minor - interior.Minor) < 1e-10);
        Require(Math.Abs(ShapeMoments.Point(0, 0).Combine(ShapeMoments.Point(1, 0), 300).Penalty() -
            ShapeMoments.Point(300, 0).Combine(ShapeMoments.Point(301, 0), 300).Penalty()) < 1e-10);
        Console.WriteLine("PASS structural metrics: regular physical hex, polygon diameter/compactness, seam moments and periodic penalty.");
    }
}

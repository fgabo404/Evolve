// Measures island shapes, component mixing, one-cell straits and open water on the real cylindrical Grid.
// These are descriptive diagnostics, not geographic acceptance thresholds or changes to published data.
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.WorldGeneration.Landmass.Checks;
using Evolve.Experimental.Archipelagos;
internal sealed record ExperimentMeasurements(int Islands, double LargestShare, int MinimumCells, int P25Cells,
    int MedianCells, int P75Cells, int MaximumCells, int TinyUnder8, double CoastToHull, double Compactness,
    double? Elongation, double CompressionEnrichment, double GroupPurity, int MixedComponents,
    int NarrowOceanCells, double OpenOceanShare, int MaximumOceanDistance)
{
    internal static ExperimentMeasurements Measure(HexGridData grid, LandmassData data, ArchipelagosGenerator.Outcome outcome)
    {
        var cells = Enumerable.Range(0, grid.CellCount).Where(data.IsLand).ToArray();
        var components = cells.GroupBy(data.GetLandmassId).ToArray();
        var areas = components.Select(group => group.Count()).Order().ToArray();
        var shapes = ContinentsShapeMeasurements.Measure(grid, data);
        double Weighted(Func<ContinentShape, double> value) => shapes.Sum(shape => value(shape) * shape.Cells) / data.LandCellCount;
        var distance = Enumerable.Repeat(-1, grid.CellCount).ToArray(); var queue = new Queue<int>();
        foreach (int cell in cells) { distance[cell] = 0; queue.Enqueue(cell); }
        while (queue.TryDequeue(out int cell)) for (int direction = 0; direction < 6; direction++)
            if (grid.TryGetNeighbor(cell, (HexDirection)direction, out int next) && distance[next] < 0) { distance[next] = distance[cell] + 1; queue.Enqueue(next); }
        int narrow = 0, open = 0, maxDistance = 0; var labels = new int[6];
        foreach (int cell in Enumerable.Range(0, grid.CellCount).Where(data.IsOcean))
        {
            int count = 0;
            for (int direction = 0; direction < 6; direction++) if (grid.TryGetNeighbor(cell, (HexDirection)direction, out int next) && data.IsLand(next))
            { int id = data.GetLandmassId(next); if (!labels.AsSpan(0, count).Contains(id)) labels[count++] = id; }
            if (count >= 2) narrow++;
            if (distance[cell] >= Math.Ceiling(grid.Rows * .06)) open++;
            maxDistance = Math.Max(maxDistance, distance[cell]);
        }
        double purity = components.Sum(group => group.GroupBy(cell => outcome.GroupOwner[cell]).Max(family => family.Count())) / (double)data.LandCellCount;
        int mixed = components.Count(group => group.Select(cell => outcome.GroupOwner[cell]).Distinct().Skip(1).Any());
        int Quantile(double q) => areas[(int)Math.Floor((areas.Length - 1) * q)];
        return new(areas.Length, areas[^1] / (double)data.LandCellCount, areas[0], Quantile(.25), Quantile(.5), Quantile(.75), areas[^1], areas.Count(area => area < 8),
            Weighted(shape => shape.OutlineToHullRatio), Weighted(shape => shape.Compactness),
            shapes.Where(shape => shape.Elongation.HasValue).Sum(shape => shape.Elongation!.Value * shape.Cells) / shapes.Where(shape => shape.Elongation.HasValue).Sum(shape => shape.Cells),
            cells.Average(cell => outcome.Compression[cell]) / outcome.Compression.Average(), purity, mixed, narrow, open / (double)data.OceanCellCount, maxDistance);
    }
}

// Measures island shapes, component mixing, one-cell straits and open water on the real cylindrical Grid.
// These are descriptive diagnostics, not geographic acceptance thresholds or changes to published data.
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.WorldGeneration.Landmass.Checks;
using Evolve.Experimental.Archipelagos;
using ArchipelagosGenerator = Evolve.Experimental.Archipelagos.ArchipelagosGenerator;
internal sealed record ExperimentMeasurements(int Islands, double LargestShare, int MinimumCells, int P25Cells,
    int MedianCells, int P75Cells, int MaximumCells, int TinyUnder8, double CoastToHull, double Compactness,
    double? Elongation, double CompressionEnrichment, double GroupPurity, int MixedComponents,
    int NarrowOceanCells, double OpenOceanShare, int MaximumOceanDistance,
    double HullDeficit, double ThinArmShare, int ErodedCores, int EnclosedOceanComponents, int SmallEnclosedOceanComponents)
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
        // Add each hexagon's own isotropic area moment (5/24 for radius one), rather
        // than treating a one-cell-wide component as zero-width point masses.
        double period = FlatHexGeometry.PeriodWidth(grid.Columns);
        double Elongation(IGrouping<int, int> component)
        {
            var points = component.Select(cell => FlatHexGeometry.Center(grid.GetOffset(cell))).ToArray();
            double angle = Math.Atan2(points.Sum(p => Math.Sin(p.X * 2 * Math.PI / period)), points.Sum(p => Math.Cos(p.X * 2 * Math.PI / period)));
            double center = angle * period / (2 * Math.PI);
            var positions = points.Select(p => (X: p.X + period * Math.Round((center - p.X) / period), Y: (double)p.Y)).ToArray();
            double x = positions.Average(p => p.X), y = positions.Average(p => p.Y);
            double xx = positions.Average(p => (p.X - x) * (p.X - x)), yy = positions.Average(p => (p.Y - y) * (p.Y - y)), xy = positions.Average(p => (p.X - x) * (p.Y - y));
            double delta = Math.Sqrt((xx - yy) * (xx - yy) + 4 * xy * xy);
            return Math.Sqrt(((xx + yy + delta) / 2 + 5d / 24) / (Math.Max(0, (xx + yy - delta) / 2) + 5d / 24));
        }
        double elongation = components.Sum(component => component.Count() * Elongation(component)) / data.LandCellCount;
        int mixed = components.Count(group => group.Select(cell => outcome.GroupOwner[cell]).Distinct().Skip(1).Any());
        // Diagnostic erosion never changes the generated mask. It exposes thin necks/multiple bodies
        // at a stated scale, instead of treating a greater number of islands as greater naturalness.
        var inland = Enumerable.Repeat(-1, grid.CellCount).ToArray(); queue.Clear();
        foreach (int cell in cells)
            if (grid.GetNeighbors(cell).Any(data.IsOcean)) { inland[cell] = 0; queue.Enqueue(cell); }
        while (queue.TryDequeue(out int cell)) foreach (int next in grid.GetNeighbors(cell))
            if (data.IsLand(next) && inland[next] < 0) { inland[next] = inland[cell] + 1; queue.Enqueue(next); }
        int width = Math.Max(1, (int)Math.Round(grid.Rows * .015)); int cores = 0, thin = 0;
        var seen = new bool[grid.CellCount];
        var componentSizes = components.ToDictionary(group => group.Key, group => group.Count());
        foreach (int cell in cells)
        {
            if (componentSizes[data.GetLandmassId(cell)] >= 64 && grid.GetNeighbors(cell).Count(data.IsLand) <= 2) thin++;
            if (inland[cell] < width || seen[cell]) continue;
            cores++; seen[cell] = true; queue.Enqueue(cell);
            while (queue.TryDequeue(out int current)) foreach (int next in grid.GetNeighbors(current))
                if (data.IsLand(next) && inland[next] >= width && !seen[next]) { seen[next] = true; queue.Enqueue(next); }
        }
        var oceans = Enumerable.Range(0, grid.CellCount).Where(data.IsOcean).GroupBy(data.GetOceanId).OrderByDescending(group => group.Count()).Skip(1).Where(group => group.All(cell => grid.GetOffset(cell).Row > 0 && grid.GetOffset(cell).Row < grid.Rows - 1)).Select(group => group.Count()).ToArray();
        int Quantile(double q) => areas[(int)Math.Floor((areas.Length - 1) * q)];
        return new(areas.Length, areas[^1] / (double)data.LandCellCount, areas[0], Quantile(.25), Quantile(.5), Quantile(.75), areas[^1], areas.Count(area => area < 8),
            Weighted(shape => shape.OutlineToHullRatio), Weighted(shape => shape.Compactness),
            elongation,
            cells.Average(cell => outcome.Compression[cell]) / outcome.Compression.Average(), purity, mixed, narrow, open / (double)data.OceanCellCount, maxDistance,
            Weighted(shape => 1 - shape.HullFill), thin / (double)data.LandCellCount, cores, oceans.Length, oceans.Count(area => area < 8));
    }
}

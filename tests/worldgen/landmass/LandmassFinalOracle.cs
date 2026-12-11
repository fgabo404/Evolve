// Independently traverses real Grid neighbors to audit immutable land/ocean labels, coasts and geographic quotas.
// Compares the actual incremental ocean checker with global flood fills without altering candidate data.
using System.Diagnostics;
using System.Reflection;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Landmass;

namespace Evolve.WorldGeneration.Landmass.Checks;

internal sealed record FinalWorldMetrics(int LandCells, double LandPct, int[] LandAreas, int[] OceanAreas,
    int EnclosedOceans, double GlobalOceanMs, long GlobalOceanBytes, bool IncrementalFullRejects,
    string[] Errors);

internal static class LandmassFinalOracle
{
    internal static int[] Label(HexGridData grid, bool[] land)
    {
        int[] result = new int[grid.CellCount]; var queue = new Queue<int>(); int lands = 0, oceans = 0;
        for (int start = 0; start < result.Length; start++)
        {
            if (result[start] != 0) continue;
            int label = land[start] ? ++lands : --oceans; queue.Enqueue(start); result[start] = label;
            while (queue.TryDequeue(out int cell)) foreach (int next in grid.GetNeighbors(cell))
                if (result[next] == 0 && land[next] == land[start]) { result[next] = label; queue.Enqueue(next); }
        }
        return result;
    }

    // The approved convention permits the largest ocean and any additional component touching a polar row.
    internal static int Enclosed(HexGridData grid, bool[] land)
    {
        var seen = new bool[grid.CellCount]; var queue = new Queue<int>(); var oceans = new List<(int Cells, bool Polar)>();
        for (int start = 0; start < land.Length; start++)
        {
            if (land[start] || seen[start]) continue;
            int cells = 0; bool polar = false; seen[start] = true; queue.Enqueue(start);
            while (queue.TryDequeue(out int cell))
            {
                cells++; int row = grid.GetOffset(cell).Row; polar |= row == 0 || row == grid.Rows - 1;
                foreach (int next in grid.GetNeighbors(cell)) if (!land[next] && !seen[next]) { seen[next] = true; queue.Enqueue(next); }
            }
            oceans.Add((cells, polar));
        }
        return oceans.OrderByDescending(item => item.Cells).Skip(1).Count(item => !item.Polar);
    }

    internal static bool Incremental(HexGridData grid, bool[] initial, IReadOnlyList<int> proposal)
    {
        int[] labels = Label(grid, initial); var roots = new Dictionary<int, int>();
        for (int cell = 0; cell < initial.Length; cell++) if (initial[cell]) roots.TryAdd(labels[cell], cell);
        var type = typeof(ArchipelagosGenerator).Assembly.GetType("Evolve.Engine.WorldGeneration.Layers.Landmass.ArchipelagosOceanTopology")!;
        object checker = Activator.CreateInstance(type, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null,
            [grid, initial, (Func<int, int>)(cell => roots[labels[cell]])], null)!;
        return (bool)type.GetMethod("ClosesPerforation", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(checker, [proposal])!;
    }

    internal static FinalWorldMetrics Measure(HexGridData grid, LayerData<int> buffer, bool incremental)
    {
        var data = LandmassData.FromLayerData(buffer, grid); var land = Enumerable.Range(0, grid.CellCount).Select(data.IsLand).ToArray();
        int[] labels = Label(grid, land); var errors = new List<string>();
        for (int cell = 0; cell < labels.Length; cell++)
        {
            if (buffer[cell + 4] != labels[cell]) errors.Add("Noncanonical/disconnected label at " + cell);
            if (data.IsOcean(cell) == land[cell]) errors.Add("Land/ocean complement at " + cell);
            if (data.IsCoastal(cell) != grid.GetNeighbors(cell).Any(next => land[next] != land[cell])) errors.Add("Incorrect coast at " + cell);
        }
        int[] areas = labels.Where(label => label > 0).GroupBy(label => label).Select(group => group.Count()).OrderDescending().ToArray();
        int[] oceans = labels.Where(label => label < 0).GroupBy(label => label).Select(group => group.Count()).OrderDescending().ToArray();
        if (areas.Length != data.LandmassCount || oceans.Length != data.OceanCount || areas.Sum() != data.LandCellCount) errors.Add("Incorrect aggregates.");
        long allocation = GC.GetAllocatedBytesForCurrentThread(); var timer = Stopwatch.StartNew(); int enclosed = Enclosed(grid, land); timer.Stop();
        allocation = GC.GetAllocatedBytesForCurrentThread() - allocation;
        bool rejects = incremental && Incremental(grid, new bool[grid.CellCount], Enumerable.Range(0, grid.CellCount).Where(cell => land[cell]).ToArray());
        return new(data.LandCellCount, data.LandCoveragePercentage, areas, oceans, enclosed, timer.Elapsed.TotalMilliseconds, allocation, rejects, errors.ToArray());
    }

    internal static string[] GeographicErrors(WorldType type, FinalWorldMetrics metrics, int target)
    {
        var errors = metrics.Errors.ToList(); double coverage = metrics.LandPct;
        switch (type)
        {
            case WorldType.Pangea:
                var p = new PangeaProfile(); double main = metrics.LandAreas.FirstOrDefault() / (double)Math.Max(1, metrics.LandCells);
                if (coverage < p.MinimumLandFraction * 100 || coverage > p.MaximumLandFraction * 100 || main < p.MinimumMainlandShare || main > p.MaximumMainlandShare ||
                    metrics.LandAreas.Count(area => area > metrics.LandCells / 2) != 1) errors.Add("Pangea coverage/mainland/island distribution contract.");
                break;
            case WorldType.Continents:
                var c = new ContinentsProfile(); int cutoff = (int)Math.Ceiling(metrics.LandCells * c.MinimumContinentShare);
                int count = metrics.LandAreas.Count(area => area >= cutoff), small = metrics.LandAreas.Where(area => area < cutoff).Sum();
                if (c.MinimumContinentShare != .10 || coverage < c.MinimumLandFraction * 100 || coverage > c.MaximumLandFraction * 100 ||
                    count < c.MinimumContinents || count > c.MaximumContinents || metrics.LandAreas.Length - count > c.MaximumIslands || small > c.MaximumIslandShare * metrics.LandCells)
                    errors.Add("Continents coverage/mainland/island distribution contract.");
                break;
            case WorldType.Archipelagos:
                var profile = typeof(ArchipelagosGenerator).GetField("profile", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(new ArchipelagosGenerator())!;
                double Value(string name) => (double)profile.GetType().GetProperty(name)!.GetValue(profile)!;
                if (coverage < Value("MinimumLandFraction") * 100 || coverage > Value("MaximumLandFraction") * 100 ||
                    metrics.LandAreas.Any(area => area > Math.Floor(target * Value("MaximumComponentTargetShare"))) || metrics.EnclosedOceans != 0 ||
                    Value("DeformationStrength") != 1.80 || Value("CompressionCostWeight") != 16)
                    errors.Add("Archipelagos coverage/cap/ocean/fixed-profile contract.");
                break;
        }
        return errors.ToArray();
    }

    internal static object[] TopologyFixtures()
    {
        var grid = new HexGridData(MapSize.Small); var rows = new List<object>();
        int center = grid.GetCellId(new(50, 50)); int seam = grid.GetCellId(new(0, 50));
        foreach (int hole in new[] { center, seam, grid.GetCellId(new(50, 0)) })
        {
            int[] ring = grid.GetNeighbors(hole).ToArray();
            foreach (bool fill in new[] { false, true })
            {
                var initial = new bool[grid.CellCount]; int[] proposal = fill ? ring.Append(hole).ToArray() : ring;
                var final = initial.ToArray(); foreach (int cell in proposal) final[cell] = true;
                rows.Add(new { Case = $"ring-{hole}-fill-{fill}", IncrementalRejects = Incremental(grid, initial, proposal), GlobalRejects = Enclosed(grid, final) > 0 });
            }
        }
        foreach (int row in new[] { 0, 1, 50, 98, 99 })
        {
            var initial = new bool[grid.CellCount]; int[] proposal = Enumerable.Range(0, grid.Columns).Select(column => grid.GetCellId(new(column, row))).ToArray();
            var final = initial.ToArray(); foreach (int cell in proposal) final[cell] = true;
            rows.Add(new { Case = "circumference-row-" + row, IncrementalRejects = Incremental(grid, initial, proposal), GlobalRejects = Enclosed(grid, final) > 0 });
        }
        return rows.ToArray();
    }
}

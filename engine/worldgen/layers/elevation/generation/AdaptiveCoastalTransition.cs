// Lowers only adaptive coastal neighborhoods over the unchanged B/T/M/D/P cohort.
// Protects high mountains and raw/published saddle witnesses; CORE still owns final publication.
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;
using Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;

namespace Evolve.Engine.WorldGeneration.Layers.Elevation;

public readonly record struct CoastalTransitionSample(double Previous, double Adjustment, double Provisional,
    int CoastalDistance, double Width, double Roughness, double Compression, double Variation, double Protection);

public sealed class AdaptiveCoastalTransition
{
    public const string AlgorithmRevision = "adaptive-coast-1";
    private readonly HexGridData grid;
    private readonly LandmassData landmass;
    private readonly TectonicData tectonics;
    private readonly ContinentalGeometry geometry;
    private readonly TerrainDetail detail;
    private readonly ExceptionalMountainSystems mountains;
    private readonly ulong broadSeed, regionalSeed;
    private readonly Dictionary<int, double> adjustments = new();
    private readonly Dictionary<int, int> protectedDistances;
    private readonly int protectionRadius;
    public int AffectedCellCount => adjustments.Count;
    public int ProtectedWitnessCellCount => protectedDistances.Count;

    // The full height array is borrowed during construction only; diagnostics retain sparse adjustments.
    internal AdaptiveCoastalTransition(GenerationRequest request, HexGridData grid, TectonicData tectonics,
        LandmassData landmass, ContinentalGeometry geometry, TerrainDetail detail,
        ExceptionalMountainSystems mountains, double[] heights,
        ReadOnlySpan<double> roughness = default, ReadOnlySpan<double> compression = default)
    {
        if (heights.Length != grid.CellCount || heights.Any(h => !double.IsFinite(h) || h < 0))
            throw new ArgumentException("Coastal transition requires finite complete previous heights.");
        if ((!roughness.IsEmpty && roughness.Length != grid.CellCount) || (!compression.IsEmpty && compression.Length != grid.CellCount))
            throw new ArgumentException("Coastal workspaces must match the complete input cohort.");
        this.grid = grid; this.tectonics = tectonics; this.landmass = landmass; this.geometry = geometry;
        this.detail = detail; this.mountains = mountains;
        var random = ElevationGenerator.CreateProcessRandom(request, ElevationProcess.CoastalTransition);
        broadSeed = random.NextUInt64(); regionalSeed = random.NextUInt64();
        protectionRadius = Math.Max(2, grid.Rows / 50);
        protectedDistances = ProtectSaddles(grid, heights, mountains.Summits, protectionRadius);
        for (int cell = 0; cell < heights.Length; cell++)
        {
            if (landmass.IsOcean(cell) != (heights[cell] == 0)) throw new ArgumentException("Coastal inputs disagree with Landmass.");
            if (landmass.IsOcean(cell) || heights[cell] >= 59.5) continue;
            int distance = geometry.GetCoastalDistance(cell);
            if (distance < 0 || distance >= grid.Rows * .061) continue;
            var sample = Calculate(cell, heights[cell], roughness.IsEmpty ? detail.GetRoughness(cell) : roughness[cell],
                compression.IsEmpty ? tectonics.GetInfluence(cell).Compression : compression[cell]);
            if (sample.Adjustment != 0) adjustments.Add(cell, sample.Adjustment);
        }
    }

    public double GetAdjustment(int cell)
    {
        _ = grid.GetOffset(cell);
        return adjustments.GetValueOrDefault(cell);
    }

    public CoastalTransitionSample GetSample(int cell)
    {
        _ = grid.GetOffset(cell);
        var terrain = detail.GetSample(cell);
        double previous = terrain.Provisional + mountains.GetAdjustment(cell);
        var sample = Calculate(cell, previous, terrain.Roughness, tectonics.GetInfluence(cell).Compression);
        return sample with { Adjustment = GetAdjustment(cell), Provisional = previous + GetAdjustment(cell) };
    }

    private CoastalTransitionSample Calculate(int cell, double previous, double roughness, double compression)
    {
        if (landmass.IsOcean(cell)) return new(0, 0, 0, -1, 0, 0, 0, 0, 1);
        int distance = geometry.GetCoastalDistance(cell);
        var center = FlatHexGeometry.Center(grid.GetOffset(cell)); double period = FlatHexGeometry.PeriodWidth(grid.Columns);
        double u = center.X / period, v = center.Y / period;
        double variation = .65 * PeriodicTectonicNoise.Sample(u, v, 1, 1, 2, broadSeed) +
            .35 * PeriodicTectonicNoise.Sample(u, v, 1, 1, 7, regionalSeed);
        double protection = protectedDistances.TryGetValue(cell, out int steps) ? 1 - Smooth((double)steps / protectionRadius) : 0;
        var component = geometry.GetComponent(landmass.GetLandmassId(cell));
        var evaluated = Evaluate(previous, distance, roughness, compression, grid.Rows, component.CellCount, variation, protection);
        return new(previous, evaluated.Adjustment, previous + evaluated.Adjustment, distance, evaluated.Width,
            roughness, compression, variation, protection);
    }

    // Smooth compact support varies spatially and by component extent; no quotas or post-quantization edits.
    internal static (double Adjustment, double Width) Evaluate(double previous, int distance, double roughness,
        double compression, int rows, int componentCells, double variation, double protection)
    {
        if (!double.IsFinite(previous) || previous < 0 || !double.IsFinite(roughness) || roughness < 0 ||
            !double.IsFinite(compression) || compression < 0 || !double.IsFinite(variation) || variation is < -1 or > 1 ||
            !double.IsFinite(protection) || protection is < 0 or > 1 || rows <= 0 || componentCells <= 0)
            throw new ArgumentException("Invalid adaptive coastal sample.");
        double noise = .5 + .5 * variation;
        double extent = .4 + .6 * Math.Min(1, Math.Sqrt(componentCells) / rows);
        double width = Math.Max(1.25, rows * .045 * extent * (.65 + .7 * noise));
        if (distance < 0 || distance >= width || previous >= 59.5 || previous <= 1) return (0, width);
        double rugged = .25 * Math.Clamp(previous / 50, 0, 1) + .45 * Math.Clamp(roughness / 14, 0, 1) +
            .30 * compression / (1 + compression);
        double rocky = Smooth((rugged - .20) / .5);
        double cliff = Smooth((rugged - .7) / .3) * Smooth((variation - .1) / .5);
        double shore = Math.Min(previous, 1.1 + 1.8 * noise + 5 * rocky + 20 * cliff);
        double weight = (1 - Smooth(distance / width)) * Smooth((59.5 - previous) / 19.5) * (1 - protection);
        return ((shore - previous) * weight, width);
    }

    private static double Smooth(double value) { double t = Math.Clamp(value, 0, 1); return t * t * (3 - 2 * t); }

    // Lowering cannot raise a saddle. An unchanged path to an elder summit proves its lower bound too.
    // Preserve witnesses in both double and quantized terrain, then soften their surroundings locally.
    internal static Dictionary<int, int> ProtectSaddles(HexGridData grid, double[] heights,
        IReadOnlyList<ExceptionalSummit> summits, int radius)
    {
        var result = new Dictionary<int, int>();
        if (!summits.Any(s => s.FinalSaddle > 0 || s.PublishedSaddle > 0)) return result;
        var parents = new int[heights.Length]; var queue = new int[heights.Length];
        double Height(int cell, bool integer) => integer ? ElevationGenerator.Quantize(heights[cell], heights[cell] == 0) : heights[cell];
        void Witness(int peak, double saddle, bool integer)
        {
            if (saddle <= 0) return;
            double height = Height(peak, integer);
            Array.Fill(parents, -1); int head = 0, tail = 1, representative = peak;
            queue[0] = peak; parents[peak] = peak;
            while (head < tail)
            {
                int cell = queue[head++]; representative = Math.Min(representative, cell);
                for (int d = 0; d < 6; d++)
                    if (grid.TryGetNeighbor(cell, (HexDirection)d, out int next) && parents[next] < 0 && Height(next, integer) == height)
                    { parents[next] = cell; queue[tail++] = next; }
            }
            if (!integer) representative = peak;
            Array.Fill(parents, -1); head = 0; tail = 1; queue[0] = representative; parents[representative] = representative;
            while (head < tail)
            {
                int cell = queue[head++]; double current = Height(cell, integer);
                if (current > height || current == height && cell < representative)
                {
                    while (true) { result[cell] = 0; if (parents[cell] == cell) break; cell = parents[cell]; }
                    return;
                }
                for (int d = 0; d < 6; d++)
                    if (grid.TryGetNeighbor(cell, (HexDirection)d, out int next) && parents[next] < 0 && Height(next, integer) >= saddle)
                    { parents[next] = cell; queue[tail++] = next; }
            }
            throw new ArgumentException("Exceptional summit has no valid coastal-protection saddle witness.");
        }
        foreach (var summit in summits) { Witness(summit.CellId, summit.FinalSaddle, false); Witness(summit.CellId, summit.PublishedSaddle, true); }
        var pending = new Queue<int>(result.Keys);
        while (pending.TryDequeue(out int cell))
        {
            int distance = result[cell]; if (distance >= radius) continue;
            for (int d = 0; d < 6; d++)
                if (grid.TryGetNeighbor(cell, (HexDirection)d, out int next) && heights[next] > 0 && result.TryAdd(next, distance + 1)) pending.Enqueue(next);
        }
        return result;
    }
}

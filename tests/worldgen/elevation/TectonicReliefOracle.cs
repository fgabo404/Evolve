// Independently reconstructs C1/C2 geometry, Gaussian provenance, noise, terms and signed composition.
// Uses an explicit offset graph, priority-ordered shortest paths and the independently implemented B3 lattice oracle.
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;
using Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;

namespace Evolve.WorldGeneration.Elevation.Checks;

internal sealed class TectonicReliefOracle
{
    internal readonly record struct Guide(int Edge, int Distance);
    internal readonly record struct Terms(double Uplift, double Rift, double Shoulder, double Shear)
    { internal double Raw => Uplift + (Shoulder - Rift) + Shear; }
    internal readonly record struct Result(Terms Terms, double Applied, double Height);
    private readonly HexGridData grid;
    private readonly int[] anyDistance;
    private readonly TectonicBoundary[] edges;
    private readonly int[] neighbors;
    private readonly Guide[][] nearest, dominant;
    private readonly float[][] reconstructed;
    private readonly ulong broadSeed, regionalSeed;
    internal int Reach { get; }

    internal TectonicReliefOracle(HexGridData grid, TectonicData data, long seed)
        : this(grid, Enumerable.Range(0, data.BoundaryCount).Select(data.GetBoundary).ToArray(), data.DynamicsProfile.Radius, data.DynamicsProfile.Cutoff, seed) { }

    internal TectonicReliefOracle(HexGridData grid, IReadOnlyList<TectonicBoundary> boundaries, float radius, float cutoff, long seed)
    {
        this.grid = grid; edges = boundaries.ToArray();
        neighbors = new int[grid.CellCount * 6]; Array.Fill(neighbors, -1);
        for (int id = 0; id < grid.CellCount; id++)
        {
            int c = id % grid.Columns, r = id / grid.Columns, p = c & 1, k = 0;
            Add(c, r - 1); Add(c, r + 1); Add(c - 1, r + p - 1); Add(c - 1, r + p); Add(c + 1, r + p - 1); Add(c + 1, r + p);
            void Add(int col, int row) { if (row >= 0 && row < grid.Rows) neighbors[id * 6 + k] = row * grid.Columns + (col + grid.Columns) % grid.Columns; k++; }
        }
        anyDistance = Enumerable.Repeat(int.MaxValue, grid.CellCount).ToArray();
        var all = new PriorityQueue<int, int>();
        foreach (var edge in edges) foreach (int cell in new[] { edge.FirstCellId, edge.SecondCellId })
            if (anyDistance[cell] != 0) { anyDistance[cell] = 0; all.Enqueue(cell, 0); }
        while (all.TryDequeue(out int cell, out int distance))
        {
            if (distance != anyDistance[cell]) continue;
            for (int k = 0; k < 6; k++)
            {
                int next = neighbors[cell * 6 + k]; if (next < 0 || anyDistance[next] <= distance + 1) continue;
                anyDistance[next] = distance + 1; all.Enqueue(next, distance + 1);
            }
        }
        Reach = (int)Math.Ceiling((double)radius * cutoff);
        nearest = new Guide[3][]; dominant = new Guide[3][]; reconstructed = new float[3][];
        var sourceEdges = new int[3][]; var sourceValues = new float[3][];
        for (int channel = 0; channel < 3; channel++)
        {
            nearest[channel] = Enumerable.Repeat(new Guide(-1, -1), grid.CellCount).ToArray();
            dominant[channel] = Enumerable.Repeat(new Guide(-1, -1), grid.CellCount).ToArray();
            reconstructed[channel] = new float[grid.CellCount];
            sourceEdges[channel] = Enumerable.Repeat(-1, grid.CellCount).ToArray(); sourceValues[channel] = new float[grid.CellCount];
            var activeSeeds = new int[grid.CellCount]; Array.Fill(activeSeeds, -1);
            for (int edge = 0; edge < edges.Length; edge++)
            {
                float amplitude = Amplitude(edges[edge], channel);
                if (amplitude == 0) continue;
                foreach (int cell in new[] { edges[edge].FirstCellId, edges[edge].SecondCellId })
                {
                    if (amplitude > sourceValues[channel][cell]) { sourceEdges[channel][cell] = edge; sourceValues[channel][cell] = amplitude; }
                    int previous = activeSeeds[cell];
                    if (edges[edge].Kind != TectonicInteractionKind.Quiet && (previous < 0 || amplitude > Amplitude(edges[previous], channel))) activeSeeds[cell] = edge;
                }
            }
            // Dijkstra keys resolve equal-distance ownership by canonical seed-cell ID, independently of BFS queue order.
            var roots = Enumerable.Repeat(int.MaxValue, grid.CellCount).ToArray();
            var queue = new PriorityQueue<(int Cell, int Root, int Distance), (int Distance, int Root)>();
            for (int cell = 0; cell < grid.CellCount; cell++) if (activeSeeds[cell] >= 0)
            { nearest[channel][cell] = new(activeSeeds[cell], 0); roots[cell] = cell; queue.Enqueue((cell, cell, 0), (0, cell)); }
            while (queue.TryDequeue(out var step, out _))
            {
                if (nearest[channel][step.Cell].Distance != step.Distance || roots[step.Cell] != step.Root || step.Distance == Reach) continue;
                for (int k = 0; k < 6; k++)
                {
                    int next = neighbors[step.Cell * 6 + k]; if (next < 0) continue;
                    int distance = step.Distance + 1; var old = nearest[channel][next];
                    if (old.Edge >= 0 && (old.Distance < distance || old.Distance == distance && roots[next] <= step.Root)) continue;
                    nearest[channel][next] = new(activeSeeds[step.Root], distance); roots[next] = step.Root;
                    queue.Enqueue((next, step.Root, distance), (distance, step.Root));
                }
            }
        }
        // Reconstruct winning Gaussian sources only in this diagnostic oracle, sharing one traversal across channels.
        int[] visited = new int[grid.CellCount], distances = new int[grid.CellCount], pending = new int[grid.CellCount];
        var weights = Enumerable.Range(0, Reach + 1).Select(d => (float)Math.Exp(-Math.Pow(d / (double)radius, 2))).ToArray();
        for (int source = 0; source < grid.CellCount; source++)
        {
            if (sourceValues.All(channel => channel[source] == 0)) continue;
            int stamp = source + 1, head = 0, tail = 1; pending[0] = source; visited[source] = stamp; distances[source] = 0;
            while (head < tail)
            {
                int cell = pending[head++], distance = distances[cell];
                for (int channel = 0; channel < 3; channel++)
                {
                    float candidate = sourceValues[channel][source] * weights[distance];
                    if (candidate > reconstructed[channel][cell])
                    { reconstructed[channel][cell] = candidate; dominant[channel][cell] = new(sourceEdges[channel][source], distance); }
                }
                if (distance == Reach) continue;
                for (int k = 0; k < 6; k++)
                {
                    int next = neighbors[cell * 6 + k]; if (next < 0 || visited[next] == stamp) continue;
                    visited[next] = stamp; distances[next] = distance + 1; pending[tail++] = next;
                }
            }
        }
        unchecked
        {
            ulong state = Mix((ulong)seed + 0x9E3779B97F4A7C15UL * ((ulong)GenerationStage.Elevation + 1)) ^ 0x3154434554564C45UL;
            broadSeed = Mix(state + 0x9E3779B97F4A7C15UL); regionalSeed = Mix(state + 2UL * 0x9E3779B97F4A7C15UL);
        }
    }
    private static ulong Mix(ulong x)
    { unchecked { x = (x ^ (x >> 30)) * 0xBF58476D1CE4E5B9UL; x = (x ^ (x >> 27)) * 0x94D049BB133111EBUL; return x ^ (x >> 31); } }
    private static float Amplitude(TectonicBoundary edge, int channel) => channel == 0 ? Math.Max(0, -edge.SignedNormal) : channel == 1 ? Math.Max(0, edge.SignedNormal) : Math.Abs(edge.SignedTangent);
    internal Guide GetGuide(int cell, int channel, bool weighted = false) => (weighted ? dominant : nearest)[channel][cell];
    internal float Reconstructed(int cell, int channel) => reconstructed[channel][cell];
    internal TectonicCellInfluence Field(int cell) => new((uint)anyDistance[cell], reconstructed[0][cell], reconstructed[1][cell], reconstructed[2][cell]);
    internal IEnumerable<int> Neighbors(int cell) { for (int k = 0; k < 6; k++) if (neighbors[cell * 6 + k] >= 0) yield return neighbors[cell * 6 + k]; }
    internal (double X, double Y) Normal(int edge)
    {
        var b = edges[edge]; int ca = b.FirstCellId % grid.Columns, cb = b.SecondCellId % grid.Columns;
        double dx = 1.5 * (cb - ca), period = 1.5 * grid.Columns;
        if (dx > period / 2) dx -= period; if (dx < -period / 2) dx += period;
        double dy = (double)(float)(Math.Sqrt(3) * (b.SecondCellId / grid.Columns + .5 * (cb & 1) + .5)) - (float)(Math.Sqrt(3) * (b.FirstCellId / grid.Columns + .5 * (ca & 1) + .5));
        double length = Math.Sqrt(dx * dx + dy * dy); return (dx / length, dy / length);
    }

    internal Result Evaluate(int cell, TectonicReliefProfile profile, double baseHeight, bool weighted = false, int orientationOverride = -1, int orientationChannel = -1, int weightedChannel = -1)
    {
        if (baseHeight == 0) return default;
        var field = Field(cell); var p = profile.Parameters;
        ReadOnlySpan<double> amplitudes = [field.Compression, field.Extension, field.Shear];
        double uplift = 0, rift = 0, shoulder = 0, shear = 0;
        for (int channel = 0; channel < 3; channel++)
        {
            var guide = GetGuide(cell, channel, weighted && (weightedChannel < 0 || weightedChannel == channel)); if (guide.Edge < 0) continue;
            var normal = Normal(orientationOverride >= 0 && (orientationChannel < 0 || orientationChannel == channel) ? orientationOverride : guide.Edge);
            double u = (1 + 1.5 * (cell % grid.Columns)) / (1.5 * grid.Columns);
            double v = (float)(Math.Sqrt(3) * (cell / grid.Columns + .5 * (cell % grid.Columns & 1) + .5)) / (Math.Sqrt(3) * (grid.Rows + .5));
            double ox = -normal.Y * .015 * grid.Rows * Math.Sqrt(3) / (1.5 * grid.Columns);
            double oy = normal.X * .015 * grid.Rows / (grid.Rows + .5);
            double broad = (.5 * ContinentalBaseOracle.Noise(u, v, 3, broadSeed) +
                .25 * (ContinentalBaseOracle.Noise(u + ox, v + oy, 3, broadSeed) + ContinentalBaseOracle.Noise(u - ox, v - oy, 3, broadSeed)));
            double regional = ContinentalBaseOracle.Noise(u, v, 11, regionalSeed);
            double distance = guide.Distance + guide.Distance * (p.WidthBroad * broad + p.WidthRegional * regional);
            double core = Math.Max(.75, grid.Rows * profile.CoreWidth), foot = Math.Max(1.5, grid.Rows * profile.FoothillWidth), width = Math.Max(2, grid.Rows * profile.RegionalWidth);
            double strength = amplitudes[channel] == 0 ? 0 : 1 / (1 + 8 / amplitudes[channel]);
            double G(double w) => Math.Exp(-distance * distance / (w * w));
            double longitudinal = 1 + p.LongitudinalBroad * broad + p.LongitudinalRegional * regional;
            if (channel == 0)
            {
                double regionalEnvelope = Math.Exp(-(double)field.DistanceToBoundary * field.DistanceToBoundary / (width * width));
                uplift = p.Uplift * longitudinal * regionalEnvelope * (p.CoreWeight * strength * G(core) *
                    (1 + p.CrestVariation * (.6 * regional + .4 * broad)) + p.FoothillWeight * Math.Sqrt(strength) * G(foot) + p.RegionalWeight * Math.Pow(strength, .25) * G(width));
            }
            if (channel == 1)
            {
                rift = p.Rift * strength * longitudinal * G(core);
                double side = distance * distance / (foot * foot); shoulder = p.Shoulder * Math.Sqrt(strength) * side * Math.Exp(1 - side);
            }
            if (channel == 2) shear = p.Shear * strength * regional * G(foot);
        }
        var terms = new Terms(uplift, rift, shoulder, shear);
        double applied = terms.Raw < 1 - baseHeight ? 1 - baseHeight : terms.Raw;
        return new(terms, applied, baseHeight + applied);
    }
}

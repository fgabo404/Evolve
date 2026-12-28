// Adds deterministic sparse mountain envelopes to existing natural summits without changing B/T/M/D or world geography.
// Uses topographic saddles, published compression guides and terrain-following graph costs; overlapping uplift takes the maximum.
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;
namespace Evolve.Engine.WorldGeneration.Layers.Elevation;

public readonly record struct ExceptionalSummit(int CellId, int Rank, int TargetHeight,
    double PreviousHeight, double PreviousSaddle, double PreviousProminence, double FinalSaddle, double FinalProminence);

public sealed class ExceptionalMountainSystems
{
    public const int ConceptualMetersPerUnit = 40;
    private readonly TerrainDetail detail;
    private readonly int cellCount;
    private readonly Dictionary<int, double> adjustments;
    public IReadOnlyList<ExceptionalSummit> Summits { get; }
    public int AffectedCellCount => adjustments.Count;

    internal ExceptionalMountainSystems(GenerationRequest request, HexGridData grid, TectonicData tectonics,
        LandmassData landmass, TerrainDetail detail, TectonicRelief relief)
    {
        this.detail = detail; cellCount = grid.CellCount;
        var previous = Enumerable.Range(0, cellCount).Select(i => detail.GetSample(i).Provisional).ToArray();
        var saddles = MountainProminence.Saddles(grid, previous);
        var random = ElevationGenerator.CreateProcessRandom(request, ElevationProcess.ExceptionalMountains);
        int count = request.Settings.MapSize switch
        {
            MapSize.Small => 1, MapSize.Medium => 1 + (int)(random.NextUInt64() % 2),
            MapSize.Large => 2 + (int)(random.NextUInt64() % 2), _ => throw new ArgumentOutOfRangeException(nameof(request))
        };
        // Candidates are existing local maxima, never invented locations or points spaced by an arbitrary minimum distance.
        bool Maximum(int cell, double[] heights)
        {
            for (int d = 0; d < 6; d++) if (grid.TryGetNeighbor(cell, (HexDirection)d, out int next) &&
                (heights[next] > heights[cell] || heights[next] == heights[cell] && next < cell)) return false;
            return true;
        }
        var candidates = Enumerable.Range(0, cellCount)
            .Where(i => landmass.IsLand(i) && previous[i] >= 8 && previous[i] - saddles[i] >= .5 && Maximum(i, previous))
            .Select(i => (Cell: i, Score: .55 * Strength(tectonics.GetInfluence(i).Compression) +
                .30 * previous[i] / 99 + .15 * Math.Min(1, (previous[i] - saddles[i]) / 20) +
                .025 * ((random.NextUInt64() >> 11) * (1d / (1UL << 53)))))
            .OrderByDescending(x => x.Score).ThenBy(x => x.Cell).ToArray();
        var uplift = new double[cellCount]; var current = previous.ToArray();
        var selected = new List<ExceptionalSummit>();
        double[] distances = new double[cellCount];
        for (int rank = 0; rank < count; rank++)
        {
            int low = rank == 0 ? 88 : rank == 1 ? 78 : 70, high = rank == 0 ? 99 : rank == 1 ? 87 : 77;
            int target = low + (int)(random.NextUInt64() % (ulong)(high - low + 1));
            bool accepted = false;
            foreach (var candidate in candidates)
            {
                int peak = candidate.Cell;
                if (selected.Any(s => s.CellId == peak) || current[peak] >= target - 1) continue;
                // Width responds continuously to existing terrain: smooth elevated regions can form broad systems.
                double roughness = detail.GetSample(peak).Roughness;
                double radius = grid.Rows * (.065 + .025 / (1 + roughness));
                Array.Fill(distances, double.PositiveInfinity); distances[peak] = 0;
                var queue = new PriorityQueue<int, (double Cost, int Cell)>(); queue.Enqueue(peak, (0, peak));
                var proposed = new Dictionary<int, double>();
                while (queue.TryDequeue(out int cell, out var priority))
                {
                    double distance = priority.Cost;
                    if (distance != distances[cell] || distance >= radius) continue;
                    double t = distance / radius;
                    // Compact C2 envelope has zero boundary value/slope; terrain modulation prevents a perfect radial cone.
                    double envelope = Math.Pow(1 - t, 4) * (1 + 4 * t);
                    double shape = Math.Clamp(.65 + .35 * previous[cell] / previous[peak], .35, 1);
                    double p = Math.Max(0, target - previous[cell]) * envelope * shape;
                    if (p > uplift[cell]) proposed[cell] = p;
                    for (int d = 0; d < 6; d++)
                    {
                        if (!grid.TryGetNeighbor(cell, (HexDirection)d, out int next) || landmass.IsOcean(next)) continue;
                        var guide = relief.Geometry.GetGuide(cell, 0);
                        double across = 0;
                        if (guide.BoundaryIndex >= 0)
                        {
                            var normal = relief.Geometry.GetBoundary(guide.BoundaryIndex).Normal;
                            var a = FlatHexGeometry.Center(grid.GetOffset(cell)); var b = FlatHexGeometry.Center(grid.GetOffset(next));
                            double dx = b.X - a.X, period = FlatHexGeometry.PeriodWidth(grid.Columns);
                            dx -= Math.Round(dx / period) * period; double dy = b.Y - a.Y;
                            across = (dx * normal.X + dy * normal.Y) / Math.Sqrt(dx * dx + dy * dy);
                        }
                        double anisotropy = 1 + 2 * roughness / (roughness + 2) * across * across;
                        double cost = (.65 + .35 * anisotropy) * (1 - .3 * Strength(tectonics.GetInfluence(next).Compression)) *
                            (1 + .025 * Math.Abs(previous[cell] - previous[next]));
                        double nextDistance = distance + cost;
                        if (nextDistance < distances[next] && nextDistance < radius)
                        { distances[next] = nextDistance; queue.Enqueue(next, (nextDistance, next)); }
                    }
                }
                // A candidate must remain a distinct peak after blending, with an actual saddle and positive prominence.
                foreach (var item in proposed) current[item.Key] = previous[item.Key] + item.Value;
                var finalSaddles = MountainProminence.Saddles(grid, current);
                bool valid = Maximum(peak, current) && current[peak] - finalSaddles[peak] >= 1 &&
                    selected.All(s => Maximum(s.CellId, current) && current[s.CellId] - finalSaddles[s.CellId] >= 1);
                if (!valid) { foreach (var item in proposed) current[item.Key] = previous[item.Key] + uplift[item.Key]; continue; }
                foreach (var item in proposed) uplift[item.Key] = item.Value;
                selected.Add(new(peak, rank + 1, target, previous[peak], saddles[peak], previous[peak] - saddles[peak], 0, 0));
                accepted = true; break;
            }
            if (!accepted) throw new InvalidOperationException("Exceptional mountain selection has insufficient distinct natural summits.");
        }
        var finalKeys = MountainProminence.Saddles(grid, current);
        Summits = Array.AsReadOnly(selected.Select(s => s with { FinalSaddle = finalKeys[s.CellId],
            FinalProminence = current[s.CellId] - finalKeys[s.CellId] }).ToArray());
        adjustments = Enumerable.Range(0, cellCount).Where(i => uplift[i] > 0).ToDictionary(i => i, i => uplift[i]);
    }

    private static double Strength(double value) => value / (value + 8);
    public double GetAdjustment(int cell)
    {
        if ((uint)cell >= (uint)cellCount) throw new ArgumentOutOfRangeException(nameof(cell));
        return adjustments.GetValueOrDefault(cell);
    }
    public double GetPreviousHeight(int cell) => detail.GetSample(cell).Provisional;
    public double GetAdjustedHeight(int cell) => GetPreviousHeight(cell) + GetAdjustment(cell);
}

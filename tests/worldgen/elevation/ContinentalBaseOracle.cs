// Reconstructs B3 geography, ELVBASE1 noise and every composition term independently of production composition.
// Uses an explicit offset graph, Dijkstra, independently counted areas and bilinear lattice weights as a test oracle.
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Elevation;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Landmass;

namespace Evolve.WorldGeneration.Elevation.Checks;

internal sealed class ContinentalBaseOracle
{
    internal const double FieldTolerance = 4e-13;
    internal const double HeightTolerance = 2e-11;
    private readonly HexGridData grid;
    private readonly LandmassData landmass;
    private readonly ulong primarySeed, secondarySeed;
    internal int[] Distances { get; }
    internal int[] Areas { get; }
    internal readonly record struct Terms(double Initial, double Coastal, double Geometry, double Primary,
        double Secondary, double Raw, double Final, double PrimarySignal, double SecondarySignal);

    internal ContinentalBaseOracle(HexGridData grid, LandmassData landmass, long rootSeed)
    {
        this.grid = grid; this.landmass = landmass;
        Areas = new int[landmass.LandmassCount + 1];
        Distances = Enumerable.Repeat(int.MaxValue, grid.CellCount).ToArray();
        var pending = new PriorityQueue<int, int>();
        for (int id = 0; id < grid.CellCount; id++)
        {
            int component = landmass.GetLandmassId(id);
            if (component == 0) { Distances[id] = -1; continue; }
            Areas[component]++;
            if (Neighbors(grid, id).Any(landmass.IsOcean)) { Distances[id] = 0; pending.Enqueue(id, 0); }
        }
        while (pending.TryDequeue(out int id, out int distance))
        {
            if (Distances[id] != distance) continue;
            foreach (int other in Neighbors(grid, id))
                if (landmass.GetLandmassId(id) == landmass.GetLandmassId(other) && Distances[other] > distance + 1)
                { Distances[other] = distance + 1; pending.Enqueue(other, distance + 1); }
        }
        if (Distances.Contains(int.MaxValue)) throw new ArgumentException("Independent oracle found coastless land.");
        (primarySeed, secondarySeed) = Seeds(rootSeed);
    }

    // Avoid the productive stream factory and PRNG implementation when checking the two exact domain words.
    internal static (ulong Primary, ulong Secondary) Seeds(long seed)
    {
        unchecked
        {
            ulong state = Mix((ulong)seed + 0x9E3779B97F4A7C15UL * ((ulong)GenerationStage.Elevation + 1)) ^ 0x3145534142564C45UL;
            return (Mix(state + 0x9E3779B97F4A7C15UL), Mix(state + 2UL * 0x9E3779B97F4A7C15UL));
        }
    }
    private static ulong Mix(ulong x)
    {
        unchecked { x = (x ^ (x >> 30)) * 0xBF58476D1CE4E5B9UL; x = (x ^ (x >> 27)) * 0x94D049BB133111EBUL; return x ^ (x >> 31); }
    }

    internal Terms Evaluate(int id, ElevationProfile profile)
    {
        // Independently derive normalized physical centers rather than calling the productive coordinate sampler.
        double x = (1 + 1.5 * (id % grid.Columns)) / (1.5 * grid.Columns);
        double y = (id / grid.Columns + .5 * (id % grid.Columns % 2) + .5) / (grid.Rows + .5);
        var signal = Fields(x, y, profile, primarySeed, secondarySeed);
        if (landmass.IsOcean(id)) return new(0, 0, 0, 0, 0, 0, 0, signal.Primary, signal.Secondary);
        double distance = Distances[id] / (double)grid.Rows;
        double scale = Math.Sqrt(Areas[landmass.GetLandmassId(id)] / (double)grid.CellCount);
        double coast = -profile.CoastalAmplitude * Math.Exp(-distance / profile.CoastalDecayScale);
        // Algebraically equivalent, differently factored area conditioning checks the productive ratio/sign.
        double geometry = profile.ComponentAmplitude * (scale - profile.ComponentScale) / (scale + profile.ComponentScale);
        double primary = profile.PrimaryAmplitude * signal.Primary, secondary = profile.SecondaryAmplitude * signal.Secondary;
        double raw = profile.InitialLevel + coast + geometry + primary + secondary;
        double final = raw < 1 ? 1 : raw > 40 ? 40 : raw;
        return new(profile.InitialLevel, coast, geometry, primary, secondary, raw, final, signal.Primary, signal.Secondary);
    }

    internal static (double Primary, double Secondary) Fields(double x, double y, ElevationProfile profile, ulong primary, ulong secondary) =>
        (Noise(x, y, profile.PrimaryFrequency, primary), Noise(x, y, profile.SecondaryFrequency, secondary));

    internal static double Noise(double x, double y, int frequency, ulong seed)
    {
        x -= Math.Floor(x); double result = 0;
        for (int octave = 0; octave < 3; octave++)
        {
            int period = frequency * (1 << octave); double px = x * period, py = y * period;
            int ix = (int)Math.Floor(px), iy = (int)Math.Floor(py);
            double dx = px - ix, dy = py - iy;
            double sx = 3 * dx * dx - 2 * dx * dx * dx, sy = 3 * dy * dy - 2 * dy * dy * dy;
            ulong salt = unchecked(seed + (ulong)octave * 0x9E3779B97F4A7C15UL);
            double a = Hash(ix % period, iy, salt), b = Hash((ix + 1) % period, iy, salt);
            double c = Hash(ix % period, iy + 1, salt), d = Hash((ix + 1) % period, iy + 1, salt);
            result += ((1 - sx) * (1 - sy) * a + sx * (1 - sy) * b + (1 - sx) * sy * c + sx * sy * d) / (1 << octave);
        }
        return result / 1.75;
    }
    private static double Hash(int x, int y, ulong seed)
    {
        ulong key = unchecked(seed ^ (ulong)(long)x * 0x9E3779B97F4A7C15UL ^ (ulong)(long)y * 0xD1B54A32D192ED03UL);
        return (Mix(key) >> 11) / 4503599627370496d - 1;
    }

    internal static IEnumerable<int> Neighbors(HexGridData grid, int id)
    {
        int c = id % grid.Columns, r = id / grid.Columns, p = c % 2;
        (int C, int R)[] points = [(c, r - 1), (c, r + 1), (c - 1, r + p - 1), (c - 1, r + p), (c + 1, r + p - 1), (c + 1, r + p)];
        foreach (var (col, row) in points) if (row >= 0 && row < grid.Rows)
            yield return row * grid.Columns + (col + grid.Columns) % grid.Columns;
    }
}

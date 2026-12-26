// Independently reconstructs E1 seeds, frequencies, land-only roughness and continuous Terrain Detail composition.
// Reuses the existing test-only lattice oracle and explicit offset graph, never the productive adaptation/noise kernel.
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Elevation;
using Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;
using Evolve.Engine.WorldGeneration.Layers.Grid;

namespace Evolve.WorldGeneration.Elevation.Checks;

internal static class TerrainDetailOracle
{
    internal static (double R, double I, double L, int FR, int FI, int FL) Profile(WorldType type, TerrainDetailVariant variant = TerrainDetailVariant.Baseline) => (type,variant) switch
    {
        (WorldType.Pangea,TerrainDetailVariant.Baseline)=>(5,3,1,2,4,8),
        (WorldType.Pangea,TerrainDetailVariant.Balanced)=>(4,3.5,1.5,2,5,9),
        (WorldType.Pangea,TerrainDetailVariant.Rugged)=>(3,3.5,2.5,2,6,10),
        (WorldType.Continents,TerrainDetailVariant.Baseline)=>(4.5,3.5,1.5,2,5,9),
        (WorldType.Continents,TerrainDetailVariant.Balanced)=>(3.5,4,2,2,6,10),
        (WorldType.Continents,TerrainDetailVariant.Rugged)=>(2.5,4,3,3,7,10),
        (WorldType.Archipelagos,TerrainDetailVariant.Baseline)=>(3.5,4,1.5,3,6,10),
        (WorldType.Archipelagos,TerrainDetailVariant.Balanced)=>(3,4,2,3,7,10),
        (WorldType.Archipelagos,TerrainDetailVariant.Rugged)=>(2,4,3,4,8,10),
        _=>throw new NotSupportedException()
    };

    private static ulong Mix(ulong value)
    {
        unchecked { value = (value ^ (value >> 30)) * 0xBF58476D1CE4E5B9UL; value = (value ^ (value >> 27)) * 0x94D049BB133111EBUL; return value ^ (value >> 31); }
    }

    internal static ulong Word(long root, int index)
    {
        unchecked
        {
            ulong state = Mix((ulong)root + 4UL * 0x9E3779B97F4A7C15UL) ^ 0x314C544544564C45UL;
            return Mix(state + (ulong)index * 0x9E3779B97F4A7C15UL);
        }
    }

    internal static TerrainDetailFields Fields(WorldType type, long seed, double u, double v, TerrainDetailVariant variant = TerrainDetailVariant.Baseline)
    {
        var p = Profile(type,variant);
        return new(ContinentalBaseOracle.Noise(u, v, p.FR, Word(seed, 1)),
            ContinentalBaseOracle.Noise(u, v, p.FI, Word(seed, 2)), ContinentalBaseOracle.Noise(u, v, p.FL, Word(seed, 3)));
    }

    // Respect Grid's published float center contract, independently deriving its column parity and physical units.
    internal static TerrainDetailFields CellFields(WorldType type, long seed, HexGridData grid, int cell, TerrainDetailVariant variant = TerrainDetailVariant.Baseline)
    {
        int c = cell % grid.Columns, r = cell / grid.Columns;
        double x = (float)(1 + 1.5 * c), y = (float)(Math.Sqrt(3) * (r + .5 * (c % 2) + .5));
        return Fields(type, seed, x / (1.5 * grid.Columns), y / (1.5 * grid.Columns),variant);
    }

    internal static double Roughness(double center, IEnumerable<double> landNeighbors)
    {
        var values = landNeighbors.ToArray();
        return values.Length == 0 ? 0 : Math.Sqrt(values.Sum(value => (value - center) * (value - center)) / values.Length);
    }

    private static double Ease(double value, double a, double b)
    {
        if (value <= a) return 0;
        if (value >= b) return 1;
        double t = (value - a) / (b - a);
        return 3 * t * t - 2 * t * t * t;
    }

    internal static TerrainDetailSample Evaluate(WorldType type, double previous, double rough, double tectonic,
        int coast, int rows, TerrainDetailFields fields, bool land, TerrainDetailVariant variant = TerrainDetailVariant.Baseline)
    {
        if (!land) return new(0, 0, 0, -1, fields, default, 0, 0, 0, 0, 0, 0, 0, 0, 0);
        var p = Profile(type,variant);
        double h = Ease(previous, 8, 40), r = Ease(rough, .25, 4), t = Math.Abs(tectonic) / (Math.Abs(tectonic) + 12);
        double c = .35 + .65 * Ease(coast, 0, rows / 40d);
        double rf = .2 + .35 * h + .25 * r + .2 * t, mf = .1 + .15 * h + .5 * r + .25 * t;
        double lf = .05 + .05 * h + .65 * r + .25 * t;
        double ar = p.R * rf * c, ai = p.I * mf * c, al = p.L * lf * c;
        double dr = fields.Regional * ar, di = fields.Intermediate * ai, dl = fields.Local * al;
        double raw = dr + di + dl, applied = previous + raw < 1 ? 1 - previous : raw;
        return new(previous, rough, tectonic, coast, fields, new(h, r, t, c, rf, mf, lf), ar, ai, al,
            dr, di, dl, raw, applied, previous + applied);
    }
}

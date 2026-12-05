// Composes the existing periodic noise primitive into warped broad, regional and coastal land fields.
// Reuses the accepted pure lattice function without modifying tectonic data, profiles or seed streams.
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

namespace Evolve.Engine.WorldGeneration.Layers.Landmass;

internal static class LandmassNoise
{
    // One periodic deformation/shore field is shared by whole arcs, never resampled per island.
    internal static (double X, double Y, double Coast) ArcDeformation(HexGridData grid, int cell, ulong seed, ArchipelagosProfile profile)
    {
        var offset = grid.GetOffset(cell); double row = offset.Row + .5 * (offset.Column & 1);
        double Noise(int frequency, ulong channel) => PeriodicTectonicNoise.Sample(offset.Column, row, grid.Columns, grid.Rows, frequency, seed ^ channel);
        return (grid.Rows * profile.WarpFraction * Noise(profile.WarpFrequency, 0x1B39UL),
            grid.Rows * profile.WarpFraction * Noise(profile.WarpFrequency, 0x71C5UL),
            .65 * Noise(profile.CoastFrequency, 0xF451UL) + .35 * Noise(profile.CoastFrequency * 2, 0x91A7UL));
    }

    // A separate entry preserves Pangea's exact evaluation order and existing diagnostic reflection bindings.
    internal static double SampleContinents(HexGridData grid, int cell, ulong seed, ContinentsProfile profile)
    {
        var offset = grid.GetOffset(cell);
        double x = offset.Column, y = offset.Row + .5 * (offset.Column & 1);
        double Noise(double column, double row, int frequency, ulong salt) =>
            PeriodicTectonicNoise.Sample(column, row, grid.Columns, grid.Rows, frequency, seed ^ salt);
        double warpX = Noise(x, y, profile.BroadFrequency, 0xB537UL) * grid.Columns * profile.WarpFraction;
        double warpY = Noise(x, y, profile.BroadFrequency, 0xC891UL) * grid.Rows * profile.WarpFraction;
        x += warpX; y += warpY;
        return profile.BroadNoiseWeight * Noise(x, y, profile.BroadFrequency, 0x301UL) +
            profile.RegionalNoiseWeight * Noise(x, y, profile.RegionalFrequency, 0x702UL) +
            profile.CoastalNoiseWeight * Noise(x, y, profile.CoastalFrequency, 0xA03UL);
    }

    internal static double Sample(HexGridData grid, int cell, ulong seed, PangeaProfile profile)
    {
        var offset = grid.GetOffset(cell);
        double x = offset.Column, y = offset.Row + .5 * (offset.Column & 1);
        double Noise(double column, double row, int frequency, ulong salt) =>
            PeriodicTectonicNoise.Sample(column, row, grid.Columns, grid.Rows, frequency, seed ^ salt);
        double warpX = Noise(x, y, profile.BroadFrequency, 0xB537UL) * grid.Columns * profile.WarpFraction;
        double warpY = Noise(x, y, profile.BroadFrequency, 0xC891UL) * grid.Rows * profile.WarpFraction;
        x += warpX; y += warpY;
        return profile.BroadNoiseWeight * Noise(x, y, profile.BroadFrequency, 0x301UL) +
            profile.RegionalNoiseWeight * Noise(x, y, profile.RegionalFrequency, 0x702UL) +
            profile.CoastalNoiseWeight * Noise(x, y, profile.CoastalFrequency, 0xA03UL);
    }
}

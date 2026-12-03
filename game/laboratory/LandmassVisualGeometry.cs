// Projects published Landmass values into colors, coverage and statistics for the existing Laboratory renderer.
// Reuses the tectonic triangle ordering; owns no generation, alternate topology or persistent per-cell data.
using System.Numerics;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

namespace Evolve.Game;

internal enum LandmassView { LandAndOcean, Components, Coasts }

internal static class LandmassVisualGeometry
{
    public static readonly Vector3 Land = new(.22f, .59f, .34f);
    public static readonly Vector3 Ocean = new(.16f, .36f, .65f);
    public static readonly Vector3 Coast = new(.95f, .78f, .32f);
    public static string Name(LandmassView view) => view switch
    {
        LandmassView.LandAndOcean => "TIERRA Y OCEANOS",
        LandmassView.Components => "MASAS TERRESTRES",
        LandmassView.Coasts => "COSTAS",
        _ => throw new ArgumentOutOfRangeException(nameof(view))
    };

    // Colors use only canonical component IDs, never a random stream or world regeneration.
    public static Vector3 ComponentColor(int id)
    {
        if (id <= 0) throw new ArgumentOutOfRangeException(nameof(id));
        uint value = unchecked((uint)id * 0x9E3779B9u);
        return new(.25f + .65f * ((value >> 16) & 255) / 255f,
            .25f + .65f * ((value >> 8) & 255) / 255f, .25f + .65f * (value & 255) / 255f);
    }

    public static Vector3 Color(LandmassData data, LandmassView view, int cellId) => view switch
    {
        LandmassView.LandAndOcean => data.IsLand(cellId) ? Land : Ocean,
        LandmassView.Components => data.IsLand(cellId) ? ComponentColor(data.GetLandmassId(cellId)) : Ocean,
        LandmassView.Coasts => data.IsCoastal(cellId) ? Coast : data.IsLand(cellId) ? Land : Ocean,
        _ => throw new ArgumentOutOfRangeException(nameof(view))
    };

    // The existing fill mesh is grouped by plate; changing only its color attribute preserves all vertex buffers.
    public static uint[] Colors(LandmassData data, LandmassView view, TectonicData tectonics, int[] starts)
    {
        if (data.CellCount != tectonics.CellCount || data.Size != tectonics.Size || starts.Length != 14)
            throw new ArgumentException("Landmass colors require the matching published tectonic mesh.");
        var colors = new uint[checked(data.CellCount * 18)];
        int[] cursor = starts.ToArray();
        for (int cell = 0; cell < data.CellCount; cell++)
        {
            var color = Color(data, view, cell);
            uint packed = (uint)(color.X * 255) | (uint)(color.Y * 255) << 8 | (uint)(color.Z * 255) << 16 | 0xFF000000u;
            byte plate = tectonics.GetPlateId(cell);
            Array.Fill(colors, packed, cursor[plate], 18); cursor[plate] += 18;
        }
        return colors;
    }

    public static double LandFraction(LandmassData data) => data.LandCoveragePercentage / 100d;
    public static string Statistics(LandmassData data) => FormattableString.Invariant(
        $"TIERRA: {data.LandCoveragePercentage:F2}%\nOCEANO: {100d - data.LandCoveragePercentage:F2}%\nHEXAGONOS: {data.CellCount}\nTERRESTRES: {data.LandCellCount}\nOCEANICOS: {data.OceanCellCount}\nMASAS TERRESTRES: {data.LandmassCount}\nCOMP. OCEANICOS: {data.OceanCount}");
}

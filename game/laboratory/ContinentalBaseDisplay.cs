// Presents the selected Continental Base through the existing Laboratory mesh and fixed scale.
// Retains historical palette helpers for regression only; the live selector exposes the base view alone.
using System.Numerics;
using Evolve.Engine.WorldGeneration.Layers.Elevation;
using static Evolve.Game.ElevationVisualGeometry;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

namespace Evolve.Game;

internal enum ContinentalBaseView { Base, CoastalDistance, Primary, Secondary, Clamping, Difference }

internal static class ContinentalBaseDisplay
{
    public static Vector3 BaseColor(double height) => Vector3.Lerp(new(.18f,.5f,.25f), new(.95f,.88f,.65f),
        (float)Math.Clamp((height - 1) / 39, 0, 1));
    public static string Name(ContinentalBaseView view) => view switch
    {
        ContinentalBaseView.Base => "CONTINENTAL BASE",
        ContinentalBaseView.CoastalDistance => "COASTAL DISTANCE",
        ContinentalBaseView.Primary => "PRIMARY REGIONAL FIELD",
        ContinentalBaseView.Secondary => "SECONDARY REGIONAL FIELD",
        ContinentalBaseView.Clamping => "CLAMPING",
        ContinentalBaseView.Difference => "PROFILE DIFFERENCE",
        _ => throw new ArgumentOutOfRangeException(nameof(view))
    };

    public static string Legend(ContinentalBaseView view) => view switch
    {
        ContinentalBaseView.Base => "BASE: 1 - 40 | AZUL: OCEANO",
        ContinentalBaseView.CoastalDistance => "DISTANCIA / FILAS: 0 - 0.5",
        ContinentalBaseView.Primary or ContinentalBaseView.Secondary => "CAMPO: -1 - 0 - +1",
        ContinentalBaseView.Clamping => "ROJO: BAJO 1 | MAGENTA: SOBRE 40\nCIAN: EXACTO 1 | AMARILLO: EXACTO 40\nGRIS: SIN RECORTE",
        _ => "DELTA BASELINE: -10 - 0 - +10\nAZUL: REDUCE | ROJO: AUMENTA"
    };

    public static Vector3 Color(ContinentalBaseSample sample, ContinentalBaseView view)
    {
        if (!sample.IsLand) return LandmassVisualGeometry.Ocean;
        if (view == ContinentalBaseView.Base) return BaseColor(sample.Final);
        if (view == ContinentalBaseView.Clamping) return sample.ClampCategory switch
        {
            -2 => new(.95f,.15f,.12f), 2 => new(.9f,.15f,.85f),
            -1 => new(.1f,.9f,.9f), 1 => new(.95f,.9f,.1f), _ => new(.45f,.49f,.5f)
        };
        double value = view switch
        {
            ContinentalBaseView.Base => (sample.Final - 1) / 39,
            ContinentalBaseView.CoastalDistance => sample.RelativeCoastalDistance / .5,
            ContinentalBaseView.Primary => (sample.Primary + 1) / 2,
            ContinentalBaseView.Secondary => (sample.Secondary + 1) / 2,
            ContinentalBaseView.Difference => (sample.Difference + 10) / 20,
            _ => throw new ArgumentOutOfRangeException(nameof(view))
        };
        float t = (float)Math.Clamp(value, 0, 1);
        if (view is ContinentalBaseView.Primary or ContinentalBaseView.Secondary or ContinentalBaseView.Difference)
            return t <= .5f ? Vector3.Lerp(new(.16f,.35f,.8f), new(.85f,.85f,.8f), t * 2)
                : Vector3.Lerp(new(.85f,.85f,.8f), new(.85f,.2f,.15f), (t - .5f) * 2);
        return Vector3.Lerp(new(.18f,.5f,.25f), new(.95f,.88f,.65f), t);
    }

    // Recolor only on diagnostic/view changes, retaining the renderer's existing position mesh and buffers.
    public static uint[] Colors(ContinentalBaseDiagnostics data, ContinentalBaseView view, TectonicData tectonics, int[] starts)
    {
        if (data.CellCount != tectonics.CellCount || starts.Length != 14) throw new ArgumentException("Mismatched diagnostic mesh.");
        var colors = new uint[checked(data.CellCount * 18)];
        int[] cursor = starts.ToArray();
        for (int cell = 0; cell < data.CellCount; cell++)
        {
            var color = Color(data.GetSample(cell), view);
            uint packed = (uint)(color.X * 255) | (uint)(color.Y * 255) << 8 | (uint)(color.Z * 255) << 16 | 0xFF000000u;
            byte plate = tectonics.GetPlateId(cell);
            Array.Fill(colors, packed, cursor[plate], 18); cursor[plate] += 18;
        }
        return colors;
    }

    public static string Describe(ContinentalBaseSample s) => FormattableString.Invariant(
        $"CELLID: {s.CellId}\nLANDMASSID: {s.LandmassId}\nCOAST: {s.CoastalDistance} ({s.RelativeCoastalDistance:G9})\nPRIMARY: {s.Primary:G17}\nSECONDARY: {s.Secondary:G17}\nL0: {FormatHeight(s.Initial)}\nC: {FormatHeight(s.Coastal)}\nG: {FormatHeight(s.Component)}\nR: {FormatHeight(s.Regional)}\nPRECLAMP: {FormatHeight(s.Raw)}\nFINAL: {FormatHeight(s.Final)}");
}

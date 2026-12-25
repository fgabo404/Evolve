// Projects actual private relief diagnostics into fixed selected-profile palettes, legends and selected-cell text.
// Shares the existing fill mesh and published boundary order; no generation or permanent inspection buffers belong here.
using System.Numerics;
using Evolve.Engine.WorldGeneration.Layers.Elevation;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

namespace Evolve.Game;

internal enum TectonicReliefView { Relief, Provisional, Alignment, MantleAdjustment, MantleAlignment }

internal static class TectonicReliefDisplay
{
    public static bool UsesMantle(TectonicReliefView view) => view is TectonicReliefView.Provisional or TectonicReliefView.MantleAdjustment or TectonicReliefView.MantleAlignment;

    public static string Name(TectonicReliefView view) => view switch
    {
        TectonicReliefView.MantleAdjustment => "MANTLE ADJUSTMENT",
        TectonicReliefView.MantleAlignment => "MANTLE ALIGNMENT",
        TectonicReliefView.Relief => "TECTONIC RELIEF",
        TectonicReliefView.Provisional => "ELEVACION PROVISIONAL",
        TectonicReliefView.Alignment => "TECTONIC ALIGNMENT",
        _ => throw new ArgumentOutOfRangeException(nameof(view))
    };
    public static string Legend(TectonicReliefView view) => view switch
    {
        TectonicReliefView.MantleAdjustment => "MANTO APLICADO | -12 / 0 / +12\nAZUL: DESCENSO | ROJO: ASCENSO",
        TectonicReliefView.MantleAlignment => "SIGNEDVERTICAL ORIGINAL | -1 / 0 / +1\nOCEANO AZUL | INSPECCION: AJUSTE TERRESTRE",
        TectonicReliefView.Relief => "RELIEVE: -60 AZUL / 0 / +60 ROJO",
        TectonicReliefView.Provisional => "PROVISIONAL B+T+M: 0 OCEANO | TIERRA 1-99\n99+ BLANCO; SIN RECORTE NUMERICO",
        TectonicReliefView.Alignment => "B+T 0-99 | LIMITES REALES\nNARANJA: CONV. | CIAN: DIV.\nAMARILLO: TRANSF. | VIOLETA: MIXTO",
        _ => throw new ArgumentOutOfRangeException(nameof(view))
    };
    public static Vector3 HeightColor(double height)
    {
        double t = Math.Clamp((height - 1) / 98, 0, 1);
        return t < .4 ? Vector3.Lerp(ElevationVisualGeometry.LowLand, new(.67f,.68f,.43f), (float)(t / .4)) :
            Vector3.Lerp(new(.67f,.68f,.43f), Vector3.One, (float)((t - .4) / .6));
    }
    public static Vector3 Signed(double value, double limit)
    {
        float t = (float)Math.Clamp(Math.Abs(value) / limit, 0, 1);
        return Vector3.Lerp(new(.86f,.86f,.80f), value < 0 ? new(.18f,.36f,.83f) : new(.82f,.18f,.12f), t);
    }
    public static Vector3 Color(TectonicReliefView view, double applied, double provisional) =>
        provisional == 0 ? ElevationVisualGeometry.Ocean : view switch
        {
            TectonicReliefView.Relief => Signed(applied, 60),
            _ => HeightColor(provisional)
        };
    public static Vector3 BoundaryColor(TectonicInteractionKind kind) => kind switch
    {
        TectonicInteractionKind.Convergent => new(.98f,.44f,.12f),
        TectonicInteractionKind.Divergent => new(.2f,.85f,.95f),
        TectonicInteractionKind.Transform => new(.98f,.9f,.2f),
        TectonicInteractionKind.Mixed => new(.8f,.38f,.9f),
        _ => new(.4f,.45f,.5f)
    };
    public static uint Pack(Vector3 color) => (uint)(color.X * 255) | (uint)(color.Y * 255) << 8 | (uint)(color.Z * 255) << 16 | 0xFF000000u;
    public static uint[] Colors(TectonicReliefDiagnostics data, TectonicReliefView view, TectonicData tectonics, int[] starts, MantleAdjustmentVariant variant = MantleAdjustmentVariant.Baseline)
    {
        if (data.CellCount != tectonics.CellCount || starts.Length != 14) throw new ArgumentException("Relief colors require the published mesh.");
        var colors = new uint[checked(data.CellCount * 18)]; int[] cursor = starts.ToArray();
        var mantle = UsesMantle(view) ? data.CreateMantleAdjustment(variant) : null;
        for (int cell = 0; cell < data.CellCount; cell++)
        {
            var heights = data.GetHeights(cell);
            var color = Color(view, heights.Applied, heights.Provisional);
            if (mantle is not null && heights.Provisional != 0)
            {
                var sample = mantle.GetSample(cell);
                color = view switch
                {
                    TectonicReliefView.MantleAdjustment => Signed(sample.Applied, 12),
                    TectonicReliefView.MantleAlignment => Signed(sample.SignedVertical, 1),
                    _ => HeightColor(sample.Provisional)
                };
            }
            byte plate = tectonics.GetPlateId(cell); Array.Fill(colors, Pack(color), cursor[plate], 18); cursor[plate] += 18;
        }
        return colors;
    }
    public static uint[] BoundaryColors(TectonicData data)
    {
        var colors = new uint[data.BoundaryCount * 2];
        for (int index = 0; index < data.BoundaryCount; index++) colors[index * 2] = colors[index * 2 + 1] = Pack(BoundaryColor(data.GetBoundary(index).Kind));
        return colors;
    }
    public static string DescribeMantle(TectonicReliefSample relief, TectonicReliefDiagnostics data, int cell, MantleAdjustmentVariant variant)
    {
        var adjustment = data.CreateMantleAdjustment(variant);
        var s = adjustment.GetSample(cell);
        var baseline = data.CreateMantleAdjustment(MantleAdjustmentVariant.Baseline).GetSample(cell);
        return FormattableString.Invariant(
            $"CELLID: {cell} | PLATEID: {relief.PlateId}\nLANDMASSID: {relief.LandmassId}\nBASE: {relief.ContinentalBase:G17}\nRELIEVE: {relief.Applied:G17}\nB+T: {s.Previous:G17}\nSIGNEDVERTICAL: {s.SignedVertical:G9}\nNORMALIZADO: {s.Normalized:G17}\nMANTO: {variant} | GAIN: {adjustment.Gain:G}\nLIMITES: -{adjustment.SubsidenceAmplitude:G} / +{adjustment.UpliftAmplitude:G}\nM BASE: {s.Base:G17}\nM ESCALADO: {s.Scaled:G17}\nM BRUTO: {s.Raw:G17}\nM APLICADO: {s.Applied:G17}\nLIMITE: {(s.Scaled != s.Raw ? "SI" : "NO")} | SUELO: {(s.Raw != s.Applied ? "SI" : "NO")}\nB+T+M: {s.Provisional:G17}\nDELTA BASELINE: {s.Provisional - baseline.Provisional:G17}");
    }

    public static string Describe(TectonicReliefSample s) => FormattableString.Invariant(
        $"CELLID: {s.CellId} | PLATEID: {s.PlateId}\nLANDMASSID: {s.LandmassId}\nBASE: {s.ContinentalBase:G17}\nINFLUENCIA PUBLICADA\nCOMPRESION: {s.Compression:G9}\nEXTENSION: {s.Extension:G9}\nCIZALLA: {s.Shear:G9}\nDIST. CUALQUIER LIMITE: {s.BoundaryDistance}\nGUIAS APROXIMADAS C/E/S\nDIST: {s.CompressionGuideDistance}/{s.ExtensionGuideDistance}/{s.ShearGuideDistance}\nLEVANTAMIENTO: {s.Uplift:G17}\nDEPRESION: {s.Depression:G17}\nFLANCOS: {s.Shoulder:G17}\nAPORTE CIZALLA: {s.ShearContribution:G17}\nRELIEVE BRUTO: {s.Raw:G17}\nRELIEVE APLICADO: {s.Applied:G17}\nALTURA PROVISIONAL: {s.Provisional:G17}");
}

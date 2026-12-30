// Projects actual private relief diagnostics into fixed selected-profile palettes, legends and selected-cell text.
// Shares the existing fill mesh and published boundary order; no generation or permanent inspection buffers belong here.
using System.Numerics;
using Evolve.Engine.WorldGeneration.Layers.Elevation;
using static Evolve.Game.ElevationVisualGeometry;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

namespace Evolve.Game;

internal enum TectonicReliefView { Relief, Elevation, Alignment, MantleAdjustment, MantleAlignment, TerrainDetail, RegionalDetail, IntermediateDetail, LocalDetail, TerrainAdaptation, ExceptionalMountains, CoastalTransition }

internal static class TectonicReliefDisplay
{
    public static bool UsesTerrain(TectonicReliefView view) => view == TectonicReliefView.Elevation || view >= TectonicReliefView.TerrainDetail;
    public static double Limit(TectonicReliefView view) => view switch { TectonicReliefView.CoastalTransition=>60,TectonicReliefView.TerrainDetail=>10, TectonicReliefView.RegionalDetail=>5,
        TectonicReliefView.IntermediateDetail=>4,TectonicReliefView.LocalDetail=>3,TectonicReliefView.TerrainAdaptation=>1,_=>99 };
    public static bool UsesMantle(TectonicReliefView view) => view is TectonicReliefView.Elevation or TectonicReliefView.MantleAdjustment or TectonicReliefView.MantleAlignment;

    public static string Name(TectonicReliefView view) => view switch
    {
        TectonicReliefView.CoastalTransition => "COASTAL TRANSITION",
        TectonicReliefView.ExceptionalMountains => "EXCEPTIONAL MOUNTAIN SYSTEMS",
        TectonicReliefView.TerrainDetail => "TERRAIN DETAIL",
        TectonicReliefView.RegionalDetail => "REGIONAL DETAIL",
        TectonicReliefView.IntermediateDetail => "INTERMEDIATE DETAIL",
        TectonicReliefView.LocalDetail => "LOCAL DETAIL",
        TectonicReliefView.TerrainAdaptation => "TERRAIN ADAPTATION",
        TectonicReliefView.MantleAdjustment => "MANTLE ADJUSTMENT",
        TectonicReliefView.MantleAlignment => "MANTLE ALIGNMENT",
        TectonicReliefView.Relief => "TECTONIC RELIEF",
        TectonicReliefView.Elevation => "ELEVATION",
        TectonicReliefView.Alignment => "TECTONIC ALIGNMENT",
        _ => throw new ArgumentOutOfRangeException(nameof(view))
    };
    public static string Legend(TectonicReliefView view) => view switch
    {
        TectonicReliefView.CoastalTransition => "C: AJUSTE COSTERO | -60 AZUL / 0 NEUTRO\nALCANCE ADAPTATIVO; CUMBRES PROTEGIDAS",
        TectonicReliefView.ExceptionalMountains => $"P: REGIONES AMARILLAS | CUMBRES MAGENTA\nOSCURO: SIN P | {ExceptionalMountainSystems.ConceptualMetersPerUnit} M/UNIDAD CONCEPTUAL",
        TectonicReliefView.TerrainDetail => "DETALLE APLICADO -10 / 0 / +10",
        TectonicReliefView.RegionalDetail => "REGIONAL -5 / 0 / +5",
        TectonicReliefView.IntermediateDetail => "INTERMEDIO -4 / 0 / +4",
        TectonicReliefView.LocalDetail => "LOCAL -3 / 0 / +3",
        TectonicReliefView.TerrainAdaptation => "AMPLITUD EFECTIVA / NOMINAL: 0 - 1",
        TectonicReliefView.MantleAdjustment => "MANTO APLICADO | -12 / 0 / +12\nAZUL: DESCENSO | ROJO: ASCENSO",
        TectonicReliefView.MantleAlignment => "SIGNEDVERTICAL ORIGINAL | -1 / 0 / +1\nOCEANO AZUL | INSPECCION: AJUSTE TERRESTRE",
        TectonicReliefView.Relief => "RELIEVE: -60 AZUL / 0 / +60 ROJO",
        TectonicReliefView.Elevation => "ELEVATION PUBLICADA | OCEANO 0 | TIERRA 1-99\nENTERO FINAL; DIAGNOSTICOS EN DOUBLE",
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
    public static uint[] Colors(TectonicReliefDiagnostics data, TectonicReliefView view, TectonicData tectonics, int[] starts, TerrainDetailDiagnostics? terrain = null, ElevationData? elevation = null)
    {
        if (data.CellCount != tectonics.CellCount || starts.Length != 14) throw new ArgumentException("Relief colors require the published mesh.");
        var colors = new uint[checked(data.CellCount * 18)]; int[] cursor = starts.ToArray();
        var mantle = !UsesTerrain(view) && UsesMantle(view) ? data.CreateMantleAdjustment() : null;
        var mountains = view == TectonicReliefView.ExceptionalMountains ? terrain?.ExceptionalMountains : null;
        var summitIds = mountains?.Summits.Select(s => s.CellId).ToHashSet();
        for (int cell = 0; cell < data.CellCount; cell++)
        {
            Vector3 color;
            if (view == TectonicReliefView.CoastalTransition)
            {
                if (terrain is null || elevation?.GenerationRevision < 3 || elevation is null) throw new ArgumentException("Coastal view requires revision-3 Elevation.");
                color = elevation.IsOcean(cell) ? ElevationVisualGeometry.Ocean : Signed(terrain.CoastalTransition.GetAdjustment(cell), 60);
            }
            else if (view == TectonicReliefView.Elevation)
            {
                if(elevation is null)throw new ArgumentException("Elevation view requires a completed published result.");
                byte height = elevation.GetElevation(cell);
                color = height == 0 ? ElevationVisualGeometry.Ocean : HeightColor(height);
            }
            else if (view == TectonicReliefView.ExceptionalMountains)
            {
                if (terrain is null || elevation is null || elevation.GenerationRevision < 2) throw new ArgumentException("Mountain view requires revision-2 Elevation.");
                double previous = mountains!.GetPreviousHeight(cell), adjustment = mountains.GetAdjustment(cell);
                color = previous == 0 ? ElevationVisualGeometry.Ocean :
                    summitIds!.Contains(cell) ? new Vector3(1f,.15f,.8f) :
                    adjustment > 0 ? Vector3.Lerp(HeightColor(previous + adjustment),new(1f,.8f,.15f),.45f) :
                    HeightColor(previous) * .65f;
            }
            else if (UsesTerrain(view))
            {
                if (terrain is null) throw new ArgumentException("Terrain views require the shared Terrain Detail reader.");
                color = TerrainColor(view, terrain.Read(cell));
            }
            else
            {
                var heights = data.GetHeights(cell);
                color = Color(view, heights.Applied, heights.Provisional);
                if (mantle is not null && heights.Provisional != 0)
                {
                    var sample = mantle.GetSample(cell);
                    color = view == TectonicReliefView.MantleAlignment ? Signed(sample.SignedVertical,1) : Signed(sample.Applied,12);
                }
            }
            byte plate = tectonics.GetPlateId(cell); Array.Fill(colors, Pack(color), cursor[plate], 18); cursor[plate] += 18;
        }
        return colors;
    }
    public static Vector3 TerrainColor(TectonicReliefView view,TerrainDetailInspection inspection)
    {
        var s=inspection.Sample;
        if(s.Previous==0)return ElevationVisualGeometry.Ocean;
        return Signed(view switch
        {TectonicReliefView.TerrainDetail=>s.Applied,TectonicReliefView.RegionalDetail=>s.Regional,
        TectonicReliefView.IntermediateDetail=>s.Intermediate,TectonicReliefView.LocalDetail=>s.Local,
        TectonicReliefView.TerrainAdaptation=>inspection.Adaptation,
        _=>throw new ArgumentOutOfRangeException(nameof(view))},Limit(view));
    }
    public static uint[] BoundaryColors(TectonicData data)
    {
        var colors = new uint[data.BoundaryCount * 2];
        for (int index = 0; index < data.BoundaryCount; index++) colors[index * 2] = colors[index * 2 + 1] = Pack(BoundaryColor(data.GetBoundary(index).Kind));
        return colors;
    }
    public static string DescribeMantle(TectonicReliefSample relief, TectonicReliefDiagnostics data, int cell)
    {
        var adjustment = data.CreateMantleAdjustment();
        var s = adjustment.GetSample(cell);
        return FormattableString.Invariant(
            $"CELLID: {cell} | PLATEID: {relief.PlateId}\nLANDMASSID: {relief.LandmassId}\nBASE: {FormatHeight(relief.ContinentalBase)}\nRELIEVE: {FormatHeight(relief.Applied)}\nB+T: {FormatHeight(s.Previous)}\nSIGNEDVERTICAL: {s.SignedVertical:G9}\nNORMALIZADO: {s.Normalized:G17}\nMANTO: BALANCED | GAIN: {adjustment.Gain:G}\nLIMITES: -{adjustment.SubsidenceAmplitude:G} / +{adjustment.UpliftAmplitude:G}\nM BASE: {FormatHeight(s.Base)}\nM ESCALADO: {FormatHeight(s.Scaled)}\nM BRUTO: {FormatHeight(s.Raw)}\nM APLICADO: {FormatHeight(s.Applied)}\nLIMITE: {(s.Scaled != s.Raw ? "SI" : "NO")} | SUELO: {(s.Raw != s.Applied ? "SI" : "NO")}\nB+T+M: {FormatHeight(s.Provisional)}");
    }

    public static string Describe(TectonicReliefSample s) => FormattableString.Invariant(
        $"CELLID: {s.CellId} | PLATEID: {s.PlateId}\nLANDMASSID: {s.LandmassId}\nBASE: {FormatHeight(s.ContinentalBase)}\nINFLUENCIA PUBLICADA\nCOMPRESION: {s.Compression:G9}\nEXTENSION: {s.Extension:G9}\nCIZALLA: {s.Shear:G9}\nDIST. CUALQUIER LIMITE: {s.BoundaryDistance}\nGUIAS APROXIMADAS C/E/S\nDIST: {s.CompressionGuideDistance}/{s.ExtensionGuideDistance}/{s.ShearGuideDistance}\nLEVANTAMIENTO: {FormatHeight(s.Uplift)}\nDEPRESION: {FormatHeight(s.Depression)}\nFLANCOS: {FormatHeight(s.Shoulder)}\nAPORTE CIZALLA: {FormatHeight(s.ShearContribution)}\nRELIEVE BRUTO: {FormatHeight(s.Raw)}\nRELIEVE APLICADO: {FormatHeight(s.Applied)}\nALTURA PROVISIONAL: {FormatHeight(s.Provisional)}");
}

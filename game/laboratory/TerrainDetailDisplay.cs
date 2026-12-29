// Formats the selected cell's actual E2 Terrain Detail reader without duplicating generation or storing world data.
// Rounds displayed heights only; technical decimals and original double/publication values remain intact.
using Evolve.Engine.WorldGeneration.Layers.Elevation;
using static Evolve.Game.ElevationVisualGeometry;
namespace Evolve.Game;
internal static class TerrainDetailDisplay
{
    public static string Describe(TectonicReliefSample relief,TectonicReliefDiagnostics previous,TerrainDetailDiagnostics detail,int cell,byte? finalHeight=null, ExceptionalMountainSystems? mountains=null)
    {
        var read=detail.Read(cell);var s=read.Sample;var m=previous.CreateMantleAdjustment().GetSample(cell);
        var a=detail.Amplitudes;var f=detail.Frequencies;
        string mountainText = mountains is null ? "" : FormattableString.Invariant($"\nALTURA PREVIA B+T+M+D: {FormatHeight(s.Provisional)}\nAJUSTE P: {FormatHeight(mountains.GetAdjustment(cell))}");
        if (mountains is not null && mountains.ReductionCount > 0)
            mountainText += FormattableString.Invariant($"\nCUMBRES: {mountains.Summits.Count}/{mountains.RequestedSummitCount} (REDUCCION POR CANDIDATOS)");
        if (mountains is not null && mountains.Summits.FirstOrDefault(x=>x.CellId==cell) is { Rank: > 0 } summit)
            mountainText += FormattableString.Invariant($"\nCUMBRE EXCEPCIONAL #{summit.Rank}\nOBJETIVO: {summit.TargetHeight}\nPROMINENCIA: {summit.PublishedProminence}");
        return FormattableString.Invariant($"CELLID: {cell} | PLATEID: {relief.PlateId}\nLANDMASSID: {relief.LandmassId}\nBASE: {FormatHeight(relief.ContinentalBase)}\nRELIEVE: {FormatHeight(relief.Applied)}\nMANTO: {FormatHeight(m.Applied)}\nH PREVIO B+T+M: {FormatHeight(s.Previous)}\nRMS: {s.Roughness:G17}\nDIST. COSTERA: {s.CoastalDistance}\nDETALLE: BALANCED\nFRECUENCIAS R/I/L: {f.Regional}/{f.Intermediate}/{f.Local}\nAMP. NOMINALES: {a.Regional:G}/{a.Intermediate:G}/{a.Local:G}\nh: {s.Response.Height:G17}\nr: {s.Response.Roughness:G17}\nt: {s.Response.Tectonics:G17}\nc: {s.Response.Coast:G17}\nFr: {s.Response.Regional:G17}\nFi: {s.Response.Intermediate:G17}\nFl: {s.Response.Local:G17}\nN REGIONAL: {s.Fields.Regional:G17}\nN INTERMEDIO: {s.Fields.Intermediate:G17}\nN LOCAL: {s.Fields.Local:G17}\nAMP. EFECTIVA R: {s.RegionalAmplitude:G17}\nAMP. EFECTIVA I: {s.IntermediateAmplitude:G17}\nAMP. EFECTIVA L: {s.LocalAmplitude:G17}\nD REGIONAL: {FormatHeight(s.Regional)}\nD INTERMEDIO: {FormatHeight(s.Intermediate)}\nD LOCAL: {FormatHeight(s.Local)}\nD BRUTO: {FormatHeight(s.Raw)}\nD APLICADO: {FormatHeight(s.Applied)}\nSUELO: {(s.FloorActive?"SI":"NO")}\nDIAGNOSTICO DOUBLE B+T+M+D: {FormatHeight(s.Provisional)}\nALTURA FINAL ENTERA: {(finalHeight is byte height?height.ToString():"NO PUBLICADA")}{mountainText}");
    }
}

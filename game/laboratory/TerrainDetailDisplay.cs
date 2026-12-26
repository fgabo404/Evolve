// Formats the selected cell's actual E2 Terrain Detail reader without duplicating generation or storing world data.
// The existing scrolled inspection panel preserves full double precision and original cell/publication identities.
using Evolve.Engine.WorldGeneration.Layers.Elevation;
namespace Evolve.Game;
internal static class TerrainDetailDisplay
{
    public static string Describe(TectonicReliefSample relief,TectonicReliefDiagnostics previous,TerrainDetailDiagnostics detail,int cell,byte? finalHeight=null)
    {
        var read=detail.Read(cell);var s=read.Sample;var m=previous.CreateMantleAdjustment().GetSample(cell);
        var a=detail.Amplitudes;var f=detail.Frequencies;
        return FormattableString.Invariant($"CELLID: {cell} | PLATEID: {relief.PlateId}\nLANDMASSID: {relief.LandmassId}\nBASE: {relief.ContinentalBase:G17}\nRELIEVE: {relief.Applied:G17}\nMANTO: {m.Applied:G17}\nH PREVIO B+T+M: {s.Previous:G17}\nRMS: {s.Roughness:G17}\nDIST. COSTERA: {s.CoastalDistance}\nDETALLE: BALANCED\nFRECUENCIAS R/I/L: {f.Regional}/{f.Intermediate}/{f.Local}\nAMP. NOMINALES: {a.Regional:G}/{a.Intermediate:G}/{a.Local:G}\nh: {s.Response.Height:G17}\nr: {s.Response.Roughness:G17}\nt: {s.Response.Tectonics:G17}\nc: {s.Response.Coast:G17}\nFr: {s.Response.Regional:G17}\nFi: {s.Response.Intermediate:G17}\nFl: {s.Response.Local:G17}\nN REGIONAL: {s.Fields.Regional:G17}\nN INTERMEDIO: {s.Fields.Intermediate:G17}\nN LOCAL: {s.Fields.Local:G17}\nAMP. EFECTIVA R: {s.RegionalAmplitude:G17}\nAMP. EFECTIVA I: {s.IntermediateAmplitude:G17}\nAMP. EFECTIVA L: {s.LocalAmplitude:G17}\nD REGIONAL: {s.Regional:G17}\nD INTERMEDIO: {s.Intermediate:G17}\nD LOCAL: {s.Local:G17}\nD BRUTO: {s.Raw:G17}\nD APLICADO: {s.Applied:G17}\nSUELO: {(s.FloorActive?"SI":"NO")}\nDIAGNOSTICO DOUBLE B+T+M+D: {s.Provisional:G17}\nALTURA FINAL ENTERA: {(finalHeight is byte height?height.ToString():"NO PUBLICADA")}");
    }
}

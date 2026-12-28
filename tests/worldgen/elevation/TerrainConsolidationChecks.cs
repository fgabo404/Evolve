// Reads accepted pre-E3 E2 variants and protects historical doubles independently of final byte quantization.
// Validation only reads committed little-endian digests; accepted references cannot be regenerated here.
namespace Evolve.WorldGeneration.Elevation.Checks;
internal static class TerrainConsolidationChecks
{
    internal const string Source = "80e3c85b0b4169d1e3494e3c18cb266d895d3df5";
    internal static Dictionary<string,string[]> Read()
    {
        var rows=File.ReadAllLines(Path.Combine(AppContext.BaseDirectory,"e2-terrain-lock.csv"));
        TerrainDetailChecks.Require(rows.Length==272 && rows[0]=="# "+Source,"Invalid E2 lock provenance or count.");
        return rows.Skip(2).Select(r=>r.Split(',')).ToDictionary(r=>string.Join(',',r.Take(4)),r=>r.Skip(4).ToArray());
    }
}

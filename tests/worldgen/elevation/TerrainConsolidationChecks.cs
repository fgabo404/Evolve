// Captures pre-E3 E2 variants and protects historical double results independently of final byte quantization.
// Only explicit capture commands write references; normal validation reads committed little-endian digests.
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Elevation;
using Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;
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
    internal static void Capture(string directory)
    {
        Directory.CreateDirectory(directory);
        string file=Path.Combine(directory,"e2-terrain-lock.csv");
        if(File.Exists(file))throw new IOException("Refusing to overwrite E2 references.");
        using var writer=new StreamWriter(file);writer.WriteLine("# "+Source);
        writer.WriteLine("type,size,seed,variant,digests-in-e1-channel-order");int rows=0;
        foreach(var type in TerrainDetailChecks.Types)foreach(var size in Enum.GetValues<MapSize>())
        foreach(long seed in TerrainDetailReferences.Training.Concat(TerrainDetailReferences.Reserved))
        {
            var w=TerrainDetailChecks.Create(type,size,seed);
            foreach(var variant in Enum.GetValues<TerrainDetailVariant>())
            {
                var model=w.Detail().WithProfile(TerrainDetailProfile.ForWorldType(type,variant));
                var samples=Enumerable.Range(0,w.Grid.CellCount).Select(model.GetSample).ToArray();
                writer.WriteLine(TerrainDetailReferences.Key(w)+","+variant+","+string.Join(',',TerrainDetailReferences.Digests(w,model,samples)));
                writer.Flush();Console.WriteLine($"E2 FREEZE {++rows}/270 {TerrainDetailReferences.Key(w)}/{variant}");
            }
        }
    }
}

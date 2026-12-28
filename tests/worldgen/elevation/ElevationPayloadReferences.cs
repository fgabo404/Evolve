// Reads complete pre-F1 Elevation byte publications with immutable request and prerequisite identities.
// The compressed fixture is lossless, ordered by its manifest; normal regressions read it and never rewrite references.
using System.IO.Compression;
using System.Security.Cryptography;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Elevation;
namespace Evolve.WorldGeneration.Elevation.Checks;
internal static class ElevationPayloadReferences
{
    internal const string Source="c9e7b31127e7957f973c9ab5ed0aa6cc3647e1dc";
    internal sealed record Entry(string Key,int Offset,int Length,uint Revision,string Hash,string Grid,string Tectonics,string Landmass);
    private sealed class Replay(GenerationStage stage,LayerData? data):IWorldGenerationLayer
    {
        public GenerationStage Stage=>stage;
        public LayerExecutionResult Execute(GenerationLayerInputs inputs)=>data is null?LayerExecutionResult.Failed("Test-only unavailable future layer."):LayerExecutionResult.Success(data);
    }
    // Reuses real upstream publications in a fresh context; the real Elevation layer still runs under the actual CORE coordinator.
    internal static WorldGenerationOrchestrator Runner(TerrainDetailChecks.World w)=>new(new WorldGenerationLayerRegistry(
        Enum.GetValues<GenerationStage>().Select(stage=>stage==GenerationStage.Elevation?(IWorldGenerationLayer)new ElevationLayer(true):
            new Replay(stage,stage<GenerationStage.Elevation?w.Publications[(int)stage]:null))));
    internal static LayerData<byte> Publish(TerrainDetailChecks.World w,out WorldGenerationOrchestrator runner,out GenerationContext context)
    {
        runner=Runner(w);context=runner.CreateGeneration(w.Request);runner.RunUntil(context,GenerationStage.Elevation);
        TerrainDetailChecks.Require(context.GetProgress().GetStatus(GenerationStage.Elevation)==GenerationStageStatus.Completed,
            context.GetProgress().GetFailure(GenerationStage.Elevation)??"Elevation did not complete.");
        return (LayerData<byte>)context.GetLayerData(GenerationStage.Elevation)!;
    }
    internal static (Dictionary<string,Entry> Entries,byte[] Bytes) Read()
    {
        var rows=File.ReadAllLines(Path.Combine(AppContext.BaseDirectory,"f1-elevation-lock.csv"));
        TerrainDetailChecks.Require(rows.Length==92&&rows[0]=="# "+Source,"Invalid F1 reference provenance/count.");
        var entries=rows.Skip(2).Select(line=>line.Split(',')).Select(r=>new Entry(string.Join(',',r.Take(3)),int.Parse(r[3]),int.Parse(r[4]),uint.Parse(r[5]),r[6],r[7],r[8],r[9])).ToDictionary(x=>x.Key);
        using var compressed=new BrotliStream(File.OpenRead(Path.Combine(AppContext.BaseDirectory,"f1-elevation-payloads.br")),CompressionMode.Decompress);
        using var memory=new MemoryStream();compressed.CopyTo(memory);byte[] bytes=memory.ToArray();int offset=0;
        foreach(var e in entries.Values.OrderBy(e=>e.Offset))
        {
            TerrainDetailChecks.Require(e.Offset==offset&&e.Length is 20024 or 45024 or 80024&&e.Revision==1,"Invalid F1 reference interval/metadata.");
            TerrainDetailChecks.Require(Convert.ToHexString(SHA256.HashData(bytes.AsSpan(e.Offset,e.Length)))==e.Hash,"Complete frozen payload digest mismatch.");offset+=e.Length;
        }
        TerrainDetailChecks.Require(offset==bytes.Length&&offset==4352160,"Missing/trailing frozen payload bytes.");return(entries,bytes);
    }
}

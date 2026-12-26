// Captures and checks exact pre-E2 E1 outputs using canonical little-endian scalar and identifier encodings.
// Reference creation is explicit; normal regressions only read the committed lock and never overwrite it.
using System.Buffers.Binary;
using System.Security.Cryptography;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;
using Evolve.Engine.WorldGeneration.Layers.Grid;

namespace Evolve.WorldGeneration.Elevation.Checks;

internal static class TerrainDetailReferences
{
    internal const string Source = "e94b1aacb81c24771ff01ead48725e32351d64a4";
    internal static readonly long[] Training = [0, 1, -1];
    internal static readonly long[] Reserved = [2, 42, 12345, -42, 2026, long.MinValue, long.MaxValue];
    private static readonly (string Name, Func<TerrainDetailSample, double> Read)[] Channels =
    [
        ("previous",s=>s.Previous),("roughness",s=>s.Roughness),("tectonic",s=>s.TectonicContribution),
        ("n_regional",s=>s.Fields.Regional),("n_intermediate",s=>s.Fields.Intermediate),("n_local",s=>s.Fields.Local),
        ("h",s=>s.Response.Height),("r",s=>s.Response.Roughness),("t",s=>s.Response.Tectonics),("c",s=>s.Response.Coast),
        ("fr",s=>s.Response.Regional),("fi",s=>s.Response.Intermediate),("fl",s=>s.Response.Local),
        ("ar",s=>s.RegionalAmplitude),("ai",s=>s.IntermediateAmplitude),("al",s=>s.LocalAmplitude),
        ("dr",s=>s.Regional),("di",s=>s.Intermediate),("dl",s=>s.Local),
        ("raw",s=>s.Raw),("applied",s=>s.Applied),("provisional",s=>s.Provisional)
    ];
    internal static string Key(TerrainDetailChecks.World w) => FormattableString.Invariant($"{w.Request.Settings.WorldType},{w.Request.Settings.MapSize},{w.Request.Seed}");

    // Hash exact IEEE754 words rather than text, host-endian spans or tolerance comparisons.
    internal static string DoubleHash(IEnumerable<double> values)
    {
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256); Span<byte> bytes = stackalloc byte[8];
        foreach (double value in values) { BinaryPrimitives.WriteInt64LittleEndian(bytes, BitConverter.DoubleToInt64Bits(value)); hash.AppendData(bytes); }
        return Convert.ToHexString(hash.GetHashAndReset());
    }
    internal static string IntegerHash(IEnumerable<long> values)
    {
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256); Span<byte> bytes = stackalloc byte[8];
        foreach (long value in values) { BinaryPrimitives.WriteInt64LittleEndian(bytes, value); hash.AppendData(bytes); }
        return Convert.ToHexString(hash.GetHashAndReset());
    }
    private static string WordHash(IEnumerable<ulong> values)
    {
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256); Span<byte> bytes = stackalloc byte[8];
        foreach (ulong value in values) { BinaryPrimitives.WriteUInt64LittleEndian(bytes, value); hash.AppendData(bytes); }
        return Convert.ToHexString(hash.GetHashAndReset());
    }
    internal static string Publication(LayerData data) => data switch
    {
        LayerData<uint> d => IntegerHash(d.Select(value => (long)value)),
        LayerData<int> d => IntegerHash(d.Select(value => (long)value)),
        LayerData<HexGridDescriptor> d => IntegerHash(d.Select(value => (long)value.Size)),
        _ => throw new InvalidOperationException("Unknown reference publication.")
    };
    internal static string[] Digests(TerrainDetailChecks.World w, TerrainDetail model, TerrainDetailSample[] samples)
    {
        IEnumerable<long> GridIdentity()
        {
            yield return (long)w.Request.Settings.MapSize; yield return w.Grid.Columns; yield return w.Grid.Rows; yield return w.Grid.CellCount;
            for (int cell = 0; cell < w.Grid.CellCount; cell++) { var offset = w.Grid.GetOffset(cell); yield return cell; yield return offset.Column; yield return offset.Row; }
        }
        return [IntegerHash(GridIdentity()), ..w.Publications.Select(Publication),
            DoubleHash(Enumerable.Range(0,w.Grid.CellCount).Select(w.Base.GetBaseHeight)),
            DoubleHash(Enumerable.Range(0,w.Grid.CellCount).Select(w.Relief.GetRawContribution)),
            DoubleHash(Enumerable.Range(0,w.Grid.CellCount).Select(w.Relief.GetContribution)),
            DoubleHash(Enumerable.Range(0,w.Grid.CellCount).Select(i=>w.Mantle.GetSample(i).Applied)),
            WordHash([model.Seeds.Regional,model.Seeds.Intermediate,model.Seeds.Local]),
            IntegerHash(samples.Select(s=>(long)s.CoastalDistance)), ..Channels.Select(channel=>DoubleHash(samples.Select(channel.Read)))];
    }
    internal static void Capture(string directory)
    {
        Directory.CreateDirectory(directory);
        string path = Path.Combine(directory,"e1-terrain-lock.csv");
        if (File.Exists(path)) throw new IOException("Refusing to overwrite an existing E1 reference capture.");
        using var writer = new StreamWriter(path);
        writer.WriteLine("# " + Source);
        writer.WriteLine("type,size,seed,grid,grid_publication,tectonics,landmass,base,relief_raw,relief_applied,mantle_applied,seeds,coast,"+string.Join(',',Channels.Select(c=>c.Name)));
        int worlds=0;
        foreach(var type in TerrainDetailChecks.Types) foreach(var size in Enum.GetValues<MapSize>()) foreach(long seed in Training.Concat(Reserved))
        {
            var w=TerrainDetailChecks.Create(type,size,seed); var model=w.Detail();
            var samples=Enumerable.Range(0,w.Grid.CellCount).Select(model.GetSample).ToArray();
            writer.WriteLine(Key(w)+","+string.Join(',',Digests(w,model,samples)));writer.Flush();worlds++;
            Console.WriteLine($"E1 CAPTURE {Key(w)} {worlds}/90");
        }
    }
    internal static Dictionary<string,string[]> Read()
    {
        var lines=File.ReadAllLines(Path.Combine(AppContext.BaseDirectory,"e1-terrain-lock.csv"));
        TerrainDetailChecks.Require(lines.Length==92&&lines[0]=="# "+Source,"Invalid E1 lock provenance/count.");
        return lines.Skip(2).Select(line=>line.Split(',')).ToDictionary(row=>string.Join(',',row.Take(3)),row=>row.Skip(3).ToArray());
    }
}

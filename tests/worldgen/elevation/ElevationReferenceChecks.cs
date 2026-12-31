// Reads owner-accepted revision-3 and historical revision-2 publications without regenerating fixtures.
// Binds real CORE replay, six IEEE754 fields, Landmass and mountain metadata to the immutable reference manifest.
using System.Buffers.Binary;
using System.Globalization;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Elevation;
using Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;

namespace Evolve.WorldGeneration.Elevation.Checks;

internal static class ElevationReferenceChecks
{
    private static void Require(bool value, string message) => TerrainDetailChecks.Require(value, message);
    private static string Hash(ReadOnlySpan<byte> bytes) => Convert.ToHexString(SHA256.HashData(bytes));
    private sealed record Archive(JsonElement[] Entries, Dictionary<string, byte[]> Bundles);
    private static readonly string[] BundleNames = ["revision3", "revision2", "landmass", "mountains"];
    private static readonly string[] Fields = ["B", "T", "M", "D", "P", "C"];

    // Trust no individual interval before the manifest, compressed stream and complete decoded bundle agree.
    private static Archive Read()
    {
        string root = Path.Combine(AppContext.BaseDirectory, "references");
        byte[] source = File.ReadAllBytes(Path.Combine(root, "revision3-lock.json"));
        Require(Hash(source) == File.ReadAllText(Path.Combine(root, "revision3-lock.sha256")).Trim(), "Reference manifest SHA-256 differs.");
        using var doc = JsonDocument.Parse(source); var manifest = doc.RootElement;
        Require(manifest.GetProperty("schema").GetInt32() == 1 && manifest.GetProperty("status").GetString() == "accepted" &&
            manifest.GetProperty("generationRevision").GetInt32() == 3 && manifest.GetProperty("sourceCommit").GetString() == "fa8a066932de0277cc727b449fa95ef2929a74f5" &&
            manifest.GetProperty("fieldOrder").EnumerateArray().Select(e => e.GetString()).SequenceEqual(Fields), "Invalid accepted reference provenance/format.");
        var bundles = new Dictionary<string, byte[]>();
        Require(manifest.GetProperty("bundles").EnumerateObject().Select(p => p.Name).Order().SequenceEqual(BundleNames.Order()), "Unexpected reference bundles.");
        foreach (string name in BundleNames)
        {
            var item = manifest.GetProperty("bundles").GetProperty(name); string file = item.GetProperty("file").GetString()!;
            Require(Path.GetFileName(file) == file, "Unsafe reference filename.");
            byte[] packed = File.ReadAllBytes(Path.Combine(root, file));
            Require(packed.Length == item.GetProperty("compressedLength").GetInt32() && Hash(packed) == item.GetProperty("compressedSHA256").GetString(), "Compressed reference length/hash differs.");
            byte[] bytes = new byte[item.GetProperty("length").GetInt32()];
            using var input = new BrotliStream(new MemoryStream(packed), CompressionMode.Decompress);
            input.ReadExactly(bytes); Require(input.ReadByte() == -1 && Hash(bytes) == item.GetProperty("sha256").GetString(), "Logical reference length/hash differs.");
            bundles.Add(name, bytes);
        }
        var entries = manifest.GetProperty("entries").EnumerateArray().Select(e => e.Clone()).ToArray();
        var seen = new HashSet<string>(); int payloadOffset = 0, landOffset = 0, metaOffset = 0, summits = 0; long cells = 0;
        foreach (var entry in entries)
        {
            string type = entry.GetProperty("type").GetString()!, size = entry.GetProperty("size").GetString()!, seed = entry.GetProperty("seed").GetString()!;
            Require(seen.Add(type + "/" + size + "/" + seed) && TerrainDetailChecks.Types.Contains(Enum.Parse<WorldType>(type)), "Unknown/duplicate reference case.");
            _ = long.Parse(seed, CultureInfo.InvariantCulture); var mapSize = Enum.Parse<MapSize>(size);
            int count = mapSize switch { MapSize.Small => 20000, MapSize.Medium => 45000, MapSize.Large => 80000, _ => 0 };
            int length = entry.GetProperty("length").GetInt32(), landLength = entry.GetProperty("landmassLength").GetInt32(), metaLength = entry.GetProperty("metadataLength").GetInt32();
            Require(count > 0 && entry.GetProperty("cells").GetInt32() == count && length == count + 24 && landLength == count * 4 + 16 && metaLength > 0 &&
                entry.GetProperty("offset").GetInt32() == payloadOffset && entry.GetProperty("landmassOffset").GetInt32() == landOffset && entry.GetProperty("metadataOffset").GetInt32() == metaOffset &&
                entry.GetProperty("fieldsLength").GetInt32() == count * 48, "Invalid contiguous reference intervals.");
            var current = bundles["revision3"].AsSpan(payloadOffset, length); var previous = bundles["revision2"].AsSpan(payloadOffset, length);
            var land = bundles["landmass"].AsSpan(landOffset, landLength); var metadata = bundles["mountains"].AsSpan(metaOffset, metaLength);
            Require(Hash(current) == entry.GetProperty("sha256").GetString() && Hash(previous) == entry.GetProperty("revision2SHA256").GetString() &&
                Hash(land) == entry.GetProperty("landmassSHA256").GetString() && Hash(metadata) == entry.GetProperty("metadataSHA256").GetString(), "Individual reference SHA binding differs.");
            foreach (uint revision in new uint[] { 2, 3 })
            {
                var bytes = revision == 3 ? current : previous;
                Require(BinaryPrimitives.ReadUInt32LittleEndian(bytes) == 0x56454c45 && BinaryPrimitives.ReadUInt32LittleEndian(bytes[4..]) == 1 &&
                    BinaryPrimitives.ReadUInt32LittleEndian(bytes[8..]) == revision && BinaryPrimitives.ReadUInt32LittleEndian(bytes[12..]) == (uint)mapSize &&
                    BinaryPrimitives.ReadUInt32LittleEndian(bytes[16..]) == count && BinaryPrimitives.ReadUInt32LittleEndian(bytes[20..]) == (uint)Enum.Parse<WorldType>(type), "Invalid complete Elevation header.");
            }
            Require(BinaryPrimitives.ReadUInt32LittleEndian(land) == 0x4c4d4153 && BinaryPrimitives.ReadInt32LittleEndian(land[4..]) == 1 &&
                BinaryPrimitives.ReadInt32LittleEndian(land[8..]) == (int)mapSize && BinaryPrimitives.ReadInt32LittleEndian(land[12..]) == count, "Invalid Landmass reference header.");
            for (int cell = 0; cell < count; cell++)
            {
                bool terrestrial = BinaryPrimitives.ReadInt32LittleEndian(land[(16 + cell * 4)..]) > 0;
                byte h = current[24 + cell], old = previous[24 + cell];
                Require(terrestrial ? h is >= 1 and <= 99 && old is >= 1 and <= 99 : h == 0 && old == 0, "Landmass/height reference identity differs.");
                Require(h <= old && (old < 60 || h == old), "Accepted coastal reference changed high mountains or raised terrain.");
            }
            using var mountain = JsonDocument.Parse(metadata.ToArray());
            int peaks = mountain.RootElement.GetProperty("Summits").GetArrayLength();
            Require(peaks == entry.GetProperty("summits").GetInt32(), "Reference summit count differs.");
            summits += peaks; cells += count; payloadOffset += length; landOffset += landLength; metaOffset += metaLength;
        }
        Require(entries.Length == 369 && cells == 17835000 && summits == 606 && payloadOffset == bundles["revision3"].Length && payloadOffset == bundles["revision2"].Length &&
            landOffset == bundles["landmass"].Length && metaOffset == bundles["mountains"].Length, "Incomplete/trailing reference archive.");
        return new(entries, bundles);
    }

    // Default coverage checks every stored publication without invoking world generation.
    internal static void Controls()
    {
        _ = Read();
        Console.WriteLine("PASS accepted references: 369 revision-3/2 payloads, Landmass, all field locks, 606 summit metadata records and complete physical/logical SHA intervals.");
    }

    // Keep ordinary regression runs short while covering all three real world-type executors.
    internal static void Smoke()
    {
        var archive = Read();
        foreach (var entry in archive.Entries.Where(e => e.GetProperty("size").GetString() == "Small" && e.GetProperty("seed").GetString() == "0")) Verify(archive, entry, true);
    }

    // Recompute the exact immutable cohort through production and compare bytes/bits, never replace expected data.
    private static void Verify(Archive archive, JsonElement entry, bool deep)
    {
        string type = entry.GetProperty("type").GetString()!, size = entry.GetProperty("size").GetString()!, seed = entry.GetProperty("seed").GetString()!;
        var w = TerrainDetailChecks.Create(Enum.Parse<WorldType>(type), Enum.Parse<MapSize>(size), long.Parse(seed, CultureInfo.InvariantCulture)); int n = w.Grid.CellCount;
        var detail = new TerrainDetail(w.Request, w.Grid, w.Tectonics, w.Landmass, w.Base, w.Relief, w.Mantle);
        var p = new ExceptionalMountainSystems(w.Request,w.Grid,w.Tectonics,w.Landmass,detail,w.Relief,out var previous,out var roughness,out var compression);
        var previousBytes = new byte[n * 8];
        for (int cell = 0; cell < n; cell++) { BinaryPrimitives.WriteDoubleLittleEndian(previousBytes.AsSpan(cell * 8, 8), previous[cell]); previous[cell] += p.GetAdjustment(cell); }
        Require(Hash(previousBytes) == entry.GetProperty("historicalPreviousSHA256").GetString(), "Historical previous-height field bits differ.");
        var c = new AdaptiveCoastalTransition(w.Request,w.Grid,w.Tectonics,w.Landmass,w.Base.Geometry,detail,p,previous,roughness,compression);
        var fields = new byte[n * 48]; Span<double> values = stackalloc double[6];
        for (int cell = 0; cell < n; cell++)
        {
            var scalar = detail.GetSample(cell);
            Require(BitConverter.DoubleToInt64Bits(scalar.Provisional) == BinaryPrimitives.ReadInt64LittleEndian(previousBytes.AsSpan(cell * 8, 8)) &&
                BitConverter.DoubleToInt64Bits(scalar.Roughness) == BitConverter.DoubleToInt64Bits(roughness[cell]), "Batch/scalar field bits differ.");
            values[0]=w.Base.GetBaseHeight(cell);values[1]=w.Relief.GetContribution(cell);values[2]=w.Mantle.GetSample(cell).Applied;
            values[3]=scalar.Applied;values[4]=p.GetAdjustment(cell);values[5]=c.GetAdjustment(cell);
            for(int component=0;component<6;component++) BinaryPrimitives.WriteDoubleLittleEndian(fields.AsSpan((cell*6+component)*8,8),values[component]);
        }
        Require(Hash(fields) == entry.GetProperty("fieldsSHA256").GetString(), "Complete B/T/M/D/P/C field bits differ.");
        var componentBytes = new byte[n * 8];
        for (int component = 0; component < 6; component++)
        {
            for(int cell=0;cell<n;cell++)fields.AsSpan((cell*6+component)*8,8).CopyTo(componentBytes.AsSpan(cell*8,8));
            Require(Hash(componentBytes) == entry.GetProperty("fieldSHA256").GetProperty(Fields[component]).GetString(), "Individual contribution field bits differ.");
            if(component==4)Require(Hash(componentBytes)==entry.GetProperty("historicalP_SHA256").GetString(),"Historical P bits differ.");
        }
        byte[] metadata = JsonSerializer.SerializeToUtf8Bytes(new { p.RequestedSummitCount,p.ReductionCount,p.AffectedCellCount,p.Summits,p.Recovery });
        Require(Hash(metadata) == entry.GetProperty("metadataSHA256").GetString(), "Full summit/prominence/saddle/recovery metadata differs.");
        int offset=entry.GetProperty("offset").GetInt32(),length=entry.GetProperty("length").GetInt32();
        byte[] historical=ElevationGenerator.GenerateMountainHistorical(w.Request,w.Grid,w.Tectonics,w.Landmass).ToArray();
        Require(historical.AsSpan().SequenceEqual(archive.Bundles["revision2"].AsSpan(offset,length)),"Historical revision-2 complete payload differs.");
        var runner=ElevationGenerationChecks.Runner(w,new ElevationLayer());var context=runner.CreateGeneration(w.Request);runner.RunUntil(context,GenerationStage.Elevation);
        Require(context.GetProgress().GetStatus(GenerationStage.Elevation)==GenerationStageStatus.Completed,"Real reference execution failed.");
        var publication=(LayerData<byte>)context.GetLayerData(GenerationStage.Elevation)!;byte[] actual=publication.ToArray();
        Require(actual.AsSpan().SequenceEqual(archive.Bundles["revision3"].AsSpan(offset,length)),"Revision-3 complete CORE publication differs.");
        var land=(LayerData<int>)w.Publications[2];var landBytes=new byte[land.Count*4];for(int i=0;i<land.Count;i++)BinaryPrimitives.WriteInt32LittleEndian(landBytes.AsSpan(i*4,4),land[i]);
        Require(Hash(landBytes)==entry.GetProperty("landmassSHA256").GetString(),"Actual Landmass publication differs.");
        for(int cell=0;cell<n;cell++)Require(actual[24+cell]==ElevationGenerator.Quantize(previous[cell]+c.GetAdjustment(cell),w.Landmass.IsOcean(cell)),"Published composition/quantization differs.");
        if(deep)
        {
            var raw=Enumerable.Range(0,n).Select(i=>previous[i]+c.GetAdjustment(i)).ToArray();var integer=actual.Skip(24).Select(b=>(double)b).ToArray();
            foreach(var summit in p.Summits)
            {
                var peak=MountainPeakAnalysis.Analyse(w.Grid,integer,summit.CellId);
                Require(peak.IsMaximum&&peak.Height==summit.PublishedHeight&&peak.PlateauCells==summit.PlateauCells&&peak.HighCells==summit.HighMountainCells&&
                    MountainRobustnessChecks.Saddle(w.Grid,integer,peak.Representative)==summit.PublishedSaddle&&MountainRobustnessChecks.Saddle(w.Grid,raw,summit.CellId)==summit.FinalSaddle,"Independent protected peak/saddle differs.");
            }
        }
        Console.WriteLine($"PASS REFERENCE {type}/{size}/{seed}: exact revisions 2/3, six fields, Landmass and mountain metadata.");
    }

    // Record all failing cases instead of stopping early or concealing a failed reference behind a retry.
    internal static void Matrix(string directory)
    {
        if(Directory.Exists(directory)&&Directory.EnumerateFileSystemEntries(directory).Any())throw new IOException("Use a fresh reference replay destination.");
        Directory.CreateDirectory(directory);var archive=Read();int failures=0;
        foreach(var entry in archive.Entries)
            try{Verify(archive,entry,true);}catch(Exception error){failures++;File.AppendAllText(Path.Combine(directory,"failures.txt"),entry.GetRawText()+Environment.NewLine+error+Environment.NewLine);Console.WriteLine("FAIL REFERENCE: "+error.Message);}
        File.WriteAllText(Path.Combine(directory,"result.json"),JsonSerializer.Serialize(new{worlds=369,passed=369-failures,cells=17835000,summits=606,generationRevision=3,source="fa8a066932de0277cc727b449fa95ef2929a74f5"}));
        Require(failures==0,"Accepted reference matrix failed; all failure records retained.");
        Console.WriteLine("PASS REFERENCE MATRIX: 369/369; exact revisions 2/3, 107010000 field values, 606 full summit records, real CORE publications and independent saddles.");
    }
}

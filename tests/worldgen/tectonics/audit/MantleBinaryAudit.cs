// Audits original Mantle bytes and frozen input bindings using only framework JSON, Brotli and SHA-256 APIs.
// This isolated executable has no Engine references, linked sources, builders or dependency on the test reader.
using System.Buffers;
using System.Buffers.Binary;
using System.Globalization;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Evolve.Mantle.BinaryAudit;

internal static class MantleBinaryAudit
{
    private static readonly Dictionary<string,int> Cells=new() { ["Small"]=20000,["Medium"]=45000,["Large"]=80000 };
    private static readonly long[] Seeds=[0,1,-1,long.MinValue,long.MaxValue];
    private static readonly string[] Types=["Pangea","Continents","Archipelagos","RealEarth"];
    private static readonly CultureInfo Culture=CultureInfo.InvariantCulture;
    private static void Check(bool condition,string message) { if(!condition) throw new InvalidDataException(message); }
    private static string Text(JsonElement parent,string name)
    {
        Check(parent.ValueKind==JsonValueKind.Object && parent.TryGetProperty(name,out _),$"Missing property {name}.");
        var value=parent.GetProperty(name); Check(value.ValueKind==JsonValueKind.String && !string.IsNullOrWhiteSpace(value.GetString()),$"Invalid string {name}.");
        return value.GetString()!;
    }
    private static string Hash(byte[] data)=>Convert.ToHexString(SHA256.HashData(data));

    private static int Main(string[] args)
    {
        try
        {
            SelfTest();
            if(args.SequenceEqual(new[]{"--self-test"})) return 0;
            if(args.Length!=2) throw new ArgumentException("Usage: <tectonics-checks-directory> <new-empty-report-directory> or --self-test");
            Run(Path.GetFullPath(args[0]),Path.GetFullPath(args[1])); return 0;
        }
        catch(Exception exception)
        { Console.Error.WriteLine($"FAIL BINARY AUDIT: {exception.GetType().Name}: {exception.Message}"); return 1; }
    }

    private static void Run(string directory,string output)
    {
        Check(!Directory.Exists(output)||!Directory.EnumerateFileSystemEntries(output).Any(),"Use a new empty report directory.");
        Directory.CreateDirectory(output);
        using var document=JsonDocument.Parse(File.ReadAllText(Path.Combine(directory,"mantle-candidate-vectors","manifest.json")));
        using var baseline=JsonDocument.Parse(File.ReadAllText(Path.Combine(directory,"mantle-verification-lock.json")));
        using var influence=JsonDocument.Parse(File.ReadAllText(Path.Combine(directory,"influence-vectors","manifest.json")));
        var manifest=document.RootElement;
        Check(manifest.GetProperty("FormatVersion").GetInt32()==1,"Unexpected manifest version.");
        var identity=manifest.GetProperty("Identity"); var parameters=manifest.GetProperty("Parameters");
        Check(Text(identity,"Identifier")=="tectonic-mantle-balanced-historical-v1" && identity.GetProperty("Revision").GetUInt32()==1 &&
            Text(identity,"Model")=="A" && Text(identity,"Operator")=="R0" && Text(identity,"Sampling")=="A0" &&
            Text(identity,"NumericPolicy")=="sequential-double-potential-and-edges-final-float-v1" &&
            identity.GetProperty("SeedDomain").GetUInt64()==0x31544E4D31304757,"Candidate identity differs.");
        Check(parameters.GetProperty("BroadFrequency").GetInt32()==2 && parameters.GetProperty("RegionalFrequency").GetInt32()==6,"Frequency differs.");
        foreach(string name in new[]{"TectonicWeight","BroadWeight","RegionalWeight"})
            Check(BitConverter.SingleToUInt32Bits(parameters.GetProperty(name).GetSingle())==0x40000000,$"Weight differs: {name}.");
        Check(BitConverter.SingleToUInt32Bits(parameters.GetProperty("ReferenceSpeed").GetSingle())==0x3F800000,"ReferenceSpeed differs.");
        Check(Text(manifest,"Status").Contains("NOT formally frozen",StringComparison.Ordinal),"Candidate status differs.");
        Check(Text(manifest,"Encoding")=="CellId ascending; Potential,FlowX,FlowY,SignedVertical; IEEE754 binary32 little-endian; 16 bytes/cell; no padding/header","Encoding differs.");
        Check(Text(baseline.RootElement,"BaselineCommit")=="89ea9ad5132b32e8bc14e0ca74f7a99a8469dc74","Wrong E3-FINAL baseline.");
        var locked=baseline.RootElement.GetProperty("Vectors").EnumerateArray().ToDictionary(row=>Text(row,"File"));
        Check(locked.Count==15,"Baseline requires fifteen files.");
        var cases=manifest.GetProperty("Cases").EnumerateArray().ToArray(); Check(cases.Length==60,"Expected sixty logical cases.");
        var expected=(from size in Cells.Keys from seed in Seeds from type in Types select Key(size,seed,type)).ToHashSet();
        var found=new HashSet<string>(); var decoded=new Dictionary<string,byte[]>(); var rows=new List<string>();
        rows.Add("File,CellCount,CompressedBytes,ConsumedBytes,RawBytes,WrittenBytes,CompressedSha256,RawSha256,FiniteCanonicalBoundedWords,WorldTypeCases");
        var bindings=new List<string>{"Size,Seed,WorldType,OwnershipSha256,MotionSha256,InfluenceSha256"};
        foreach(var row in cases)
        {
            string size=Text(row,"Size"),type=Text(row,"WorldType"); long seed=row.GetProperty("Seed").GetInt64();
            Check(found.Add(Key(size,seed,type)) && expected.Contains(Key(size,seed,type)),"Duplicate/unknown logical case.");
            int count=Cells[size],rawBytes=checked(count*16); string file=Text(row,"File");
            Check(file==$"{size}-{seed.ToString(Culture)}.mantle-candidate.br","Unexpected physical path.");
            Check(row.GetProperty("CellCount").GetInt32()==count && row.GetProperty("RawBytes").GetInt32()==rawBytes,"Logical dimensions/length differ.");
            Check(row.GetProperty("Cal01Cal02Overlap").GetBoolean()==(seed!=1),"Historical overlap differs.");
            var original=locked[file];
            foreach(string name in new[]{"RawSha256","CompressedSha256"}) Check(Text(original,name)==Text(row,name),"Original E3-FINAL checksum differs.");
            Check(original.GetProperty("RawBytes").GetInt32()==rawBytes,"Original logical size differs.");
            int physicalBytes=row.GetProperty("CompressedBytes").GetInt32();
            Check(physicalBytes==original.GetProperty("CompressedBytes").GetInt32(),"Original physical length differs.");
            if(!decoded.ContainsKey(file))
            {
                string path=Path.Combine(directory,"mantle-candidate-vectors",file);
                Check(new FileInfo(path).Length==physicalBytes,"Physical file length differs.");
                byte[] compressed=File.ReadAllBytes(path); Check(Hash(compressed)==Text(row,"CompressedSha256"),"Compressed checksum differs.");
                var (raw,consumed,written)=Decode(compressed,rawBytes); Check(Hash(raw)==Text(row,"RawSha256"),"Logical checksum differs.");
                Channels(raw,count); decoded.Add(file,raw);
                rows.Add($"{file},{count},{physicalBytes},{consumed},{rawBytes},{written},{Hash(compressed)},{Hash(raw)},{4L*count},4");
                Console.WriteLine($"PASS BINARY {file}: physical={physicalBytes}; logical={written}; SHA256={Hash(raw)}; all {4L*count} words checked.");
            }
            string ownership=Hash(File.ReadAllBytes(Path.Combine(directory,"vectors",$"{size}-{seed.ToString(Culture)}.words")));
            byte[] motionBytes=File.ReadAllBytes(Path.Combine(directory,"motion-vectors",$"{size}-{seed.ToString(Culture)}.words")); string motion=Hash(motionBytes);
            Check(BinaryPrimitives.ReadUInt32LittleEndian(motionBytes.AsSpan(4))==1 && BinaryPrimitives.ReadUInt32LittleEndian(motionBytes.AsSpan(8))==7,"Historical M reference is not schema 1/features 7.");
            var inputRows=influence.RootElement.GetProperty("Cases").EnumerateArray().Where(input=>Text(input,"Size")==size &&
                input.GetProperty("Seed").GetInt64()==seed && Text(input,"WorldType")==type).ToArray(); Check(inputRows.Length==1,"Missing/duplicate Influence binding.");
            var input=inputRows[0]; Check(Text(input,"File")==$"{size}-{seed.ToString(Culture)}.influence.br","Unexpected Influence path.");
            byte[] inputCompressed=File.ReadAllBytes(Path.Combine(directory,"influence-vectors",Text(input,"File")));
            Check(Hash(inputCompressed)==Text(input,"CompressedSha256"),"Frozen Influence physical checksum differs.");
            Check(input.GetProperty("CellCount").GetInt32()==count && input.GetProperty("RawBytes").GetInt32()==rawBytes,"Influence dimensions differ.");
            string influenceHash=Hash(Decode(inputCompressed,rawBytes).Raw);
            Check(influenceHash==Text(input,"Sha256") && influenceHash==Text(row,"InfluenceSha256") &&
                ownership==Text(row,"OwnershipSha256") && motion==Text(row,"MotionSha256") && ownership==Text(input,"OwnershipSha256") && motion==Text(input,"MotionSha256"),"Frozen input binding differs.");
            bindings.Add($"{size},{seed.ToString(Culture)},{type},{ownership},{motion},{influenceHash}");
        }
        Check(found.SetEquals(expected) && decoded.Count==15 && locked.Keys.ToHashSet().SetEquals(decoded.Keys),"Incomplete case/file matrix.");
        // Source fingerprints are a traceability guard; values above were checked without calling source code.
        string root=Path.GetFullPath(Path.Combine(directory,"..","..","..")); int dependencies=0;
        foreach(var item in baseline.RootElement.GetProperty("Dependencies").EnumerateArray())
        {
            string relative=Text(item,"Path"),path=Path.GetFullPath(Path.Combine(root,relative));
            Check(path.StartsWith(root+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase),"Unsafe dependency path.");
            string normalized=File.ReadAllText(path).Replace("\r\n","\n",StringComparison.Ordinal);
            string expectedHash=Text(item,"NormalizedSha256");
            string transitionPath=Path.Combine(directory,"integration-source-transition.json");
            if(File.Exists(transitionPath) && relative is "engine/worldgen/layers/tectonics/TectonicData.cs" or "engine/worldgen/layers/tectonics/TectonicPlatesLayer.cs")
            {
                using var transition=JsonDocument.Parse(File.ReadAllText(transitionPath));
                Check(Text(transition.RootElement,"Authorization")=="WG-01-E4-01; schema-2 codec and atomic executor only; frozen numeric profiles unchanged" &&
                    Text(transition.RootElement,"BaselineCommit")=="a7d6378d5cdd7028b84203b17f4ea6eba1016cc2","Unknown source transition authorization.");
                var permitted=transition.RootElement.GetProperty("Sources").EnumerateArray().ToArray();
                Check(permitted.Length==2,"Unexpected number of source transition exceptions.");
                var change=permitted.Single(row=>Text(row,"Path")==relative);
                Check(Text(change,"BeforeNormalizedSha256")==expectedHash,"Historical source lock was replaced.");
                expectedHash=Text(change,"AfterNormalizedSha256");
                string diagnosticPath=Path.Combine(directory,"diagnostic-source-transition.json");
                if(relative=="engine/worldgen/layers/tectonics/TectonicPlatesLayer.cs" && File.Exists(diagnosticPath))
                {
                    using var diagnostic=JsonDocument.Parse(File.ReadAllText(diagnosticPath));var fix=diagnostic.RootElement;
                    Check(Text(fix,"Authorization")=="WG-01-E4-02 MINOR-01; stage-specific diagnostics only" &&
                        Text(fix,"BaselineCommit")=="3cdb01802dcb8039ce81007db8e6734d8303d839" && Text(fix,"Path")==relative &&
                        Text(fix,"BeforeNormalizedSha256")==expectedHash,"Unknown diagnostic source transition.");
                    expectedHash=Text(fix,"AfterNormalizedSha256");
                }
            }
            Check(Hash(Encoding.UTF8.GetBytes(normalized))==expectedHash,"Dependency fingerprint differs: "+relative); dependencies++;
        }
        Check(dependencies==29,"Incomplete source lock.");
        File.WriteAllLines(Path.Combine(output,"buffers.csv"),rows);
        File.WriteAllLines(Path.Combine(output,"bindings.csv"),bindings);
        File.WriteAllText(Path.Combine(output,"environment.json"),JsonSerializer.Serialize(new
        {
            Runtime=RuntimeInformation.FrameworkDescription,OS=RuntimeInformation.OSDescription,Architecture=RuntimeInformation.ProcessArchitecture.ToString(),
            ManifestSha256=Hash(File.ReadAllBytes(Path.Combine(directory,"mantle-candidate-vectors","manifest.json"))),
            Files=decoded.Count,LogicalCases=found.Count,CheckedFloatWords=decoded.Values.Sum(bytes=>(long)bytes.Length/4),Dependencies=dependencies,
            Notes="Independent executable/reader; no Engine or production builders. Uses the same framework Brotli codec, not a separately implemented decompression algorithm. Developer evidence is not independent Auditor approval."
        },new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine("PASS BINARY AUDIT: 15/15 original buffers, 60/60 logical/input bindings, 2900000 complete float words, 29 source fingerprints; no vector regeneration.");
    }

    private static string Key(string size,long seed,string type)=>$"{size}/{seed.ToString(Culture)}/{type}";

    // Bounded destination and exact consumed/written counts reject truncation, suffixes and concatenation.
    private static (byte[] Raw,int Consumed,int Written) Decode(byte[] compressed,int length)
    {
        Check(length>0 && length<=1280000,"Unsupported logical allocation size.");
        Check(compressed.Length>0 && compressed.Length<=length+4096,"Unsupported physical size.");
        byte[] raw=new byte[length]; using var decoder=new BrotliDecoder();
        var status=decoder.Decompress(compressed,raw,out int consumed,out int written);
        Check(status==OperationStatus.Done && consumed==compressed.Length && written==length,"Nonexact Brotli stream: truncated, trailing or oversized.");
        return(raw,consumed,written);
    }

    private static void Channels(byte[] raw,int count)
    {
        Check(raw.Length==checked(count*16),"Channel length differs.");
        for(int cell=0;cell<count;cell++)
        for(int channel=0;channel<4;channel++)
        {
            uint bits=BinaryPrimitives.ReadUInt32LittleEndian(raw.AsSpan(cell*16+channel*4)); float value=BitConverter.UInt32BitsToSingle(bits);
            Check(float.IsFinite(value) && bits!=0x80000000 && Math.Abs(value)<=(channel==0?1f:MathF.BitIncrement(12f)),
                $"Nonfinite, negative-zero or out-of-bound channel at cell {cell}, channel {channel}.");
        }
    }

    // Deterministic synthetic bytes test the auditor itself; they are never accepted as world references.
    private static void SelfTest()
    {
        byte[] valid=new byte[16]; Channels(valid,1);
        byte[] Compress(byte[] bytes)
        { using var memory=new MemoryStream(); using(var writer=new BrotliStream(memory,CompressionLevel.SmallestSize,true)) writer.Write(bytes); return memory.ToArray(); }
        void Reject(Action action)
        { try { action(); } catch(InvalidDataException) { return; } throw new InvalidOperationException("Auditor negative self-test was accepted."); }
        byte[] packed=Compress(valid); Check(Decode(packed,16).Raw.SequenceEqual(valid),"Auditor positive codec self-test failed.");
        Reject(()=>Decode(packed[..^1],16)); Reject(()=>Decode([..packed,0],16)); Reject(()=>Decode([..packed,..packed],16));
        Reject(()=>Decode(packed,15)); Reject(()=>Decode(packed,17));
        int malformed=0;
        for(int channel=0;channel<4;channel++)
        foreach(uint word in new uint[]{0x80000000,0x7F800000,0xFF800000,0x7FC00000,BitConverter.SingleToUInt32Bits(channel==0?MathF.BitIncrement(1):MathF.BitIncrement(MathF.BitIncrement(12)))})
        {
            byte[] bad=new byte[16];BinaryPrimitives.WriteUInt32LittleEndian(bad.AsSpan(channel*4),word); Reject(()=>Channels(bad,1));malformed++;
        }
        Console.WriteLine($"PASS AUDITOR SELF-TEST: exact codec, 5 malformed streams and {malformed} malformed channel words.");
    }
}

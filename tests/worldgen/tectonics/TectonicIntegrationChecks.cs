// Verifies the real atomic schema-2 pipeline against unchanged complete historical inputs and field vectors.
// Exercises checked readers, failure boundaries, lifecycle and explicit codec-only source transitions.
using System.Buffers.Binary;
using System.IO.Compression;
using System.Text;
using System.Security.Cryptography;
using System.Text.Json;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;
using static Evolve.WorldGeneration.Tectonics.Checks.TectonicCheckFixtures;

namespace Evolve.WorldGeneration.Tectonics.Checks;

internal static class TectonicIntegrationChecks
{
    internal static readonly string[] Steps = ["BeforePartition","Partition","Motion","Boundaries","Sources","Distances","Influence","Mantle",
        "Encoded","ValidatedLegacy","ValidatedProfile","ValidationSources","ValidationDistances","ValidationInfluence","ValidationPotential",
        "ValidationMantle","ValidatedDraft","ImmutableCopy","BeforeSuccess"];
    internal sealed record Vector(string Size, long Seed, string File, int RawBytes, string Sha256, string CompressedSha256);

    // The historical lock is retained. Only the two explicitly authorized codec/executor sources may transition.
    internal static string ExpectedSourceHash(string root, string path, string previous)
    {
        if (path is not ("engine/worldgen/layers/tectonics/TectonicData.cs" or "engine/worldgen/layers/tectonics/TectonicPlatesLayer.cs")) return previous;
        using var document = JsonDocument.Parse(File.ReadAllText(Path.Combine(root,"tests/worldgen/tectonics/integration-source-transition.json")));
        Require(document.RootElement.GetProperty("Authorization").GetString()=="WG-01-E4-01; schema-2 codec and atomic executor only; frozen numeric profiles unchanged", "Wrong source transition authorization.");
        var rows=document.RootElement.GetProperty("Sources").EnumerateArray().ToArray();
        Require(rows.Length==2,"Unexpected numeric source exception count.");
        var row=rows.Single(item=>item.GetProperty("Path").GetString()==path);
        Require(row.GetProperty("BeforeNormalizedSha256").GetString()==previous,"Historical dependency hash was replaced.");
        string expected=row.GetProperty("AfterNormalizedSha256").GetString()!;
        string diagnostic=Path.Combine(root,"tests/worldgen/tectonics/diagnostic-source-transition.json");
        if(path=="engine/worldgen/layers/tectonics/TectonicPlatesLayer.cs" && File.Exists(diagnostic))
        {
            using var followup=JsonDocument.Parse(File.ReadAllText(diagnostic));var change=followup.RootElement;
            Require(change.GetProperty("Authorization").GetString()=="WG-01-E4-02 MINOR-01; stage-specific diagnostics only" &&
                change.GetProperty("BaselineCommit").GetString()=="3cdb01802dcb8039ce81007db8e6734d8303d839" &&
                change.GetProperty("Path").GetString()==path && change.GetProperty("BeforeNormalizedSha256").GetString()==expected,
                "Unknown diagnostic source transition.");
            expected=change.GetProperty("AfterNormalizedSha256").GetString()!;
        }
        return expected;
    }

    internal static byte[] Bytes(LayerData<uint> words)
    {
        byte[] result=new byte[checked(words.Count*4)];
        for(int i=0;i<words.Count;i++) BinaryPrimitives.WriteUInt32LittleEndian(result.AsSpan(i*4),words[i]);
        return result;
    }
    private static byte[] Decode(string path,int length)
    {
        byte[] compressed=File.ReadAllBytes(path),raw=new byte[length]; using var decoder=new BrotliDecoder();
        Require(decoder.Decompress(compressed,raw,out int consumed,out int written)==System.Buffers.OperationStatus.Done &&
            consumed==compressed.Length && written==length,"Nonexact reference Brotli stream.");return raw;
    }
    private static string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes));

    internal static void CompareFrozen(HexGridData grid, LayerData<uint> words, long seed)
    {
        var data=TectonicData.FromLayerData(words,grid);
        Require(data.SchemaVersion==2 && words[2]==31 && data.HasMotion && data.HasBoundaries && data.HasInfluence && data.HasMantle &&
            data.PartitionRevision==2 && data.MotionRevision==1 && data.InfluenceRevision==1 && data.MantleRevision==1,"Wrong integrated identity.");
        Require(words.Count*4==624L+33L*grid.CellCount+20L*data.BoundaryCount,"Schema-2 byte formula mismatch.");
        var profile=data.DynamicsProfile;
        Require(profile.MantleModelKind==1 && profile.BroadFrequency==2 && profile.RegionalFrequency==6 && profile.SeedPolicyRevision==1 &&
            profile.RadiusPolicyRevision==1 && profile.TectonicWeight==2 && profile.BroadWeight==2 && profile.RegionalWeight==2 && profile.ReferenceSpeed==1,
            "Published frozen profile differs.");
        string name=$"{data.Size}-{seed}";
        Require(Bytes(OwnershipOnly(words)).SequenceEqual(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"vectors",name+".words"))),"Original R projection changed.");
        Require(Bytes(MotionOnly(words)).SequenceEqual(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"motion-vectors",name+".words"))),"Original M projection changed.");
        byte[] i=Bytes(words).AsSpan(checked((int)words[13]*4),grid.CellCount*16).ToArray();
        byte[] m=Bytes(words).AsSpan(checked((int)words[23]*4),grid.CellCount*16).ToArray();
        Require(i.SequenceEqual(Decode(Path.Combine(AppContext.BaseDirectory,"influence-vectors",name+".influence.br"),i.Length)),"Published Influence words changed.");
        Require(m.SequenceEqual(Decode(Path.Combine(AppContext.BaseDirectory,"mantle-candidate-vectors",name+".mantle-candidate.br"),m.Length)),"Published Mantle words changed.");
        for(int cell=0;cell<grid.CellCount;cell++)
        {
            var a=data.GetInfluence(cell);var b=data.GetMantle(cell);
            Require(a.DistanceToBoundary==BinaryPrimitives.ReadUInt32LittleEndian(i.AsSpan(cell*16)),"Typed distance changed.");
            float[] values=[a.Compression,a.Extension,a.Shear,b.Potential,b.FlowX,b.FlowY,b.SignedVertical];
            for(int channel=0;channel<7;channel++)
            {
                uint expected=channel<3 ? BinaryPrimitives.ReadUInt32LittleEndian(i.AsSpan(cell*16+4+channel*4)) :
                    BinaryPrimitives.ReadUInt32LittleEndian(m.AsSpan(cell*16+(channel-3)*4));
                Require(BitConverter.SingleToUInt32Bits(values[channel])==expected,"Typed field word differs.");
            }
            Require(b.Upwelling==Math.Max(0,b.SignedVertical) && b.Downwelling==Math.Max(0,-b.SignedVertical) &&
                b.Magnitude==Math.Sqrt((double)b.FlowX*b.FlowX+(double)b.FlowY*b.FlowY),"Derived value semantics differ.");
        }
    }

    internal static void Export(string directory)
    {
        if(Directory.Exists(directory)&&Directory.EnumerateFileSystemEntries(directory).Any()) throw new ArgumentException("Use an empty new reference directory.");
        Directory.CreateDirectory(directory);var rows=new List<Vector>();
        foreach(var size in Enum.GetValues<MapSize>()) foreach(long seed in TectonicInfluenceFinalChecks.Seeds)
        {
            var(grid,words)=GenerateIntegrated(size,seed);CompareFrozen(grid,words,seed);
            byte[] raw=Bytes(words);string file=$"{size}-{seed}.schema2.br";
            using(var stream=File.Create(Path.Combine(directory,file)))using(var encoder=new BrotliStream(stream,CompressionLevel.SmallestSize)) encoder.Write(raw);
            rows.Add(new(size.ToString(),seed,file,raw.Length,Hash(raw),Hash(File.ReadAllBytes(Path.Combine(directory,file)))));
            Console.WriteLine($"E4 VECTOR {size}/{seed}: {raw.Length} bytes; all four frozen sections matched; SHA256={Hash(raw)}");
        }
        File.WriteAllText(Path.Combine(directory,"manifest.json"),JsonSerializer.Serialize(rows,new JsonSerializerOptions{WriteIndented=true}));
    }

    internal static void Compatibility()
    {
        var rows=JsonSerializer.Deserialize<Vector[]>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"integrated-vectors","manifest.json")))!;
        Require(rows.Length==15 && rows.Select(row=>(row.Size,row.Seed)).Distinct().Count()==15,"Incomplete schema-2 references.");
        int cases=0;
        foreach(var row in rows)
        {
            byte[] compressed=File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"integrated-vectors",row.File));
            Require(Hash(compressed)==row.CompressedSha256,"Integrated physical checksum differs.");
            byte[] expected=Decode(Path.Combine(AppContext.BaseDirectory,"integrated-vectors",row.File),row.RawBytes);
            Require(Hash(expected)==row.Sha256,"Integrated raw checksum differs.");
            foreach(var type in Enum.GetValues<WorldType>())
            {
                var(grid,words)=GenerateIntegrated(Enum.Parse<MapSize>(row.Size),row.Seed,type);
                CompareFrozen(grid,words,row.Seed);Require(Bytes(words).SequenceEqual(expected),"Full schema-2 determinism/type independence differs.");cases++;
            }
        }
        Console.WriteLine($"E4 COMPATIBILITY: {cases}/60 full integrated cases; 15 new schema-2 buffers and all 60 original R/M/Influence/Mantle buffers matched.");
    }

    internal static void Malformed()
    {
        var(grid,words)=GenerateIntegrated(MapSize.Small);var data=TectonicData.FromLayerData(words,grid);
        void Reject(uint[] bad)=>Expect<ArgumentException>(()=>TectonicData.FromLayerData(new LayerData<uint>(GenerationStage.Tectonics,bad),grid));
        void Change(int offset,uint value){var bad=words.ToArray();bad[offset]=value;Reject(bad);}
        foreach(int header in Enumerable.Range(0,32)) Change(header,uint.MaxValue);
        foreach(int offset in Enumerable.Range(checked((int)words[26]),12)) Change(offset,uint.MaxValue);
        foreach(uint flags in new uint[]{0,1,7,15,23,30,63}) Change(2,flags);
        foreach(uint schema in new uint[]{0,1,3,uint.MaxValue}) Change(1,schema);
        foreach(int offset in new[]{13,23,26}) foreach(uint bad in new uint[]{0,1,uint.MaxValue,words[offset]-1,words[offset]+1}) Change(offset,bad);
        foreach(int header in new[]{18,25}) Change(header,2);
        foreach(int section in new[]{checked((int)words[13]),checked((int)words[23])})
        for(int channel=0;channel<4;channel++)
        foreach(uint invalid in new uint[]{0x80000000,0x7FC00000,0x7F800000,0xFF800000,uint.MaxValue}) Change(section+channel,invalid);
        Change(checked((int)words[13]+data.GetBoundary(0).FirstCellId*4),1); // Endpoint distance zero cannot become one.
        Change(checked((int)words[13])+1,words[checked((int)words[13])+1]^1);
        Change(checked((int)words[23])+1,words[checked((int)words[23])+1]^1);
        Change(checked((int)words[23]),BitConverter.SingleToUInt32Bits(2));
        Reject(words.Take(words.Count-1).ToArray());Reject([..words,0]);
        foreach(var legacy in new[]{OwnershipOnly(words),MotionOnly(words)})
        {
            var old=TectonicData.FromLayerData(legacy,grid);
            Require(old.SchemaVersion==1 && !old.HasInfluence && !old.HasMantle,"Legacy reader enabled absent fields.");
            Expect<InvalidOperationException>(()=>old.GetInfluence(0));Expect<InvalidOperationException>(()=>old.GetMantle(0));
            Expect<InvalidOperationException>(()=>_=old.DynamicsProfile);
            Expect<ArgumentOutOfRangeException>(()=>old.GetInfluence(-1));Expect<ArgumentOutOfRangeException>(()=>old.GetMantle(grid.CellCount));
        }
        Expect<ArgumentOutOfRangeException>(()=>data.GetInfluence(-1));Expect<ArgumentOutOfRangeException>(()=>data.GetMantle(grid.CellCount));
        uint[] mutable=words.ToArray();var copy=new LayerData<uint>(GenerationStage.Tectonics,mutable);var view=TectonicData.FromLayerData(copy,grid);
        var prior=view.GetMantle(0);Array.Fill(mutable,uint.MaxValue);
        Require(copy.SequenceEqual(words)&&view.GetMantle(0)==prior,"Published values retained mutable input.");
        foreach(var type in new[]{typeof(TectonicCellInfluence),typeof(MantleConvectionCell),typeof(TectonicDynamicsProfile)})
            Require(type.GetProperties().All(property=>property.SetMethod is null),"Mutable dynamics metadata escaped.");
        Console.WriteLine("E4 MALFORMED: all header/profile words, feature/revision/offset corruption, complete field mismatches, legacy absence and immutable views passed.");
    }

    internal static void Atomic()
    {
        foreach(string target in Steps)
        {
            bool inject=true;GenerationContext? context=null;LayerData? grid=null;
            var runner=Orchestrator(new TectonicPlatesLayer(step=>
            {
                Require(context!.GetLayerData(GenerationStage.Tectonics) is null && context.GetProgress().GetStatus(GenerationStage.Tectonics)==GenerationStageStatus.Running,
                    "Partial publication during a private boundary.");
                if(inject && step==target){inject=false;throw new InvalidOperationException("Injected "+step);}
            }));
            context=runner.CreateGeneration(Request(MapSize.Small,-1));runner.RunNext(context);grid=context.GetLayerData(GenerationStage.Grid);
            runner.RunNext(context);
            Require(!inject && context.GetProgress().GetStatus(GenerationStage.Tectonics)==GenerationStageStatus.Failed && context.GetLayerData(GenerationStage.Tectonics) is null &&
                ReferenceEquals(grid,context.GetLayerData(GenerationStage.Grid)),"Boundary failure published partial data or altered Grid.");
            runner.RunNext(context);Require(context.GetProgress().GetStatus(GenerationStage.Tectonics)==GenerationStageStatus.Completed,"Retry failed.");
            var previous=Published(context);var old=TectonicData.FromLayerData(previous,new(MapSize.Small));var value=old.GetMantle(0);
            runner.RunAll(context);var historical=runner.FinalizeWorld(context);runner.RebuildFrom(context,GenerationStage.Tectonics);
            Require(context.GetLayerData(GenerationStage.Tectonics) is null && ReferenceEquals(grid,context.GetLayerData(GenerationStage.Grid)),"Rebuild kept dynamics or invalidated Grid.");
            runner.RunUntil(context,GenerationStage.Tectonics);
            Require(previous.SequenceEqual(Published(context)) && old.GetMantle(0)==value && historical.GetLayerData(GenerationStage.Tectonics)==previous,
                "Retry/rebuild changed historical immutable dynamics.");
        }
        using var entered=new ManualResetEventSlim();using var release=new ManualResetEventSlim();
        GenerationContext? active=null;WorldGenerationOrchestrator? coordinator=null;
        coordinator=Orchestrator(new TectonicPlatesLayer(step=>
        {
            if(step!="Mantle")return;
            Expect<InvalidOperationException>(()=>coordinator!.RunNext(active!));
            entered.Set();if(!release.Wait(TimeSpan.FromSeconds(30)))throw new TimeoutException("Concurrency check release timed out.");
        }));
        active=coordinator.CreateGeneration(Request(MapSize.Small));coordinator.RunNext(active);
        var work=Task.Run(()=>coordinator.RunNext(active));
        try
        {
            Require(entered.Wait(TimeSpan.FromSeconds(30)),"Concurrent pipeline did not reach Mantle.");
            Expect<InvalidOperationException>(()=>coordinator.RunAll(active));Expect<InvalidOperationException>(()=>coordinator.RebuildFrom(active,GenerationStage.Grid));
            Expect<InvalidOperationException>(()=>coordinator.FinalizeWorld(active));
            Require(active.GetLayerData(GenerationStage.Tectonics) is null,"Running dynamics leaked.");
        }
        finally{release.Set();}work.GetAwaiter().GetResult();
        Require(active.GetProgress().GetStatus(GenerationStage.Tectonics)==GenerationStageStatus.Completed,"Concurrent/reentrant rejection damaged pipeline.");
        Console.WriteLine($"E4 ATOMIC: {Steps.Length} private boundaries failed/retried/rebuilt without partial publication; historical snapshots and concurrent/reentrant rejection passed.");
    }

    internal static void Diagnostics()
    {
        string[] labels=["R partition","R partition","M motion","M boundaries","Influence sources","Influence distances",
            "Influence propagation","Mantle generation","encoding","R/M validation","profile validation","Influence sources validation",
            "Influence distances validation","Influence field validation","Mantle potential validation","Mantle flow validation",
            "complete candidate validation","immutable copy","completion"];
        for(int index=0;index<Steps.Length;index++)
        foreach(bool argumentFailure in new[]{true,false})
        {
            bool inject=true;string step=Steps[index];
            var runner=Orchestrator(new TectonicPlatesLayer(current=>
            {
                if(inject && current==step)
                {
                    inject=false;
                    if(argumentFailure)throw new ArgumentException("diagnostic probe");
                    throw new InvalidOperationException("diagnostic probe");
                }
            }));
            var context=runner.CreateGeneration(Request(MapSize.Small));runner.RunNext(context);var grid=context.GetLayerData(GenerationStage.Grid);
            var progress=runner.RunNext(context);string message=progress.GetFailure(GenerationStage.Tectonics)??"";
            Require(progress.GetStatus(GenerationStage.Tectonics)==GenerationStageStatus.Failed && message.Contains(labels[index],StringComparison.Ordinal) &&
                message.Contains("diagnostic probe",StringComparison.Ordinal) && !message.Contains("Invalid tectonic partition",StringComparison.Ordinal) &&
                context.GetLayerData(GenerationStage.Tectonics) is null && ReferenceEquals(grid,context.GetLayerData(GenerationStage.Grid)),"Wrong failure phase or partial publication.");
            runner.RunNext(context);Require(context.GetProgress().GetStatus(GenerationStage.Tectonics)==GenerationStageStatus.Completed,"Diagnostic failure damaged retry.");
        }
        Console.WriteLine("E4-02 DIAGNOSTICS: 38 phase-tagged argument/exception failures, intact Grid, no partial publication and deterministic retry passed.");
    }
}

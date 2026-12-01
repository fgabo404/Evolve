// Exercises E3-FIX01 manifest trust boundaries and independent diagnostic rejection.
// Pins the E3-FINAL dependency closure and fifteen original physical/logical references without regeneration.
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;
using static Evolve.WorldGeneration.Tectonics.Checks.TectonicCheckFixtures;

namespace Evolve.WorldGeneration.Tectonics.Checks;

internal static class MantleVerificationChecks
{
    internal static void Run()
    {
        string json=File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"mantle-candidate-vectors","manifest.json"));
        var valid=JsonNode.Parse(json)!.AsObject(); int rejected=0;
        void Reject(string malformed)
        {
            try { MantleCandidateVectors.ReadManifest(malformed); }
            catch(JsonException exception)
            { Require(!string.IsNullOrWhiteSpace(exception.Message),"Missing JSON diagnostic."); rejected++; return; }
            throw new InvalidOperationException("Malformed JSON did not produce a controlled JsonException.");
        }
        Reject("null"); Reject("[]"); Reject("{}");
        var selectors=new Func<JsonObject,JsonObject>[]
        {
            root=>root,root=>root["Identity"]!.AsObject(),root=>root["Parameters"]!.AsObject(),
            root=>root["Seeds"]![0]!.AsObject(),root=>root["Cases"]![0]!.AsObject()
        };
        foreach(var select in selectors)
        foreach(string name in select(valid).Select(property=>property.Key).ToArray())
        {
            var changed=valid.DeepClone().AsObject(); select(changed)[name]=null; Reject(changed.ToJsonString());
            changed=valid.DeepClone().AsObject(); select(changed).Remove(name);
            // CompressedBytes is additive format-1 metadata: absence reads the original E3-FINAL contract.
            if(name=="CompressedBytes") MantleCandidateVectors.ReadManifest(changed.ToJsonString());
            else Reject(changed.ToJsonString());
        }
        foreach(string array in new[]{"Seeds","Cases"})
        foreach(int index in new[]{0,valid[array]!.AsArray().Count-1})
        {
            var changed=valid.DeepClone().AsObject(); changed[array]![index]=null; Reject(changed.ToJsonString());
            changed=valid.DeepClone().AsObject(); changed[array]![index]="wrong element type"; Reject(changed.ToJsonString());
        }
        var legacy=valid.DeepClone().AsObject();
        foreach(var row in legacy["Cases"]!.AsArray()) row!.AsObject().Remove("CompressedBytes");
        MantleCandidateVectors.ReadManifest(legacy.ToJsonString());
        Expect<JsonException>(()=>MantleCandidateVectors.ValidateManifest(null));
        Console.WriteLine($"E3-FIX01 JSON: {rejected} null/missing/wrong-kind cases rejected with diagnostics; historical format-1 length omission remains readable.");
        VerifyLock(); VerifyBudgetRejection();
    }

    // Source hashes normalize only checkout line endings; unrelated VERSION changes do not affect this lock.
    private static void VerifyLock()
    {
        var directory=new DirectoryInfo(AppContext.BaseDirectory);
        while(directory is not null && !File.Exists(Path.Combine(directory.FullName,"architecture.MD"))) directory=directory.Parent;
        Require(directory is not null,"Run dependency verification from a repository checkout or source archive.");
        string root=directory!.FullName;
        using var document=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"mantle-verification-lock.json")));
        Require(document.RootElement.GetProperty("BaselineCommit").GetString()=="89ea9ad5132b32e8bc14e0ca74f7a99a8469dc74","Wrong numerical baseline.");
        var dependencies=document.RootElement.GetProperty("Dependencies"); Require(dependencies.GetArrayLength()==29,"Incomplete dependency closure.");
        foreach(var dependency in dependencies.EnumerateArray())
        {
            string text=File.ReadAllText(Path.Combine(root,dependency.GetProperty("Path").GetString()!));
            string Hash(string value)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value.Replace("\r\n","\n",StringComparison.Ordinal))));
            string expected=TectonicIntegrationChecks.ExpectedSourceHash(root, dependency.GetProperty("Path").GetString()!,
                dependency.GetProperty("NormalizedSha256").GetString()!);
            Require(Hash(text)==expected,"Numeric dependency changed without explicit compatibility review: "+dependency.GetProperty("Path").GetString());
            Require(Hash(text+" ")!=expected,"Dependency fingerprint mutation control failed.");
        }
        var manifest=MantleCandidateVectors.ReadManifest(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"mantle-candidate-vectors","manifest.json")));
        var vectors=document.RootElement.GetProperty("Vectors"); Require(vectors.GetArrayLength()==15,"Incomplete baseline vector lock.");
        foreach(var vector in vectors.EnumerateArray())
        {
            string file=vector.GetProperty("File").GetString()!;
            foreach(var row in manifest.Cases.Where(row=>row.File==file))
                Require(row.RawSha256==vector.GetProperty("RawSha256").GetString() && row.CompressedSha256==vector.GetProperty("CompressedSha256").GetString()
                    && row.RawBytes==vector.GetProperty("RawBytes").GetInt32() && row.CompressedBytes==vector.GetProperty("CompressedBytes").GetInt32(),
                    "E3-FINAL vector identity changed.");
            byte[] bytes=File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"mantle-candidate-vectors",file));
            Require(bytes.Length==vector.GetProperty("CompressedBytes").GetInt32() && Convert.ToHexString(SHA256.HashData(bytes))==vector.GetProperty("CompressedSha256").GetString(),"Original physical vector changed.");
        }
        Console.WriteLine("E3-FIX01 LOCK: 29 source dependencies and 15 original compressed/raw identities preserved.");
    }

    // Test-only corruption proves global verification rejects diagnostic metadata independently of payloads.
    private static void VerifyBudgetRejection()
    {
        var grid=new HexGridData(MapSize.Small); float[] potential=new float[grid.CellCount]; potential[0]=.25f;
        var field=MantleConvectionField.Build(grid,MantlePotentialField.FromValues(potential));
        MantleIndependentOracle.Check(grid,field);
        var property=typeof(MantleConvectionField).GetField("<Balance>k__BackingField",BindingFlags.Instance|BindingFlags.NonPublic)!;
        var original=field.Balance;
        try
        {
            foreach(var wrong in new[]{original with {DoubleBudget=original.DoubleBudget*2}, original with {FloatBudget=original.FloatBudget*2},
                original with {DoubleSum=double.Epsilon},original with {FloatSum=double.Epsilon},original with {RoundingErrorUpper=1}})
            {
                property.SetValue(field,wrong);
                Expect<InvalidOperationException>(()=>MantleIndependentOracle.Check(grid,field));
            }
        }
        finally { property.SetValue(field,original); }
        MantleIndependentOracle.Check(grid,field);
        Console.WriteLine("E3-FIX01 GLOBAL: five forged sum/budget/rounding diagnostics rejected; independent full reconstruction passed.");
    }
}

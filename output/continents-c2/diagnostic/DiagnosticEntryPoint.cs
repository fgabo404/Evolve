// Records all bounded production Continents attempts, including invalid assemblies, without publishing them.
// Uses private-method reflection only in ignored diagnostic tooling; validates the actual public generator separately.
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

internal static class DiagnosticEntryPoint
{
    private sealed class Missing(GenerationStage stage) : IWorldGenerationLayer
    { public GenerationStage Stage => stage; public LayerExecutionResult Execute(GenerationLayerInputs _) => LayerExecutionResult.Failed("Later stage unavailable."); }
    private static void Main(string[] args)
    {
        string destination=Path.GetFullPath(args[0]);Directory.CreateDirectory(destination);
        var rows=new List<object>();var summary=new List<string>{"Size,Seed,Success,Attempt,InitialGroups,MainComponents,IslandComponents,LandPct,IslandPct,Milliseconds,AllocatedBytes,SHA256"};
        var policy=new ContinentsProfile();var generator=new ContinentsGenerator(policy);
        var method=typeof(ContinentsGenerator).GetMethod("Assemble",BindingFlags.Instance|BindingFlags.NonPublic)!;
        bool smoke=args.Contains("--smoke");
        foreach(var size in (smoke?new[]{MapSize.Small}:Enum.GetValues<MapSize>()))
        foreach(long seed in (smoke?new long[]{0,-1,1,2,17}:new long[]{0,-1,long.MinValue,long.MaxValue,1,2,17,42,8675309,-2026}))
        {
            var runner=new WorldGenerationOrchestrator(new WorldGenerationLayerRegistry(Enum.GetValues<GenerationStage>().Select(s=>s switch{GenerationStage.Grid=>(IWorldGenerationLayer)new HexGridLayer(),GenerationStage.Tectonics=>new TectonicPlatesLayer(),_=>new Missing(s)})));
            var context=runner.CreateGeneration(new(seed,new(WorldType.Continents,size)));runner.RunUntil(context,GenerationStage.Tectonics);
            var grid=new HexGridData(size);var tectonics=TectonicData.FromLayerData(context.GetLayerData(GenerationStage.Tectonics)!,grid);
            var random=new DeterministicStageRandom(DeterministicStageRandom.DeriveSeed(seed,GenerationStage.Landmasses));var attempts=new List<object>();bool success=false;string hash="";int accepted=0;
            for(int attempt=1;attempt<=policy.MaximumAttempts;attempt++)
            {
                var result=method.Invoke(generator,[grid,tectonics,new DeterministicStageRandom(random.NextUInt64())]);
                if(result is null){attempts.Add(new{Attempt=attempt,Success=false,Failure="Initial nucleus placement or budget."});Console.WriteLine($"ATTEMPT {size}/{seed}/{attempt}: initial assembly failed");continue;}
                var t=result.GetType();bool[] mask=(bool[])t.GetProperty("Land")!.GetValue(result)!;int[][] nuclei=(int[][])t.GetProperty("Nuclei")!.GetValue(result)!;
                int[] labels=Label(grid,mask);var areas=labels.Where(v=>v>0).GroupBy(v=>v).ToDictionary(g=>g.Key,g=>g.Count());int total=areas.Values.Sum();int cutoff=(int)Math.Ceiling(total*policy.MinimumContinentShare);
                int main=areas.Values.Count(v=>v>=cutoff),islands=areas.Count-main,islandCells=areas.Values.Where(v=>v<cutoff).Sum();
                success=total>=Math.Ceiling(grid.CellCount*.4)&&total<=Math.Floor(grid.CellCount*.45)&&main>=2&&main<=4&&islands<=6&&islandCells<=total*.05;
                var candidate=LandmassData.CreateCandidate(grid,labels);hash=Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(candidate.ToArray().AsSpan())));
                attempts.Add(new{Attempt=attempt,Success=success,InitialGroups=nuclei.Length,MainComponents=main,IslandComponents=islands,LandCells=total,IslandCells=islandCells,Areas=areas.Values.OrderDescending().ToArray(),Nuclei=nuclei,FinalNucleusComponents=nuclei.Select(group=>group.Select(cell=>labels[cell]).Distinct().ToArray()).ToArray(),SHA256=hash});
                Console.WriteLine($"ATTEMPT {size}/{seed}/{attempt}: valid={success} groups={nuclei.Length} main={main} islands={islands} land={100d*total/grid.CellCount:F3}% areas={string.Join('/',areas.Values.OrderDescending())}");
                File.WriteAllBytes(Path.Combine(destination,$"{size}-{seed}-attempt-{attempt}.words"),MemoryMarshal.AsBytes(candidate.ToArray().AsSpan()).ToArray());
                if(success)
                {
                    long start=GC.GetAllocatedBytesForCurrentThread();var timer=Stopwatch.StartNew();var actual=generator.Generate(grid,tectonics,new(DeterministicStageRandom.DeriveSeed(seed,GenerationStage.Landmasses)));timer.Stop();long bytes=GC.GetAllocatedBytesForCurrentThread()-start;
                    if(!actual.SequenceEqual(candidate))throw new InvalidOperationException("Public generation differs from traced production attempts.");
                    summary.Add(FormattableString.Invariant($"{size},{seed},true,{attempt},{nuclei.Length},{main},{islands},{100d*total/grid.CellCount:F6},{100d*islandCells/total:F6},{timer.Elapsed.TotalMilliseconds:F3},{bytes},{hash}"));accepted=attempt;break;
                }
            }
            if(!success)summary.Add($"{size},{seed},false,{policy.MaximumAttempts},,,,,,,,");
            rows.Add(new{Size=size.ToString(),Seed=seed.ToString(),Success=success,AcceptedAttempt=accepted,Attempts=attempts});
            File.WriteAllText(Path.Combine(destination,"attempts.json"),JsonSerializer.Serialize(rows,new JsonSerializerOptions{WriteIndented=true}));File.WriteAllLines(Path.Combine(destination,"summary.csv"),summary);
        }
    }
    private static int[] Label(HexGridData grid,bool[] mask)
    {
        var result=new int[grid.CellCount];var queue=new Queue<int>();int positive=0,negative=0;
        for(int cell=0;cell<result.Length;cell++)
        {
            if(result[cell]!=0)continue;int id=mask[cell]?++positive:--negative;result[cell]=id;queue.Enqueue(cell);
            while(queue.TryDequeue(out int current))foreach(int next in grid.GetNeighbors(current))if(result[next]==0&&mask[next]==mask[cell]){result[next]=id;queue.Enqueue(next);}
        }
        return result;
    }
}

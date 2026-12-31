// Measures historical or current private Elevation components and CORE execution on a fixed immutable input cohort.
// Test-only sampling records observer overhead, GC activity and sampled memory; it never rewrites production or references.
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Elevation;
using Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;
namespace Evolve.WorldGeneration.Elevation.Checks;
internal static class ElevationPerformanceChecks
{
    private static double consumed;
    private const int Warmups=2, Repetitions=9;
    private static void Collect(){GC.Collect();GC.WaitForPendingFinalizers();GC.Collect();}
    // A separate observer samples endpoints/peaks; 2 ms sampling cannot prove an exact instantaneous maximum.
    private sealed class MemoryObserver:IDisposable
    {
        private readonly Thread worker;
        private volatile bool stop;
        internal long ManagedPeak,PrivatePeak,WorkingPeak;
        internal MemoryObserver(){worker=new Thread(()=>{using var p=Process.GetCurrentProcess();while(!stop){p.Refresh();ManagedPeak=Math.Max(ManagedPeak,GC.GetTotalMemory(false));PrivatePeak=Math.Max(PrivatePeak,p.PrivateMemorySize64);WorkingPeak=Math.Max(WorkingPeak,p.WorkingSet64);Thread.Sleep(2);}}){IsBackground=true};worker.Start();}
        public void Dispose(){stop=true;worker.Join();}
    }
    private sealed class Probe(IWorldGenerationLayer real,Action<long,long> report):IWorldGenerationLayer
    {
        public GenerationStage Stage=>GenerationStage.Elevation;
        public LayerExecutionResult Execute(GenerationLayerInputs inputs){long a=GC.GetAllocatedBytesForCurrentThread(),s=Stopwatch.GetTimestamp();var r=real.Execute(inputs);report(Stopwatch.GetTimestamp()-s,GC.GetAllocatedBytesForCurrentThread()-a);return r;}
    }
    // Fresh contexts replay real preceding immutable publications; upstream geographic generation is outside measured operations.
    private sealed class Replay(GenerationStage stage,LayerData? data):IWorldGenerationLayer
    {
        public GenerationStage Stage=>stage;
        public LayerExecutionResult Execute(GenerationLayerInputs inputs)=>data is null?LayerExecutionResult.Failed("Test-only unavailable stage."):LayerExecutionResult.Success(data);
    }
    internal static void Run(WorldType type,MapSize size,string directory,bool current=false)
    {
        Directory.CreateDirectory(directory);string file=Path.Combine(directory,$"{type}-{size}.csv");if(File.Exists(file))throw new IOException("Use a fresh benchmark destination.");
        var w=TerrainDetailChecks.Create(type,size,0);int n=w.Grid.CellCount;
        var b=w.Base;var t=w.Relief;var m=w.Mantle;var d=new TerrainDetail(w.Request,w.Grid,w.Tectonics,w.Landmass,b,t,m);
        var mountains=current?new ExceptionalMountainSystems(w.Request,w.Grid,w.Tectonics,w.Landmass,d,w.Relief):null;
        var samples=Enumerable.Range(0,n).Select(i=>d.GetSample(i).Provisional+(mountains?.GetAdjustment(i)??0)).ToArray();
        if(current)
        {
            var coast=new AdaptiveCoastalTransition(w.Request,w.Grid,w.Tectonics,w.Landmass,b.Geometry,d,mountains!,samples);
            for(int cell=0;cell<n;cell++)samples[cell]+=coast.GetAdjustment(cell);
        }
        var heights=Enumerable.Range(0,n).Select(i=>ElevationGenerator.Quantize(samples[i],w.Landmass.IsOcean(i))).ToArray();
        LayerData<byte> Generate()=>current?ElevationGenerator.Generate(w.Request,w.Grid,w.Tectonics,w.Landmass):ElevationGenerator.GenerateHistorical(w.Request,w.Grid,w.Tectonics,w.Landmass);
        LayerData<byte>? candidate=null;long bodyTicks=0,bodyAllocated=0;
        var probe=new Probe(new ElevationLayer(!current),(ticks,allocated)=>{bodyTicks=ticks;bodyAllocated=allocated;});
        var runner=new WorldGenerationOrchestrator(new WorldGenerationLayerRegistry(Enum.GetValues<GenerationStage>().Select(stage=>stage==GenerationStage.Elevation?(IWorldGenerationLayer)probe:new Replay(stage,stage<GenerationStage.Elevation?w.Publications[(int)stage]:null))));
        var context=runner.CreateGeneration(w.Request);runner.RunUntil(context,GenerationStage.Landmasses);
        var inputs=new GenerationLayerInputs(context,GenerationStage.Elevation);
        using var writer=new StreamWriter(file);writer.WriteLine("phase,iteration,operations,ms,thread_allocated,total_allocated,gc0,gc1,gc2,managed_before,managed_after,managed_sampled_peak,private_before,private_after,private_sampled_peak,working_before,working_after,working_sampled_peak,layer_ms,layer_thread_allocated");
        void Measure(string phase,int operations,Func<double> operation,bool traceBody=false)
        {
            for(int i=0;i<Warmups;i++)consumed+=operation();Collect();
            for(int i=0;i<Repetitions;i++)
            {
                using var observer=new MemoryObserver();using var p=Process.GetCurrentProcess();p.Refresh();long managed=GC.GetTotalMemory(false),priv=p.PrivateMemorySize64,working=p.WorkingSet64;
                int g0=GC.CollectionCount(0),g1=GC.CollectionCount(1),g2=GC.CollectionCount(2);long total=GC.GetTotalAllocatedBytes(false),allocated=GC.GetAllocatedBytesForCurrentThread(),start=Stopwatch.GetTimestamp();
                consumed+=operation();double elapsed=Stopwatch.GetElapsedTime(start).TotalMilliseconds;long threadBytes=GC.GetAllocatedBytesForCurrentThread()-allocated,totalBytes=GC.GetTotalAllocatedBytes(false)-total;
                int dg0=GC.CollectionCount(0)-g0,dg1=GC.CollectionCount(1)-g1,dg2=GC.CollectionCount(2)-g2;
                long after=GC.GetTotalMemory(false);p.Refresh();long pa=p.PrivateMemorySize64,wa=p.WorkingSet64;observer.Dispose();
                writer.WriteLine(phase+","+ElevationMorphologyMetrics.Csv(i,operations,elapsed,threadBytes,totalBytes,dg0,dg1,dg2,managed,after,Math.Max(Math.Max(managed,after),observer.ManagedPeak),priv,pa,Math.Max(Math.Max(priv,pa),observer.PrivatePeak),working,wa,Math.Max(Math.Max(working,wa),observer.WorkingPeak),traceBody?bodyTicks*1000d/Stopwatch.Frequency:0,traceBody?bodyAllocated:0));writer.Flush();
            }
        }
        Measure("harness-empty",1,()=>0);
        Measure("B-construct",1,()=>{b=ContinentalBase.Create(w.Request,w.Grid,w.Landmass);return b.GetBaseHeight(0);});
        Measure("B-sample",n,()=>{double sum=0;for(int i=0;i<n;i++)sum+=b.GetBaseHeight(i);return sum;});
        Measure("T-construct",1,()=>{t=TectonicRelief.Create(w.Request,w.Grid,w.Tectonics,w.Landmass,b);return t.GetContribution(0);});
        Measure("T-sample",n,()=>{double sum=0;for(int i=0;i<n;i++)sum+=t.GetContribution(i);return sum;});
        Measure("M-construct",1,()=>{m=new MantleAdjustment(w.Request,w.Grid,w.Tectonics,w.Landmass,t);return m.Gain;});
        Measure("M-sample",n,()=>{double sum=0;for(int i=0;i<n;i++)sum+=m.GetSample(i).Provisional;return sum;});
        Measure("D-construct",1,()=>{d=new TerrainDetail(w.Request,w.Grid,w.Tectonics,w.Landmass,b,t,m);return d.CellCount;});
        Measure("D-sample",n,()=>{double sum=0;for(int i=0;i<n;i++)sum+=d.GetSample(i).Provisional;return sum;});
        Measure("quantization",n,()=>{double sum=0;for(int i=0;i<n;i++)sum+=ElevationGenerator.Quantize(samples[i],w.Landmass.IsOcean(i));return sum;});
        Measure("encoding-validation-copy",n,()=>{candidate=ElevationData.CreateCandidate(w.Request,w.Grid,w.Landmass,heights,current?ElevationData.SupportedGenerationRevision:1u);return candidate.Count;});
        TerrainDetailChecks.Require(candidate!.SequenceEqual(Generate()),"Isolated quantization/encoding does not match the complete selected producer.");
        candidate=Generate();
        Measure("reader-validation",n,()=>ElevationData.FromLayerData(candidate,w.Request,w.Grid,w.Landmass).CellCount);
        Measure("complete-generator",1,()=>{candidate=Generate();return candidate.Count;});
        Measure("layer-validation-generation",1,()=>((LayerData<byte>)new ElevationLayer(!current).Execute(inputs).Candidate!).Count);
        // Candidate generation is excluded here: this isolates the real CORE envelope on a prevalidated immutable candidate.
        var publicationRunner=new WorldGenerationOrchestrator(new WorldGenerationLayerRegistry(Enum.GetValues<GenerationStage>().Select(stage=>(IWorldGenerationLayer)new Replay(stage,stage==GenerationStage.Elevation?candidate:stage<GenerationStage.Elevation?w.Publications[(int)stage]:null))));
        var publicationContext=publicationRunner.CreateGeneration(w.Request);publicationRunner.RunUntil(publicationContext,GenerationStage.Landmasses);
        Measure("CORE-candidate-envelope",1,()=>{publicationRunner.RebuildFrom(publicationContext,GenerationStage.Elevation);publicationRunner.RunNext(publicationContext);return ((LayerData<byte>)publicationContext.GetLayerData(GenerationStage.Elevation)!).Count;});
        Measure("CORE-first-execution",1,()=>{context=runner.CreateGeneration(w.Request);runner.RunUntil(context,GenerationStage.Landmasses);runner.RunNext(context);return ((LayerData<byte>)context.GetLayerData(GenerationStage.Elevation)!).Count;},true);
        Measure("CORE-rebuild",1,()=>{runner.RebuildFrom(context,GenerationStage.Elevation);runner.RunNext(context);return ((LayerData<byte>)context.GetLayerData(GenerationStage.Elevation)!).Count;},true);
        var historical=ElevationPayloadReferences.Read();var e=historical.Entries[$"{type},{size},0"];
        TerrainDetailChecks.Require(candidate!.SequenceEqual(current?Generate():historical.Bytes.AsSpan(e.Offset,e.Length).ToArray()),"Benchmark changed the selected complete result.");
        Collect();long baseline=GC.GetTotalMemory(true);var released=Retention(runner,context);Collect();long retained=GC.GetTotalMemory(true);int alive=released.Count(x=>x.IsAlive);
        TerrainDetailChecks.Require(alive==0,"Rebuilt Elevation snapshots remain retained unexpectedly.");
        File.WriteAllText(Path.Combine(directory,$"{type}-{size}-environment.json"),JsonSerializer.Serialize(new{generationRevision=current?ElevationData.SupportedGenerationRevision:1,algorithm=current?AdaptiveCoastalTransition.AlgorithmRevision:"historical",type=type.ToString(),size=size.ToString(),seed="0",warmups=Warmups,repetitions=Repetitions,process=Environment.ProcessId,runtime=System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription,os=System.Runtime.InteropServices.RuntimeInformation.OSDescription,architecture=System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture.ToString(),processors=Environment.ProcessorCount,processor=Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER"),serverGC=System.Runtime.GCSettings.IsServerGC,latency=System.Runtime.GCSettings.LatencyMode.ToString(),stopwatchFrequency=Stopwatch.Frequency,baselineManaged=baseline,retainedManaged=retained,retentionDelta=retained-baseline,releasedSnapshots=released.Length,aliveSnapshots=alive,checksum=consumed,notes="Single case/process; real prerequisites excluded. Warmups per phase; no forced GC within measured calls. Observer runs outside caller thread allocations; total allocation includes observer. Sampled peaks are lower bounds; endpoint live memory is not owned retained memory. Empty harness is reported without subtraction. Retention test retains one current context, not old snapshots."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS F2 engine {type}/{size}: {17*Repetitions} raw rows; exact selected payload; {released.Length} historical snapshots released.");
    }
    // A complete-byte oracle catches omitted C and stale revision-2 encoding in isolated phase instrumentation.
    internal static void CurrentRevisionControl()
    {
        var w=TerrainDetailChecks.Create(WorldType.Pangea,MapSize.Small,0);
        var d=new TerrainDetail(w.Request,w.Grid,w.Tectonics,w.Landmass,w.Base,w.Relief,w.Mantle);
        var p=new ExceptionalMountainSystems(w.Request,w.Grid,w.Tectonics,w.Landmass,d,w.Relief,out var previous);
        for(int i=0;i<previous.Length;i++)previous[i]+=p.GetAdjustment(i);
        var c=new AdaptiveCoastalTransition(w.Request,w.Grid,w.Tectonics,w.Landmass,w.Base.Geometry,d,p,previous);
        var bytes=Enumerable.Range(0,previous.Length).Select(i=>ElevationGenerator.Quantize(previous[i]+c.GetAdjustment(i),w.Landmass.IsOcean(i))).ToArray();
        var isolated=ElevationData.CreateCandidate(w.Request,w.Grid,w.Landmass,bytes,3);
        TerrainDetailChecks.Require(isolated.SequenceEqual(ElevationGenerator.Generate(w.Request,w.Grid,w.Tectonics,w.Landmass)),"Revision-3 isolated phase differs.");
        var omitted=ElevationData.CreateCandidate(w.Request,w.Grid,w.Landmass,Enumerable.Range(0,previous.Length).Select(i=>ElevationGenerator.Quantize(previous[i],w.Landmass.IsOcean(i))),3);
        TerrainDetailChecks.Require(!isolated.SequenceEqual(omitted),"Negative omitted-C body control was ineffective.");
        TerrainDetailChecks.Require(!isolated.SequenceEqual(ElevationData.CreateCandidate(w.Request,w.Grid,w.Landmass,bytes,2)),"Negative revision-only control was ineffective.");
        TerrainDetailChecks.Require(!isolated.SequenceEqual(ElevationGenerator.GenerateMountainHistorical(w.Request,w.Grid,w.Tectonics,w.Landmass)),"Negative missing-C/revision-2 control was ineffective.");
        Console.WriteLine("PASS isolated revision-3 quantization/encoding identity and missing-C/revision-2 negative control.");
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference[] Retention(WorldGenerationOrchestrator runner,GenerationContext context)
    {
        var result=new WeakReference[8];for(int i=0;i<result.Length;i++){result[i]=new WeakReference(context.GetLayerData(GenerationStage.Elevation)!);runner.RebuildFrom(context,GenerationStage.Elevation);runner.RunNext(context);}return result;
    }
}

// Measures normal integrated stage/checked-reader costs separately from isolated simultaneous-memory probes.
// Child processes retain raw live-GC checkpoints and OS process high-water marks without claiming an exact managed peak.
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text.Json;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;
using static Evolve.WorldGeneration.Tectonics.Checks.TectonicCheckFixtures;

namespace Evolve.WorldGeneration.Tectonics.Checks;

internal static class TectonicIntegrationPerformance
{
    private sealed record Timing(string Size,long Seed,int Batch,bool Warmup,string Phase,double Milliseconds,long AllocatedBytes,int PayloadBytes,string Sha256);
    internal sealed record Checkpoint(string Phase,long ManagedLiveBytes,long HeapSizeBytes,long WorkingSetBytes,long PeakWorkingSetBytes,long ThreadAllocatedSinceStart);
    internal sealed record MemoryCase(string Size,long Seed,int PayloadBytes,long BaselineManagedLiveBytes,long MaximumObservedManagedLiveBytes,
        long MaximumObservedManagedLiveDeltaBytes,long ProcessPeakWorkingSetBytes,Checkpoint[] Checkpoints);
    private static readonly long[] Seeds=[0,-1,long.MinValue,long.MaxValue];

    internal static void MemoryChild(MapSize size,long seed,string file)
    {
        var rows=new List<Checkpoint>();using var process=Process.GetCurrentProcess();
        long startAllocated=GC.GetAllocatedBytesForCurrentThread();
        void Observe(string phase)
        {
            long live=GC.GetTotalMemory(true);var info=GC.GetGCMemoryInfo();process.Refresh();
            rows.Add(new(phase,live,info.HeapSizeBytes,process.WorkingSet64,process.PeakWorkingSet64,
                GC.GetAllocatedBytesForCurrentThread()-startAllocated));
        }
        var runner=Orchestrator(new TectonicPlatesLayer(Observe));var context=runner.CreateGeneration(Request(size,seed));
        runner.RunNext(context);Observe("BaselineAfterGrid");long baseline=rows[0].ManagedLiveBytes;
        runner.RunNext(context);Require(context.GetProgress().GetStatus(GenerationStage.Tectonics)==GenerationStageStatus.Completed,"Memory probe stage failed.");
        Observe("Published");var words=Published(context);var view=TectonicData.FromLayerData(words,new HexGridData(size));Observe("CheckedViewRetained");
        long maximum=rows.Max(row=>row.ManagedLiveBytes);process.Refresh();
        File.WriteAllText(file,JsonSerializer.Serialize(new MemoryCase(size.ToString(),seed,words.Count*4,baseline,maximum,maximum-baseline,
            process.PeakWorkingSet64,rows.ToArray()),new JsonSerializerOptions{WriteIndented=true}));
        GC.KeepAlive(view);GC.KeepAlive(context);
        Console.WriteLine($"E4 MEMORY {size}/{seed}: max observed live delta={maximum-baseline} B; OS high-water={process.PeakWorkingSet64} B; {rows.Count} checkpoints.");
    }

    internal static void Run(string directory)
    {
        if(Directory.Exists(directory)&&Directory.EnumerateFileSystemEntries(directory).Any())throw new ArgumentException("Use a new empty evidence directory.");
        Directory.CreateDirectory(directory);var options=new JsonSerializerOptions{WriteIndented=true};
        File.WriteAllText(Path.Combine(directory,"environment.json"),JsonSerializer.Serialize(new
        {
            Runtime=RuntimeInformation.FrameworkDescription,OS=RuntimeInformation.OSDescription,OSArchitecture=RuntimeInformation.OSArchitecture.ToString(),
            ProcessArchitecture=RuntimeInformation.ProcessArchitecture.ToString(),Processor=Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER"),Environment.ProcessorCount,
            Stopwatch.Frequency,Tiering=Environment.GetEnvironmentVariable("DOTNET_TieredCompilation"),Seeds,
            WarmupBatches=1,MeasuredBatches=3,
            TimingPolicy="Normal public layer; no checkpoints or forced GC inside timed operations. Grid outside timers. Stage includes CORE invocation, all four builders, checked encoding and one immutable copy. Reader separately includes complete Gaussian/flux recomputation. Hashes outside timers.",
            MemoryPolicy="One fresh child per size/seed, no pipeline warmup; forced GC at actual private boundaries. Max observed managed live delta is not an exact between-checkpoint managed peak. OS PeakWorkingSet64 includes process startup/JIT/runtime/probes. Source packed buffer is retained through the checkpoint immediately after its inevitable defensive-copy overlap. Observer rows add small harness overhead. Frozen builder scratch is not individually instrumented."
        },options));
        var timings=new List<Timing>();
        var references=JsonSerializer.Deserialize<TectonicIntegrationChecks.Vector[]>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"integrated-vectors","manifest.json")))!;
        foreach(var size in Enum.GetValues<MapSize>())foreach(long seed in Seeds)
        {
            for(int batch=0;batch<=3;batch++)
            {
                var runner=Orchestrator();var context=runner.CreateGeneration(Request(size,seed));runner.RunNext(context);
                var grid=new HexGridData(size);
                GC.Collect();GC.WaitForPendingFinalizers();GC.Collect();
                long allocated=GC.GetAllocatedBytesForCurrentThread(),start=Stopwatch.GetTimestamp();
                runner.RunNext(context);
                long end=Stopwatch.GetTimestamp(),stageBytes=GC.GetAllocatedBytesForCurrentThread()-allocated;
                Require(context.GetProgress().GetStatus(GenerationStage.Tectonics)==GenerationStageStatus.Completed,"Timed integrated stage failed.");
                var words=Published(context);
                double stageMilliseconds=(end-start)*1000d/Stopwatch.Frequency;
                allocated=GC.GetAllocatedBytesForCurrentThread();start=Stopwatch.GetTimestamp();
                var view=TectonicData.FromLayerData(words,grid);end=Stopwatch.GetTimestamp();
                long decodeBytes=GC.GetAllocatedBytesForCurrentThread()-allocated;
                string hash=TectonicInfluenceVectors.Hash(TectonicIntegrationChecks.Bytes(words));
                Require(hash==references.Single(row=>row.Size==size.ToString()&&row.Seed==seed).Sha256,"Measured complete output differs.");
                timings.Add(new(size.ToString(),seed,batch,batch==0,"IntegratedStage",stageMilliseconds,stageBytes,words.Count*4,hash));
                timings.Add(new(size.ToString(),seed,batch,batch==0,"CheckedReader",(end-start)*1000d/Stopwatch.Frequency,decodeBytes,words.Count*4,hash));
                GC.KeepAlive(view);GC.KeepAlive(context);
            }
            Console.WriteLine($"E4 PERF {size}/{seed}: 1 warmup + 3 normal stage/reader samples; complete hash passed.");
        }
        WriteCsv(Path.Combine(directory,"timings.csv"),timings);
        WriteCsv(Path.Combine(directory,"summary.csv"),timings.Where(row=>!row.Warmup).GroupBy(row=>(row.Size,row.Seed,row.Phase)).Select(group=>new
        {
            group.Key.Size,group.Key.Seed,group.Key.Phase,Samples=group.Count(),MinimumMs=group.Min(row=>row.Milliseconds),
            MedianMs=Median(group.Select(row=>row.Milliseconds)),MaximumMs=group.Max(row=>row.Milliseconds),MeanAllocatedBytes=group.Average(row=>row.AllocatedBytes),
            PayloadBytes=group.First().PayloadBytes
        }));
        var memory=new List<MemoryCase>();
        foreach(var size in Enum.GetValues<MapSize>())foreach(long seed in Seeds)
        {
            string path=Path.GetFullPath(Path.Combine(directory,$"memory-{size}-{seed}.json"));
            string executable=Environment.ProcessPath??throw new InvalidOperationException("Process executable path is unavailable.");
            var info=new ProcessStartInfo(executable){UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true};
            if(string.Equals(Path.GetFileNameWithoutExtension(executable),"dotnet",StringComparison.OrdinalIgnoreCase))
                info.ArgumentList.Add(typeof(TectonicIntegrationPerformance).Assembly.Location);
            foreach(string argument in new[]{"--integrated-memory-case",size.ToString(),seed.ToString(CultureInfo.InvariantCulture),path}) info.ArgumentList.Add(argument);
            using var child=Process.Start(info)??throw new InvalidOperationException("Memory child could not start.");
            var stdout=child.StandardOutput.ReadToEndAsync();var stderr=child.StandardError.ReadToEndAsync();
            if(!child.WaitForExit(120000)){child.Kill(true);throw new TimeoutException("Memory child timeout.");}
            string message=stdout.GetAwaiter().GetResult(),error=stderr.GetAwaiter().GetResult();
            File.WriteAllText(path+".log",message+error);Require(child.ExitCode==0,"Memory child failed: "+error);
            memory.Add(JsonSerializer.Deserialize<MemoryCase>(File.ReadAllText(path))!);Console.Write(message);
        }
        WriteCsv(Path.Combine(directory,"memory-summary.csv"),memory.Select(row=>new
        {
            row.Size,row.Seed,row.PayloadBytes,row.BaselineManagedLiveBytes,row.MaximumObservedManagedLiveBytes,
            row.MaximumObservedManagedLiveDeltaBytes,row.ProcessPeakWorkingSetBytes,Checkpoints=row.Checkpoints.Length
        }));
        Console.WriteLine("E4 PERFORMANCE: 96 raw timing rows, 12 isolated process memory traces; no hardware-independent thresholds or exact managed-peak claim.");
    }

    private static double Median(IEnumerable<double> values)
    {
        double[] ordered=values.Order().ToArray();int count=ordered.Length;
        return count%2==0?ordered[count/2-1]/2+ordered[count/2]/2:ordered[count/2];
    }
    private static void WriteCsv<T>(string path,IEnumerable<T> rows)
    {
        var properties=typeof(T).GetProperties();using var writer=new StreamWriter(path);
        writer.WriteLine(string.Join(",",properties.Select(property=>property.Name)));
        foreach(var row in rows)writer.WriteLine(string.Join(",",properties.Select(property=>"\""+
            Convert.ToString(property.GetValue(row),CultureInfo.InvariantCulture)!.Replace("\"","\"\"")+"\"")));
    }
}

// Verifies selected E2-equivalent doubles, final quantization and actual CORE publication without GPU dependencies.
// Real input worlds are shared; arrays and timing hooks here are diagnostics, never production caches or alternate generators.
using System.Diagnostics;
using System.Security.Cryptography;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Elevation;
using Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;
using Evolve.Game;
namespace Evolve.WorldGeneration.Elevation.Checks;
internal static class ElevationGenerationChecks
{
    private static void Require(bool value,string message)=>TerrainDetailChecks.Require(value,message);
    private sealed class Probe(GenerationStage stage,Func<GenerationLayerInputs,LayerExecutionResult> execute):IWorldGenerationLayer
    {public GenerationStage Stage=>stage;public LayerExecutionResult Execute(GenerationLayerInputs inputs)=>execute(inputs);}
    internal static WorldGenerationOrchestrator Runner(TerrainDetailChecks.World w,IWorldGenerationLayer layer)=>new(new WorldGenerationLayerRegistry(
        Enum.GetValues<GenerationStage>().Select(stage=>stage==GenerationStage.Elevation?layer:new Probe(stage,_=>
            stage<GenerationStage.Elevation?LayerExecutionResult.Success(w.Publications[(int)stage]):LayerExecutionResult.Failed("Test-only unavailable future layer.")))));
    private static byte Oracle(double height,bool ocean)=>ocean?(byte)0:(byte)Math.Floor(Math.Min(99,Math.Max(1,height))+.5);
    internal static void Controls()
    {
        foreach(double h in new[]{-double.MaxValue,-1,0,.5,1,1.5,2.5,98.5,99,99.5,double.MaxValue})
            foreach(bool ocean in new[]{false,true})Require(ElevationGenerator.Quantize(h,ocean)==Oracle(h,ocean),"Final rounding/clamp mismatch.");
        foreach(double invalid in new[]{double.NaN,double.PositiveInfinity,double.NegativeInfinity})foreach(bool ocean in new[]{false,true})
        {bool rejected=false;try{ElevationGenerator.Quantize(invalid,ocean);}catch(ArgumentException){rejected=true;}Require(rejected,"Non-finite final height accepted.");}
        foreach(var type in TerrainDetailChecks.Types)
            Require(TerrainDetailProfile.ForWorldType(type).Variant==TerrainDetailVariant.Balanced,"Automatic detail is not BALANCED.");
    }
    internal static void Lifecycle()
    {
        var w=TerrainDetailChecks.Create(WorldType.Pangea,MapSize.Small,0);int attempts=0;GenerationContext? context=null;
        var runner=Runner(w,new Probe(GenerationStage.Elevation,input=>
        {
            var result=new ElevationLayer().Execute(input);attempts++;
            Require(result.Candidate is not null && context!.GetLayerData(GenerationStage.Elevation)is null && context.GetProgress().GetStatus(GenerationStage.Elevation)==GenerationStageStatus.Running,"Candidate escaped before completion.");
            if(attempts==1)return LayerExecutionResult.Failed("Test-only failure after complete private generation.");
            if(attempts==2)throw new InvalidOperationException("Test-only exception after generation.");
            if(attempts==3)
            {
                var corrupted=((LayerData<byte>)result.Candidate!).ToArray();corrupted[0]^=128;
                _=ElevationData.FromLayerData(new LayerData<byte>(GenerationStage.Elevation,corrupted),w.Request,w.Grid,w.Landmass);
            }
            return result;
        }));
        context=runner.CreateGeneration(w.Request);runner.RunUntil(context,GenerationStage.Landmasses);
        for(int i=0;i<3;i++){runner.RunNext(context);Require(context.GetLayerData(GenerationStage.Elevation)is null&&context.GetProgress().GetStatus(GenerationStage.Elevation)==GenerationStageStatus.Failed,"Failure published partial bytes.");}
        runner.RunNext(context);var original=(LayerData<byte>)context.GetLayerData(GenerationStage.Elevation)!;var snapshot=original.ToArray();
        runner.RunUntil(context,GenerationStage.Elevation);Require(attempts==4,"Completed Elevation reran.");
        runner.RebuildFrom(context,GenerationStage.Elevation);Require(context.GetLayerData(GenerationStage.Elevation)is null&&context.GetProgress().GetStatus(GenerationStage.Elevation)==GenerationStageStatus.Invalidated && context.GetProgress().GetStatus(GenerationStage.Landforms)==GenerationStageStatus.Pending,"Rebuild did not invalidate suffix.");
        runner.RunNext(context);Require(original.SequenceEqual(snapshot)&&original.SequenceEqual((LayerData<byte>)context.GetLayerData(GenerationStage.Elevation)!),"Rebuild mutated history or changed deterministic bytes.");
        for(int i=0;i<3;i++)Require(ReferenceEquals(w.Publications[i],context.GetLayerData((GenerationStage)i)),"Retry/rebuild replaced dependencies.");
    }
    internal static void Matrix(string directory)
    {
        Controls();Directory.CreateDirectory(directory);var historical=TerrainConsolidationChecks.Read();
        var completeReferences=ElevationPayloadReferences.Read();
        using var metrics=new StreamWriter(Path.Combine(directory,"worlds.csv"));using var hist=new StreamWriter(Path.Combine(directory,"histograms.csv"));
        metrics.WriteLine("type,size,seed,land,bytes,sha256,detail_floor,lower,upper,integer_changed,lost_detail,absolute_double,individual_retained,compose_ms,compose_bytes,quantize_ms,quantize_bytes,candidate_ms,candidate_bytes,layer_ms,layer_bytes,core_ms,core_bytes,publication_return_ms,publication_return_bytes");
        hist.WriteLine("type,size,seed,height,cells");int worlds=0;
        foreach(var type in TerrainDetailChecks.Types)foreach(var size in Enum.GetValues<MapSize>())foreach(long seed in TerrainDetailReferences.Training.Concat(TerrainDetailReferences.Reserved))
        {
            var w=TerrainDetailChecks.Create(type,size,seed);var selected=new TerrainDetail(w.Request,w.Grid,w.Tectonics,w.Landmass,w.Base,w.Relief,w.Mantle);
            var samples=new TerrainDetailSample[w.Grid.CellCount];long allocated=GC.GetAllocatedBytesForCurrentThread(),start=Stopwatch.GetTimestamp();
            for(int cell=0;cell<samples.Length;cell++)samples[cell]=selected.GetSample(cell);
            double composeMs=Stopwatch.GetElapsedTime(start).TotalMilliseconds;long composeBytes=GC.GetAllocatedBytesForCurrentThread()-allocated;
            Require(TerrainDetailReferences.Digests(w,selected,samples).SequenceEqual(historical[TerrainDetailReferences.Key(w)+",Balanced"]),"Automatic BALANCED differs from accepted E2.");
            var bytes=new byte[samples.Length];allocated=GC.GetAllocatedBytesForCurrentThread();start=Stopwatch.GetTimestamp();
            for(int cell=0;cell<bytes.Length;cell++)bytes[cell]=ElevationGenerator.Quantize(samples[cell].Provisional,w.Landmass.IsOcean(cell));
            double quantMs=Stopwatch.GetElapsedTime(start).TotalMilliseconds;long quantBytes=GC.GetAllocatedBytesForCurrentThread()-allocated;
            // Independently rebuild land-only RMS, fields, adaptation and final rounding over the locked preceding composition.
            var previous=samples.Select(x=>x.Previous).ToArray();
            for(int cell=0;cell<bytes.Length;cell++)
            {
                bool land=w.Landmass.IsLand(cell);double rough=land?TerrainDetailOracle.Roughness(previous[cell],ContinentalBaseOracle.Neighbors(w.Grid,cell).Where(w.Landmass.IsLand).Select(n=>previous[n])):0;
                var fields=land?TerrainDetailOracle.CellFields(type,seed,w.Grid,cell,TerrainDetailVariant.Balanced):default;
                var expected=TerrainDetailOracle.Evaluate(type,previous[cell],rough,land?w.Relief.GetContribution(cell):0,samples[cell].CoastalDistance,w.Grid.Rows,fields,land,TerrainDetailVariant.Balanced);
                TerrainDetailChecks.CheckSample(samples[cell],expected);
                Require(bytes[cell]==Oracle(expected.Provisional,!land),"Independent final composition/quantization mismatch.");
            }
            allocated=GC.GetAllocatedBytesForCurrentThread();start=Stopwatch.GetTimestamp();var candidate=ElevationData.CreateCandidate(w.Request,w.Grid,w.Landmass,bytes,1);
            double candidateMs=Stopwatch.GetElapsedTime(start).TotalMilliseconds;long candidateBytes=GC.GetAllocatedBytesForCurrentThread()-allocated;
            double layerMs=0;long layerBytes=0,callbackEnd=0,callbackBytes=0;GenerationContext? context=null;
            var runner=Runner(w,new Probe(GenerationStage.Elevation,input=>
            {
                long count=GC.GetAllocatedBytesForCurrentThread(),time=Stopwatch.GetTimestamp();var result=new ElevationLayer(true).Execute(input);
                layerMs=Stopwatch.GetElapsedTime(time).TotalMilliseconds;layerBytes=GC.GetAllocatedBytesForCurrentThread()-count;
                Require(context!.GetLayerData(GenerationStage.Elevation)is null,"Private candidate became visible early.");callbackEnd=Stopwatch.GetTimestamp();callbackBytes=GC.GetAllocatedBytesForCurrentThread();return result;
            }));
            context=runner.CreateGeneration(w.Request);runner.RunUntil(context,GenerationStage.Landmasses);
            allocated=GC.GetAllocatedBytesForCurrentThread();start=Stopwatch.GetTimestamp();runner.RunNext(context);
            long coreEnd=Stopwatch.GetTimestamp(),coreEndBytes=GC.GetAllocatedBytesForCurrentThread();
            double coreMs=Stopwatch.GetElapsedTime(start,coreEnd).TotalMilliseconds;long coreBytes=coreEndBytes-allocated;
            double publicationMs=Stopwatch.GetElapsedTime(callbackEnd,coreEnd).TotalMilliseconds;long publicationBytes=coreEndBytes-callbackBytes;
            double firstLayerMs=layerMs;long firstLayerBytes=layerBytes;
            Require(context.GetProgress().GetStatus(GenerationStage.Elevation)==GenerationStageStatus.Completed,"Elevation execution failed.");
            var published=(LayerData<byte>)context.GetLayerData(GenerationStage.Elevation)!;
            // Complete pre-F1 bytes protect later optimizations independently of recomputed candidates.
            var frozen=completeReferences.Entries[TerrainDetailReferences.Key(w)];
            Require(published.SequenceEqual(completeReferences.Bytes.AsSpan(frozen.Offset,frozen.Length).ToArray()),"Complete v0.0.87 publication changed.");
            Require(w.Publications.Select(TerrainDetailReferences.Publication).SequenceEqual(new[]{frozen.Grid,frozen.Tectonics,frozen.Landmass}),"Frozen prerequisite identity changed.");
            var data=ElevationData.FromLayerData(published,w.Request,w.Grid,w.Landmass);
            Require(published.SequenceEqual(candidate)&&published.Count==24+w.Grid.CellCount,"Wrong binary candidate or length.");
            var history=published.ToArray();runner.RebuildFrom(context,GenerationStage.Elevation);runner.RunNext(context);
            Require(published.SequenceEqual(history)&&published.SequenceEqual((LayerData<byte>)context.GetLayerData(GenerationStage.Elevation)!),"Binary determinism/history failed.");
            for(int i=0;i<3;i++)Require(ReferenceEquals(w.Publications[i],context.GetLayerData((GenerationStage)i)),"Dependency reference changed.");
            int changed=0,lost=0;double absolute=0,retained=0;
            for(int cell=0;cell<bytes.Length;cell++)
            {
                Require(data.GetElevation(cell)==bytes[cell]&&data.IsLand(cell)==w.Landmass.IsLand(cell),"Final data changed geography.");
                if(w.Landmass.IsOcean(cell))continue;
                int delta=bytes[cell]-Oracle(samples[cell].Previous,false);changed+=delta!=0?1:0;
                double detail=Math.Abs(samples[cell].Applied);absolute+=detail;retained+=Math.Min(detail,Math.Abs(delta));lost+=detail!=0&&delta==0?1:0;
            }
            metrics.WriteLine(TerrainDetailReferences.Key(w)+","+string.Join(',',new object[]{bytes.Count(x=>x>0),published.Count,Convert.ToHexString(SHA256.HashData(published.ToArray())),samples.Count(x=>x.FloorActive),samples.Count(x=>x.Previous>0 && x.Provisional<1),samples.Count(x=>x.Provisional>99),changed,lost,absolute,retained,composeMs,composeBytes,quantMs,quantBytes,candidateMs,candidateBytes,firstLayerMs,firstLayerBytes,coreMs,coreBytes,publicationMs,publicationBytes}.Select(x=>Convert.ToString(x,System.Globalization.CultureInfo.InvariantCulture))));metrics.Flush();
            for(int height=0;height<=99;height++)hist.WriteLine(TerrainDetailReferences.Key(w)+","+height+","+bytes.Count(x=>x==height));
            if(seed==0)Maps(directory,w,samples,bytes);
            Console.WriteLine($"E3 {++worlds}/90 {TerrainDetailReferences.Key(w)}: exact BALANCED, independent quantization, real publication and rebuild PASS.");
        }
        Require(worlds==90,"Incomplete E3 matrix.");
    }
    private static void Maps(string directory,TerrainDetailChecks.World w,TerrainDetailSample[] samples,byte[] bytes)
    {
        int[] raster=ContinentalBaseDiagnostics.BuildRaster(w.Grid,out int width,out int height);string key=TerrainDetailReferences.Key(w).Replace(',','-');
        foreach(string mode in new[]{"double","final","quantization"})
        {
            double[] values=Enumerable.Range(0,bytes.Length).Select(i=>w.Landmass.IsOcean(i)?double.NaN:mode=="double"?samples[i].Provisional:mode=="final"?bytes[i]:bytes[i]-samples[i].Provisional).ToArray();
            ContinentalBaseDiagnostics.WritePng(Path.Combine(directory,key+"-"+mode+".png"),width,height,raster,values,mode,x=>
            {var c=double.IsNaN(x)?ElevationVisualGeometry.Ocean:mode=="quantization"?TectonicReliefDisplay.Signed(x,.5):TectonicReliefDisplay.HeightColor(x);return((byte)(c.X*255),(byte)(c.Y*255),(byte)(c.Z*255));});
        }
    }
}

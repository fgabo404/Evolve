// Registers the owner-specified E2 experiment before reserved evaluation and verifies every principal/factorial cell.
// Shares real CORE publications and the frozen E1 lock; experimental arrays belong only to this headless diagnostic.
using System.Globalization;
using System.Security.Cryptography;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Elevation;
using Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

namespace Evolve.WorldGeneration.Elevation.Checks;

internal static class TerrainCalibrationChecks
{
    private static void Require(bool value,string text)=>TerrainDetailChecks.Require(value,text);
    private static void Reject<T>(Action action) where T:Exception
    {try{action();}catch(T){return;}throw new InvalidOperationException("Expected "+typeof(T).Name);}
    internal static string Configuration()=>string.Join('\n',TerrainDetailChecks.Types.SelectMany(type=>Enum.GetValues<TerrainDetailVariant>().Select(v=>
    {
        var p=TerrainDetailProfile.ForWorldType(type,v);
        return FormattableString.Invariant($"{type},{v},{p.RegionalAmplitude:G17},{p.IntermediateAmplitude:G17},{p.LocalAmplitude:G17},{p.RegionalFrequency},{p.IntermediateFrequency},{p.LocalFrequency}");
    })))+"\n";

    internal static void Controls()
    {
        foreach(var type in TerrainDetailChecks.Types)foreach(var variant in Enum.GetValues<TerrainDetailVariant>())
        {
            var p=TerrainDetailProfile.ForWorldType(type,variant);var e=TerrainDetailOracle.Profile(type,variant);
            Require((p.RegionalAmplitude,p.IntermediateAmplitude,p.LocalAmplitude,p.RegionalFrequency,p.IntermediateFrequency,p.LocalFrequency)==e,"E2 profile differs from authorized table.");
            Require(p.RegionalFrequency<p.IntermediateFrequency&&p.IntermediateFrequency<p.LocalFrequency&&p.LocalFrequency<=10&&
                double.IsFinite(p.MaximumAbsoluteDetail)&&p.MaximumAbsoluteDetail==(type==WorldType.Continents?9.5:9),"E2 profile bounds/order.");
            Require(typeof(TerrainDetailProfile).GetProperties().All(property=>property.SetMethod is null),"Mutable E2 configuration.");
        }
        foreach(var variant in new[]{(TerrainDetailVariant)(-1),(TerrainDetailVariant)99})Reject<ArgumentOutOfRangeException>(()=>TerrainDetailProfile.ForWorldType(WorldType.Pangea,variant));
        Reject<NotSupportedException>(()=>TerrainDetailProfile.ForWorldType(WorldType.RealEarth,TerrainDetailVariant.Baseline));
        Reject<ArgumentOutOfRangeException>(()=>TerrainDetailProfile.ForWorldType((WorldType)99,TerrainDetailVariant.Baseline));
        var w=TerrainDetailChecks.Create(WorldType.Pangea,MapSize.Small,0);var p0=TerrainDetailProfile.ForWorldType(WorldType.Pangea,TerrainDetailVariant.Baseline);
        Reject<ArgumentException>(()=>new TerrainDetail(w.Request,w.Grid,w.Tectonics,w.Landmass,w.Base,w.Relief,
            new MantleAdjustment(w.Request,w.Grid,w.Tectonics,w.Landmass,w.Relief,MantleAdjustmentVariant.Dynamic)));
        Reject<ArgumentException>(()=>new TerrainDetail(new GenerationRequest(1,w.Request.Settings),w.Grid,w.Tectonics,w.Landmass,w.Base,w.Relief,w.Mantle));
        Reject<ArgumentException>(()=>new TerrainDetail(w.Request,new HexGridData(MapSize.Large),w.Tectonics,w.Landmass,w.Base,w.Relief,w.Mantle));
        Reject<ArgumentException>(()=>new TerrainDetail(w.Request,w.Grid,TectonicData.FromLayerData(w.Publications[1],w.Grid),w.Landmass,w.Base,w.Relief,w.Mantle));
        Reject<ArgumentException>(()=>new TerrainDetail(w.Request,w.Grid,w.Tectonics,LandmassData.FromLayerData(w.Publications[2],w.Grid),w.Base,w.Relief,w.Mantle));
        var otherBase=ContinentalBase.Create(w.Request,w.Grid,w.Landmass);var otherRelief=TectonicRelief.Create(w.Request,w.Grid,w.Tectonics,w.Landmass,otherBase);
        Reject<ArgumentException>(()=>new TerrainDetail(w.Request,w.Grid,w.Tectonics,w.Landmass,otherBase,w.Relief,w.Mantle));
        Reject<ArgumentException>(()=>new TerrainDetail(w.Request,w.Grid,w.Tectonics,w.Landmass,w.Base,otherRelief,w.Mantle));
        Reject<ArgumentException>(()=>new TerrainDetail(w.Request,w.Grid,w.Tectonics,w.Landmass,w.Base,w.Relief,new MantleAdjustment(w.Request,w.Grid,w.Tectonics,w.Landmass,otherRelief)));
        foreach(double invalid in new[]{1.000001,-1.000001,double.NaN,double.PositiveInfinity,double.NegativeInfinity})
        foreach(var fields in new[]{new TerrainDetailFields(invalid,0,0),new(0,invalid,0),new(0,0,invalid)})
            Reject<ArgumentException>(()=>TerrainDetail.Evaluate(p0,10,1,2,1,100,fields,true));
        foreach(double invalid in new[]{0d,-1,double.NaN,double.PositiveInfinity,double.NegativeInfinity})
            Reject<ArgumentException>(()=>TerrainDetail.Evaluate(p0,invalid,1,2,1,100,default,true));
        foreach(double invalid in new[]{-1d,double.NaN,double.PositiveInfinity,double.NegativeInfinity})
            Reject<ArgumentException>(()=>TerrainDetail.Evaluate(p0,10,invalid,2,1,100,default,true));
        foreach(int invalid in new[]{-1,int.MinValue})Reject<ArgumentException>(()=>TerrainDetail.Evaluate(p0,10,1,2,invalid,100,default,true));
        foreach(int invalid in new[]{0,-1})Reject<ArgumentException>(()=>TerrainDetail.Evaluate(p0,10,1,2,1,invalid,default,true));
        Reject<ArgumentException>(()=>TerrainDetail.Evaluate(p0,10,1,double.NaN,1,100,default,true));
        Console.WriteLine("MINOR-E1-01: individual incompatible readers, DYNAMIC Mantle, invalid fields/scalars/dimensions/types/variants rejected; nine immutable rows PASS.");
    }

    internal static void Run(string split,string directory)
    {
        if(split is not ("training" or "reserved"))throw new ArgumentException("Use training or reserved.");
        Directory.CreateDirectory(directory);string registration=Path.Combine(directory,"registered.csv");
        if(split=="training")
        {
            if(File.Exists(registration))throw new IOException("Use a new calibration directory; registration is never overwritten.");
            File.WriteAllText(registration,Configuration());
            File.WriteAllText(Path.Combine(directory,"registration.txt"),$"UTC={DateTime.UtcNow:O}\nsource={TerrainDetailReferences.Source}\nprotocol=training 0,1,-1; reserved 2,42,12345,-42,2026,Int64 endpoints\nLocal developer chronology, not independent timestamp authentication.\n");
        }
        Require(File.ReadAllText(registration).Replace("\r\n","\n")==Configuration(),"Registered E2 coefficients changed.");
        if(split=="reserved")Require(File.Exists(Path.Combine(directory,"training-completed.txt")),"Reserved evaluation requires successful training first.");
        var locks=TerrainDetailReferences.Read();
        var historical=TerrainConsolidationChecks.Read();
        using var report=new TerrainDetailDiagnostics(Path.Combine(directory,split),true);
        using var factorReport=new TerrainDetailDiagnostics(Path.Combine(directory,split+"-factorial"),true);
        using var analysis=new TerrainCalibrationAnalysis(Path.Combine(directory,split));
        using var links=new StreamWriter(Path.Combine(directory,split+"-factorial-links.csv"));links.WriteLine("world,variant,mode,source");
        int worlds=0,evaluations=0,factorials=0;
        foreach(var type in TerrainDetailChecks.Types)foreach(var size in Enum.GetValues<MapSize>())foreach(long seed in split=="training"?TerrainDetailReferences.Training:TerrainDetailReferences.Reserved)
        {
            var w=TerrainDetailChecks.Create(type,size,seed);var baseline=w.Detail();
            var data=Enumerable.Range(0,w.Grid.CellCount).Select(baseline.GetSample).ToArray();
            Require(TerrainDetailReferences.Digests(w,baseline,data).SequenceEqual(locks[TerrainDetailReferences.Key(w)]),"Frozen E1 BASELINE changed: "+TerrainDetailReferences.Key(w));
            var original=w.Publications.Select(TerrainDetailReferences.Publication).ToArray();
            var previous=data.Select(s=>s.Previous).ToArray();var coasts=new ContinentalBaseOracle(w.Grid,w.Landmass,seed).Distances;
            var rough=Enumerable.Range(0,w.Grid.CellCount).Select(i=>w.Landmass.IsOcean(i)?0:TerrainDetailOracle.Roughness(previous[i],ContinentalBaseOracle.Neighbors(w.Grid,i).Where(w.Landmass.IsLand).Select(n=>previous[n]))).ToArray();
            foreach(var variant in Enum.GetValues<TerrainDetailVariant>())
            {
                var profile=TerrainDetailProfile.ForWorldType(type,variant);var model=baseline.WithProfile(profile);
                var samples=variant==TerrainDetailVariant.Baseline?data:new TerrainDetailSample[data.Length];
                for(int cell=0;cell<data.Length;cell++)
                {
                    bool land=w.Landmass.IsLand(cell);
                    if(variant!=TerrainDetailVariant.Baseline)samples[cell]=model.OnPrevious(cell,data[cell],baseline.Profile);
                    var fields=land?TerrainDetailOracle.CellFields(type,seed,w.Grid,cell,variant):default;
                    TerrainDetailChecks.CheckSample(samples[cell],TerrainDetailOracle.Evaluate(type,previous[cell],rough[cell],land?w.Relief.GetContribution(cell):0,coasts[cell],w.Grid.Rows,fields,land,variant));
                    if(cell%97==0)Require(samples[cell]==model.GetSample(cell),"Prepared-input path differs from normal production sampling.");
                }
                for(int cell=data.Length-1;cell>=0;cell-=97)Require(samples[cell]==model.GetSample(cell),"Alternative order/reverse replay differs.");
                Require(model.Seeds==baseline.Seeds,"Alternative changed field seeds.");
                Require(TerrainDetailReferences.Digests(w,model,samples).SequenceEqual(historical[TerrainDetailReferences.Key(w)+","+variant]),"Historical E2 variant changed.");
                report.Record(w,model,samples,data);analysis.Record(w,model,samples,data);
                if(split=="training"&&variant!=TerrainDetailVariant.Baseline)
                {
                    foreach(bool amplitudeOnly in new[]{true,false})
                    {
                        var combined=TerrainDetailProfile.CombineForDiagnostics(amplitudeOnly?profile:baseline.Profile,amplitudeOnly?baseline.Profile:profile);
                        var probe=baseline.WithProfile(combined);var factors=new TerrainDetailSample[data.Length];
                        for(int cell=0;cell<data.Length;cell++)
                        {
                            bool land=w.Landmass.IsLand(cell);var fields=land?TerrainDetailOracle.CellFields(type,seed,w.Grid,cell,amplitudeOnly?TerrainDetailVariant.Baseline:variant):default;
                            factors[cell]=amplitudeOnly?TerrainDetail.Evaluate(combined,data[cell].Previous,data[cell].Roughness,data[cell].TectonicContribution,data[cell].CoastalDistance,w.Grid.Rows,data[cell].Fields,land):probe.OnPrevious(cell,data[cell],baseline.Profile);
                            TerrainDetailChecks.CheckSample(factors[cell],TerrainDetailOracle.Evaluate(type,previous[cell],rough[cell],land?w.Relief.GetContribution(cell):0,coasts[cell],w.Grid.Rows,fields,land,amplitudeOnly?variant:TerrainDetailVariant.Baseline));
                        }
                        string label=variant+(amplitudeOnly?"-amplitudes":"-frequencies");factorReport.Record(w,probe,factors,data,label);factorials++;
                        links.WriteLine(TerrainDetailReferences.Key(w).Replace(',','/')+","+variant+","+label+","+split+"-factorial/worlds.csv");
                    }
                    links.WriteLine(TerrainDetailReferences.Key(w).Replace(',','/')+","+variant+",both,"+split+"/worlds.csv");
                }
                evaluations++;Console.WriteLine($"E2 {split} {TerrainDetailReferences.Key(w)}/{variant}: exact BASELINE, independent cells and same seeds PASS.");
            }
            for(int i=0;i<3;i++)Require(ReferenceEquals(w.Publications[i],w.Context.GetLayerData((GenerationStage)i))&&TerrainDetailReferences.Publication(w.Publications[i])==original[i],"Calibration mutated a prior publication.");
            Require(w.Context.GetLayerData(GenerationStage.Elevation)is null,"Calibration published partial Elevation.");worlds++;
        }
        Require(worlds==(split=="training"?27:63)&&evaluations==worlds*3&&factorials==(split=="training"?108:0),"Incomplete calibration phase.");
        File.WriteAllText(Path.Combine(directory,split+"-completed.txt"),$"{worlds} worlds; {evaluations} principal; {factorials} additional factorial; UTC={DateTime.UtcNow:O}");
        Console.WriteLine($"E2 {split}: {worlds} unique worlds, {evaluations} principal, {factorials} additional factorial evaluations PASS.");
    }
}

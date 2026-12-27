// Executes the preregistered F1 historical/new matrices against independent contribution and quantization oracles.
// Production code is read-only; full prior payloads, deterministic rebuilds and diagnostic evidence are checked without publishing test geography.
using System.Buffers.Binary;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Elevation;
using Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;
namespace Evolve.WorldGeneration.Elevation.Checks;
internal static class ElevationFinalValidationChecks
{
    internal const double Tolerance=3e-8;
    internal static long[] NewSeeds()
    {
        var lines=File.ReadAllLines(Path.Combine(AppContext.BaseDirectory,"f1-new-seeds.csv"));
        TerrainDetailChecks.Require(lines.Length==31,"F1 needs exactly 30 preregistered seeds.");var result=new long[30];
        for(int i=0;i<30;i++)
        {
            var row=lines[i+1].Split(',');byte[] hash=SHA256.HashData(Encoding.UTF8.GetBytes("EVOLVE/WG-03-F1/new/"+i.ToString("D2",CultureInfo.InvariantCulture)));
            result[i]=long.Parse(row[1],CultureInfo.InvariantCulture);
            TerrainDetailChecks.Require(row[0]==i.ToString(CultureInfo.InvariantCulture)&&row[2]==Convert.ToHexString(hash).ToLowerInvariant()&&result[i]==BinaryPrimitives.ReadInt64LittleEndian(hash),"Preregistered seed changed.");
        }
        TerrainDetailChecks.Require(result.Distinct().Count()==30&&!result.Intersect(TerrainDetailReferences.Training.Concat(TerrainDetailReferences.Reserved)).Any(),"Seed overlap/duplicates.");return result;
    }
    internal static void Controls()
    {
        NewSeeds();var references=ElevationPayloadReferences.Read();
        foreach(var type in TerrainDetailChecks.Types)foreach(var size in Enum.GetValues<MapSize>())foreach(long seed in TerrainDetailReferences.Training.Concat(TerrainDetailReferences.Reserved))
        {
            string key=$"{type},{size},{seed}";var row=references.Entries[key];var payload=references.Bytes.AsSpan(row.Offset,row.Length);
            TerrainDetailChecks.Require(row.Length==24+new Evolve.Engine.WorldGeneration.Layers.Grid.HexGridData(size).CellCount,"Frozen size/length mismatch.");
            TerrainDetailChecks.Require(BinaryPrimitives.ReadUInt32LittleEndian(payload)==0x56454c45&&BinaryPrimitives.ReadUInt32LittleEndian(payload[4..])==1&&BinaryPrimitives.ReadUInt32LittleEndian(payload[8..])==row.Revision&&BinaryPrimitives.ReadUInt32LittleEndian(payload[12..])==(uint)size&&BinaryPrimitives.ReadUInt32LittleEndian(payload[16..])==row.Length-24&&BinaryPrimitives.ReadUInt32LittleEndian(payload[20..])==(uint)type,"Frozen complete payload metadata mismatch.");
        }
    }
    private static double Mantle(WorldType type,float vertical,double previous,bool land)
    {
        if(!land)return 0;(double down,double up)=type switch{WorldType.Pangea=>(8,12),WorldType.Continents=>(7,10),WorldType.Archipelagos=>(5,8),_=>throw new NotSupportedException()};
        double normalized=Math.Max(-1,Math.Min(1,vertical/12d)),scaled=8*(normalized<0?down:up)*normalized;
        return Math.Max(1-previous,Math.Min(up,Math.Max(-down,scaled)));
    }
    private static byte Q(double value,bool land)=>land?(byte)Math.Floor(Math.Min(99,Math.Max(1,value))+.5):(byte)0;
    internal static void Run(string set,string directory)
    {
        if(set is not ("historical" or "new" or "smoke"))throw new ArgumentException("Use historical, new or smoke.");
        Controls();Directory.CreateDirectory(directory);
        if(File.Exists(Path.Combine(directory,set+"-completed.txt"))||File.Exists(Path.Combine(directory,"numeric.csv")))throw new IOException("Use a fresh matrix output directory.");
        File.Copy(Path.Combine(AppContext.BaseDirectory,"f1-new-seeds.csv"),Path.Combine(directory,"registered-seeds.csv"));
        var references=ElevationPayloadReferences.Read();long[] seeds=set=="new"?NewSeeds():TerrainDetailReferences.Training.Concat(TerrainDetailReferences.Reserved).ToArray();
        using var numeric=new StreamWriter(Path.Combine(directory,"numeric.csv"));using var failures=new StreamWriter(Path.Combine(directory,"failures.csv"));
        numeric.WriteLine("set,type,size,seed,cells,land,length,revision,sha256,base_lower,base_upper,tectonic_floor,mantle_cap,mantle_floor,detail_floor,final_lower,final_upper,max_oracle_error,seam_edges,polar_cells");
        failures.WriteLine("set,type,size,seed,error_file");using var metrics=new ElevationMorphologyMetrics(directory);int count=0,failed=0;long cells=0;
        var cases=from type in TerrainDetailChecks.Types from size in Enum.GetValues<MapSize>() from seed in seeds select(type,size,seed);
        if(set=="smoke")cases=cases.Take(1);
        foreach(var (type,size,seed) in cases)
        {
            string key=$"{type},{size},{seed}";
            try
            {
                var w=TerrainDetailChecks.Create(type,size,seed);var published=ElevationPayloadReferences.Publish(w,out var runner,out var context);
                var view=ElevationData.FromLayerData(published,w.Request,w.Grid,w.Landmass);var bytes=published.ToArray();
                if(set!="new")
                {
                    var expected=references.Entries[key];
                    TerrainDetailChecks.Require(bytes.AsSpan().SequenceEqual(references.Bytes.AsSpan(expected.Offset,expected.Length))&&view.GenerationRevision==expected.Revision,"Full historical payload changed.");
                    TerrainDetailChecks.Require(w.Publications.Select(TerrainDetailReferences.Publication).SequenceEqual(new[]{expected.Grid,expected.Tectonics,expected.Landmass}),"Frozen prerequisite identity changed.");
                }
                runner.RebuildFrom(context,GenerationStage.Elevation);runner.RunNext(context);
                TerrainDetailChecks.Require(published.SequenceEqual((LayerData<byte>)context.GetLayerData(GenerationStage.Elevation)!),"Nondeterministic complete payload on rebuild.");
                for(int i=0;i<3;i++)TerrainDetailChecks.Require(ReferenceEquals(w.Publications[i],context.GetLayerData((GenerationStage)i)),"Rebuild changed prior publication identity.");
                int n=w.Grid.CellCount;var samples=new TerrainDetailSample[n];var model=new TerrainDetail(w.Request,w.Grid,w.Tectonics,w.Landmass,w.Base,w.Relief,w.Mantle);
                var b=new double[n];var t=new double[n];var m=new double[n];var oraclePrevious=new double[n];var oracleT=new double[n];var baseOracle=new ContinentalBaseOracle(w.Grid,w.Landmass,seed);var tectonicOracle=new TectonicReliefOracle(w.Grid,w.Tectonics,seed);
                double maxError=0;int bLow=0,bHigh=0,tFloor=0,mCap=0,mFloor=0,dFloor=0,finalLow=0,finalHigh=0,seam=0;
                void Near(double a,double expected){double error=Math.Abs(a-expected);maxError=Math.Max(maxError,error);TerrainDetailChecks.Require(double.IsFinite(a)&&double.IsFinite(expected)&&error<=Tolerance,$"F1 independent oracle mismatch {key}: {a:G17} / {expected:G17}");}
                for(int i=0;i<n;i++)
                {
                    bool land=w.Landmass.IsLand(i);b[i]=w.Base.GetBaseHeight(i);t[i]=w.Relief.GetContribution(i);var ms=w.Mantle.GetSample(i);m[i]=ms.Applied;
                    var bo=baseOracle.Evaluate(i,ElevationProfile.ForWorldType(type));var to=tectonicOracle.Evaluate(i,w.Relief.Profile,bo.Final);
                    double mo=Mantle(type,w.Tectonics.GetMantle(i).SignedVertical,to.Height,land);oraclePrevious[i]=land?to.Height+mo:0;oracleT[i]=to.Applied;
                    Near(b[i],bo.Final);Near(t[i],to.Applied);Near(m[i],mo);
                    if(land){bLow+=bo.Raw<1?1:0;bHigh+=bo.Raw>40?1:0;tFloor+=w.Relief.GetRawContribution(i)!=t[i]?1:0;mCap+=ms.Scaled!=ms.Raw?1:0;mFloor+=ms.Raw!=ms.Applied?1:0;}
                }
                for(int i=0;i<n;i++)
                {
                    bool land=w.Landmass.IsLand(i);var s=model.GetSample(i);samples[i]=s;
                    double rough=land?TerrainDetailOracle.Roughness(oraclePrevious[i],ContinentalBaseOracle.Neighbors(w.Grid,i).Where(w.Landmass.IsLand).Select(j=>oraclePrevious[j])):0;
                    var field=land?TerrainDetailOracle.CellFields(type,seed,w.Grid,i,TerrainDetailVariant.Balanced):default;
                    var expected=TerrainDetailOracle.Evaluate(type,oraclePrevious[i],rough,land?oracleT[i]:0,baseOracle.Distances[i],w.Grid.Rows,field,land,TerrainDetailVariant.Balanced);
                    Near(s.Previous,oraclePrevious[i]);Near(s.Roughness,rough);Near(s.Raw,expected.Raw);Near(s.Applied,expected.Applied);Near(s.Provisional,expected.Provisional);
                    TerrainDetailChecks.Require(view.GetElevation(i)==Q(expected.Provisional,land)&&(view.GetElevation(i)>0)==land,"Independent final quantization/geography mismatch.");
                    if(land){dFloor+=s.FloorActive?1:0;finalLow+=s.Provisional<1?1:0;finalHigh+=s.Provisional>99?1:0;}
                    foreach(int j in w.Grid.GetNeighbors(i))
                    {
                        if(j>i&&Math.Abs(i%w.Grid.Columns-j%w.Grid.Columns)>1)seam++;
                        TerrainDetailChecks.Require(Math.Abs(i/w.Grid.Columns-j/w.Grid.Columns)<=1,"Unexpected vertical wrapping.");
                    }
                }
                foreach(double u in new[]{-.17,0,.31,.99})foreach(double v in new[]{-.01,.1,.7,1.01})
                {
                    var a=model.SampleFields(u,v);var z=model.SampleFields(u+1,v);Near(a.Regional,z.Regional);Near(a.Intermediate,z.Intermediate);Near(a.Local,z.Local);
                }
                TerrainDetailChecks.Require(seam==2*w.Grid.Rows-1,"Unexpected cylindrical seam edge count.");
                for(int i=0;i<published.Count;i++)TerrainDetailChecks.Require(published[i]==bytes[i],"Diagnostics changed complete immutable bytes.");
                metrics.Record(set,w,samples,b,t,m,Enumerable.Range(0,n).Select(view.GetElevation).ToArray());
                numeric.WriteLine(set+","+key+","+n+","+Enumerable.Range(0,n).Count(w.Landmass.IsLand)+","+published.Count+","+view.GenerationRevision+","+Convert.ToHexString(SHA256.HashData(bytes))+","+ElevationMorphologyMetrics.Csv(bLow,bHigh,tFloor,mCap,mFloor,dFloor,finalLow,finalHigh,maxError,seam,2*w.Grid.Columns));numeric.Flush();
                count++;cells+=n;Console.WriteLine($"F1 {set} {count}/{(set=="new"?270:set=="smoke"?1:90)} {key}: full payload, independent B/T/M/D, quantization, rebuild and morphology PASS.");
            }
            catch(Exception error)
            {
                failed++;string file="failure-"+key.Replace(',','-')+".txt";File.WriteAllText(Path.Combine(directory,file),error.ToString());failures.WriteLine(set+","+key+","+file);failures.Flush();Console.Error.WriteLine($"FAIL F1 {set} {key}: {error.Message}");
            }
        }
        int expectedCount=set=="new"?270:set=="smoke"?1:90;
        TerrainDetailChecks.Require(count==expectedCount&&failed==0,$"F1 {set}: {count}/{expectedCount} passed, {failed} failures. Production remains unchanged.");
        File.WriteAllText(Path.Combine(directory,set+"-completed.txt"),$"worlds={count}; cells={cells}; failures={failed}; UTC={DateTime.UtcNow:O}");
    }
}

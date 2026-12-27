// Measures fixed diagnostic elevation contexts, gradient sensitivity and exact region-overlap morphology.
// These headless metrics use accepted Grid adjacency; they neither classify productive Landforms nor impose Earth-equivalence thresholds.
using Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Game;
namespace Evolve.WorldGeneration.Elevation.Checks;
internal sealed class ElevationMorphologyMetrics:IDisposable
{
    internal static readonly double[] GradientThresholds=[0,1e-12,1e-8,1e-5,.001,.01,.1];
    private readonly string directory;
    private readonly StreamWriter statistics,histograms,contexts,edges,orientation,regions,links,visibility,smooth;
    internal ElevationMorphologyMetrics(string directory)
    {
        this.directory=directory;Directory.CreateDirectory(directory);
        StreamWriter Open(string file,string header){var w=new StreamWriter(Path.Combine(directory,file+".csv"));w.WriteLine("set,type,size,seed,"+header);return w;}
        statistics=Open("statistics","stage,cells,min,p05,p25,p50,p75,p95,max,mean,sd,low8,high40,rms_mean,strict_minima,weak_minima,strict_crests");
        histograms=Open("histograms","height,cells");
        contexts=Open("contexts","kind,cells,previous_mean,previous_rms_mean,final_mean,final_rms_mean,detail_abs_mean,coast_factor_mean,effective_mean");
        edges=Open("edges","stage,kind,edges,abs_mean,abs_p95,abs_max");
        orientation=Open("orientation","comparison,threshold,guided,eligible,rotation_mean,rotation_p50,rotation_p95,normal_alignment_before,normal_alignment_after,longitudinal_before,longitudinal_after,transverse_before,transverse_after");
        regions=Open("regions","comparison,mask,before_regions,after_regions,one_to_one_overlap,exact,split_before,merged_after,new_after,vanished_before,before_cells,after_cells,overlap_cells,jaccard,before_largest,after_largest");
        links=Open("region-links","comparison,mask,before_id,after_id,overlap_cells,before_size,after_size,before_fraction,after_fraction");
        visibility=Open("quantization","contribution,land,changed,lost,abs_contribution,abs_integer_delta,individual_retained,round_error_mean,round_error_abs_mean,round_error_abs_max");
        smooth=Open("high-smooth-cells","cell_id,height_previous,rms_previous,tectonic,mantle,detail,provisional,final,final_rms,coastal_distance");
    }
    internal static string Csv(params double[] values)=>string.Join(',',values.Select(x=>x.ToString("G17",System.Globalization.CultureInfo.InvariantCulture)));
    private static double Quantile(double[] sorted,double p)
    {if(sorted.Length==0)return 0;double n=(sorted.Length-1)*p;int i=(int)n;return sorted[i]+(sorted[Math.Min(i+1,sorted.Length-1)]-sorted[i])*(n-i);}
    private static double Mean(IEnumerable<double> x)=>x.DefaultIfEmpty().Average();
    private static double[] Rough(HexGridData grid,Func<int,bool> land,double[] values)
    {
        var result=new double[values.Length];for(int cell=0;cell<result.Length;cell++)if(land(cell))
        {double sum=0;int count=0;for(int d=0;d<6;d++)if(grid.TryGetNeighbor(cell,(Evolve.Engine.WorldGeneration.Layers.Grid.Geometry.HexDirection)d,out int n)&&land(n)){double delta=values[cell]-values[n];sum+=delta*delta;count++;}result[cell]=count==0?0:Math.Sqrt(sum/count);}
        return result;
    }
    // A magnitude threshold gates both vectors; zero is always excluded even when the threshold is zero.
    internal static bool Eligible(double first,double second,double threshold)=>first>0&&second>0&&first>=threshold&&second>=threshold;
    internal static void Controls()
    {
        double[] magnitudes=[0,1e-10,1e-4,1];
        TerrainDetailChecks.Require(magnitudes.Count(x=>Eligible(x,x,0))==3&&magnitudes.Count(x=>Eligible(x,x,1e-8))==2&&magnitudes.Count(x=>Eligible(x,x,.01))==1,"Gradient threshold sensitivity failed.");
        TerrainDetailChecks.Require(!Eligible(0,1,0)&&!Eligible(1e-10,1,.001),"Both gradient magnitudes must pass the diagnostic cutoff.");
    }
    internal void Record(string set,TerrainDetailChecks.World w,TerrainDetailSample[] data,double[] b,double[] t,double[] m,byte[] final)
    {
        string key=set+","+TerrainDetailReferences.Key(w);var grid=w.Grid;Func<int,bool> land=w.Landmass.IsLand;
        int[] ids=Enumerable.Range(0,grid.CellCount).Where(land).ToArray();double[] relief=b.Zip(t,(x,y)=>x+y).ToArray(),previous=data.Select(x=>x.Previous).ToArray(),provisional=data.Select(x=>x.Provisional).ToArray(),integer=final.Select(x=>(double)x).ToArray();
        var fields=new[]{("base",b),("relief",relief),("previous",previous),("double",provisional),("final",integer)};
        double[] previousRms=data.Select(x=>x.Roughness).ToArray(),finalRms=Rough(grid,land,integer),doubleRms=Rough(grid,land,provisional);
        foreach(var (name,values) in fields)
        {
            double[] sorted=ids.Select(i=>values[i]).Order().ToArray(),rms=name=="previous"?previousRms:name=="double"?doubleRms:name=="final"?finalRms:Rough(grid,land,values);
            int minima=0,weak=0,crests=0;var ll=new List<double>();var seam=new List<double>();var polar=new List<double>();
            foreach(int cell in ids)
            {
                int ncount=0;bool min=true,max=true,le=true,lt=false;
                foreach(int n in grid.GetNeighbors(cell))if(land(n))
                {
                    ncount++;min&=values[cell]<values[n];max&=values[cell]>values[n];le&=values[cell]<=values[n];lt|=values[cell]<values[n];
                    if(n>cell){double d=Math.Abs(values[cell]-values[n]);ll.Add(d);if(Math.Abs(cell%grid.Columns-n%grid.Columns)>1)seam.Add(d);if(cell/grid.Columns==0||n/grid.Columns==0||cell/grid.Columns==grid.Rows-1||n/grid.Columns==grid.Rows-1)polar.Add(d);}
                }
                if(ncount>=2){if(min)minima++;if(max)crests++;if(le&&lt)weak++;}
            }
            double mean=Mean(sorted),sd=Math.Sqrt(Mean(sorted.Select(x=>(x-mean)*(x-mean))));
            statistics.WriteLine(key+","+name+","+Csv(sorted.Length,sorted.DefaultIfEmpty().Min(),Quantile(sorted,.05),Quantile(sorted,.25),Quantile(sorted,.5),Quantile(sorted,.75),Quantile(sorted,.95),sorted.DefaultIfEmpty().Max(),mean,sd,sorted.Count(x=>x<=8),sorted.Count(x=>x>=40),Mean(ids.Select(i=>rms[i])),minima,weak,crests));
            void Edge(string kind,List<double> list){var s=list.Order().ToArray();edges.WriteLine(key+","+name+","+kind+","+Csv(s.Length,Mean(s),Quantile(s,.95),s.DefaultIfEmpty().Max()));}
            Edge("land-land",ll);Edge("seam-land",seam);Edge("polar-land",polar);
        }
        for(int h=0;h<=99;h++)histograms.WriteLine(key+","+h+","+final.Count(x=>x==h));
        foreach(string context in new[]{"coast0","coast1","interior2plus","component-below100","component-100plus","coastal-low8","coastal-high40","historical-high-smooth","rms0to.25","rms.25to1","rms1to4","rms4plus","tectonic-negative","tectonic-positive"})
        {
            bool Includes(int i)=>context switch
            {
                "coast0"=>data[i].CoastalDistance==0,"coast1"=>data[i].CoastalDistance==1,"interior2plus"=>data[i].CoastalDistance>=2,
                "component-below100"=>w.Base.Geometry.GetComponent(w.Landmass.GetLandmassId(i)).CellCount<100,"component-100plus"=>w.Base.Geometry.GetComponent(w.Landmass.GetLandmassId(i)).CellCount>=100,
                "coastal-low8"=>data[i].CoastalDistance==0&&previous[i]<=8,"coastal-high40"=>data[i].CoastalDistance==0&&previous[i]>=40,
                "historical-high-smooth"=>previous[i]>=40&&previousRms[i]<=.25,"rms0to.25"=>previousRms[i]<=.25,"rms.25to1"=>previousRms[i]>.25&&previousRms[i]<1,
                "rms1to4"=>previousRms[i]>=1&&previousRms[i]<4,"rms4plus"=>previousRms[i]>=4,"tectonic-negative"=>t[i]<0,_=>t[i]>0
            };
            var subset=ids.Where(Includes).ToArray();
            contexts.WriteLine(key+","+context+","+Csv(subset.Length,Mean(subset.Select(i=>previous[i])),Mean(subset.Select(i=>previousRms[i])),Mean(subset.Select(i=>integer[i])),Mean(subset.Select(i=>finalRms[i])),Mean(subset.Select(i=>Math.Abs(data[i].Applied))),Mean(subset.Select(i=>data[i].Response.Coast)),Mean(subset.Select(i=>data[i].RegionalAmplitude+data[i].IntermediateAmplitude+data[i].LocalAmplitude))));
        }
        foreach(int i in ids.Where(i=>previous[i]>=40&&previousRms[i]<=.25))smooth.WriteLine(key+","+Csv(i,previous[i],previousRms[i],t[i],m[i],data[i].Applied,provisional[i],final[i],finalRms[i],data[i].CoastalDistance));
        foreach(var (name,before,after,contribution) in new[]{("T",b,relief,t),("M",relief,previous,m),("D",previous,provisional,data.Select(x=>x.Applied).ToArray())})
        {
            int Q(double x)=>(int)Math.Floor(Math.Clamp(x,1,99)+.5);int changed=0,lost=0;double absolute=0,integerDelta=0,retained=0,error=0,errorAbs=0,errorMax=0;
            foreach(int i in ids){int d=Q(after[i])-Q(before[i]);double c=Math.Abs(contribution[i]),e=Q(after[i])-after[i];changed+=d!=0?1:0;lost+=c!=0&&d==0?1:0;absolute+=c;integerDelta+=Math.Abs(d);retained+=Math.Min(c,Math.Abs(d));error+=e;errorAbs+=Math.Abs(e);errorMax=Math.Max(errorMax,Math.Abs(e));}
            visibility.WriteLine(key+","+name+","+Csv(ids.Length,changed,lost,absolute,integerDelta,retained,error/Math.Max(1,ids.Length),errorAbs/Math.Max(1,ids.Length),errorMax));
        }
        void Correspond(string name,string mask,double[] before,double[] after,double[] rb,double[] ra)
        {
            bool[] Mask(double[] h,double[] r)=>Enumerable.Range(0,h.Length).Select(i=>land(i)&&(mask=="high40"?h[i]>=40:mask=="low8"?h[i]<=8:mask=="high-smooth"?h[i]>=40&&r[i]<=.25:h[i]>=40&&w.Tectonics.GetInfluence(i).Compression>=4)).ToArray();
            var result=ElevationRegionCorrespondence.Compare(Mask(before,rb),Mask(after,ra),grid.GetNeighbors);int bc=result.Before.Sizes.Sum(),ac=result.After.Sizes.Sum(),intersection=result.Overlap;
            regions.WriteLine(key+","+name+","+mask+","+Csv(result.Before.Sizes.Length,result.After.Sizes.Length,result.OneToOne,result.Exact,result.Split,result.Merged,result.New,result.Vanished,bc,ac,intersection,bc+ac-intersection==0?1:(double)intersection/(bc+ac-intersection),result.Before.Sizes.DefaultIfEmpty().Max(),result.After.Sizes.DefaultIfEmpty().Max()));
            foreach(var edge in result.Links)links.WriteLine(key+","+name+","+mask+","+Csv(edge.Before,edge.After,edge.Cells,result.Before.Sizes[edge.Before-1],result.After.Sizes[edge.After-1],(double)edge.Cells/result.Before.Sizes[edge.Before-1],(double)edge.Cells/result.After.Sizes[edge.After-1]));
        }
        Correspond("previous-double","high40",previous,provisional,previousRms,doubleRms);Correspond("double-final","high40",provisional,integer,doubleRms,finalRms);Correspond("relief-final","high40",relief,integer,previousRms,finalRms);
        foreach(string mask in new[]{"low8","high-smooth","compressed-high40"})Correspond("previous-final",mask,previous,integer,previousRms,finalRms);
        var gradients=new Dictionary<double[],(double X,double Y,bool Valid)[]>();
        foreach(var h in new[]{relief,previous,provisional,integer}){var g=new (double,double,bool)[h.Length];foreach(int i in ids){bool ok=TerrainCalibrationAnalysis.Gradient(grid,land,h,i,out var value);g[i]=(value.X,value.Y,ok);}gradients[h]=g;}
        foreach(var (name,before,after) in new[]{("relief-final",relief,integer),("previous-double",previous,provisional),("double-final",provisional,integer)})foreach(double threshold in GradientThresholds)
        {
            var angles=new List<double>();double align0=0,align1=0,long0=0,long1=0,trans0=0,trans1=0;int guided=0;
            foreach(int cell in ids)
            {
                var guide=w.Relief.Geometry.GetGuide(cell,0);if(guide.BoundaryIndex<0)continue;var n=w.Relief.Geometry.GetBoundary(guide.BoundaryIndex).Normal;
                var x=gradients[before][cell];var y=gradients[after][cell];if(!x.Valid||!y.Valid)continue;guided++;double a=Math.Sqrt(x.X*x.X+x.Y*x.Y),c=Math.Sqrt(y.X*y.X+y.Y*y.Y);if(!Eligible(a,c,threshold))continue;
                angles.Add(Math.Acos(Math.Clamp((x.X*y.X+x.Y*y.Y)/(a*c),-1,1))*180/Math.PI);align0+=Math.Abs((n.X*x.X+n.Y*x.Y)/a);align1+=Math.Abs((n.X*y.X+n.Y*y.Y)/c);
                long0+=Math.Abs(-n.Y*x.X+n.X*x.Y);long1+=Math.Abs(-n.Y*y.X+n.X*y.Y);trans0+=Math.Abs(n.X*x.X+n.Y*x.Y);trans1+=Math.Abs(n.X*y.X+n.Y*y.Y);
            }
            var sorted=angles.Order().ToArray();int count=Math.Max(1,sorted.Length);orientation.WriteLine(key+","+name+","+Csv(threshold,guided,sorted.Length,Mean(sorted),Quantile(sorted,.5),Quantile(sorted,.95),align0/count,align1/count,long0/count,long1/count,trans0/count,trans1/count));
        }
        if(w.Request.Seed==0||w.Request.Seed==ElevationFinalValidationChecks.NewSeeds()[0])Maps(key.Replace(',','-'),grid,land,previous,provisional,integer,finalRms);
    }
    private void Maps(string key,HexGridData grid,Func<int,bool> land,double[] before,double[] provisional,double[] final,double[] rough)
    {
        int[] raster=ContinentalBaseDiagnostics.BuildRaster(grid,out int width,out int height);
        foreach(string field in new[]{"previous","double","final","roughness","high40","rounding"})
        {
            double[] values=Enumerable.Range(0,grid.CellCount).Select(i=>!land(i)?double.NaN:field=="previous"?before[i]:field=="double"?provisional[i]:field=="final"?final[i]:field=="roughness"?rough[i]:field=="high40"?(final[i]>=40?1d:0):final[i]-provisional[i]).ToArray();
            ContinentalBaseDiagnostics.WritePng(Path.Combine(directory,key+"-"+field+".png"),width,height,raster,values,field,x=>
            {var c=double.IsNaN(x)?ElevationVisualGeometry.Ocean:field=="roughness"?TectonicReliefDisplay.Signed(x,10):field=="rounding"?TectonicReliefDisplay.Signed(x,.5):field=="high40"?(x>0?System.Numerics.Vector3.One:ElevationVisualGeometry.LowLand):TectonicReliefDisplay.HeightColor(x);return((byte)(c.X*255),(byte)(c.Y*255),(byte)(c.Z*255));});
        }
    }
    public void Dispose(){statistics.Dispose();histograms.Dispose();contexts.Dispose();edges.Dispose();orientation.Dispose();regions.Dispose();links.Dispose();visibility.Dispose();smooth.Dispose();}
}

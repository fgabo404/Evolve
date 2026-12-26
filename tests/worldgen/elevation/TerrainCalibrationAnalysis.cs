// Collects E2 morphology, quantization, coastal strata, directional proxies and regular-field spectral diagnostics.
// All rasters/arrays and FFTs are test-only; continuous periodic transects are not rectangular transforms of hex IDs.
using System.Numerics;
using Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;

namespace Evolve.WorldGeneration.Elevation.Checks;

internal sealed class TerrainCalibrationAnalysis : IDisposable
{
    private readonly StreamWriter quant,regions,strata,morphology,orientation,variograms,spectrum;
    private static string Csv(params double[] a)=>string.Join(',',a.Select(v=>v.ToString("G17",System.Globalization.CultureInfo.InvariantCulture)));
    internal TerrainCalibrationAnalysis(string directory)
    {
        Directory.CreateDirectory(directory);
        StreamWriter Open(string name,string header){var w=new StreamWriter(Path.Combine(directory,name+".csv"));w.WriteLine("type,size,seed,variant,"+header);return w;}
        quant=Open("quantization","rule,cells,changed,up,down,absolute_double,absolute_integer,aggregate_ratio,individual_capped_retention,lost_individual,overshoot,regions,largest,hypothetical_bounds_changed,histogram");
        regions=Open("regions","field,component,cells");
        strata=Open("strata","kind,bin,cells,height_mean,rms_mean,tectonic_abs_mean,coast_factor_mean,effective_mean,detail_mean,detail_abs_mean,p05,p50,p95");
        morphology=Open("morphology","high_before,high_after,retained,lost,new,net,jaccard,before_regions,after_regions,before_largest,after_largest,contrast_delta_abs_p95,contrast_delta_abs_max");
        orientation=Open("orientation","guided_cells,longitudinal_before,longitudinal_after,transverse_before,transverse_after,normal_alignment_before,normal_alignment_after,rotation_degrees_mean,rotation_degrees_p95,compression_cells,compression_high_retained,crests_before,crests_after,crests_retained");
        variograms=Open("variograms","field,adapted,lag,land_pairs,pearson,semivariance");
        spectrum=Open("spectrum","field,modulation,regular_samples,frequency,power,reference_hex_nyquist");
    }

    private static List<int> Components(HexGridData grid,bool[] membership)
    {
        var active=membership.ToArray();var sizes=new List<int>();var q=new Queue<int>();
        for(int i=0;i<active.Length;i++)if(active[i])
        {
            int count=0;active[i]=false;q.Enqueue(i);
            while(q.TryDequeue(out int cell)){count++;for(int d=0;d<6;d++)if(grid.TryGetNeighbor(cell,(HexDirection)d,out int n)&&active[n]){active[n]=false;q.Enqueue(n);}}
            sizes.Add(count);
        }
        return sizes;
    }

    internal void Record(TerrainDetailChecks.World w,TerrainDetail model,TerrainDetailSample[] data,TerrainDetailSample[] baseline)
    {
        string key=TerrainDetailReferences.Key(w)+","+model.Profile.Variant;var grid=w.Grid;
        var land=Enumerable.Range(0,data.Length).Where(w.Landmass.IsLand).ToArray();
        double Mean(IEnumerable<double> a)=>a.DefaultIfEmpty().Average();
        double[] height=data.Select(s=>s.Previous).ToArray(),after=data.Select(s=>s.Provisional).ToArray();
        bool[] beforeHigh=data.Select(s=>s.Previous>=40).ToArray(),afterHigh=data.Select(s=>s.Provisional>=40).ToArray();
        var bRegions=Components(grid,beforeHigh);var aRegions=Components(grid,afterHigh);
        void RegionRows(string field,List<int> values){for(int i=0;i<values.Count;i++)regions.WriteLine(key+","+field+","+(i+1)+","+values[i]);}
        RegionRows("high-before",bRegions);RegionRows("high-after",aRegions);
        var localDelta=new List<double>();
        foreach(int cell in land)for(int d=0;d<6;d++)if(grid.TryGetNeighbor(cell,(HexDirection)d,out int n)&&n>cell&&w.Landmass.IsLand(n))
            localDelta.Add(Math.Abs(Math.Abs(after[cell]-after[n])-Math.Abs(height[cell]-height[n])));
        localDelta.Sort();int countBefore=land.Count(i=>beforeHigh[i]),countAfter=land.Count(i=>afterHigh[i]),retained=land.Count(i=>beforeHigh[i]&&afterHigh[i]);
        morphology.WriteLine(key+","+Csv(countBefore,countAfter,retained,countBefore-retained,countAfter-retained,countAfter-countBefore,
            countBefore+countAfter-retained==0?1:(double)retained/(countBefore+countAfter-retained),bRegions.Count,aRegions.Count,bRegions.DefaultIfEmpty().Max(),aRegions.DefaultIfEmpty().Max(),
            localDelta.Count==0?0:localDelta[(int)(.95*(localDelta.Count-1))],localDelta.DefaultIfEmpty().Max()));

        foreach(string rule in new[]{"nearest-away","floor","nearest-away-bounds-1-99"})
        {
            int Round(double v)=>(int)(rule=="floor"?Math.Floor(v):Math.Round(v,MidpointRounding.AwayFromZero));
            var diffs=new int[data.Length];int bounded=0;
            foreach(int i in land)
            {
                int b=Round(height[i]),a=Round(after[i]);
                if(rule.EndsWith("99",StringComparison.Ordinal)){int old=a;a=Math.Clamp(a,1,99);bounded+=old!=a?1:0;b=Math.Clamp(b,1,99);}
                diffs[i]=a-b;
            }
            var changes=Components(grid,diffs.Select(x=>x!=0).ToArray());
            double absolute=land.Sum(i=>Math.Abs(data[i].Applied)),integer=land.Sum(i=>(double)Math.Abs(diffs[i]));
            string histogram=string.Join(';',land.GroupBy(i=>diffs[i]).OrderBy(g=>g.Key).Select(g=>g.Key+":"+g.Count()));
            quant.WriteLine(key+","+rule+","+Csv(land.Length,land.Count(i=>diffs[i]!=0),land.Count(i=>diffs[i]>0),land.Count(i=>diffs[i]<0),absolute,integer,
                absolute==0?0:integer/absolute,absolute==0?0:land.Sum(i=>Math.Min(Math.Abs(data[i].Applied),Math.Abs(diffs[i])))/absolute,
                land.Count(i=>data[i].Applied!=0&&diffs[i]==0),land.Count(i=>Math.Abs(diffs[i])>Math.Abs(data[i].Applied)),changes.Count,changes.DefaultIfEmpty().Max(),bounded)+","+histogram);
        }

        foreach(string kind in new[]{"height","rms","tectonic","coast","component","coastal-height","high-smooth"})
        {
            string Bin(int i)=>kind switch
            {
                "height"=>data[i].Previous<8?"below8":data[i].Previous<20?"8to20":data[i].Previous<40?"20to40":"40plus",
                "rms"=>data[i].Roughness<=.25?"0to.25":data[i].Roughness<1?".25to1":data[i].Roughness<4?"1to4":"4plus",
                "tectonic"=>Math.Abs(data[i].TectonicContribution)<1?"below1":Math.Abs(data[i].TectonicContribution)<12?"1to12":"12plus",
                "coast"=>data[i].CoastalDistance==0?"coastal":data[i].CoastalDistance==1?"first-strip":"interior",
                "component"=>w.Base.Geometry.GetComponent(w.Landmass.GetLandmassId(i)).CellCount<100?"below100":"100plus",
                "coastal-height"=>data[i].CoastalDistance==0?(data[i].Previous>=40?"coastal-high":"coastal-low"):"not-coastal",
                _=>data[i].Previous>=40&&data[i].Roughness<=.25?"historical-high-smooth":"complement"
            };
            foreach(var group in land.GroupBy(Bin))
            {
                int[] ids=group.ToArray();double[] detail=ids.Select(i=>data[i].Applied).Order().ToArray();
                strata.WriteLine(key+","+kind+","+group.Key+","+Csv(ids.Length,Mean(ids.Select(i=>height[i])),Mean(ids.Select(i=>data[i].Roughness)),
                    Mean(ids.Select(i=>Math.Abs(data[i].TectonicContribution))),Mean(ids.Select(i=>data[i].Response.Coast)),
                    Mean(ids.Select(i=>data[i].RegionalAmplitude+data[i].IntermediateAmplitude+data[i].LocalAmplitude)),detail.Average(),detail.Average(Math.Abs),
                    detail[(int)(.05*(detail.Length-1))],detail[(detail.Length-1)/2],detail[(int)(.95*(detail.Length-1))]));
            }
        }

        var rotations=new List<double>();double lb=0,la=0,tb=0,ta=0,ab=0,aa=0;int guided=0,compression=0,compRetained=0,crestB=0,crestA=0,crestBoth=0;
        foreach(int cell in land)
        {
            var guide=w.Relief.Geometry.GetGuide(cell,0);if(guide.BoundaryIndex<0)continue;
            var normal=w.Relief.Geometry.GetBoundary(guide.BoundaryIndex).Normal;
            if(!Gradient(grid,w.Landmass.IsLand,height,cell,out var g0)||!Gradient(grid,w.Landmass.IsLand,after,cell,out var g1))continue;
            double mag0=Math.Sqrt(g0.X*g0.X+g0.Y*g0.Y),mag1=Math.Sqrt(g1.X*g1.X+g1.Y*g1.Y);
            guided++;lb+=Math.Abs(-normal.Y*g0.X+normal.X*g0.Y);la+=Math.Abs(-normal.Y*g1.X+normal.X*g1.Y);
            tb+=Math.Abs(normal.X*g0.X+normal.Y*g0.Y);ta+=Math.Abs(normal.X*g1.X+normal.Y*g1.Y);
            if(mag0>0&&mag1>0){ab+=Math.Abs((normal.X*g0.X+normal.Y*g0.Y)/mag0);aa+=Math.Abs((normal.X*g1.X+normal.Y*g1.Y)/mag1);rotations.Add(Math.Acos(Math.Clamp((g0.X*g1.X+g0.Y*g1.Y)/(mag0*mag1),-1,1))*180/Math.PI);}
            if(w.Tectonics.GetInfluence(cell).Compression>=4){compression++;if(beforeHigh[cell]&&afterHigh[cell])compRetained++;}
            bool b=true,a=true;int neighbors=0;
            for(int d=0;d<6;d++)if(grid.TryGetNeighbor(cell,(HexDirection)d,out int n)&&w.Landmass.IsLand(n)){neighbors++;b&=height[cell]>height[n];a&=after[cell]>after[n];}
            if(neighbors>1){if(b)crestB++;if(a)crestA++;if(a&&b)crestBoth++;}
        }
        rotations.Sort();orientation.WriteLine(key+","+Csv(guided,lb/Math.Max(1,guided),la/Math.Max(1,guided),tb/Math.Max(1,guided),ta/Math.Max(1,guided),
            ab/Math.Max(1,rotations.Count),aa/Math.Max(1,rotations.Count),rotations.DefaultIfEmpty().Average(),rotations.Count==0?0:rotations[(int)(.95*(rotations.Count-1))],compression,compRetained,crestB,crestA,crestBoth));

        for(int field=0;field<3;field++)
        {
            double Value(int i,bool adapted)=>field switch{0=>adapted?data[i].Regional:data[i].Fields.Regional,1=>adapted?data[i].Intermediate:data[i].Fields.Intermediate,_=>adapted?data[i].Local:data[i].Fields.Local};
            foreach(bool positive in new[]{false,true})
            {
                bool[] sign=new bool[data.Length];foreach(int i in land){TerrainDetailChecks.Require(Math.Sign(Value(i,false))==Math.Sign(Value(i,true)),"Positive adaptation changed field sign/connectivity.");sign[i]=positive?Value(i,false)>0:Value(i,false)<0;}
                RegionRows("scale"+field+(positive?"-positive":"-negative")+"-raw-and-adapted",Components(grid,sign));
            }
            foreach(bool adapted in new[]{false,true})foreach(int lag in new[]{1,2,4,8,16,32})
            {
                double sa=0,sb=0,saa=0,sbb=0,sab=0,delta=0;int pairs=0;
                for(int ix=0;ix<land.Length;ix+=Math.Max(1,land.Length/256))for(int d=0;d<6;d++)
                {
                    int target=land[ix];bool valid=true;for(int step=0;step<lag;step++)if(!grid.TryGetNeighbor(target,(HexDirection)d,out target)){valid=false;break;}
                    if(!valid||!w.Landmass.IsLand(target))continue;
                    double x=Value(land[ix],adapted),y=Value(target,adapted);pairs++;sa+=x;sb+=y;saa+=x*x;sbb+=y*y;sab+=x*y;delta+=(x-y)*(x-y);
                }
                double denom=Math.Sqrt(Math.Max(0,(pairs*saa-sa*sa)*(pairs*sbb-sb*sb)));
                variograms.WriteLine(key+",scale"+field+","+adapted+","+lag+","+pairs+","+Csv(denom==0?0:(pairs*sab-sa*sb)/denom,pairs==0?0:delta/(2*pairs)));
            }
        }
        if(w.Request.Seed==0)Spectral(w,model,data,key);
        quant.Flush();regions.Flush();strata.Flush();morphology.Flush();orientation.Flush();variograms.Flush();spectrum.Flush();
    }

    // Fit a local physical gradient with a two-by-two least-squares system; only real terrestrial edges participate.
    internal static bool Gradient(HexGridData grid,Func<int,bool> land,double[] heights,int cell,out (double X,double Y) gradient)
    {
        var center=FlatHexGeometry.Center(grid.GetOffset(cell));double w=FlatHexGeometry.PeriodWidth(grid.Columns),xx=0,xy=0,yy=0,bx=0,by=0;
        for(int d=0;d<6;d++)if(grid.TryGetNeighbor(cell,(HexDirection)d,out int n)&&land(n))
        {
            var c=FlatHexGeometry.Center(grid.GetOffset(n));double dx=Math.IEEERemainder(c.X-center.X,w),dy=c.Y-center.Y,dh=heights[n]-heights[cell];
            xx+=dx*dx;xy+=dx*dy;yy+=dy*dy;bx+=dx*dh;by+=dy*dh;
        }
        double det=xx*yy-xy*xy;gradient=det<=1e-12?default:((bx*yy-by*xy)/det,(by*xx-bx*xy)/det);return det>1e-12;
    }

    private static void Fft(Complex[] data)
    {
        int n=data.Length;
        for(int i=1,j=0;i<n;i++){int bit=n>>1;for(; (j&bit)!=0;bit>>=1)j^=bit;j^=bit;if(i<j)(data[i],data[j])=(data[j],data[i]);}
        for(int len=2;len<=n;len<<=1){var step=Complex.FromPolarCoordinates(1,-2*Math.PI/len);for(int first=0;first<n;first+=len){Complex phase=1;for(int k=0;k<len/2;k++){var a=data[first+k];var b=phase*data[first+k+len/2];data[first+k]=a+b;data[first+k+len/2]=a-b;phase*=step;}}}
    }
    internal static double[] Power(double[] signal)
    {
        double mean=signal.Average();var a=signal.Select(x=>new Complex(x-mean,0)).ToArray();Fft(a);
        return a.Take(a.Length/2+1).Select(z=>z.Magnitude*z.Magnitude/(signal.Length*signal.Length)).ToArray();
    }

    private void Spectral(TerrainDetailChecks.World w,TerrainDetail model,TerrainDetailSample[] samples,string key)
    {
        const int lines=8;double period=FlatHexGeometry.PeriodWidth(w.Grid.Columns),h=FlatHexGeometry.MapHeight(w.Grid.Rows);
        // Bilinear interpolation of staggered per-cell effective amplitudes is diagnostic only.
        // Ocean amplitudes are zero: this masked spectrum intentionally includes coast/mask modulation.
        double Amplitude(double u,double v,int channel)
        {
            double col=(u*period-1)/1.5;int left=(int)Math.Floor(col);double fx=col-left;
            double Column(int column)
            {
                column=(column%w.Grid.Columns+w.Grid.Columns)%w.Grid.Columns;
                double r=v*period/Math.Sqrt(3)-.5-.5*(column&1);int low=(int)Math.Floor(r);double f=r-low;
                double Read(int row){row=Math.Clamp(row,0,w.Grid.Rows-1);var s=samples[row*w.Grid.Columns+column];return channel==0?s.RegionalAmplitude:channel==1?s.IntermediateAmplitude:s.LocalAmplitude;}
                return (1-f)*Read(low)+f*Read(low+1);
            }
            return (1-fx)*Column(left)+fx*Column(left+1);
        }
        foreach(int count in new[]{512,1024})for(int channel=0;channel<3;channel++)foreach(bool adapted in new[]{false,true})
        {
            var total=new double[count/2+1];
            for(int row=0;row<lines;row++)
            {
                double v=(row+.5)/lines*h/period;var values=new double[count];
                for(int x=0;x<count;x++){double u=(double)x/count;var n=model.SampleFields(u,v);values[x]=(channel==0?n.Regional:channel==1?n.Intermediate:n.Local)*(adapted?Amplitude(u,v,channel):1);}
                var power=Power(values);for(int i=1;i<power.Length;i++)total[i]+=power[i]/lines;
            }
            for(int f=1;f<total.Length;f++)spectrum.WriteLine(key+",scale"+channel+","+(adapted?"masked-amplitude-interpolation":"continuous-noise")+","+count+","+f+","+Csv(total[f],period/(2*Math.Sqrt(3))));
        }
    }
    public void Dispose(){quant.Dispose();regions.Dispose();strata.Dispose();morphology.Dispose();orientation.Dispose();variograms.Dispose();spectrum.Dispose();}
}

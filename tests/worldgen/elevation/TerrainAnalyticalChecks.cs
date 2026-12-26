// Separates sampling-resolution effects from independently generated worlds using equivalent periodic analytic surfaces.
// Synthetic heights/coast proxies remain diagnostic-only and never become CORE publications or production profiles.
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Elevation;
using Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

namespace Evolve.WorldGeneration.Elevation.Checks;
internal static class TerrainAnalyticalChecks
{
    private static string Csv(params double[] values)=>string.Join(',',values.Select(v=>v.ToString("G17",System.Globalization.CultureInfo.InvariantCulture)));
    internal static void Controls()
    {
        var signal=Enumerable.Range(0,512).Select(i=>Math.Sin(2*Math.PI*5*i/512)).ToArray();var power=TerrainCalibrationAnalysis.Power(signal);
        TerrainDetailChecks.Near(power[5],.25);TerrainDetailChecks.Require(power.Where((v,i)=>i!=5).Sum()<1e-20,"FFT cannot isolate a known periodic mode.");
        var grid=new HexGridData(MapSize.Small);var heights=Enumerable.Range(0,grid.CellCount).Select(i=>20+.5*FlatHexGeometry.Center(grid.GetOffset(i)).Y).ToArray();
        foreach(int cell in new[]{grid.GetCellId(new(0,50)),grid.GetCellId(new(100,50)),grid.GetCellId(new(199,50))})
        {
            TerrainDetailChecks.Require(TerrainCalibrationAnalysis.Gradient(grid,_=>true,heights,cell,out var gradient),"Controlled gradient unavailable.");
            TerrainDetailChecks.Near(gradient.X,0,1e-8);TerrainDetailChecks.Near(gradient.Y,.5,1e-8);
        }
    }
    internal static void Run(string directory)
    {
        Directory.CreateDirectory(directory);using var output=new StreamWriter(Path.Combine(directory,"analytical-surfaces.csv"));
        using var coastal=new StreamWriter(Path.Combine(directory,"analytical-coasts.csv"));
        coastal.WriteLine("type,variant,size,surface,prescribed_coast_distance,cells,coast_factor_mean,effective_mean,detail_abs_mean");
        output.WriteLine("type,variant,size,surface,cells,height_mean,rms_mean,h_mean,r_mean,t_mean,coast_mean,effective_mean,detail_abs_mean,contrast_before,contrast_after,regional_lag1,intermediate_lag1,local_lag1");
        Span<double> neighbors=stackalloc double[6];
        foreach(var type in TerrainDetailChecks.Types)foreach(var variant in Enum.GetValues<TerrainDetailVariant>())foreach(var size in Enum.GetValues<MapSize>())
        foreach(string surface in new[]{"plain","plateau","slope","ridge","depression"})
        {
            var grid=new HexGridData(size);var p=TerrainDetailProfile.ForWorldType(type,variant);
            double period=FlatHexGeometry.PeriodWidth(grid.Columns),height=FlatHexGeometry.MapHeight(grid.Rows);
            var previous=new double[grid.CellCount];var tectonic=new double[grid.CellCount];var coordinates=new (double U,double V)[grid.CellCount];
            for(int cell=0;cell<grid.CellCount;cell++)
            {
                var center=FlatHexGeometry.Center(grid.GetOffset(cell));double u=center.X/period,v=center.Y/height;
                coordinates[cell]=(u,center.Y/period);double ridge=Math.Exp(-Math.Pow(Math.Sin(2*Math.PI*u),2)/.08);
                previous[cell]=surface switch{"plain"=>5,"plateau"=>45,"slope"=>10+30*v,"ridge"=>20+25*ridge,_=>12-10*ridge};
                tectonic[cell]=surface=="ridge"?25*ridge:surface=="depression"?-8*ridge:0;
            }
            double sh=0,sr=0,hh=0,rr=0,tt=0,cc=0,eff=0,detail=0,cb=0,ca=0;int edges=0;
            var data=new TerrainDetailSample[grid.CellCount];
            for(int cell=0;cell<data.Length;cell++)
            {
                int n=0;
                for(int d=0;d<6;d++)if(grid.TryGetNeighbor(cell,(HexDirection)d,out int other))neighbors[n++]=previous[other];
                double rms=TerrainDetail.Roughness(previous[cell],neighbors[..n]);
                double independent=Math.Sqrt(neighbors[..n].ToArray().Sum(v=>(v-previous[cell])*(v-previous[cell]))/n);
                TerrainDetailChecks.Near(rms,independent);
                var uv=coordinates[cell];var fields=new TerrainDetailFields(PeriodicTectonicNoise.Sample(uv.U,uv.V,1,1,p.RegionalFrequency,TerrainDetailOracle.Word(0,1)),
                    PeriodicTectonicNoise.Sample(uv.U,uv.V,1,1,p.IntermediateFrequency,TerrainDetailOracle.Word(0,2)),PeriodicTectonicNoise.Sample(uv.U,uv.V,1,1,p.LocalFrequency,TerrainDetailOracle.Word(0,3)));
                var s=TerrainDetail.Evaluate(p,previous[cell],rms,tectonic[cell],(int)(.04*grid.Rows),grid.Rows,fields,true);data[cell]=s;
                TerrainDetailChecks.CheckSample(s,TerrainDetailOracle.Evaluate(type,previous[cell],rms,tectonic[cell],(int)(.04*grid.Rows),grid.Rows,fields,true,variant));
                sh+=s.Previous;sr+=s.Roughness;hh+=s.Response.Height;rr+=s.Response.Roughness;tt+=s.Response.Tectonics;cc+=s.Response.Coast;eff+=s.RegionalAmplitude+s.IntermediateAmplitude+s.LocalAmplitude;detail+=Math.Abs(s.Applied);
            }
            double[] products=new double[3],first=new double[3],second=new double[3],squaresA=new double[3],squaresB=new double[3];
            foreach(int cell in Enumerable.Range(0,grid.CellCount))for(int d=0;d<6;d++)if(grid.TryGetNeighbor(cell,(HexDirection)d,out int n)&&n>cell)
            {
                edges++;cb+=Math.Abs(previous[cell]-previous[n]);ca+=Math.Abs(data[cell].Provisional-data[n].Provisional);
                double[] a=[data[cell].Fields.Regional,data[cell].Fields.Intermediate,data[cell].Fields.Local],b=[data[n].Fields.Regional,data[n].Fields.Intermediate,data[n].Fields.Local];
                for(int k=0;k<3;k++){products[k]+=a[k]*b[k];first[k]+=a[k];second[k]+=b[k];squaresA[k]+=a[k]*a[k];squaresB[k]+=b[k]*b[k];}
            }
            double Correlation(int k)=>(edges*products[k]-first[k]*second[k])/Math.Sqrt((edges*squaresA[k]-first[k]*first[k])*(edges*squaresB[k]-second[k]*second[k]));
            double count=grid.CellCount;output.WriteLine($"{type},{variant},{size},{surface},"+Csv(count,sh/count,sr/count,hh/count,rr/count,tt/count,cc/count,eff/count,detail/count,cb/edges,ca/edges,Correlation(0),Correlation(1),Correlation(2)));output.Flush();
            // Prescribed graph distances isolate the coastal response from changes in generated coastlines.
            foreach(int distance in new[]{0,1})
            {
                double csum=0,asum=0,dsum=0;
                foreach(var original in data)
                {
                    var probe=TerrainDetail.Evaluate(p,original.Previous,original.Roughness,original.TectonicContribution,distance,grid.Rows,original.Fields,true);
                    csum+=probe.Response.Coast;asum+=probe.RegionalAmplitude+probe.IntermediateAmplitude+probe.LocalAmplitude;dsum+=Math.Abs(probe.Applied);
                }
                coastal.WriteLine($"{type},{variant},{size},{surface},{distance},"+Csv(count,csum/count,asum/count,dsum/count));coastal.Flush();
            }
        }
        Console.WriteLine("E2 analytical controls: 135 equivalent surface/type/variant/size cases plus 270 prescribed coastal responses PASS; no original geography regenerated.");
    }
}

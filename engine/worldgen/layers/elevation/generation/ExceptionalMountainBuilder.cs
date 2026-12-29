// Builds sparse mountain envelopes with deterministic preferred/expanded/adapted/reduced recovery.
// Input integrity errors propagate; only explicit morphological rejection can reduce the requested summit count.
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;
namespace Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;

internal sealed record MountainBuild(Dictionary<int,double> Adjustments, ExceptionalSummit[] Summits, MountainRecovery[] Recovery, int Requested);
internal static class ExceptionalMountainBuilder
{
    internal static MountainBuild Build(GenerationRequest request, HexGridData grid, double[] previous,
        double[] roughness, double[] compression, Func<int,TectonicVector?> normal)
    {
        ArgumentNullException.ThrowIfNull(request); ArgumentNullException.ThrowIfNull(grid); ArgumentNullException.ThrowIfNull(normal);
        ArgumentNullException.ThrowIfNull(previous); ArgumentNullException.ThrowIfNull(roughness); ArgumentNullException.ThrowIfNull(compression);
        int n = grid.CellCount; var preset = new HexGridData(request.Settings.MapSize);
        if (grid.Rows != preset.Rows || grid.Columns != preset.Columns || previous.Length != n || roughness.Length != n || compression.Length != n ||
            previous.Any(x=>!double.IsFinite(x)||x<0) || roughness.Any(x=>!double.IsFinite(x)||x<0) || compression.Any(x=>!double.IsFinite(x)||x<0))
            throw new ArgumentException("Invalid mountain input dimensions or finite nonnegative fields.");
        var workspace = new MountainProminence.Workspace(n);
        var keys = new double[n]; MountainProminence.Calculate(grid, previous, workspace, keys);
        var random = ElevationGenerator.CreateProcessRandom(request,ElevationProcess.ExceptionalMountains);
        int requested = request.Settings.MapSize switch { MapSize.Small=>1,MapSize.Medium=>1+(int)(random.NextUInt64()%2),MapSize.Large=>2+(int)(random.NextUInt64()%2),_=>throw new ArgumentOutOfRangeException(nameof(request)) };
        bool NaturalMaximum(int cell)
        {
            for (int direction = 0; direction < 6; direction++)
                if (grid.TryGetNeighbor(cell, (HexDirection)direction, out int next) &&
                    (previous[next] > previous[cell] || previous[next] == previous[cell] && next < cell)) return false;
            return true;
        }
        double Strength(double x)=>x/(x+8);
        var natural=Enumerable.Range(0,n).Where(i=>previous[i]>0&&NaturalMaximum(i)).ToArray();
        bool Preferred(int cell)=>previous[cell]>=8&&previous[cell]-keys[cell]>=.5;
        double Score(int cell)=>.55*Strength(compression[cell])+.30*previous[cell]/99+.15*Math.Min(1,(previous[cell]-keys[cell])/20);
        // Preserve the existing preferred-candidate PRNG draws and target stream exactly.
        // Reserve candidates use deterministic score/CellId ties without consuming that stream.
        var preferred=natural.Where(Preferred).Select(i=>(Cell:i,Preferred:true,Score:Score(i)+.025*((random.NextUInt64()>>11)*(1d/(1UL<<53)))))
            .OrderByDescending(x=>x.Score).ThenBy(x=>x.Cell).ToArray();
        (int Cell, bool Preferred, double Score)[]? reserves = null;
        IEnumerable<(int Cell, bool Preferred, double Score)> Candidates(int level)
        {
            if (level == 0) return preferred;
            // Reserve scoring has no PRNG effects and is needed only by actual recovery.
            reserves ??= natural.Where(i=>!Preferred(i)).Select(i=>(Cell:i,Preferred:false,Score:Score(i)))
                .OrderByDescending(x=>x.Score).ThenBy(x=>x.Cell).ToArray();
            return level == 1 ? reserves : preferred.Concat(reserves);
        }
        var uplift=new double[n];var current=previous.ToArray();var quantized=new double[n];var distances=new double[n];
        var selected=new List<ExceptionalSummit>();var recovery=new List<MountainRecovery>();
        for (int i = 0; i < n; i++) quantized[i] = ElevationGenerator.Quantize(previous[i], previous[i] == 0);
        var publishedKeys = new double[n]; bool publishedKeysMatch = false;
        MountainPeak[]? acceptedAnalyses = null;
        double[] standardScales = [1], adaptedScales = [1.35, .8, 1.8];
        for(int rank=1;rank<=requested;rank++)
        {
            int low=rank==1?88:rank==2?78:70,high=rank==1?99:rank==2?87:77;
            int target=low+(int)(random.NextUInt64()%(ulong)(high-low+1));bool accepted=false;
            for(int level=0;level<3&&!accepted;level++)
            {
                int tried=0;
                foreach(var candidate in Candidates(level))
                {
                    if(level==0&&!candidate.Preferred||level==1&&candidate.Preferred)continue;
                    int peak=candidate.Cell;
                    if(selected.Any(x=>x.CellId==peak)||current[peak]>=target-1)continue;
                    foreach(double scale in level < 2 ? standardScales : adaptedScales)
                    {
                        tried++;
                        var proposed=Envelope(peak,target,scale);
                        // Only proposed cells change; all other published bytes retain their already validated values.
                        foreach(var pair in proposed)
                        {
                            current[pair.Key]=previous[pair.Key]+pair.Value;
                            quantized[pair.Key]=ElevationGenerator.Quantize(current[pair.Key],previous[pair.Key]==0);
                        }
                        publishedKeysMatch = false;
                        var prospective=selected.Append(new ExceptionalSummit(peak,rank,target,previous[peak],keys[peak],previous[peak]-keys[peak],0,0)).ToArray();
                        var analyses=prospective.Select(x=>MountainPeakAnalysis.Analyse(grid,quantized,x.CellId)).ToArray();
                        // Three cells establish a connected region, rather than one isolated high-altitude cell. No surface is clamped to 60.
                        bool valid=analyses.Select((a,i)=>a.IsMaximum&&a.Height==prospective[i].TargetHeight&&a.HighCells>=3&&(a.Height<99||a.PlateauCells<=7)).All(x=>x);
                        if(valid)
                        {
                            MountainProminence.Calculate(grid, quantized, workspace, publishedKeys); publishedKeysMatch = true;
                            valid=analyses.All(a=>a.Height-publishedKeys[a.Representative]>=1);
                        }
                        if(!valid)
                        {
                            foreach(var pair in proposed)
                            {
                                current[pair.Key]=previous[pair.Key]+uplift[pair.Key];
                                quantized[pair.Key]=ElevationGenerator.Quantize(current[pair.Key],previous[pair.Key]==0);
                            }
                            publishedKeysMatch = false; continue;
                        }
                        acceptedAnalyses = analyses;
                        foreach(var pair in proposed)uplift[pair.Key]=pair.Value;
                        selected.Add(prospective[^1] with{RecoveryLevel=level,EnvelopeScale=scale});accepted=true;break;
                    }
                    if(accepted)break;
                }
                recovery.Add(new(rank,level,tried,accepted,accepted?"Accepted after quantized maximum/band/saddle/connected-region validation.":"No feasible natural candidate in this recovery level."));
            }
            if(!accepted){recovery.Add(new(rank,3,0,false,$"Reduced by {requested-selected.Count}: exhausted natural maxima and local envelope adaptations."));break;}
        }
        var finalKeys=new double[n]; MountainProminence.Calculate(grid, current, workspace, finalKeys);
        // A rejected final trial invalidates the scratch saddle map, but leaves the accepted terrain/analysis unchanged.
        if (!publishedKeysMatch) MountainProminence.Calculate(grid, quantized, workspace, publishedKeys);
        var integerKeys = publishedKeys;
        var records=selected.Select((s,index)=>{var a=acceptedAnalyses![index];return s with{
            FinalSaddle=finalKeys[s.CellId],FinalProminence=current[s.CellId]-finalKeys[s.CellId],PublishedHeight=(byte)a.Height,
            PublishedSaddle=(byte)integerKeys[a.Representative],PublishedProminence=(byte)(a.Height-integerKeys[a.Representative]),PlateauCells=a.PlateauCells,HighMountainCells=a.HighCells};}).ToArray();
        return new(Enumerable.Range(0,n).Where(i=>uplift[i]>0).ToDictionary(i=>i,i=>uplift[i]),records,recovery.ToArray(),requested);

        Dictionary<int,double> Envelope(int peak,int target,double scale)
        {
            double r=roughness[peak],radius=grid.Rows*(.065+.025/(1+r))*scale;
            Array.Fill(distances,double.PositiveInfinity);distances[peak]=0;
            var queue=new PriorityQueue<int,(double Cost,int Cell)>();queue.Enqueue(peak,(0,peak));var proposed=new Dictionary<int,double>();
            while(queue.TryDequeue(out int cell,out var priority))
            {
                double distance=priority.Cost;if(distance!=distances[cell]||distance>=radius)continue;
                double t=distance/radius;
                // A broader C2 shoulder favours connected >=60 systems, while preserving a progressive tail below 60.
                double envelope=.35*Math.Pow(1-t,4)*(1+4*t)+.65*Math.Pow(1-t*t,3);
                double shape=Math.Clamp(.65+.35*previous[cell]/previous[peak],.35,1);
                double p=Math.Max(0,target-previous[cell])*envelope*shape;if(p>uplift[cell])proposed[cell]=p;
                for(int d=0;d<6;d++)
                {
                    if(!grid.TryGetNeighbor(cell,(HexDirection)d,out int next)||previous[next]==0)continue;
                    double across=0;var guide=normal(cell);
                    if(guide is {} vector)
                    {
                        if(!double.IsFinite(vector.X)||!double.IsFinite(vector.Y)||Math.Abs(vector.X*vector.X+vector.Y*vector.Y-1)>1e-8)
                            throw new ArgumentException("Invalid compression guide normal.");
                        var a=FlatHexGeometry.Center(grid.GetOffset(cell));var b=FlatHexGeometry.Center(grid.GetOffset(next));
                        double dx=b.X-a.X,period=FlatHexGeometry.PeriodWidth(grid.Columns);dx-=Math.Round(dx/period)*period;double dy=b.Y-a.Y;
                        across=(dx*vector.X+dy*vector.Y)/Math.Sqrt(dx*dx+dy*dy);
                    }
                    double anisotropy=1+2*r/(r+2)*across*across;
                    double cost=(.65+.35*anisotropy)*(1-.3*Strength(compression[next]))*(1+.025*Math.Abs(previous[cell]-previous[next]));
                    double nd=distance+cost;if(nd<distances[next]&&nd<radius){distances[next]=nd;queue.Enqueue(next,(nd,next));}
                }
            }
            return proposed;
        }
    }
}

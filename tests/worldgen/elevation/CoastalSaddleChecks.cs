// Protects permanent independent coastal saddle regressions after temporary optimization tools are retired.
// Exercises production witness selection with real cylindrical Grid topology and test-only height fields.
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Elevation;
using Evolve.Engine.WorldGeneration.Layers.Grid;
namespace Evolve.WorldGeneration.Elevation.Checks;
internal static class CoastalSaddleChecks
{
    private static void Require(bool value, string message) => TerrainDetailChecks.Require(value, message);
    // Independent widest-path saddles exercise plateaus, alternatives, seam neighbors and open polar rows.
    internal static void Run()
    {
        var grid = new HexGridData(MapSize.Small); int cases = 0;
        foreach (var location in new[] { (40, 30), (198, 30), (40, 0), (198, 99) })
        foreach (bool plateau in new[] { false, true })
        {
            int peak=grid.GetCellId(new(location.Item1,location.Item2)), elder=grid.GetCellId(new((location.Item1+4)%grid.Columns,location.Item2));
            int[] Path(HashSet<int> blocked)
            {
                var parents=Enumerable.Repeat(-1,grid.CellCount).ToArray();var queue=new Queue<int>();queue.Enqueue(peak);parents[peak]=peak;
                while(queue.TryDequeue(out int cell))
                {
                    if(cell==elder){var route=new List<int>();while(cell!=peak){route.Add(cell);cell=parents[cell];}route.Add(peak);return route.ToArray();}
                    foreach(int next in grid.GetNeighbors(cell))if(parents[next]<0&&!blocked.Contains(next)){parents[next]=cell;queue.Enqueue(next);}
                }
                throw new InvalidOperationException("Synthetic alternate path missing.");
            }
            var lowPath=Path([]);var highPath=Path(lowPath.Where(c=>c!=peak&&c!=elder).ToHashSet());
            var heights=Enumerable.Repeat(10.5,grid.CellCount).ToArray();
            foreach(int cell in lowPath)heights[cell]=20.5;foreach(int cell in highPath)heights[cell]=30.5;
            heights[peak]=90.4;heights[elder]=95.2;
            if(plateau){int adjacent=grid.GetNeighbors(peak).First(c=>c!=elder);heights[adjacent]=90.2;}
            var integer=heights.Select(h=>(double)ElevationGenerator.Quantize(h,false)).ToArray();
            int Representative(double[] h)
            {
                var seen=new HashSet<int>{peak};var pending=new Queue<int>();pending.Enqueue(peak);
                while(pending.TryDequeue(out int cell))foreach(int next in grid.GetNeighbors(cell))if(h[next]==h[peak]&&seen.Add(next))pending.Enqueue(next);
                return seen.Min();
            }
            int representative=Representative(integer);
            double rawSaddle=MountainRobustnessChecks.Saddle(grid,heights,peak),publishedSaddle=MountainRobustnessChecks.Saddle(grid,integer,representative);
            Require(rawSaddle>=30.5&&publishedSaddle>=30,"Higher alternate saddle was ignored by the independent oracle.");
            var summit=new ExceptionalSummit(peak,1,90,90.4,rawSaddle,90.4-rawSaddle,rawSaddle,90.4-rawSaddle,90,(byte)publishedSaddle,(byte)(90-publishedSaddle));
            var protectedCells=AdaptiveCoastalTransition.ProtectSaddles(grid,heights,[summit],2);
            var replay=AdaptiveCoastalTransition.ProtectSaddles(grid,heights,[summit],2);
            Require(protectedCells.Count==replay.Count&&protectedCells.All(p=>replay[p.Key]==p.Value),"Witness search is nondeterministic.");
            var lowered=heights.Select((h,cell)=>h>=59.5||protectedCells.GetValueOrDefault(cell,-1)==0?h:Math.Max(1,h-7)).ToArray();
            var quantized=lowered.Select(h=>(double)ElevationGenerator.Quantize(h,false)).ToArray();
            Require(MountainRobustnessChecks.Saddle(grid,lowered,peak)==rawSaddle&&MountainRobustnessChecks.Saddle(grid,quantized,representative)==publishedSaddle,"Protected alternative/raw/quantized saddle changed.");
            bool rejected=false;try{AdaptiveCoastalTransition.ProtectSaddles(grid,heights,[summit with{FinalSaddle=89}],2);}catch(ArgumentException){rejected=true;}
            Require(rejected,"Invalid alternate-path saddle metadata accepted.");cases++;
        }
        var noMountains=AdaptiveCoastalTransition.ProtectSaddles(grid,new double[grid.CellCount],[],2);
        Require(noMountains.Count==0,"Empty summit set created protection.");
        Console.WriteLine($"PASS coastal saddle controls: {cases} plateau/alternative/seam/polar cases, raw and published independent widest-path oracles, deterministic witnesses and malformed metadata.");
    }

}

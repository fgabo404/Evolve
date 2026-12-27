// Labels diagnostic masks on the accepted topology and reconstructs exact overlap correspondences between regions.
// All membership, split/merge and one-to-one classifications are test metrics, never productive Landforms.
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
namespace Evolve.WorldGeneration.Elevation.Checks;
internal static class ElevationRegionCorrespondence
{
    internal sealed record Regions(int[] Labels,int[] Sizes);
    internal sealed record Link(int Before,int After,int Cells);
    internal sealed record Result(Regions Before,Regions After,Link[] Links,int OneToOne,int Exact,int Split,int Merged,int New,int Vanished)
    {
        internal int Overlap=>Links.Sum(x=>x.Cells);
    }
    internal static Regions Label(bool[] mask,Func<int,IEnumerable<int>> neighbors)
    {
        int[] labels=new int[mask.Length];var sizes=new List<int>();var queue=new Queue<int>();
        for(int root=0;root<mask.Length;root++)
        {
            if(!mask[root]||labels[root]!=0)continue;int id=sizes.Count+1,count=0;labels[root]=id;queue.Enqueue(root);
            while(queue.TryDequeue(out int cell)){count++;foreach(int n in neighbors(cell))if(mask[n]&&labels[n]==0){labels[n]=id;queue.Enqueue(n);}}
            sizes.Add(count);
        }
        return new(labels,sizes.ToArray());
    }
    internal static Result Compare(bool[] before,bool[] after,Func<int,IEnumerable<int>> neighbors)
    {
        TerrainDetailChecks.Require(before.Length==after.Length,"Region masks differ in length.");
        var b=Label(before,neighbors);var a=Label(after,neighbors);var overlap=new Dictionary<(int,int),int>();
        for(int i=0;i<before.Length;i++)if(b.Labels[i]>0&&a.Labels[i]>0){var key=(b.Labels[i],a.Labels[i]);overlap[key]=overlap.GetValueOrDefault(key)+1;}
        var links=overlap.OrderBy(x=>x.Key.Item1).ThenBy(x=>x.Key.Item2).Select(x=>new Link(x.Key.Item1,x.Key.Item2,x.Value)).ToArray();
        int[] outgoing=new int[b.Sizes.Length],incoming=new int[a.Sizes.Length];foreach(var edge in links){outgoing[edge.Before-1]++;incoming[edge.After-1]++;}
        int one=0,exact=0;foreach(var edge in links)if(outgoing[edge.Before-1]==1&&incoming[edge.After-1]==1)
        {one++;if(edge.Cells==b.Sizes[edge.Before-1]&&edge.Cells==a.Sizes[edge.After-1])exact++;}
        var result=new Result(b,a,links,one,exact,outgoing.Count(x=>x>1),incoming.Count(x=>x>1),incoming.Count(x=>x==0),outgoing.Count(x=>x==0));
        TerrainDetailChecks.Require(result.Overlap==before.Where((value,i)=>value&&after[i]).Count(),"Region overlap accounting failed.");return result;
    }
    internal static void Controls()
    {
        IEnumerable<int> Line(int i)=>new[]{i-1,i+1}.Where(n=>n>=0&&n<9);
        bool[] Mask(params int[] cells)=>Enumerable.Range(0,9).Select(c=>cells.Contains(c)).ToArray();
        var split=Compare(Mask(0,1,2,3,4),Mask(0,1,3,4),Line);
        TerrainDetailChecks.Require(split.Split==1&&split.After.Sizes.Length==2&&split.Overlap==4&&split.OneToOne==0,"Split correspondence missed.");
        var merge=Compare(Mask(0,1,3,4,6),Mask(0,1,2,3,4,8),Line);
        TerrainDetailChecks.Require(merge.Merged==1&&merge.New==1&&merge.Vanished==1&&merge.Before.Sizes.Length==3,"Merge/new/vanished correspondence missed.");
        IEnumerable<int> Square(int i)=>new[]{i-3,i+3}.Where(n=>n>=0&&n<9).Concat(new[]{i-1,i+1}.Where(n=>n>=0&&n<9&&n/3==i/3));
        var crossing=Compare(Mask(0,1,2,6,7,8),Mask(0,3,6,2,5,8),Square);
        TerrainDetailChecks.Require(crossing.Split==2&&crossing.Merged==2&&crossing.Links.Length==4&&crossing.OneToOne==0,"Many-to-many overlap graph misclassified.");
        var grid=new HexGridData(MapSize.Small);var seam=new bool[grid.CellCount];seam[50*grid.Columns]=seam[51*grid.Columns-1]=true;
        var same=Compare(seam,seam,grid.GetNeighbors);
        TerrainDetailChecks.Require(same.Exact==1&&same.Before.Sizes[0]==2,"Cylindrical region correspondence failed.");
        var poles=new bool[grid.CellCount];poles[0]=poles[(grid.Rows-1)*grid.Columns]=true;
        TerrainDetailChecks.Require(Label(poles,grid.GetNeighbors).Sizes.Length==2,"Regions wrapped vertically.");
    }
}

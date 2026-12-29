// Analyses connected quantized summit plateaus and high-mountain regions on the canonical cylindrical Grid.
// Plateau representatives, not arbitrary seed cells, define the elder-rule key saddle after quantization.
using Evolve.Engine.WorldGeneration.Layers.Grid;
namespace Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;

internal readonly record struct MountainPeak(int Representative, int Height, bool IsMaximum, int PlateauCells, int HighCells);
internal static class MountainPeakAnalysis
{
    internal static MountainPeak Analyse(HexGridData grid, double[] heights, int peak)
    {
        int height = checked((int)heights[peak]);
        var seen = new HashSet<int> { peak }; var queue = new Queue<int>(); queue.Enqueue(peak);
        bool maximum = height > 0; int representative = peak;
        while (queue.TryDequeue(out int cell)) foreach (int next in grid.GetNeighbors(cell))
        {
            if (heights[next] > height) maximum = false;
            if (heights[next] == height && seen.Add(next)) { representative = Math.Min(representative, next); queue.Enqueue(next); }
        }
        int plateau = seen.Count;
        if (height < ExceptionalMountainSystems.HighMountainThreshold) return new(representative,height,maximum,plateau,0);
        seen.Clear(); seen.Add(peak); queue.Enqueue(peak);
        while (queue.TryDequeue(out int cell)) foreach (int next in grid.GetNeighbors(cell))
            if (heights[next] >= ExceptionalMountainSystems.HighMountainThreshold && seen.Add(next)) queue.Enqueue(next);
        return new(representative,height,maximum,plateau,seen.Count);
    }
}

// Measures complete historical/candidate payload pairs without running or tuning any generator.
// Reuses accepted Grid adjacency for slopes, seam continuity, lowland regions and alongshore components.
using System.Buffers.Binary;
using System.IO.Compression;
using System.Text.Json;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;

namespace Evolve.WorldGeneration.Elevation.Checks;

internal static class CoastalMorphologyChecks
{
    internal static void Run(string baseline, string matrix, string directory)
    {
        if (Directory.Exists(directory) && Directory.EnumerateFileSystemEntries(directory).Any()) throw new IOException("Use fresh morphology output.");
        Directory.CreateDirectory(directory);
        using var manifest = JsonDocument.Parse(File.ReadAllText(Path.Combine(matrix, "manifest.json")));
        using var output = new StreamWriter(Path.Combine(directory, "continuity.csv"));
        output.WriteLine("case,land_edges,slope_mean_before,slope_mean_after,slope_p95_before,slope_p95_after,slope_max_before,slope_max_after,seam_edges,seam_mean_before,seam_mean_after,c_gradient_p95,c_gradient_max,changed_interior,low_regions_before,low_regions_after,largest_low_before,largest_low_after,low_shore_runs_before,low_shore_runs_after,largest_low_shore_before,largest_low_shore_after");
        int worlds = 0;
        foreach (var entry in manifest.RootElement.GetProperty("entries").EnumerateArray())
        {
            string type = entry.GetProperty("type").GetString()!, size = entry.GetProperty("size").GetString()!, seed = entry.GetProperty("seed").GetString()!;
            string name = $"{type}-{size}-{seed}"; var grid = new HexGridData(Enum.Parse<MapSize>(size));
            byte[] before = File.ReadAllBytes(Path.Combine(baseline, name + ".elevation-candidate"));
            byte[] after = new byte[24 + grid.CellCount];
            using (var input = File.OpenRead(Path.Combine(matrix, entry.GetProperty("file").GetString()!)))
            using (var br = new BrotliStream(input, CompressionMode.Decompress)) { br.ReadExactly(after); if (br.ReadByte() != -1) throw new InvalidDataException("Trailing candidate bytes."); }
            byte[] landBytes = File.ReadAllBytes(Path.Combine(baseline, name + ".landmass")); var words = new int[landBytes.Length / 4];
            for (int i = 0; i < words.Length; i++) words[i] = BinaryPrimitives.ReadInt32LittleEndian(landBytes.AsSpan(i * 4, 4));
            var landmass = LandmassData.FromLayerData(new LayerData<int>(GenerationStage.Landmasses, words), grid);
            var geometry = ContinentalGeometry.Calculate(grid, landmass);
            var slopesBefore = new int[100]; var slopesAfter = new int[100]; var gradients = new int[100];
            long edges = 0, sumBefore = 0, sumAfter = 0, seamEdges = 0, seamBefore = 0, seamAfter = 0; int changedInterior = 0;
            for (int cell = 0; cell < grid.CellCount; cell++)
            {
                if (landmass.IsOcean(cell)) continue;
                if (geometry.GetCoastalDistance(cell) >= Math.Ceiling(grid.Rows * .061) && before[24 + cell] != after[24 + cell]) changedInterior++;
                for (int d = 0; d < 6; d++)
                {
                    if (!grid.TryGetNeighbor(cell, (HexDirection)d, out int next) || next <= cell || landmass.IsOcean(next)) continue;
                    int oldSlope = Math.Abs(before[24 + cell] - before[24 + next]), newSlope = Math.Abs(after[24 + cell] - after[24 + next]);
                    int cGradient = Math.Abs((after[24 + cell] - before[24 + cell]) - (after[24 + next] - before[24 + next]));
                    edges++; sumBefore += oldSlope; sumAfter += newSlope; slopesBefore[oldSlope]++; slopesAfter[newSlope]++; gradients[cGradient]++;
                    if (Math.Abs(grid.GetOffset(cell).Column - grid.GetOffset(next).Column) > 1)
                    { seamEdges++; seamBefore += oldSlope; seamAfter += newSlope; }
                }
            }
            if (changedInterior != 0) throw new InvalidOperationException("Payload changed beyond the independent maximum coastal support.");
            var lowBefore = Regions(grid, cell => before[24 + cell] is > 0 and <= 10);
            var lowAfter = Regions(grid, cell => after[24 + cell] is > 0 and <= 10);
            var shoreBefore = Regions(grid, cell => geometry.GetCoastalDistance(cell) == 0 && before[24 + cell] is > 0 and <= 3);
            var shoreAfter = Regions(grid, cell => geometry.GetCoastalDistance(cell) == 0 && after[24 + cell] is > 0 and <= 3);
            output.WriteLine(FormattableString.Invariant($"{name},{edges},{(double)sumBefore / Math.Max(1, edges):R},{(double)sumAfter / Math.Max(1, edges):R},{Quantile(slopesBefore, .95)},{Quantile(slopesAfter, .95)},{Quantile(slopesBefore, 1)},{Quantile(slopesAfter, 1)},{seamEdges},{(double)seamBefore / Math.Max(1, seamEdges):R},{(double)seamAfter / Math.Max(1, seamEdges):R},{Quantile(gradients, .95)},{Quantile(gradients, 1)},{changedInterior},{lowBefore.Count},{lowAfter.Count},{lowBefore.Largest},{lowAfter.Largest},{shoreBefore.Count},{shoreAfter.Count},{shoreBefore.Largest},{shoreAfter.Largest}"));
            worlds++;
        }
        if (worlds != 369) throw new InvalidOperationException("Incomplete morphology matrix.");
        Console.WriteLine("PASS coastal morphology: 369 complete payload pairs; land/seam slopes, C gradients, low regions, shore runs and unchanged distant interior measured. No acceptance thresholds invented.");
    }

    private static int Quantile(int[] histogram, double p)
    {
        long target = Math.Max(1, (long)Math.Ceiling(histogram.Sum(x => (long)x) * p)), total = 0;
        for (int i = 0; i < histogram.Length; i++) { total += histogram[i]; if (total >= target) return i; }
        return 0;
    }

    private static (int Count, int Largest) Regions(HexGridData grid, Func<int, bool> contains)
    {
        var seen = new bool[grid.CellCount]; var pending = new Queue<int>(); int count = 0, largest = 0;
        for (int first = 0; first < grid.CellCount; first++)
        {
            if (seen[first] || !contains(first)) continue;
            count++; int size = 0; seen[first] = true; pending.Enqueue(first);
            while (pending.TryDequeue(out int cell))
            {
                size++;
                for (int d = 0; d < 6; d++) if (grid.TryGetNeighbor(cell, (HexDirection)d, out int next) && !seen[next] && contains(next))
                { seen[next] = true; pending.Enqueue(next); }
            }
            largest = Math.Max(largest, size);
        }
        return (count, largest);
    }
}

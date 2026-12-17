// Analyzes immutable Landmass components using Grid's accepted cylindrical neighbor topology.
// Keeps coastal distances and component statistics private to Elevation, without heights or CORE publication.
using System.Collections.ObjectModel;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;
using Evolve.Engine.WorldGeneration.Layers.Landmass;

namespace Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;

internal sealed class ContinentalGeometry
{
    private readonly int[] distances;
    private readonly Component[] components;
    public int CellCount => distances.Length;
    public int Rows { get; }
    public int ComponentCount => components.Length;

    private ContinentalGeometry(int[] distances, Component[] components, int rows)
    {
        this.distances = distances;
        this.components = components;
        Rows = rows;
    }

    // Every real land/ocean edge supplies a source simultaneously; missing polar neighbors supply none.
    // Each land cell enters the scratch queue once, so traversal is O(N + E) with O(N) working memory.
    public static ContinentalGeometry Calculate(HexGridData grid, LandmassData landmass)
    {
        ArgumentNullException.ThrowIfNull(grid);
        ArgumentNullException.ThrowIfNull(landmass);
        var expected = new HexGridData(landmass.Size);
        if (grid.Columns != expected.Columns || grid.Rows != expected.Rows || grid.CellCount != landmass.CellCount)
            throw new ArgumentException("Continental geometry requires matching Grid and Landmass dimensions.");

        var distances = new int[grid.CellCount];
        Array.Fill(distances, -1);
        var queue = new int[landmass.LandCellCount];
        int head = 0, tail = 0;
        for (int cell = 0; cell < grid.CellCount; cell++)
        {
            if (!landmass.IsLand(cell)) continue;
            for (int direction = 0; direction < 6; direction++)
            {
                if (!grid.TryGetNeighbor(cell, (HexDirection)direction, out int neighbor) || !landmass.IsOcean(neighbor)) continue;
                distances[cell] = 0;
                queue[tail++] = cell;
                break;
            }
        }
        while (head < tail)
        {
            int cell = queue[head++];
            int componentId = landmass.GetLandmassId(cell);
            for (int direction = 0; direction < 6; direction++)
            {
                if (!grid.TryGetNeighbor(cell, (HexDirection)direction, out int neighbor) ||
                    distances[neighbor] != -1 || landmass.GetLandmassId(neighbor) != componentId) continue;
                distances[neighbor] = distances[cell] + 1;
                queue[tail++] = neighbor;
            }
        }

        // Use canonical component IDs as indices, without relabeling or retaining another per-cell identity array.
        var counts = new int[landmass.LandmassCount];
        var maxima = new int[counts.Length];
        var sums = new long[counts.Length];
        for (int cell = 0; cell < grid.CellCount; cell++)
        {
            int id = landmass.GetLandmassId(cell);
            if (id == LandmassData.MissingId) continue;
            if (distances[cell] < 0)
                throw new ArgumentException($"Landmass {id} has no accessible coastal land cell; coastal distance is undefined.", nameof(landmass));
            counts[id - 1]++;
            maxima[id - 1] = Math.Max(maxima[id - 1], distances[cell]);
            sums[id - 1] += distances[cell];
        }
        var frequencies = new int[counts.Length][];
        for (int index = 0; index < counts.Length; index++) frequencies[index] = new int[maxima[index] + 1];
        for (int cell = 0; cell < grid.CellCount; cell++)
        {
            int id = landmass.GetLandmassId(cell);
            if (id != LandmassData.MissingId) frequencies[id - 1][distances[cell]]++;
        }
        var components = new Component[counts.Length];
        for (int index = 0; index < counts.Length; index++)
            components[index] = new Component(index + 1, counts[index], (double)counts[index] / grid.CellCount,
                (double)counts[index] / landmass.LandCellCount, maxima[index], (double)sums[index] / counts[index], frequencies[index]);
        return new ContinentalGeometry(distances, components, grid.Rows);
    }

    public int GetCoastalDistance(int cellId)
    {
        if ((uint)cellId >= (uint)CellCount) throw new ArgumentOutOfRangeException(nameof(cellId));
        return distances[cellId];
    }

    // Relative resolution, not kilometers or component-maximum normalization; ocean retains the absent sentinel.
    public double GetRelativeCoastalDistance(int cellId)
    {
        int distance = GetCoastalDistance(cellId);
        return distance < 0 ? -1 : (double)distance / Rows;
    }

    public Component GetComponent(int landmassId)
    {
        if (landmassId < 1 || landmassId > components.Length) throw new ArgumentOutOfRangeException(nameof(landmassId));
        return components[landmassId - 1];
    }

    // Copy at the construction boundary as well as wrapping; a retained caller array cannot change the histogram.
    internal sealed class Component
    {
        public int LandmassId { get; }
        public int CellCount { get; }
        public double MapShare { get; }
        public double LandShare { get; }
        public int CoastalCellCount => DistanceFrequencies[0];
        public int MaximumCoastalDistance { get; }
        public double MeanCoastalDistance { get; }
        public ReadOnlyCollection<int> DistanceFrequencies { get; }

        internal Component(int id, int count, double mapShare, double landShare, int maximum, double mean, int[] frequencies)
        {
            LandmassId = id;
            CellCount = count;
            MapShare = mapShare;
            LandShare = landShare;
            MaximumCoastalDistance = maximum;
            MeanCoastalDistance = mean;
            DistanceFrequencies = Array.AsReadOnly((int[])frequencies.Clone());
        }
    }
}

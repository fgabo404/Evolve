// Prepares fixed-scale topographic colors and inspection text from immutable Elevation data.
// Contains no generator, camera or rendering lifecycle and is not enabled in the production Laboratory selector yet.
using System.Numerics;
using Evolve.Engine.WorldGeneration.Layers.Elevation;

namespace Evolve.Game;

internal static class ElevationVisualGeometry
{
    public const byte Minimum = 0;
    public const byte Maximum = 99;
    public static readonly Vector3 Ocean = new(.16f, .36f, .65f);
    public static readonly Vector3 LowLand = new(.22f, .59f, .34f);
    public static readonly Vector3 HighLand = Vector3.One;

    // Fixed endpoints preserve cross-world comparison; never normalize by the current world's maximum.
    public static Vector3 Color(ElevationData data, int cellId)
    {
        byte elevation = data.GetElevation(cellId);
        return elevation == 0 ? Ocean : Vector3.Lerp(LowLand, HighLand, (elevation - 1) / 98f);
    }

    public static string DescribeCell(ElevationData data, int cellId) => FormattableString.Invariant(
        $"CELL ID: {cellId}\nELEVACION: {data.GetElevation(cellId)}\nTIPO: {(data.IsLand(cellId) ? "TIERRA" : "OCEANO")}");
}

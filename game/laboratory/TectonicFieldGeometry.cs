// Builds packed display colors and bounded sampled glyphs from published cell and plate vectors.
// Reuses the existing grouped hex mesh and accepted Grid centers; no field interpolation or simulation is performed.
using System.Numerics;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;

namespace Evolve.Game;

internal static class TectonicFieldGeometry
{
    public static uint[] Colors(TectonicDisplay display, TectonicView view, int[] starts)
    {
        uint[] colors = new uint[checked(display.Data.CellCount * 18)];
        int[] cursor = starts.ToArray();
        for (int cell = 0; cell < display.Data.CellCount; cell++)
        {
            byte owner = display.Data.GetPlateId(cell);
            uint color = display.CellColor(view, cell);
            Array.Fill(colors, color, cursor[owner], 18); cursor[owner] += 18;
        }
        return colors;
    }

    public static int FlowStride(HexGridData grid) => Math.Max(1, (int)Math.Ceiling(Math.Sqrt(grid.CellCount / 1200d)));
    public static IEnumerable<int> FlowSamples(HexGridData grid)
    {
        int stride = FlowStride(grid);
        for (int row = stride / 2; row < grid.Rows; row += stride)
        for (int column = stride / 2; column < grid.Columns; column += stride)
            yield return grid.GetCellId(new(column, row));
    }
    public static float[] Arrows(HexGridData grid, TectonicDisplay display, TectonicView view)
    {
        var lines = new List<float>();
        double maximum = display.Scale(view).Maximum;
        if (maximum == 0) return [];
        if (view == TectonicView.Motion)
        {
            for (byte plate = 0; plate < display.Data.PlateCount; plate++)
            {
                var motion = display.Data.GetMotion(plate);
                Add(FlatHexGeometry.Center(grid.GetOffset(TectonicVisualGeometry.Anchor(display.Data, plate))),
                    motion.Velocity.X, motion.Velocity.Y, motion.SpeedCmPerYear, grid.Rows * .07);
            }
        }
        else if (view == TectonicView.MantleFlow)
            foreach (int cell in FlowSamples(grid))
            {
                var value = display.Data.GetMantle(cell);
                Add(FlatHexGeometry.Center(grid.GetOffset(cell)), value.FlowX, value.FlowY, value.Magnitude, FlowStride(grid) * .85);
            }
        return lines.ToArray();

        void Add(Vector2 start, double x, double y, double magnitude, double maximumLength)
        {
            if (magnitude == 0) return;
            var direction = new Vector2((float)(x / magnitude), (float)(y / magnitude));
            float length = (float)(maximumLength * magnitude / maximum);
            var end = start + direction * length; var side = new Vector2(-direction.Y, direction.X);
            Line(start, end); Line(end, end - direction * length * .30f + side * length * .19f);
            Line(end, end - direction * length * .30f - side * length * .19f);
        }
        void Line(Vector2 a, Vector2 b) { lines.Add(a.X); lines.Add(a.Y); lines.Add(b.X); lines.Add(b.Y); }
    }
}

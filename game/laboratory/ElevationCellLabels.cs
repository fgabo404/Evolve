// Lays out published Elevation bytes over visible canonical cells and their cylindrical images.
// Keeps label culling, pixel alignment and zoom visibility testable without OpenGL or world-sized caches.
using System.Globalization;
using Evolve.Engine.WorldGeneration.Layers.Elevation;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;

namespace Evolve.Game;

internal static class ElevationCellLabels
{
    public const double MinimumScale = 18;
    private static readonly string[] Numbers = Enumerable.Range(0, 100)
        .Select(value => value.ToString(CultureInfo.InvariantCulture)).ToArray();

    public static bool IsVisible(LaboratorySession session) => session.ShowingRelief &&
        session.ReliefView == TectonicReliefView.Elevation && session.Elevation is not null;

    public static string Text(byte height) => Numbers[height];

    public static Enumerator Enumerate(HexGridData grid, ElevationData elevation, GridCamera camera) => new(grid, elevation, camera);

    internal readonly record struct Label(int CellId, byte Height, double Left, double Top, int Pixel)
    {
        public int Width => (Text(Height).Length * LegacyBitmapFont.Advance - 1) * Pixel;
        public int HeightPixels => LegacyBitmapFont.Height * Pixel;
    }

    // A value enumerator visits only viewport columns/rows, not every cell in a Large world.
    // Unwrapped columns name translated images; engine queries always receive canonical coordinates.
    internal struct Enumerator
    {
        private readonly HexGridData grid;
        private readonly ElevationData elevation;
        private readonly GridCamera camera;
        private readonly double pitchX, pitchY, period, worldTop, worldBottom;
        private readonly int pixel, lastColumn;
        private int imageColumn, row, lastRow, column;
        private double translation;
        public Label Current { get; private set; }

        internal Enumerator(HexGridData grid, ElevationData elevation, GridCamera camera)
        {
            this.grid = grid; this.elevation = elevation; this.camera = camera;
            var origin = FlatHexGeometry.Center(new(0, 0));
            pitchX = FlatHexGeometry.Center(new(1, 0)).X - origin.X;
            pitchY = FlatHexGeometry.Center(new(0, 1)).Y - origin.Y;
            period = camera.HorizontalPeriod;
            pixel = Math.Clamp((int)(camera.Scale / 9), 2, 4);
            var view = camera.Viewport;
            var first = camera.ToWorld(view.X, view.Y);
            var last = camera.ToWorld(view.X + view.Width, view.Y + view.Height);
            worldTop = first.Y; worldBottom = last.Y;
            // One extra column/row includes clipped text and the float engine-center rounding margin.
            imageColumn = (int)Math.Floor((first.X - origin.X) / pitchX) - 2;
            lastColumn = (int)Math.Ceiling((last.X - origin.X) / pitchX) + 1;
            if (period == 0) { imageColumn = Math.Max(-1, imageColumn); lastColumn = Math.Min(grid.Columns - 1, lastColumn); }
            if (camera.Scale < MinimumScale || view.Width <= 0 || view.Height <= 0) lastColumn = imageColumn;
            row = 1; lastRow = 0; column = 0; translation = 0; Current = default;
        }

        public Enumerator GetEnumerator() => this;

        public bool MoveNext()
        {
            while (true)
            {
                if (row > lastRow)
                {
                    if (++imageColumn > lastColumn) return false;
                    column = imageColumn % grid.Columns;
                    if (column < 0) column += grid.Columns;
                    translation = (imageColumn - column) / grid.Columns * period;
                    double firstY = FlatHexGeometry.Center(new(column, 0)).Y;
                    row = Math.Max(0, (int)Math.Floor((worldTop - firstY) / pitchY) - 1);
                    lastRow = Math.Min(grid.Rows - 1, (int)Math.Ceiling((worldBottom - firstY) / pitchY) + 1);
                    if (row > lastRow) continue;
                }
                int cell = grid.GetCellId(new(column, row++));
                byte height = elevation.GetElevation(cell);
                var center = FlatHexGeometry.Center(grid.GetOffset(cell));
                var screen = camera.ToScreen(center.X + translation, center.Y);
                int width = (Text(height).Length * LegacyBitmapFont.Advance - 1) * pixel;
                double left = Math.Round(screen.X - width / 2d), top = Math.Round(screen.Y - LegacyBitmapFont.Height * pixel / 2d);
                var view = camera.Viewport;
                if (left - 1 >= view.X + view.Width || left + width + 1 <= view.X ||
                    top - 1 >= view.Y + view.Height || top + LegacyBitmapFont.Height * pixel + 1 <= view.Y) continue;
                Current = new(cell, height, left, top, pixel);
                return true;
            }
        }
    }
}

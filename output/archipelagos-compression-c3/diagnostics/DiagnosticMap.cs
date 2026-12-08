// Renders diagnostic data snapshots, not Laboratory screenshots, using actual Grid centers and unit hexagons.
// Writes local PNG evidence with the existing bitmap font; no production rendering or palette is modified.
using System.Buffers.Binary;
using System.IO.Compression;
using System.Text;
using Evolve.Game;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;

public static class DiagnosticMap
{
    public const uint Ocean = 0x153C68, Mainland = 0x398762, Island = 0xE1A34C, Channel = 0xF4455A,
        Eligible = 0x59AEA7, Ring = 0xD97041, Current = 0xFFF06A;

    public static void Save(string path, HexGridData grid, string title, string legend, Func<int, uint> color,
        int[]? focus = null, int[]? markers = null, string? snapshotNote = null)
    {
        const int width = 1600, height = 1020;
        var pixels = new byte[width * height * 4];
        for (int pixel = 0; pixel < width * height; pixel++) Put(pixel % width, pixel / width, 0x101B2C);
        double period = FlatHexGeometry.PeriodWidth(grid.Columns), worldHeight = FlatHexGeometry.MapHeight(grid.Rows);
        double left = 0, top = 0, spanX = period, spanY = worldHeight;
        if (focus is { Length: > 0 })
        {
            double sumX = 0, sumY = 0;
            foreach (int cell in focus) { double angle = FlatHexGeometry.Center(grid.GetOffset(cell)).X / period * 2 * Math.PI; sumX += Math.Cos(angle); sumY += Math.Sin(angle); }
            double center = Math.Atan2(sumY, sumX) * period / (2 * Math.PI);
            double minX = double.PositiveInfinity, maxX = double.NegativeInfinity, minY = double.PositiveInfinity, maxY = double.NegativeInfinity;
            foreach (int cell in focus)
            {
                var position = FlatHexGeometry.Center(grid.GetOffset(cell)); double x = position.X + period * Math.Round((center - position.X) / period);
                minX = Math.Min(minX, x); maxX = Math.Max(maxX, x); minY = Math.Min(minY, position.Y); maxY = Math.Max(maxY, position.Y);
            }
            left = minX - 8; top = minY - 8; spanX = maxX - minX + 16; spanY = maxY - minY + 16;
        }
        double scale = Math.Min((width - 32) / spanX, (height - 122) / spanY);
        double centerX = left + spanX / 2, xOrigin = (width - spanX * scale) / 2, yOrigin = 100 + (height - 116 - spanY * scale) / 2;
        var corners = Enumerable.Range(0, 6).Select(index => (X: Math.Cos(index * Math.PI / 3), Y: Math.Sin(index * Math.PI / 3))).ToArray();
        for (int cell = 0; cell < grid.CellCount; cell++)
        {
            var center = FlatHexGeometry.Center(grid.GetOffset(cell)); int nearest = (int)Math.Round((centerX - center.X) / period);
            for (int image = nearest - 1; image <= nearest + 1; image++)
            {
                double x = center.X + image * period;
                if (x + 1 < left || x - 1 > left + spanX || center.Y + 1 < top || center.Y - 1 > top + spanY) continue;
                var polygon = corners.Select(corner => (X: xOrigin + (x + corner.X - left) * scale, Y: yOrigin + (center.Y + corner.Y - top) * scale)).ToArray();
                Fill(polygon, color(cell));
            }
        }
        if (markers is not null)
            foreach (int cell in markers)
            {
                var center = FlatHexGeometry.Center(grid.GetOffset(cell)); double x = center.X + period * Math.Round((centerX - center.X) / period);
                int px = (int)(xOrigin + (x - left) * scale), py = (int)(yOrigin + (center.Y - top) * scale);
                for (int offset = -4; offset <= 4; offset++) { Put(px + offset, py, 0xFFFFFF); Put(px, py + offset, 0xFFFFFF); }
            }
        Text(title, 16, 15, 2); Text(legend, 16, 39, 2);
        Text(snapshotNote ?? "DIAGNOSTIC SNAPSHOT - REAL GRID TOPOLOGY - X PERIODIC - NOT A PRODUCTION CHANGE", 16, 67, 2);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!); Png(path, width, height, pixels);

        void Put(int x, int y, uint rgb)
        {
            if ((uint)x >= width || (uint)y >= height) return;
            int offset = (y * width + x) * 4;
            pixels[offset] = (byte)(rgb >> 16); pixels[offset + 1] = (byte)(rgb >> 8); pixels[offset + 2] = (byte)rgb; pixels[offset + 3] = 255;
        }
        void Text(string text, int x, int y, int pixel)
        {
            foreach (char character in text)
            {
                var glyph = LegacyBitmapFont.Rows(character);
                for (int row = 0; row < glyph.Length; row++)
                for (int col = 0; col < 5; col++)
                    if ((glyph[row] & (1 << (4 - col))) != 0)
                        for (int dy = 0; dy < pixel; dy++) for (int dx = 0; dx < pixel; dx++) Put(x + col * pixel + dx, y + row * pixel + dy, 0xF4F6F8);
                x += 6 * pixel;
            }
        }
        void Fill((double X, double Y)[] polygon, uint rgb)
        {
            int minY = Math.Max(100, (int)Math.Ceiling(polygon.Min(point => point.Y) - .5));
            int maxY = Math.Min(height - 1, (int)Math.Floor(polygon.Max(point => point.Y) - .5));
            for (int y = minY; y <= maxY; y++)
            {
                double scan = y + .5, low = double.PositiveInfinity, high = double.NegativeInfinity;
                for (int edge = 0; edge < 6; edge++)
                {
                    var a = polygon[edge]; var b = polygon[(edge + 1) % 6];
                    if ((a.Y <= scan && b.Y > scan) || (b.Y <= scan && a.Y > scan))
                    { double x = a.X + (scan - a.Y) / (b.Y - a.Y) * (b.X - a.X); low = Math.Min(low, x); high = Math.Max(high, x); }
                }
                for (int x = Math.Max(0, (int)Math.Ceiling(low - .5)); x <= Math.Min(width - 1, (int)Math.Floor(high - .5)); x++) Put(x, y, rgb);
            }
        }
    }

    public static uint Heat(double value, double minimum, double maximum)
    {
        double fraction = maximum == minimum ? .5 : Math.Clamp((value - minimum) / (maximum - minimum), 0, 1);
        return (uint)(40 + fraction * 210) << 16 | (uint)(70 + fraction * 110) << 8 | (uint)(200 - fraction * 155);
    }

    private static void Png(string path, int width, int height, byte[] pixels)
    {
        using var output = File.Create(path); output.Write(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 });
        byte[] header = new byte[13]; BinaryPrimitives.WriteInt32BigEndian(header, width); BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(4), height); header[8] = 8; header[9] = 6; Chunk("IHDR", header);
        using var data = new MemoryStream();
        using (var zip = new ZLibStream(data, CompressionLevel.Fastest, true))
            for (int row = 0; row < height; row++) { zip.WriteByte(0); zip.Write(pixels, row * width * 4, width * 4); }
        Chunk("IDAT", data.ToArray()); Chunk("IEND", []);
        void Chunk(string type, byte[] bytes)
        {
            Span<byte> integer = stackalloc byte[4]; BinaryPrimitives.WriteInt32BigEndian(integer, bytes.Length); output.Write(integer);
            byte[] name = Encoding.ASCII.GetBytes(type); output.Write(name); output.Write(bytes); uint crc = uint.MaxValue;
            foreach (byte value in name.Concat(bytes)) { crc ^= value; for (int bit = 0; bit < 8; bit++) crc = (crc & 1) != 0 ? 0xEDB88320 ^ (crc >> 1) : crc >> 1; }
            BinaryPrimitives.WriteUInt32BigEndian(integer, ~crc); output.Write(integer);
        }
    }
}

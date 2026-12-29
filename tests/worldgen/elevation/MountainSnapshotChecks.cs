// Exports and compares provisional P fields without replacing historical fixtures.
// Counts complete raw/published maximum plateaus by cell overlap, including low and unselected maxima.
using System.Buffers.Binary;
using System.Globalization;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Elevation;
using Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;
using Evolve.Engine.WorldGeneration.Layers.Grid;
namespace Evolve.WorldGeneration.Elevation.Checks;

internal static class MountainSnapshotChecks
{
    private static void Require(bool ok, string message) => TerrainDetailChecks.Require(ok, message);
    private static byte[] Read(string directory, string file, int length)
    {
        using var input = File.OpenRead(Path.Combine(directory, file));
        using var br = new BrotliStream(input, CompressionMode.Decompress);
        using var output = new MemoryStream(); br.CopyTo(output); byte[] bytes = output.ToArray();
        Require(bytes.Length == length, "Invalid exact field length: " + file); return bytes;
    }
    internal static void Write(string directory, string name, ExceptionalMountainSystems mountains, double[] previous)
    {
        var p = new byte[previous.Length * 8]; var before = new byte[p.Length];
        for (int i = 0; i < previous.Length; i++)
        {
            BinaryPrimitives.WriteDoubleLittleEndian(p.AsSpan(i * 8, 8), mountains.GetAdjustment(i));
            BinaryPrimitives.WriteDoubleLittleEndian(before.AsSpan(i * 8, 8), previous[i]);
        }
        void Save(string file, byte[] data)
        {
            using var target = File.Create(Path.Combine(directory, file));
            using var br = new BrotliStream(target, CompressionLevel.Fastest); br.Write(data);
        }
        Save(name + ".P.br", p); Save(name + ".previous.br", before);
        File.WriteAllBytes(Path.Combine(directory, name + ".diagnostics.json"), JsonSerializer.SerializeToUtf8Bytes(new
        {
            mountains.RequestedSummitCount, mountains.ReductionCount, mountains.AffectedCellCount, mountains.Summits, mountains.Recovery
        }));
    }
    internal static void Identity(string baseline, string current)
    {
        using var a = JsonDocument.Parse(File.ReadAllText(Path.Combine(baseline, "manifest.json")));
        using var b = JsonDocument.Parse(File.ReadAllText(Path.Combine(current, "manifest.json")));
        var expected = a.RootElement.GetProperty("entries").EnumerateArray().ToArray();
        var actual = b.RootElement.GetProperty("entries").EnumerateArray().ToArray();
        string Key(JsonElement r) => string.Join('-', r.GetProperty("type").GetString(), r.GetProperty("size").GetString(), r.GetProperty("seed").GetString());
        Require(expected.Length == 369 && actual.Length == 369, "Identity comparison requires the complete provisional matrix.");
        var currentRows = actual.ToDictionary(Key); Require(currentRows.Count == 369, "Duplicate provisional case.");
        long cells = 0; int summits = 0;
        foreach (var row in expected)
        {
            string name = Key(row); Require(currentRows.TryGetValue(name, out var now), "Missing frozen case.");
            string payload = row.GetProperty("payload").GetString()!;
            Require(File.ReadAllBytes(Path.Combine(baseline, payload)).AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(current, now.GetProperty("payload").GetString()!))), "Payload changed: " + name);
            int n = row.GetProperty("length").GetInt32() - 24;
            foreach (string suffix in new[] { ".P.br", ".previous.br" })
                Require(Read(baseline, name + suffix, n * 8).AsSpan().SequenceEqual(Read(current, name + suffix, n * 8)), "IEEE754 field changed: " + name + suffix);
            byte[] diagnostics = File.ReadAllBytes(Path.Combine(current, name + ".diagnostics.json"));
            Require(diagnostics.AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(baseline, name + ".diagnostics.json"))), "Summits/recovery/diagnostics changed: " + name);
            using var record = JsonDocument.Parse(diagnostics); summits += record.RootElement.GetProperty("Summits").GetArrayLength();
            cells += n;
        }
        Require(cells == 17835000 && summits == 606, "Incomplete frozen identity coverage.");
        Console.WriteLine("PASS provisional identity: 369/369 complete payloads; 17,835,000 exact P/previous IEEE754 pairs; 606 complete summit records and all recovery records unchanged.");
    }

    private sealed record Maximum(int Representative, double Height, int[] Cells);
    private sealed record Catalog(List<Maximum> Maxima, int[] Labels);
    // Equal-height connected cells form one plateau. Any higher real neighbor disqualifies the whole plateau.
    private static Catalog Maxima(HexGridData grid, double[] heights)
    {
        var visited = new bool[heights.Length]; var labels = new int[heights.Length]; Array.Fill(labels, -1);
        var queue = new int[heights.Length]; var maxima = new List<Maximum>();
        for (int first = 0; first < heights.Length; first++)
        {
            if (visited[first] || heights[first] <= 0) continue;
            int head = 0, tail = 1; queue[0] = first; visited[first] = true; bool maximum = true;
            while (head < tail)
            {
                int cell = queue[head++];
                foreach (int next in grid.GetNeighbors(cell))
                {
                    if (heights[next] > heights[first]) maximum = false;
                    if (heights[next] == heights[first] && !visited[next]) { visited[next] = true; queue[tail++] = next; }
                }
            }
            if (!maximum) continue;
            int index = maxima.Count; int[] cells = queue.AsSpan(0, tail).ToArray();
            maxima.Add(new(first, heights[first], cells)); foreach (int cell in cells) labels[cell] = index;
        }
        return new(maxima, labels);
    }
    internal static void CensusControls()
    {
        ProminenceControls();
        var grid = new HexGridData(MapSize.Small); var before = new double[grid.CellCount]; var after = new double[grid.CellCount];
        int a = grid.GetCellId(new(40, 40)), b = grid.GetCellId(new(41, 40)), c = grid.GetCellId(new(42, 40));
        before[a] = 79; before[b] = 80; after[a] = after[b] = 80;
        var old = Maxima(grid, before); var now = Maxima(grid, after);
        Require(now.Maxima.Count == 1 && now.Maxima[0].Cells.Length == 2 && now.Maxima[0].Cells.Any(i => old.Labels[i] >= 0),
            "A shifted plateau representative incorrectly created an accidental maximum.");
        Array.Clear(before); Array.Clear(after); before[a] = after[a] = 10; before[b] = after[b] = 11; before[c] = after[c] = 10; after[a] = 12;
        old = Maxima(grid, before); now = Maxima(grid, after);
        Require(now.Maxima.Count == 1 && now.Maxima[0].Height == 12 && !now.Maxima[0].Cells.Any(i => old.Labels[i] >= 0),
            "The complete census omitted a newly created maximum below 60.");
        Console.WriteLine("PASS complete maximum census: plateau-overlap identity and newly created low maximum controls.");
    }
    private static void ProminenceControls()
    {
        var grid = new HexGridData(MapSize.Small); var heights = new double[grid.CellCount];
        var work = new MountainProminence.Workspace(grid.CellCount); var result = new double[grid.CellCount];
        foreach (double fraction in new[] { 0d, .125, 0d })
        {
            for (int i = 0; i < heights.Length; i++) heights[i] = i % 7 == 0 ? 0 : (i * 37 % 99) + 1 + fraction;
            MountainProminence.Calculate(grid, heights, work, result);
            Require(result.SequenceEqual(MountainProminence.Saddles(grid, heights)), "Reused prominence workspace differs from a fresh calculation.");
            foreach (var peak in Maxima(grid, heights).Maxima.Take(20))
                Require(result[peak.Representative] == MountainRobustnessChecks.Saddle(grid, heights, peak.Representative),
                    "Stable integer/double prominence order differs from the independent widest-path oracle.");
        }
        Array.Clear(heights); MountainProminence.Calculate(grid, heights, work, result);
        Require(result.All(x => x == 0), "Prominence workspace retained an earlier world's saddle values.");
        Console.WriteLine("PASS temporary prominence workspace: integer/double/zero reuse and independent saddle floods.");
    }
    internal static void Census(string baseline, string directory)
    {
        CensusControls(); Directory.CreateDirectory(directory);
        string file = Path.Combine(directory, "maxima.csv"); Require(!File.Exists(file), "Preserve earlier census evidence.");
        using var rows = new StreamWriter(file); using var summary = new StreamWriter(Path.Combine(directory, "census.csv"));
        rows.WriteLine("type,size,seed,surface,phase,representative,height,plateau_cells,saddle,prominence,selected_overlap,affected,overlap_with_prior_maximum");
        summary.WriteLine("type,size,seed,surface,before_maxima,after_maxima,selected_after,unselected_after,affected_unselected,created_unselected,disappeared_before,largest_plateau");
        using var manifest = JsonDocument.Parse(File.ReadAllText(Path.Combine(baseline, "manifest.json"))); int cases = 0;
        foreach (var row in manifest.RootElement.GetProperty("entries").EnumerateArray())
        {
            string type = row.GetProperty("type").GetString()!, size = row.GetProperty("size").GetString()!, seed = row.GetProperty("seed").GetString()!, name = $"{type}-{size}-{seed}";
            var grid = new HexGridData(Enum.Parse<MapSize>(size)); int n = grid.CellCount;
            byte[] pBytes = Read(baseline, name + ".P.br", n * 8), beforeBytes = Read(baseline, name + ".previous.br", n * 8);
            var p = new double[n]; var before = new double[n]; var after = new double[n];
            for (int i = 0; i < n; i++) { p[i] = BinaryPrimitives.ReadDoubleLittleEndian(pBytes.AsSpan(i * 8)); before[i] = BinaryPrimitives.ReadDoubleLittleEndian(beforeBytes.AsSpan(i * 8)); after[i] = before[i] + p[i]; }
            using var diagnostic = JsonDocument.Parse(File.ReadAllText(Path.Combine(baseline, name + ".diagnostics.json")));
            var selected = diagnostic.RootElement.GetProperty("Summits").EnumerateArray().Select(s => s.GetProperty("CellId").GetInt32()).ToHashSet();
            foreach (string surface in new[] { "raw", "published" })
            {
                if (surface == "published")
                {
                    byte[] payload = File.ReadAllBytes(Path.Combine(baseline, name + ".elevation-candidate"));
                    for (int i = 0; i < n; i++) { before[i] = before[i] == 0 ? 0 : Math.Floor(Math.Clamp(before[i], 1, 99) + .5); after[i] = payload[24 + i]; }
                }
                var old = Maxima(grid, before); var now = Maxima(grid, after);
                int chosen = 0, affected = 0, created = 0;
                foreach (var stage in new[] { (Phase: "before", Heights: before, Catalog: old), (Phase: "after", Heights: after, Catalog: now) })
                {
                    var saddles = MountainProminence.Saddles(grid, stage.Heights);
                    foreach (var peak in stage.Catalog.Maxima)
                    {
                        bool isSelected = peak.Cells.Any(selected.Contains), changed = peak.Cells.Any(i => p[i] > 0), overlap = peak.Cells.Any(i => old.Labels[i] >= 0);
                        if (stage.Phase == "after") { if (isSelected) chosen++; else if (changed) { affected++; if (!overlap) created++; } }
                        rows.WriteLine(FormattableString.Invariant($"{type},{size},{seed},{surface},{stage.Phase},{peak.Representative},{peak.Height:R},{peak.Cells.Length},{saddles[peak.Representative]:R},{peak.Height-saddles[peak.Representative]:R},{isSelected},{changed},{overlap}"));
                    }
                }
                int disappeared = old.Maxima.Count(peak => !peak.Cells.Any(i => now.Labels[i] >= 0));
                summary.WriteLine($"{type},{size},{seed},{surface},{old.Maxima.Count},{now.Maxima.Count},{chosen},{now.Maxima.Count-chosen},{affected},{created},{disappeared},{now.Maxima.Select(p => p.Cells.Length).DefaultIfEmpty().Max()}");
                if (surface == "published") Require(chosen == selected.Count, "Published maximum census lost a selected summit.");
            }
            rows.Flush(); summary.Flush(); Console.WriteLine($"PASS complete raw/published maximum census {++cases}/369 {name}");
        }
        Require(cases == 369, "Incomplete maximum census.");
    }
}

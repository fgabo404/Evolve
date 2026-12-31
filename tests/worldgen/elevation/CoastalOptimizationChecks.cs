// Freezes complete revision-3 payloads and explicit little-endian B/T/M/D/P/C fields before optimization.
// Replays the same registered worlds against immutable snapshots; never updates an existing reference.
using System.Buffers.Binary;
using System.Diagnostics;
using System.Globalization;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Elevation;
using Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Grid;

namespace Evolve.WorldGeneration.Elevation.Checks;

internal static class CoastalOptimizationChecks
{
    private static double consumed;
    private static void Require(bool value, string message) => TerrainDetailChecks.Require(value, message);
    private static string Hash(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes));
    private static byte[] Read(string path)
    {
        using var file = File.OpenRead(path); using var br = new BrotliStream(file, CompressionMode.Decompress);
        using var output = new MemoryStream(); br.CopyTo(output); return output.ToArray();
    }
    private static void Write(string path, byte[] bytes)
    {
        using var file = File.Create(path); using var br = new BrotliStream(file, CompressionLevel.Fastest); br.Write(bytes);
    }

    // Independent widest-path saddles exercise plateaus, alternatives, seam neighbors and open polar rows.
    internal static void SaddleControls()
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

    // All phases reuse immutable real prerequisites; fresh diagnostics never borrow a producer's result cache.
    internal static void Profile(WorldType type, MapSize size, string directory)
    {
        Directory.CreateDirectory(directory);
        string path = Path.Combine(directory, $"{type}-{size}.csv");
        if (File.Exists(path)) throw new IOException("Choose fresh profile observations.");
        var w = TerrainDetailChecks.Create(type, size, 0);
        var detail = new TerrainDetail(w.Request, w.Grid, w.Tectonics, w.Landmass, w.Base, w.Relief, w.Mantle);
        var p = new ExceptionalMountainSystems(w.Request, w.Grid, w.Tectonics, w.Landmass, detail, w.Relief, out var heights);
        for (int cell = 0; cell < heights.Length; cell++) heights[cell] += p.GetAdjustment(cell);
        using var output = new StreamWriter(path); output.WriteLine("phase,iteration,ms,thread_bytes,gc0,gc1,gc2");
        void Measure(string phase, Func<double> body)
        {
            for (int i = 0; i < 2; i++) consumed += body();
            GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect();
            for (int i = 0; i < 9; i++)
            {
                long a = GC.GetAllocatedBytesForCurrentThread(), start = Stopwatch.GetTimestamp();
                int g0 = GC.CollectionCount(0), g1 = GC.CollectionCount(1), g2 = GC.CollectionCount(2);
                consumed += body(); double ms = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
                output.WriteLine(FormattableString.Invariant($"{phase},{i},{ms:R},{GC.GetAllocatedBytesForCurrentThread()-a},{GC.CollectionCount(0)-g0},{GC.CollectionCount(1)-g1},{GC.CollectionCount(2)-g2}"));
                output.Flush();
            }
        }
        Measure("Tectonics-reader", () => TectonicData.FromLayerData(w.Publications[1], w.Grid).CellCount);
        Measure("Landmass-reader", () => LandmassData.FromLayerData(w.Publications[2], w.Grid).CellCount);
        Measure("P-constructor", () => new ExceptionalMountainSystems(w.Request, w.Grid, w.Tectonics, w.Landmass, detail, w.Relief).AffectedCellCount);
        Measure("C-witnesses", () => AdaptiveCoastalTransition.ProtectSaddles(w.Grid, heights, p.Summits, Math.Max(2,w.Grid.Rows/50)).Count);
        Measure("C-constructor", () => new AdaptiveCoastalTransition(w.Request,w.Grid,w.Tectonics,w.Landmass,w.Base.Geometry,detail,p,heights).AffectedCellCount);
        Measure("diagnostic-P-C", () => new Evolve.Engine.WorldGeneration.Layers.Elevation.TerrainDetailDiagnostics(w.Request,w.Grid,w.Tectonics,w.Landmass,w.Base,w.Relief).CoastalTransition.AffectedCellCount);
        Measure("diagnostic-P", () => new Evolve.Engine.WorldGeneration.Layers.Elevation.TerrainDetailDiagnostics(w.Request,w.Grid,w.Tectonics,w.Landmass,w.Base,w.Relief).ExceptionalMountains.AffectedCellCount);
        // Preconstruct P before every sample to expose only the additional lazy C activation.
        for (int i = -2; i < 9; i++)
        {
            var facade = new Evolve.Engine.WorldGeneration.Layers.Elevation.TerrainDetailDiagnostics(w.Request,w.Grid,w.Tectonics,w.Landmass,w.Base,w.Relief);
            consumed += facade.ExceptionalMountains.AffectedCellCount;
            long a=GC.GetAllocatedBytesForCurrentThread(),start=Stopwatch.GetTimestamp();
            int g0=GC.CollectionCount(0),g1=GC.CollectionCount(1),g2=GC.CollectionCount(2);
            consumed += facade.CoastalTransition.AffectedCellCount;
            if(i>=0)output.WriteLine(FormattableString.Invariant($"diagnostic-C-after-P,{i},{Stopwatch.GetElapsedTime(start).TotalMilliseconds:R},{GC.GetAllocatedBytesForCurrentThread()-a},{GC.CollectionCount(0)-g0},{GC.CollectionCount(1)-g1},{GC.CollectionCount(2)-g2}"));
        }
        Console.WriteLine($"PASS coastal profile {type}/{size}: 2 warmups / 9 repetitions, eight separate production phases; checksum={consumed:R}.");
    }

    internal static void Run(string mode, string baseline, string directory)
    {
        bool capture = mode == "--coastal-freeze";
        if (Directory.Exists(directory) && Directory.EnumerateFileSystemEntries(directory).Any()) throw new IOException("Choose a fresh coastal snapshot destination.");
        Directory.CreateDirectory(directory);
        using var manifest = JsonDocument.Parse(File.ReadAllText(Path.Combine(baseline, "manifest.json")));
        var entries = manifest.RootElement.GetProperty("entries").EnumerateArray().Select(e => e.Clone()).ToArray();
        Require(entries.Length == 369, "The complete registered matrix is required.");
        var results = new List<object>(); int summits = 0, failures = 0; long cells = 0;
        using var log = new StreamWriter(Path.Combine(directory, "worlds.csv"));
        log.WriteLine("type,size,seed,cells,elapsed_ms,thread_bytes,payload_sha256,fields_sha256,metadata_sha256");
        foreach (var entry in entries)
        {
            string typeName = entry.GetProperty("type").GetString()!, sizeName = entry.GetProperty("size").GetString()!, seedText = entry.GetProperty("seed").GetString()!;
            string name = $"{typeName}-{sizeName}-{seedText}";
            try
            {
                var w = TerrainDetailChecks.Create(Enum.Parse<WorldType>(typeName), Enum.Parse<MapSize>(sizeName), long.Parse(seedText, CultureInfo.InvariantCulture));
                int n = w.Grid.CellCount;
                var detail = new TerrainDetail(w.Request, w.Grid, w.Tectonics, w.Landmass, w.Base, w.Relief, w.Mantle);
                var p = new ExceptionalMountainSystems(w.Request, w.Grid, w.Tectonics, w.Landmass, detail, w.Relief, out var heights);
                for (int cell = 0; cell < n; cell++) heights[cell] += p.GetAdjustment(cell);
                var c = new AdaptiveCoastalTransition(w.Request, w.Grid, w.Tectonics, w.Landmass, w.Base.Geometry, detail, p, heights);
                // Six contribution doubles per canonical CellId, with no runtime-native byte ordering.
                var fields = new byte[checked(n * 6 * 8)];
                for (int cell = 0; cell < n; cell++)
                {
                    double b = w.Base.GetBaseHeight(cell), t = w.Relief.GetContribution(cell), m = w.Mantle.GetSample(cell).Applied;
                    var d = detail.GetSample(cell);
                    double[] values = [b, t, m, d.Applied, p.GetAdjustment(cell), c.GetAdjustment(cell)];
                    for (int component = 0; component < 6; component++) BinaryPrimitives.WriteDoubleLittleEndian(fields.AsSpan((cell * 6 + component) * 8, 8), values[component]);
                }
                byte[] metadata = JsonSerializer.SerializeToUtf8Bytes(new { p.RequestedSummitCount, p.ReductionCount, p.AffectedCellCount, p.Summits, p.Recovery });
                long allocated = GC.GetAllocatedBytesForCurrentThread(), started = Stopwatch.GetTimestamp();
                byte[] payload = ElevationGenerator.Generate(w.Request, w.Grid, w.Tectonics, w.Landmass).ToArray();
                double ms = Stopwatch.GetElapsedTime(started).TotalMilliseconds; long bytes = GC.GetAllocatedBytesForCurrentThread() - allocated;
                Require(ElevationData.FromLayerData(new LayerData<byte>(GenerationStage.Elevation, payload), w.Request, w.Grid, w.Landmass).GenerationRevision == 3, "Snapshot is not revision 3.");
                var landmassWords = (LayerData<int>)w.Publications[2];
                byte[] landmass = new byte[landmassWords.Count * 4];
                for (int word = 0; word < landmassWords.Count; word++) BinaryPrimitives.WriteInt32LittleEndian(landmass.AsSpan(word * 4, 4), landmassWords[word]);
                string payloadHash = Hash(payload), fieldsHash = Hash(fields), metadataHash = Hash(metadata), landmassHash = Hash(landmass);
                if (capture)
                {
                    Require(payload.AsSpan().SequenceEqual(Read(Path.Combine(baseline, name + ".elevation.br"))) && payloadHash == entry.GetProperty("sha256").GetString(), "Frozen HOTFIX-04 payload disagrees.");
                    Write(Path.Combine(directory, name + ".payload.br"), payload);
                    Write(Path.Combine(directory, name + ".fields.br"), fields);
                    File.WriteAllBytes(Path.Combine(directory, name + ".mountains.json"), metadata);
                }
                else
                {
                    Require(payload.AsSpan().SequenceEqual(Read(Path.Combine(baseline, name + ".payload.br"))), "Complete payload differs: " + name);
                    Require(fields.AsSpan().SequenceEqual(Read(Path.Combine(baseline, name + ".fields.br"))), "B/T/M/D/P/C IEEE754 bits differ: " + name);
                    Require(metadata.AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(baseline, name + ".mountains.json"))), "Summit/saddle/recovery metadata differs: " + name);
                    Require(payloadHash == entry.GetProperty("sha256").GetString() && fieldsHash == entry.GetProperty("fieldsSHA256").GetString() &&
                        metadataHash == entry.GetProperty("metadataSHA256").GetString() && landmassHash == entry.GetProperty("landmassSHA256").GetString(), "Snapshot manifest binding differs.");
                    // Retain actual post-optimization payloads for an independent decoder, without duplicating the large equal field archive.
                    Write(Path.Combine(directory, name + ".payload.br"), payload);
                    File.WriteAllBytes(Path.Combine(directory, name + ".mountains.json"), metadata);
                }
                summits += p.Summits.Count; cells += n;
                results.Add(new { type = typeName, size = sizeName, seed = seedText, length = payload.Length, sha256 = payloadHash,
                    fieldsLength = fields.Length, fieldsSHA256 = fieldsHash, metadataSHA256 = metadataHash, landmassSHA256 = landmassHash, summits = p.Summits.Count });
                log.WriteLine(FormattableString.Invariant($"{typeName},{sizeName},{seedText},{n},{ms:R},{bytes},{payloadHash},{fieldsHash},{metadataHash}")); log.Flush();
                Console.WriteLine($"PASS COAST IDENTITY {name}: complete payload, six fields and all summit/recovery records.");
            }
            catch (Exception error) { failures++; File.AppendAllText(Path.Combine(directory, "failures.txt"), name + ": " + error + Environment.NewLine); Console.WriteLine("FAIL COAST IDENTITY " + name + ": " + error.Message); }
        }
        File.WriteAllText(Path.Combine(directory, "manifest.json"), JsonSerializer.Serialize(new { schema = 1, generationRevision = 3, provisional = true,
            baseCommit = "f573e2b2f640d218b0f91ac49374ca9be1df90c7", fieldOrder = "B,T,M,D,P,C", endian = "IEEE754 float64 little-endian", cells, summits, failures, entries = results }, new JsonSerializerOptions { WriteIndented = true }));
        Require(failures == 0 && results.Count == 369 && summits == 606 && cells == 17835000, "Coastal identity matrix failed; failure records retained.");
        Console.WriteLine($"PASS COAST {(capture ? "FREEZE" : "IDENTITY")}: 369/369; {cells} cells; six complete fields; {summits} summit/saddle/recovery records.");
    }
}

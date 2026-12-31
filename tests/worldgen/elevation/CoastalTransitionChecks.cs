// Validates adaptive coast locality, frozen mountain cohorts and real revision-3 atomic publications.
// Keeps scalar controls and focused allocation/retention measurements; accepted archive replay owns matrix validation.
using System.Diagnostics;
using System.Text.Json;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Elevation;
using Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;

namespace Evolve.WorldGeneration.Elevation.Checks;

internal static class CoastalTransitionChecks
{
    private static void Require(bool value, string message) => TerrainDetailChecks.Require(value, message);


    internal static void Controls()
    {
        ElevationContractChecks.RandomDomains();
        CoastalSaddleChecks.Run();
        foreach (double height in new[] { 1d, 2, 20, 40, 55, 59.5, 70, 99 })
        foreach (double roughness in new[] { 0d, 4, 20 })
        foreach (double noise in new[] { -1d, 0, 1 })
        foreach (double shield in new[] { 0d, .5, 1 })
        {
            var first = AdaptiveCoastalTransition.Evaluate(height, 0, roughness, 2, 100, 5000, noise, shield);
            Require(first.Adjustment <= 0 && height + first.Adjustment >= 1 && double.IsFinite(first.Width), "Invalid coastal range/sign.");
            Require(AdaptiveCoastalTransition.Evaluate(height, 100, roughness, 2, 100, 5000, noise, shield).Adjustment == 0, "Interior changed.");
            if (height >= 59.5 || shield == 1) Require(first.Adjustment == 0, "High mountain or witness changed.");
            double previous = first.Adjustment;
            for (int distance = 1; distance <= 8; distance++)
            {
                double next = AdaptiveCoastalTransition.Evaluate(height, distance, roughness, 2, 100, 5000, noise, shield).Adjustment;
                Require(next >= previous && next <= 0, "Controlled transition has a reversed step."); previous = next;
            }
        }
        foreach (double invalid in new[] { double.NaN, double.PositiveInfinity, -1d })
        {
            bool rejected = false;
            try { AdaptiveCoastalTransition.Evaluate(20, 0, invalid, 0, 100, 10, 0, 0); }
            catch (ArgumentException) { rejected = true; }
            Require(rejected, "Nonfinite/negative roughness accepted.");
        }
        double low = AdaptiveCoastalTransition.Evaluate(20, 0, 0, 0, 100, 5000, 0, 0).Adjustment + 20;
        Require(low is >= 1 and <= 3, "Controlled broad low coast is not low.");
        Require(AdaptiveCoastalTransition.Evaluate(20, 0, 0, 0, 100, 1, -1, 0).Width <
            AdaptiveCoastalTransition.Evaluate(20, 0, 0, 0, 100, 10000, 1, 0).Width, "Extent/variation do not influence width.");
        var grid = new Evolve.Engine.WorldGeneration.Layers.Grid.HexGridData(MapSize.Small);
        foreach (bool seam in new[] { false, true })
        {
            var heights = new double[grid.CellCount];
            int peak = grid.GetCellId(new(seam ? grid.Columns - 1 : 40, 30));
            int bridge = seam ? grid.GetNeighbors(peak).First(cell => grid.GetOffset(cell).Column == 0) : grid.GetCellId(new(41, 30));
            int elder = grid.GetNeighbors(bridge).First(cell => cell != peak && !grid.GetNeighbors(peak).Contains(cell));
            heights[peak] = 90; heights[bridge] = 20; heights[elder] = 95;
            var summit = new ExceptionalSummit(peak, 1, 90, 90, 20, 70, 20, 70, 90, 20, 70);
            var shield = AdaptiveCoastalTransition.ProtectSaddles(grid, heights, new[] { summit }, 2);
            Require(shield[bridge] == 0 && MountainRobustnessChecks.Saddle(grid, heights, peak) == 20, "Synthetic saddle witness/seam was not protected.");
            bool invalid = false;
            try { AdaptiveCoastalTransition.ProtectSaddles(grid, heights, new[] { summit with { FinalSaddle = 30 } }, 2); }
            catch (ArgumentException) { invalid = true; }
            Require(invalid, "Invalid saddle metadata was silently accepted.");
        }
        Console.WriteLine("PASS coastal synthetic sign/range/locality, mountain protection, smooth support and invalid inputs.");
    }

    internal static void Smoke()
    {
        Controls();
        ElevationPerformanceChecks.CurrentRevisionControl();
        ElevationReferenceChecks.Smoke();
    }

    internal static void MemoryAndPerformance(string directory)
    {
        if (Directory.Exists(directory) && Directory.EnumerateFileSystemEntries(directory).Any()) throw new IOException("Use fresh C measurements.");
        Directory.CreateDirectory(directory);
        using var output = new StreamWriter(Path.Combine(directory, "coastal.csv"));
        output.WriteLine("type,size,iteration,construction_ms,thread_bytes,retained_managed_delta,affected,witness_cells");
        foreach (var type in TerrainDetailChecks.Types) foreach (var size in Enum.GetValues<MapSize>())
        {
            var w = TerrainDetailChecks.Create(type, size, 0);
            var detail = new TerrainDetail(w.Request, w.Grid, w.Tectonics, w.Landmass, w.Base, w.Relief, w.Mantle);
            var mountains = new ExceptionalMountainSystems(w.Request, w.Grid, w.Tectonics, w.Landmass, detail, w.Relief, out var heights);
            for (int cell = 0; cell < heights.Length; cell++) heights[cell] += mountains.GetAdjustment(cell);
            for (int i = -2; i < 9; i++)
            {
                var measurement = MeasureCoast(w, detail, mountains, heights);
                if (i >= 0) output.WriteLine(FormattableString.Invariant($"{type},{size},{i},{measurement.Ms:R},{measurement.Bytes},{measurement.Retained},{measurement.Affected},{measurement.Witnesses}"));
            }
            output.Flush();
            Console.WriteLine($"PASS coastal memory/performance {type}/{size}: 2 warmups, 9 samples; constructor and GC-retained sparse state separated.");
        }
        File.WriteAllText(Path.Combine(directory, "environment.json"), JsonSerializer.Serialize(new { runtime = System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription,
            os = System.Runtime.InteropServices.RuntimeInformation.OSDescription, architecture = System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture.ToString(),
            cpu = Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER"), processors = Environment.ProcessorCount, algorithm = AdaptiveCoastalTransition.AlgorithmRevision,
            notes = "Same pre-sampled B/T/M/D/P cohort per case; seed 0. Forced GC before/after construction is outside elapsed time. Retained deltas are managed endpoint observations, not exact ownership/maxima or GPU VRAM; negative observations remain visible." }));
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    private static (double Ms, long Bytes, long Retained, int Affected, int Witnesses) MeasureCoast(TerrainDetailChecks.World w,
        TerrainDetail detail, ExceptionalMountainSystems mountains, double[] heights)
    {
        GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect(); long baseline = GC.GetTotalMemory(true);
        long bytes = GC.GetAllocatedBytesForCurrentThread(), start = Stopwatch.GetTimestamp();
        var coast = new AdaptiveCoastalTransition(w.Request, w.Grid, w.Tectonics, w.Landmass, w.Base.Geometry, detail, mountains, heights);
        double ms = Stopwatch.GetElapsedTime(start).TotalMilliseconds; long allocated = GC.GetAllocatedBytesForCurrentThread() - bytes;
        long retained = GC.GetTotalMemory(true) - baseline;
        var result = (ms, allocated, retained, coast.AffectedCellCount, coast.ProtectedWitnessCellCount); GC.KeepAlive(coast); return result;
    }

}

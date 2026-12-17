// Exercises independent guide ownership and arithmetic against controlled crossings, oblique edges and seam cases.
// Deliberate input/sign/seed/composition mutations prove that the independent oracle rejects internal regressions.
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;
using Evolve.Engine.WorldGeneration.Layers.Elevation;
using Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;

namespace Evolve.WorldGeneration.Elevation.Checks;

internal static class TectonicOracleChecks
{
    internal static void Controlled()
    {
        int mutations = 0, transitions = 0; int pipelineMutations = 0;
        foreach (var size in Enum.GetValues<MapSize>())
        {
            var grid = new HexGridData(size); int middle = grid.Columns * (grid.Rows / 2) + grid.Columns / 2;
            var neighbors = grid.GetNeighbors(middle).Order().ToArray();
            var edges = new List<TectonicBoundary>();
            for (int k = 0; k < neighbors.Length; k++) Add(middle, neighbors[k], k % 3 == 0 ? 8 : -8, k % 2 == 0 ? 4 : 0);
            int seam = grid.Columns * (grid.Rows / 2); Add(seam, grid.GetNeighbors(seam).First(n => n % grid.Columns == grid.Columns - 1), -16, 8);
            // Equal-strength ties and unequal-source competition are adjacent to, but do not replace, the crossing.
            Add(middle + 5, middle + 5 + grid.Columns, -24, 3);
            Add(middle - 5, middle - 5 + grid.Columns, -8, 3);
            Add(middle + 20, middle + 20 + grid.Columns, 16, 0);
            var sorted = edges.OrderBy(e => e.FirstCellId).ThenBy(e => e.SecondCellId).ToArray();
            void Add(int a, int b, float normal, float shear)
            {
                if (a > b) (a, b) = (b, a);
                edges.Add(new(a, b, 0, 1, PlateBoundaryBuilder.Normal(grid, a, b), normal, shear, PlateBoundaryBuilder.Classify(normal, shear)));
            }
            var actual = TectonicGeometry.Create(grid, sorted, 6);
            var replay = TectonicGeometry.Create(grid, sorted.Reverse(), 6);
            var oracle = new TectonicReliefOracle(grid, sorted, 2, 3, -1);
            var wrongSeed = new TectonicReliefOracle(grid, sorted, 2, 3, 42);
            var request = new GenerationRequest(-1, new WorldGenerationSettings(WorldType.Pangea, size));
            var stream = ElevationGenerator.CreateProcessRandom(request, ElevationProcess.TectonicRelief);
            ulong broad = stream.NextUInt64(), regional = stream.NextUInt64();
            foreach (var variant in Enum.GetValues<TectonicReliefVariant>())
            {
                var profile = TectonicReliefProfile.ForVariant(WorldType.Pangea, variant);
                for (int cell = 0; cell < grid.CellCount; cell++)
                {
                    double u = 0, r = 0, f = 0, s = 0;
                    for (int channel = 0; channel < 3; channel++)
                    {
                        var guide = actual.GetGuide(cell, channel); var expectedGuide = oracle.GetGuide(cell, channel);
                        TectonicReliefChecks.Require(guide == replay.GetGuide(cell, channel) && guide.BoundaryIndex == expectedGuide.Edge && guide.Distance == expectedGuide.Distance, "Independent crossing/tie/seam ownership mismatch.");
                        if (guide.BoundaryIndex < 0) continue;
                        var n = actual.GetBoundary(guide.BoundaryIndex).Normal;
                        var variation = TectonicRelief.SampleVariation(grid, cell, n, broad, regional);
                        var flipped = TectonicRelief.SampleVariation(grid, cell, new(-n.X, -n.Y), broad, regional);
                        TectonicReliefChecks.Require(variation == flipped, "Axial reversal changed relief noise.");
                        var terms = TectonicRelief.Evaluate(profile, grid.Rows, oracle.Field(cell), guide.Distance, variation.Broad, variation.Regional);
                        if (channel == 0) u = terms.Uplift;
                        if (channel == 1) { r = terms.Rift; f = terms.Shoulder; }
                        if (channel == 2) s = terms.Shear;
                        foreach (int neighbor in oracle.Neighbors(cell))
                        {
                            var other = actual.GetGuide(neighbor, channel);
                            if (other.BoundaryIndex >= 0 && other.BoundaryIndex != guide.BoundaryIndex) transitions++;
                        }
                    }
                    double raw = u + f - r + s, baseHeight = 1.25;
                    var expected = oracle.Evaluate(cell, profile, baseHeight);
                    TectonicReliefChecks.Require(Math.Abs(raw - expected.Terms.Raw) < 3e-10 && Math.Abs(Math.Max(raw, 1 - baseHeight) - expected.Applied) < 3e-10, "Independent synthetic terms/composition mismatch.");
                    if (Math.Abs(raw) > .01)
                    {
                        if (Math.Abs(-raw - expected.Terms.Raw) > .01) mutations |= 1;
                        if (Math.Abs(raw * 1.1 - expected.Terms.Raw) > .001) mutations |= 2;
                        if (Math.Abs((f - r + s) - expected.Terms.Raw) > .001) mutations |= 4;
                        if (Math.Abs(wrongSeed.Evaluate(cell, profile, baseHeight).Terms.Raw - raw) > .001) mutations |= 8;
                    }
                    if (raw < 1 - baseHeight && Math.Abs(raw - expected.Applied) > .001) mutations |= 16;
                    if (Math.Abs(raw) > .05)
                    {
                        // Faults alter actual production-pipeline inputs, rather than deriving expected values from that pipeline.
                        for (int fault = 0; fault < 5; fault++)
                        {
                            double mu = 0, mr = 0, mf = 0, ms = 0;
                            for (int channel = 0; channel < 3; channel++)
                            {
                                var guide = actual.GetGuide(cell, channel); if (guide.BoundaryIndex < 0) continue;
                                var noise = TectonicRelief.SampleVariation(grid, cell, actual.GetBoundary(guide.BoundaryIndex).Normal, fault == 0 ? broad ^ 1UL : broad, regional);
                                var field = oracle.Field(cell);
                                if (fault == 1) field = new(field.DistanceToBoundary, 0, field.Extension, field.Shear);
                                var parameters = fault == 2 ? profile with { CoreWidth = profile.CoreWidth * 1.2 } : profile;
                                var mutant = TectonicRelief.Evaluate(parameters, grid.Rows, field, guide.Distance + (fault == 3 ? 1 : 0), noise.Broad, noise.Regional);
                                if (channel == 0) mu = mutant.Uplift;
                                if (channel == 1) { mr = mutant.Rift; mf = mutant.Shoulder; }
                                if (channel == 2) ms = mutant.Shear;
                            }
                            double candidate = mu + mf + (fault == 4 ? mr : -mr) + ms;
                            if (Math.Abs(candidate - expected.Terms.Raw) > .001) pipelineMutations |= 1 << fault;
                        }
                    }
                }
            }
        }
        TectonicReliefChecks.Require(mutations == 31 && pipelineMutations == 31 && transitions > 0, $"Oracle mutation masks {mutations}/31 and {pipelineMutations}/31; transitions {transitions}.");
        using var protocol = new TectonicCalibrationDiagnostics(null, "all");
        protocol.VerifyProtocol("reserved");
        Console.WriteLine($"C2 independent synthetic oracle: 5/5 pipeline and 5/5 composition mutation classes; {transitions} transition incidences; three resolutions PASS.");
    }
}

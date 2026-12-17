// Verifies B5's approved productive coefficients, isolated random domain and immutable diagnostic access.
// Historical B2/B3 fixtures remain read-only; the shared real-world matrix checks all ninety BALANCED hashes.
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Elevation;
using Evolve.Engine.WorldGeneration.Layers.Elevation.Generation;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;
using EngineBaseDiagnostics = Evolve.Engine.WorldGeneration.Layers.Elevation.ContinentalBaseDiagnostics;

namespace Evolve.WorldGeneration.Elevation.Checks;

internal static class ContinentalBaseConsolidationChecks
{
    private static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
    private static readonly WorldType[] Types = [WorldType.Pangea, WorldType.Continents, WorldType.Archipelagos];

    internal static void Profiles()
    {
        // Independent expected values are copied from the owner's B5 authorization, not obtained from the catalog.
        double[][] approved = [[17, 2.5, .035, 2.5, .18, 2, 5, 16, 5.5],
            [17, 3.5, .030, 2.5, .12, 3, 8, 15, 5], [15.5, 4.5, .020, 1.5, .04, 5, 12, 13, 4.5]];
        double[] historicalPrimary = [18, 17, 15];
        for (int index = 0; index < Types.Length; index++)
        {
            var profile = ElevationProfile.ForWorldType(Types[index]);
            double[] actual = [profile.InitialLevel, profile.CoastalAmplitude, profile.CoastalDecayScale,
                profile.ComponentAmplitude, profile.ComponentScale, profile.PrimaryFrequency, profile.SecondaryFrequency,
                profile.PrimaryAmplitude, profile.SecondaryAmplitude];
            Require(actual.SequenceEqual(approved[index]), "B5 selected coefficients differ from approved BALANCED.");
            Require(ReferenceEquals(profile, ContinentalBaseProfiles.Get(ContinentalBaseVariant.Balanced, Types[index])), "BALANCED has competing defaults.");
            var historical = ContinentalBaseProfiles.Get(ContinentalBaseVariant.Baseline, Types[index]);
            Require(historical.SecondaryAmplitude == (index == 2 ? 6 : 7) && historical.PrimaryAmplitude == historicalPrimary[index],
                "Historical BASELINE was silently replaced by BALANCED.");
        }
        // The historical selector retains the same controlled unsupported-type rejection as before consolidation.
        bool rejected = false;
        try { _ = ContinentalBaseProfiles.Get(ContinentalBaseVariant.Baseline, WorldType.RealEarth); }
        catch (NotSupportedException) { rejected = true; }
        Require(rejected, "Historical RealEarth rejection changed.");
    }

    internal static void DomainsAndSamples()
    {
        foreach (var type in Types)
        foreach (long seed in new[] { 0L, 1L, -1L, long.MinValue, long.MaxValue })
        {
            var request = new GenerationRequest(seed, new WorldGenerationSettings(type, MapSize.Small));
            var grid = new HexGridData(MapSize.Small);
            var landmass = ContinentalGeometryChecks.Partition(grid, (c, r) => r < grid.Rows / 2);
            var data = ContinentalBase.Create(request, grid, landmass);
            var oracle = new ContinentalBaseOracle(grid, landmass, seed);
            var random = new DeterministicStageRandom(DeterministicStageRandom.DeriveSeed(seed, GenerationStage.Elevation) ^ 0x3145534142564C45UL);
            ulong first = random.NextUInt64(), second = random.NextUInt64();
            var expectedSeeds = ContinentalBaseOracle.Seeds(seed);
            Require(first == expectedSeeds.Primary && second == expectedSeeds.Secondary, "ELVBASE1/two-word seed contract changed.");
            foreach (var process in Enum.GetValues<ElevationProcess>().Where(p => p != ElevationProcess.ContinentalBase))
            {
                var unrelated = ElevationGenerator.CreateProcessRandom(request, process);
                for (int draw = 0; draw < 10000; draw++) _ = unrelated.NextUInt64();
            }
            var replay = ContinentalBase.Create(request, grid, landmass);
            var live = EngineBaseDiagnostics.Create(request, grid, landmass);
            for (int cell = 0; cell < grid.CellCount; cell++)
            {
                double height = data.GetBaseHeight(cell);
                Require(BitConverter.DoubleToInt64Bits(height) == BitConverter.DoubleToInt64Bits(replay.GetBaseHeight(cell)) &&
                    BitConverter.DoubleToInt64Bits(height) == BitConverter.DoubleToInt64Bits(live.GetSample(cell).Final), "Productive replay/domain isolation failed.");
                Require(landmass.IsOcean(cell) ? height == 0 : height is >= 1 and <= 40, "Productive base altered ocean/range.");
                if (cell % 97 != 0) continue;
                var expected = oracle.Evaluate(cell, data.Profile); var actual = live.GetSample(cell);
                Require(Math.Abs(expected.Raw - actual.Raw) <= ContinentalBaseOracle.HeightTolerance &&
                    Math.Abs(expected.Initial - actual.Initial) <= ContinentalBaseOracle.HeightTolerance &&
                    Math.Abs(expected.Coastal - actual.Coastal) <= ContinentalBaseOracle.HeightTolerance &&
                    Math.Abs(expected.Geometry - actual.Component) <= ContinentalBaseOracle.HeightTolerance &&
                    Math.Abs(expected.Primary + expected.Secondary - actual.Regional) <= ContinentalBaseOracle.HeightTolerance,
                    "Productive diagnostic composition differs from independent oracle.");
            }
            foreach (double y in new[] { 0d, .5, 1d }) Require(data.SampleRegionalFields(0, y) == data.SampleRegionalFields(1, y), "Productive seam changed.");
            var fields = data.SampleRegionalFields(.25, .75);
            Require(fields.Primary == PeriodicTectonicNoise.Sample(.25, .75, 1, 1, data.Profile.PrimaryFrequency, first) &&
                fields.Secondary == PeriodicTectonicNoise.Sample(.25, .75, 1, 1, data.Profile.SecondaryFrequency, second), "Productive fields consume different random words.");
        }
    }
}

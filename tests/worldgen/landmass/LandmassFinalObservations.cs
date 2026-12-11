// Adds deterministic profile-boundary and local/seam/polar topology diagnostics to the final validation evidence.
// Uses actual production validation/checker methods with test-only fixtures; never changes normal generation settings.
using System.Text.Json;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

namespace Evolve.WorldGeneration.Landmass.Checks;

internal static class LandmassFinalObservations
{
    // Enrich only the observed retry/failure cases after the timed matrix, never the timed path itself.
    internal static int Rejections(string matrixDirectory, string destination)
    {
        try
        {
            if (Directory.Exists(destination)) throw new ArgumentException("Choose a new rejection-trace directory.");
            Directory.CreateDirectory(destination); int count = 0;
            using var writer = new StreamWriter(Path.Combine(destination, "continents-rejections.jsonl"));
            LandmassFinalProbe.DetailedContinents = true;
            foreach (string line in File.ReadLines(Path.Combine(matrixDirectory, "details.jsonl")))
            {
                using var document = JsonDocument.Parse(line); var item = document.RootElement.GetProperty("Case");
                if (item.GetProperty("Type").GetString() != "Continents" || item.GetProperty("Attempts").GetInt32() <= 1 && item.GetProperty("Status").GetString() != "Failed") continue;
                long seed = long.Parse(item.GetProperty("Seed").GetString()!, System.Globalization.CultureInfo.InvariantCulture);
                var size = Enum.Parse<MapSize>(item.GetProperty("Size").GetString()!); var runner = LandmassFinalValidation.Runner();
                var context = runner.CreateGeneration(new(seed, new(WorldType.Continents, size))); runner.RunUntil(context, GenerationStage.Tectonics);
                var grid = new HexGridData(size); var tectonics = TectonicData.FromLayerData(context.GetLayerData(GenerationStage.Tectonics)!, grid);
                var observed = LandmassFinalProbe.Trace(WorldType.Continents, grid, tectonics, DeterministicStageRandom.DeriveSeed(seed, GenerationStage.Landmasses));
                string hash = observed.Output is null ? "" : LandmassFinalValidation.Hash(observed.Output);
                if (hash != item.GetProperty("SHA256").GetString()) throw new InvalidOperationException("Detailed retry trace changed the recorded complete result.");
                if (observed.Output is null && observed.Error != item.GetProperty("Failure").GetString()) throw new InvalidOperationException("Detailed retry trace changed the recorded failure.");
                writer.WriteLine(JsonSerializer.Serialize(new { Case = item.Clone(), Probe = observed })); writer.Flush(); count++;
                Console.WriteLine($"REJECTIONS {size}/{seed}: {observed.Attempts} original attempts; exact matrix hash preserved.");
            }
            Console.WriteLine($"REJECTIONS COMPLETE: {count} original retry/failure worlds, no new seeds or changed results.");
            return 0;
        }
        catch (Exception exception) { Console.Error.WriteLine(exception); return 1; }
        finally { LandmassFinalProbe.DetailedContinents = false; }
    }

    internal static int Run(string destination)
    {
        try
        {
            if (Directory.Exists(destination)) throw new ArgumentException("Choose a new observation directory.");
            Directory.CreateDirectory(destination);
            var profiles = new List<object>();
            foreach (double share in new[] { .08, .10, .12 })
            {
                // Construction invokes the original production profile validation; no new geography is generated.
                var profile = new ContinentsProfile { MinimumContinentShare = share };
                _ = new ContinentsGenerator(profile);
                profiles.Add(new { MinimumContinentShare = share, AcceptedByExistingConstructor = true, ProductionDefault = share == new ContinentsProfile().MinimumContinentShare });
            }
            File.WriteAllText(Path.Combine(destination, "continents-profile.json"), JsonSerializer.Serialize(profiles, new JsonSerializerOptions { WriteIndented = true }));
            var grid = new HexGridData(MapSize.Small); var fixtures = new List<object>();
            for (int index = 0; index < 128; index++)
            {
                int column = index % 4 == 0 ? 0 : 50;
                int row = (index % 4) switch { 1 => 0, 2 => grid.Rows - 1, _ => 50 };
                var random = new DeterministicStageRandom((ulong)(202612110000 + index));
                var initial = new bool[grid.CellCount]; int cell = grid.GetCellId(new(column, row));
                for (int step = 0; step < 20; step++)
                { initial[cell] = true; int[] next = grid.GetNeighbors(cell).ToArray(); cell = next[(int)(random.NextUInt64() % (uint)next.Length)]; }
                var proposal = new List<int>(); var final = initial.ToArray();
                for (int step = 0; step < 40; step++)
                {
                    int[] next = grid.GetNeighbors(cell).ToArray(); cell = next[(int)(random.NextUInt64() % (uint)next.Length)];
                    if (!final[cell]) { final[cell] = true; proposal.Add(cell); }
                }
                int before = LandmassFinalOracle.Enclosed(grid, initial), after = LandmassFinalOracle.Enclosed(grid, final);
                bool incremental = LandmassFinalOracle.Incremental(grid, initial, proposal);
                fixtures.Add(new { Index = index, Column = column, Row = row, InitialEnclosedOceans = before, FinalEnclosedOceans = after,
                    IncrementalRejects = incremental, GlobalRejects = after > 0, ComparableFromValidBase = before == 0,
                    InitialCells = Enumerable.Range(0, grid.CellCount).Where(id => initial[id]).ToArray(), Proposal = proposal.ToArray() });
            }
            File.WriteAllText(Path.Combine(destination, "topology-supplement.json"), JsonSerializer.Serialize(fixtures, new JsonSerializerOptions { WriteIndented = true }));
            Console.WriteLine("OBSERVATIONS COMPLETE: production default .10; .08/.12 remain accepted experimental constructor inputs; 128 deterministic local/seam/polar proposals recorded, including unfavorable comparisons.");
            return 0;
        }
        catch (Exception exception) { Console.Error.WriteLine(exception); return 1; }
    }
}

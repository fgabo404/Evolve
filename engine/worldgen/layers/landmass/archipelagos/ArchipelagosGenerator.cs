// Forms all islands together by thresholding a continuous sum of real ordered tectonic arc fields.
// Returns a checked immutable Landmass candidate; CORE owns execution, atomic publication and rebuilding.
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

namespace Evolve.Engine.WorldGeneration.Layers.Landmass;

public sealed class ArchipelagosGenerator
{
    private readonly ArchipelagosProfile profile;
    public ArchipelagosGenerator(ArchipelagosProfile? profile = null)
    { this.profile = profile ?? new(); this.profile.Validate(); }

    // Thresholds the combined field once and delegates canonical component validation to the existing codec.
    public LayerData<int> Generate(HexGridData grid, TectonicData tectonics, DeterministicStageRandom random)
    {
        ArgumentNullException.ThrowIfNull(grid); ArgumentNullException.ThrowIfNull(tectonics); ArgumentNullException.ThrowIfNull(random);
        if (grid.CellCount != tectonics.CellCount || !tectonics.HasMotion || !tectonics.HasBoundaries || !tectonics.HasInfluence || !tectonics.HasMantle)
            throw new ArgumentException("Continuous archipelago fields require matching complete tectonic dynamics.");
        var candidate = Construct(grid, tectonics, random);
        return LandmassData.CreateCandidate(grid, candidate.Labels);
    }

    // Private construction evidence binds field comparisons to the exact threshold/publication.
    // It is temporary scratch; neither diagnostic arrays nor mutation hooks enter the public contract.
    private sealed record Candidate(TectonicArcField.Formation Field, int[] Labels, double Threshold, int Attempts);
    private Candidate Construct(HexGridData grid, TectonicData tectonics, DeterministicStageRandom random)
    {
        string failure = "No positive arc threshold supports the coverage envelope.";
        for (int attempt = 0; attempt < profile.MaximumAttempts; attempt++)
        {
            var field = TectonicArcField.Build(grid, tectonics, profile, random.NextUInt64());
            int minimum = (int)Math.Ceiling(grid.CellCount * profile.MinimumLandFraction), maximum = (int)Math.Floor(grid.CellCount * profile.MaximumLandFraction);
            int target = minimum + (int)(random.NextUInt64() % (uint)(maximum - minimum + 1));
            double[] sorted = field.Density.OrderDescending().ToArray(); double threshold = sorted[target];
            if (threshold <= 0) continue;
            var land = field.Density.Select(value => value > threshold).ToArray(); int count = land.Count(value => value);
            if (count < minimum || count > maximum) { failure = "A density tie does not admit the requested coverage without artificial cell selection."; continue; }
            return new(field, LandmassConnectivity.Label(grid, land), threshold, attempt + 1);
        }
        throw new InvalidOperationException($"Continuous archipelago field failed after {profile.MaximumAttempts} bounded attempts. {failure}");
    }
}

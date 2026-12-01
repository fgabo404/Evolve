// Encodes schema-2 additions and validates complete immutable dynamics at the Tectonics trust boundary.
// Reuses frozen propagation and potential-to-flux builders without rerunning partition, seeds or noise on read.
using Evolve.Engine.WorldGeneration.Layers.Grid;

namespace Evolve.Engine.WorldGeneration.Layers.Tectonics;

internal static class TectonicDynamicsCodec
{
    private static uint Bits(float value) => BitConverter.SingleToUInt32Bits(value);
    private static float Float(IReadOnlyList<uint> words, int offset) => BitConverter.UInt32BitsToSingle(words[offset]);

    internal static TectonicDynamicsProfile ReadProfile(IReadOnlyList<uint> words) => new(words);
    internal static TectonicCellInfluence ReadInfluence(IReadOnlyList<uint> words, int cell)
    {
        int start = checked((int)words[13] + cell * 4);
        return new(words[start], Float(words, start + 1), Float(words, start + 2), Float(words, start + 3));
    }
    internal static MantleConvectionCell ReadMantle(IReadOnlyList<uint> words, int cell)
    {
        int start = checked((int)words[23] + cell * 4);
        return new(Float(words, start), Float(words, start + 1), Float(words, start + 2), Float(words, start + 3));
    }

    private static uint[] ProfileWords()
    {
        var p = MantleHistoricalProfile.Parameters;
        return [1, (uint)p.BroadFrequency, (uint)p.RegionalFrequency, Bits(p.TectonicWeight), Bits(p.BroadWeight),
            Bits(p.RegionalWeight), Bits(p.ReferenceSpeed), 1, TectonicInfluenceProfile.Revision,
            Bits(TectonicInfluenceProfile.RadiusFraction), Bits(TectonicInfluenceProfile.MinimumRadius), 0];
    }

    internal static void Write(uint[] buffer, HexGridData grid, TectonicBoundaryDistances distances,
        TectonicInfluenceFields influence, MantleConvectionField mantle)
    {
        if (distances.Count != grid.CellCount || influence.Count != grid.CellCount || mantle.Count != grid.CellCount)
            throw new ArgumentException("Dynamics dimensions differ from Grid.");
        var policy = TectonicInfluenceProfile.Resolve(grid);
        if (influence.Parameters != policy) throw new ArgumentException("Unsupported Influence policy.");
        long start = checked((long)buffer[10] + (long)buffer[11] * 5), middle = checked(start + 4L * grid.CellCount), profile = checked(middle + 4L * grid.CellCount);
        if (buffer.Length != profile + 12) throw new ArgumentException("Unexpected dynamics allocation.");
        buffer[1] = 2; buffer[2] = 31; buffer[13] = checked((uint)start); buffer[14] = 4;
        buffer[18] = TectonicInfluenceProfile.Revision; buffer[21] = Bits(policy.Radius); buffer[22] = Bits(policy.Cutoff);
        buffer[23] = checked((uint)middle); buffer[24] = 4; buffer[25] = MantleHistoricalProfile.Revision;
        buffer[26] = checked((uint)profile); buffer[27] = 12;
        for (int cell = 0; cell < grid.CellCount; cell++)
        {
            int a = checked((int)start + cell * 4), b = checked((int)middle + cell * 4);
            var i = influence[cell]; var m = mantle[cell];
            buffer[a] = distances[cell]; buffer[a + 1] = Bits(i.Compression); buffer[a + 2] = Bits(i.Extension); buffer[a + 3] = Bits(i.Shear);
            buffer[b] = Bits(m.Potential); buffer[b + 1] = Bits(m.FlowX); buffer[b + 2] = Bits(m.FlowY); buffer[b + 3] = Bits(m.SignedVertical);
        }
        ProfileWords().CopyTo(buffer, checked((int)profile));
    }

    internal static void Validate(IReadOnlyList<uint> words, HexGridData grid, Action<string>? checkpoint)
    {
        long start = checked((long)words[10] + (long)words[11] * 5), middle = checked(start + 4L * grid.CellCount), profile = checked(middle + 4L * grid.CellCount);
        var policy = TectonicInfluenceProfile.Resolve(grid);
        if (words.Count != profile + 12 || words[13] != start || words[14] != 4 || words[18] != TectonicInfluenceProfile.Revision ||
            words[21] != Bits(policy.Radius) || words[22] != Bits(policy.Cutoff) || words[23] != middle || words[24] != 4 ||
            words[25] != MantleHistoricalProfile.Revision || words[26] != profile || words[27] != 12)
            throw new ArgumentException("Invalid schema-2 dynamics offsets, revisions or parameters.");
        uint[] expectedProfile = ProfileWords();
        for (int index = 0; index < expectedProfile.Length; index++)
            if (words[checked((int)profile + index)] != expectedProfile[index]) throw new ArgumentException("Unsupported dynamics profile word.");
        checkpoint?.Invoke("ValidatedProfile");
        var sources = TectonicInfluenceSources.FromBoundaries(grid,
            Enumerable.Range(0, checked((int)words[11])).Select(index => TectonicData.ReadBoundary(words, grid, index)));
        checkpoint?.Invoke("ValidationSources");
        var distances = TectonicBoundaryDistances.Build(sources);
        checkpoint?.Invoke("ValidationDistances");
        var expected = TectonicInfluenceFields.Build(sources, policy);
        expected.Validate(sources, distances);
        checkpoint?.Invoke("ValidationInfluence");
        float[] potential = new float[grid.CellCount];
        for (int cell = 0; cell < grid.CellCount; cell++)
        {
            var i = ReadInfluence(words, cell); var e = expected[cell]; var m = ReadMantle(words, cell);
            if (i.DistanceToBoundary != distances[cell] || Bits(i.Compression) != Bits(e.Compression) || Bits(i.Extension) != Bits(e.Extension) || Bits(i.Shear) != Bits(e.Shear))
                throw new ArgumentException("Stored Influence differs from complete frozen-policy recomputation.");
            Check(m.Potential, 1); Check(m.FlowX, MathF.BitIncrement(12)); Check(m.FlowY, MathF.BitIncrement(12)); Check(m.SignedVertical, MathF.BitIncrement(12));
            potential[cell] = m.Potential;
        }
        var authoritative = MantlePotentialField.FromValues(potential);
        checkpoint?.Invoke("ValidationPotential");
        var flows = MantleConvectionField.Build(grid, authoritative); flows.Validate(grid);
        checkpoint?.Invoke("ValidationMantle");
        for (int cell = 0; cell < grid.CellCount; cell++)
        {
            var stored = ReadMantle(words, cell); var reference = flows[cell];
            if (Bits(stored.FlowX) != Bits(reference.FlowX) || Bits(stored.FlowY) != Bits(reference.FlowY) || Bits(stored.SignedVertical) != Bits(reference.SignedVertical))
                throw new ArgumentException("Stored Mantle differs from canonical potential-to-flux reconstruction.");
        }
    }

    private static void Check(float value, float bound)
    {
        if (!float.IsFinite(value) || Math.Abs(value) > bound || Bits(value) == 0x80000000)
            throw new ArgumentException("Nonfinite, noncanonical or out-of-bound Mantle word.");
    }
}

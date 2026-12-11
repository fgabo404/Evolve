// Observes existing private production methods through isolated in-memory IL copies with diagnostic callbacks.
// Never patches a production assembly or changes arithmetic/branches; every traced result is checked against CORE output.
using System.Reflection;
using System.Reflection.Emit;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

namespace Evolve.WorldGeneration.Landmass.Checks;

internal sealed record NucleusObservation(int Attempt, int Fallbacks, int MinimumSpacing, double MaximumExtent,
    int RequiredSpacing, double AllowedExtent, int[] CellIds, bool Violates);
internal sealed class LandmassProbeResult
{
    public int Attempts { get; set; }
    public int IslandCalls { get; set; }
    public int IslandRecoveries { get; set; }
    public bool Residual { get; set; }
    public int ResidualCells { get; set; }
    public int BestPrivateCells { get; set; }
    public int Target { get; set; }
    public List<NucleusObservation> Nuclei { get; } = [];
    public List<object> Candidates { get; } = [];
    public string Error { get; set; } = "";
    internal LayerData<int>? Output;
    internal int CurrentIslandCalls;
    internal int Fallbacks;
}

internal static class LandmassFinalProbe
{
    private const BindingFlags All = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;
    private delegate LayerData<int> PangeaRun(PangeaGenerator target, HexGridData grid, TectonicData tectonics, DeterministicStageRandom random);
    private delegate LayerData<int> ContinentsRun(ContinentsGenerator target, HexGridData grid, TectonicData tectonics, DeterministicStageRandom random);
    private delegate LayerData<int> ArchipelagosRun(ArchipelagosGenerator target, HexGridData grid, TectonicData tectonics, DeterministicStageRandom random);
    private delegate bool[]? AssembleRun(PangeaGenerator target, HexGridData grid, TectonicData tectonics, DeterministicStageRandom random);
    private delegate int[] NucleiRun(PangeaGenerator target, HexGridData grid, TectonicData tectonics, bool[] regions, double[] favor, double[] noise, int count, DeterministicStageRandom random);
    private static LandmassProbeResult current = new();
    private static HexGridData currentGrid = null!;
    internal static bool DetailedContinents;
    private static readonly MethodInfo IslandMethod = Method(typeof(PangeaGenerator), "GrowIslands");
    private static readonly NucleiRun Select = (NucleiRun)Clone(Method(typeof(PangeaGenerator), "SelectNuclei"), (il, member) =>
    { if (member.Name == "get_SeedCellId") il.Emit(OpCodes.Call, Method(typeof(LandmassFinalProbe), nameof(Fallback))); }).CreateDelegate(typeof(NucleiRun));
    private static readonly AssembleRun Assemble = (AssembleRun)Clone(Method(typeof(PangeaGenerator), "Assemble"), replace: member => member.Name switch
    { "SelectNuclei" => Method(typeof(LandmassFinalProbe), nameof(ObserveNuclei)), "GrowIslands" => Method(typeof(LandmassFinalProbe), nameof(ObserveIslands)), _ => member }).CreateDelegate(typeof(AssembleRun));
    private static readonly PangeaRun Pangea = (PangeaRun)Clone(Method(typeof(PangeaGenerator), "Generate"), replace: member => member.Name == "Assemble" ? Method(typeof(LandmassFinalProbe), nameof(ObserveAssembly)) : member).CreateDelegate(typeof(PangeaRun));
    private static readonly ContinentsRun Continents = (ContinentsRun)Clone(Method(typeof(ContinentsGenerator), "Generate"), after: (il, member) =>
    { if (member.Name == "Assemble") { il.Emit(OpCodes.Dup); il.Emit(OpCodes.Call, Method(typeof(LandmassFinalProbe), nameof(ObserveContinents))); } }).CreateDelegate(typeof(ContinentsRun));
    private static readonly ArchipelagosRun Archipelagos = (ArchipelagosRun)Clone(Method(typeof(ArchipelagosGenerator), "Generate"), before: (il, member) =>
    { if (member.Name == "RecoverResidual") il.Emit(OpCodes.Call, Method(typeof(LandmassFinalProbe), nameof(Residual))); }, after: (il, member) =>
    {
        if (member.Name == "Build") { il.Emit(OpCodes.Dup); il.Emit(OpCodes.Call, Method(typeof(LandmassFinalProbe), nameof(ObserveArchipelagos))); }
        if (member.Name == "ReadSeeds") { il.Emit(OpCodes.Dup); il.Emit(OpCodes.Box, member.ReturnType); il.Emit(OpCodes.Call, Method(typeof(LandmassFinalProbe), nameof(ObserveSeeds))); }
    }).CreateDelegate(typeof(ArchipelagosRun));

    internal static LandmassProbeResult Trace(Evolve.Definitions.WorldGeneration.WorldType type, HexGridData grid, TectonicData tectonics, ulong seed)
    {
        current = new();
        currentGrid = grid;
        try
        {
            current.Output = type switch
            {
                Evolve.Definitions.WorldGeneration.WorldType.Pangea => Pangea(new(), grid, tectonics, new(seed)),
                Evolve.Definitions.WorldGeneration.WorldType.Continents => Continents(new(), grid, tectonics, new(seed)),
                Evolve.Definitions.WorldGeneration.WorldType.Archipelagos => Archipelagos(new(), grid, tectonics, new(seed)),
                _ => throw new ArgumentOutOfRangeException(nameof(type))
            };
            if (current.Residual) current.ResidualCells = LandmassData.FromLayerData(current.Output, grid).LandCellCount - current.BestPrivateCells;
        }
        catch (Exception exception) { current.Error = exception.GetType().Name + ": " + exception.Message; }
        return current;
    }

    // Deliberately force the existing private fallback with a test-only one-sample profile.
    // This is not a geographic matrix case and never supplies a result to the game's production pipeline.
    internal static object VerifyFallbackCounter(HexGridData grid, TectonicData tectonics)
    {
        var target = new PangeaGenerator(new PangeaProfile { NucleusSamples = 1 });
        var regions = new bool[tectonics.PlateCount]; regions[0] = true;
        var favor = new double[grid.CellCount]; var noise = new double[grid.CellCount];
        current = new();
        int[] observed = ObserveNuclei(target, grid, tectonics, regions, favor, noise, 6, new(0));
        int[] actual = (int[])Method(typeof(PangeaGenerator), "SelectNuclei").Invoke(target, [grid, tectonics, regions, favor, noise, 6, new DeterministicStageRandom(0)])!;
        if (!actual.SequenceEqual(observed) || current.Fallbacks <= 0 || !current.Nuclei.Single().Violates)
            throw new InvalidOperationException("Forced-fallback instrumentation self-test failed.");
        return new { Fixture = "Test-only NucleusSamples=1; six selections; only plate 0 enabled", ExactOriginalResult = true,
            Fallbacks = current.Fallbacks, Observation = current.Nuclei.Single() };
    }

    private static void Fallback() => current.Fallbacks++;
    private static void Residual() => current.Residual = true;
    private static void ObserveSeeds(object seeds) => current.Target = (int)seeds.GetType().GetField("Item3")!.GetValue(seeds)!;
    private static bool[]? ObserveAssembly(PangeaGenerator target, HexGridData grid, TectonicData tectonics, DeterministicStageRandom random)
    {
        current.Attempts++; current.CurrentIslandCalls = 0;
        var result = Assemble(target, grid, tectonics, random);
        current.Candidates.Add(new { Attempt = current.Attempts, LandCells = result?.Count(value => value), IslandCalls = current.CurrentIslandCalls,
            Reason = result is null ? "Production initial assembly or bounded island recovery rejected." : "Production private assembly returned; original Generate checks the distribution." });
        return result;
    }
    private static bool[]? ObserveIslands(PangeaGenerator target, HexGridData grid, bool[] mainland, double[] favor, double[] noise,
        double[] cost, int budget, DeterministicStageRandom random, ulong salt, ulong[] words)
    {
        current.IslandCalls++; if (++current.CurrentIslandCalls > 1) current.IslandRecoveries++;
        try { return (bool[]?)IslandMethod.Invoke(target, [grid, mainland, favor, noise, cost, budget, random, salt, words]); }
        catch (TargetInvocationException exception) { throw exception.InnerException!; }
    }
    private static int[] ObserveNuclei(PangeaGenerator target, HexGridData grid, TectonicData tectonics, bool[] regions,
        double[] favor, double[] noise, int count, DeterministicStageRandom random)
    {
        int before = current.Fallbacks;
        int[] cells = Select(target, grid, tectonics, regions, favor, noise, count, random);
        var profile = new PangeaProfile(); int minimum = int.MaxValue, maximum = 0;
        for (int i = 0; i < cells.Length; i++)
        { maximum = Math.Max(maximum, grid.GetDistance(cells[0], cells[i])); for (int j = 0; j < i; j++) minimum = Math.Min(minimum, grid.GetDistance(cells[i], cells[j])); }
        int required = Math.Max(3, (int)(grid.Rows * profile.MinimumNucleusSpacing)); double allowed = grid.Rows * profile.MaximumNucleusExtent;
        current.Nuclei.Add(new(current.Attempts, current.Fallbacks - before, minimum, maximum / (double)grid.Rows,
            required, profile.MaximumNucleusExtent, cells, minimum < required || maximum > allowed));
        return cells;
    }
    private static void ObserveContinents(object? assembly)
    {
        current.Attempts++;
        if (assembly is null) { current.Candidates.Add(new { Attempt = current.Attempts, Reason = "Production nucleus placement or initial assembly rejected." }); return; }
        bool[] land = (bool[])Property(assembly, "Land"); int[][] nuclei = (int[][])Property(assembly, "Nuclei");
        if (DetailedContinents)
        {
            int[] labels = LandmassFinalOracle.Label(currentGrid, land); int[] areas = labels.Where(id => id > 0).GroupBy(id => id).Select(group => group.Count()).OrderDescending().ToArray();
            var policy = new ContinentsProfile(); int cells = areas.Sum(), cutoff = (int)Math.Ceiling(cells * policy.MinimumContinentShare);
            int main = areas.Count(area => area >= cutoff), secondaryCount = areas.Length - main, secondaryCells = areas.Where(area => area < cutoff).Sum();
            var reasons = new List<string>();
            if (cells < Math.Ceiling(currentGrid.CellCount * policy.MinimumLandFraction) || cells > Math.Floor(currentGrid.CellCount * policy.MaximumLandFraction)) reasons.Add("Coverage outside default approved bounds.");
            if (main < policy.MinimumContinents || main > policy.MaximumContinents) reasons.Add("Main component count outside default approved bounds.");
            if (secondaryCount > policy.MaximumIslands) reasons.Add("Too many secondary islands.");
            if (secondaryCells > policy.MaximumIslandShare * cells) reasons.Add("Secondary land share exceeds approved bound.");
            current.Candidates.Add(new { Attempt = current.Attempts, LandCells = cells, InitialGroups = nuclei.Length, MainComponents = main,
                SecondaryComponents = secondaryCount, SecondaryCells = secondaryCells, Areas = areas, Reasons = reasons,
                FinalNucleusComponents = nuclei.Select(group => group.Select(cell => labels[cell]).Distinct().ToArray()).ToArray() });
            return;
        }
        current.Candidates.Add(new { Attempt = current.Attempts, LandCells = land.Count(value => value), InitialGroups = nuclei.Length,
            Reason = "Production private assembly returned; original Generate checks main/island quotas." });
    }
    private static void ObserveArchipelagos(object candidate)
    {
        current.Attempts++; int cells = (int)Property(candidate, "Actual"); current.BestPrivateCells = Math.Max(current.BestPrivateCells, cells);
        current.Candidates.Add(new { Attempt = current.Attempts, LandCells = cells, Reason = "Original Generate checks coverage before returning or invoking residual recovery." });
    }
    private static object Property(object target, string name) => target.GetType().GetProperty(name, All)!.GetValue(target)!;
    private static MethodInfo Method(Type type, string name) => type.GetMethod(name, All) ?? throw new MissingMethodException(type.FullName, name);

    // This narrowly scoped copier supports only the actual exception-free methods observed above.
    // Unsupported IL fails the diagnostic rather than silently dropping instructions or changing a generator.
    private sealed record Instruction(int Offset, OpCode OpCode, object? Operand);
    private static DynamicMethod Clone(MethodInfo original, Action<ILGenerator, MethodInfo>? before = null,
        Action<ILGenerator, MethodInfo>? after = null, Func<MethodInfo, MethodInfo>? replace = null)
    {
        var body = original.GetMethodBody()!;
        if (body.ExceptionHandlingClauses.Count != 0) throw new NotSupportedException("Probe requires an exception-free source method.");
        var result = new DynamicMethod("Observe_" + original.Name, original.ReturnType,
            new[] { original.DeclaringType! }.Concat(original.GetParameters().Select(parameter => parameter.ParameterType)).ToArray(), original.Module, true);
        result.InitLocals = body.InitLocals;
        var il = result.GetILGenerator(); foreach (var local in body.LocalVariables) il.DeclareLocal(local.LocalType, local.IsPinned);
        var opcodes = typeof(OpCodes).GetFields().Where(field => field.FieldType == typeof(OpCode)).Select(field => (OpCode)field.GetValue(null)!).ToDictionary(op => unchecked((ushort)op.Value));
        byte[] bytes = body.GetILAsByteArray()!; var instructions = new List<Instruction>();
        using var reader = new BinaryReader(new MemoryStream(bytes));
        while (reader.BaseStream.Position < bytes.Length)
        {
            int offset = (int)reader.BaseStream.Position; ushort value = reader.ReadByte(); if (value == 0xFE) value = (ushort)(0xFE00 | reader.ReadByte());
            var op = opcodes[value]; object? operand = op.OperandType switch
            {
                OperandType.InlineNone => null,
                OperandType.ShortInlineI => reader.ReadSByte(), OperandType.InlineI => reader.ReadInt32(), OperandType.InlineI8 => reader.ReadInt64(),
                OperandType.ShortInlineR => reader.ReadSingle(), OperandType.InlineR => reader.ReadDouble(),
                OperandType.ShortInlineVar => reader.ReadByte(), OperandType.InlineVar => reader.ReadInt16(),
                OperandType.ShortInlineBrTarget => ShortBranch(reader), OperandType.InlineBrTarget => LongBranch(reader),
                OperandType.InlineSwitch => Switch(reader),
                OperandType.InlineString => original.Module.ResolveString(reader.ReadInt32()),
                OperandType.InlineField => original.Module.ResolveField(reader.ReadInt32()),
                OperandType.InlineType => original.Module.ResolveType(reader.ReadInt32()),
                OperandType.InlineMethod => original.Module.ResolveMethod(reader.ReadInt32()),
                OperandType.InlineTok => original.Module.ResolveMember(reader.ReadInt32()),
                _ => throw new NotSupportedException("Unsupported diagnostic IL operand: " + op.OperandType)
            };
            instructions.Add(new(offset, op, operand));
        }
        var labels = instructions.Select(item => item.Offset).Append(bytes.Length).ToDictionary(offset => offset, _ => il.DefineLabel());
        foreach (var item in instructions)
        {
            il.MarkLabel(labels[item.Offset]); var op = item.OpCode;
            if (item.Operand is MethodInfo method) before?.Invoke(il, method);
            switch (op.OperandType)
            {
                case OperandType.InlineNone: il.Emit(op); break;
                // Widen short branches because callbacks may make the copied body longer.
                case OperandType.ShortInlineBrTarget:
                    var wide = opcodes.Values.Single(candidate => candidate.Name == op.Name![..^2]); il.Emit(wide, labels[(int)item.Operand!]); break;
                case OperandType.InlineBrTarget: il.Emit(op, labels[(int)item.Operand!]); break;
                case OperandType.InlineSwitch: il.Emit(op, ((int[])item.Operand!).Select(offset => labels[offset]).ToArray()); break;
                default:
                    switch (item.Operand)
                    {
                        case MethodInfo target: il.Emit(op, replace?.Invoke(target) ?? target); break;
                        case ConstructorInfo target: il.Emit(op, target); break;
                        case FieldInfo target: il.Emit(op, target); break;
                        case Type target: il.Emit(op, target); break;
                        case string target: il.Emit(op, target); break;
                        case int target: il.Emit(op, target); break;
                        case long target: il.Emit(op, target); break;
                        case byte target: il.Emit(op, target); break;
                        case sbyte target: il.Emit(op, target); break;
                        case short target: il.Emit(op, target); break;
                        case float target: il.Emit(op, target); break;
                        case double target: il.Emit(op, target); break;
                        default: throw new NotSupportedException("Unsupported resolved diagnostic operand.");
                    }
                    break;
            }
            if (item.Operand is MethodInfo called) after?.Invoke(il, called);
        }
        il.MarkLabel(labels[bytes.Length]); return result;
    }
    private static int ShortBranch(BinaryReader reader) { int distance = reader.ReadSByte(); return (int)reader.BaseStream.Position + distance; }
    private static int LongBranch(BinaryReader reader) { int distance = reader.ReadInt32(); return (int)reader.BaseStream.Position + distance; }
    private static int[] Switch(BinaryReader reader)
    { int count = reader.ReadInt32(); int end = checked((int)reader.BaseStream.Position + count * 4); return Enumerable.Range(0, count).Select(_ => end + reader.ReadInt32()).ToArray(); }
}

// Runs headless checks over actual Landmass contracts and the unchanged generation orchestrator.
// Returns a failing process status for any contract regression without loading graphics or exporting fixtures.
namespace Evolve.WorldGeneration.Landmass.Checks;

internal static class LandmassCheckEntryPoint
{
    private static int Main(string[] args)
    {
        if (args.Length != 0)
        {
            if (args.Length != 2 || args[0] != "--report")
            { Console.Error.WriteLine("Usage: [--report <new-directory>]"); return 2; }
            if (Directory.Exists(args[1])) { Console.Error.WriteLine("Report destination must not already exist."); return 2; }
            PangeaGenerationChecks.ReportDirectory = Path.GetFullPath(args[1]);
        }
        int failures = 0;
        var checks = LandmassContractChecks.All.Concat(PangeaGenerationChecks.All).Concat(ContinentsGenerationChecks.All).Concat(ArchipelagosGenerationChecks.All).ToArray();
        foreach (var (name, check) in checks)
        {
            try { check(); Console.WriteLine($"PASS WG-02 {name}"); }
            catch (Exception exception) { failures++; Console.Error.WriteLine($"FAIL WG-02 {name}: {exception}"); }
        }
        PangeaGenerationChecks.WriteReports();
        ContinentsGenerationChecks.WriteReports();
        ArchipelagosGenerationChecks.WriteReports();
        Console.WriteLine($"WG-02: {checks.Length - failures}/{checks.Length} checks passed.");
        return failures == 0 ? 0 : 1;
    }
}

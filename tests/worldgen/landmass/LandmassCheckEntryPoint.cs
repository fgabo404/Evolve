// Runs headless Landmass regression groups and optional WG-02-D diagnostic modes through actual production contracts.
// Never loads graphics or publishes diagnostic candidates; records explicit process statuses and structured evidence.
namespace Evolve.WorldGeneration.Landmass.Checks;

internal static class LandmassCheckEntryPoint
{
    private static int Main(string[] args)
    {
        if (args.Length > 0 && args[0] == "--final-validation")
            return LandmassFinalValidation.Run(args.Skip(1).ToArray());
        if (args.Length == 2 && args[0] == "--final-observations")
            return LandmassFinalObservations.Run(args[1]);
        if (args.Length == 3 && args[0] == "--final-rejections")
            return LandmassFinalObservations.Rejections(args[1], args[2]);
        if (args.Length != 0)
        {
            if (args.Length != 2 || args[0] != "--report")
            { Console.Error.WriteLine("Usage: [--report <new-directory>] | --final-validation <new-directory> [--smoke] | --final-observations <new-directory> | --final-rejections <matrix-directory> <new-directory>"); return 2; }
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

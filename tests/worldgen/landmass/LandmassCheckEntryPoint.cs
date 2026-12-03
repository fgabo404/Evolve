// Runs headless checks over actual Landmass contracts and the unchanged generation orchestrator.
// Returns a failing process status for any contract regression without loading graphics or exporting fixtures.
namespace Evolve.WorldGeneration.Landmass.Checks;

internal static class LandmassCheckEntryPoint
{
    private static int Main()
    {
        int failures = 0;
        foreach (var (name, check) in LandmassContractChecks.All)
        {
            try { check(); Console.WriteLine($"PASS WG-02-A {name}"); }
            catch (Exception exception) { failures++; Console.Error.WriteLine($"FAIL WG-02-A {name}: {exception}"); }
        }
        Console.WriteLine($"WG-02-A: {LandmassContractChecks.All.Length - failures}/{LandmassContractChecks.All.Length} checks passed.");
        return failures == 0 ? 0 : 1;
    }
}

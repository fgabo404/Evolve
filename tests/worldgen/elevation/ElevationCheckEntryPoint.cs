// Runs headless Elevation architecture checks over production contracts and test-only candidate executors.
// Reports each A01-A13 result; A14 regressions and A15 solution builds remain explicit separate commands.
namespace Evolve.WorldGeneration.Elevation.Checks;

internal static class ElevationCheckEntryPoint
{
    private static int Main()
    {
        (string Name, Action Check)[] checks =
        [
            ("A01 immutable storage and defensive ownership", ElevationContractChecks.Immutable),
            ("A02 exhaustive canonical range and exact header", ElevationContractChecks.Range),
            ("A03 all ocean cells are exactly zero", ElevationContractChecks.Oceans),
            ("A04 all land cells are within 1-99", ElevationContractChecks.Land),
            ("A05 canonical identities and all Grid sizes", ElevationContractChecks.Identity),
            ("A06 malformed and incompatible data rejected", ElevationContractChecks.Malformed),
            ("A07 complete actual prerequisites required", ElevationContractChecks.Prerequisites),
            ("A08 previous real publications remain unchanged", ElevationContractChecks.Preservation),
            ("A09 checked atomic publication, failure and retry", ElevationContractChecks.Atomic),
            ("A10 suffix invalidation, reconstruction and history", ElevationContractChecks.Rebuild),
            ("A11 isolated stable process domains", ElevationContractChecks.RandomDomains),
            ("A12 synthetic presentation and existing cylindrical navigation", ElevationContractChecks.Presentation),
            ("A13 production executor cannot publish provisional heights", ElevationContractChecks.Unavailable)
        ];
        int failures = 0;
        foreach (var (name, check) in checks)
        {
            try { check(); Console.WriteLine($"PASS {name}"); }
            catch (Exception exception) { failures++; Console.Error.WriteLine($"FAIL {name}: {exception}"); }
        }
        Console.WriteLine($"Elevation WG-03-A: {checks.Length - failures}/{checks.Length} groups passed.");
        return failures == 0 ? 0 : 1;
    }
}

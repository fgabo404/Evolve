// Runs headless Elevation architecture checks over production contracts and test-only candidate executors.
// Reports A, B1 and B2 groups; permanent regressions and solution builds remain explicit separate commands.
namespace Evolve.WorldGeneration.Elevation.Checks;

internal static class ElevationCheckEntryPoint
{
    private static int Main(string[] args)
    {
        if (args.Length == 2 && args[0] is "--diagnostics" or "--regional-diagnostics")
        {
            // Diagnostic exports stay under ignored output; run this command from the repository root.
            string target = Path.GetFullPath(args[1]);
            string output = Path.GetFullPath("output") + Path.DirectorySeparatorChar;
            if (!target.StartsWith(output, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Diagnostic exports require a subdirectory of repository output/.");
            if (args[0] == "--diagnostics") ContinentalGeometryChecks.DiagnosticDirectory = target;
            else ContinentalBaseChecks.DiagnosticDirectory = target;
        }
        else if (args.Length != 0) throw new ArgumentException("Use no arguments, --diagnostics <output-directory> or --regional-diagnostics <output-directory>.");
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
            ("A13 production executor cannot publish provisional heights", ElevationContractChecks.Unavailable),
            ("B1-01 exact independent per-cell oracle", ContinentalGeometryChecks.ExactOracle),
            ("B1-02 every real coastal land cell has distance zero", ContinentalGeometryChecks.Coasts),
            ("B1-03 ocean sentinel", ContinentalGeometryChecks.Oceans),
            ("B1-04 shortest-path recurrence", ContinentalGeometryChecks.ShortestPaths),
            ("B1-05 cylindrical seam and translation", ContinentalGeometryChecks.Seam),
            ("B1-06 no fictitious polar coastline", ContinentalGeometryChecks.Poles),
            ("B1-07 canonical separated components", ContinentalGeometryChecks.Components),
            ("B1-08 independent component statistics", ContinentalGeometryChecks.Statistics),
            ("B1-09 single, narrow, irregular, coastless and invalid inputs", ContinentalGeometryChecks.EdgeCases),
            ("B1-10 comparable relative resolution", ContinentalGeometryChecks.RelativeScale),
            ("B1-11 deterministic immutable private geometry", ContinentalGeometryChecks.Immutable),
            ("B1-12/B1-13/B1-14 real 27-world matrix, preservation and unavailability", ContinentalGeometryChecks.ProductiveMatrix),
            ("B2-01 defensive histogram ownership and retained-source mutation", ContinentalBaseChecks.DefensiveHistogram),
            ("B2-02 complete immutable provisional world-type profiles", ContinentalBaseChecks.Profiles),
            ("B2-03 exclusive ELVBASE1 seed policy and domain isolation", ContinentalBaseChecks.Domain),
            ("B2-04 exact replay, seed variation and immutable doubles", ContinentalBaseChecks.Determinism),
            ("B2-05 periodic values and smooth seam sampling", ContinentalBaseChecks.Periodicity),
            ("B2-06 bounded open poles and real center sampling", ContinentalBaseChecks.Poles),
            ("B2-07 finite land interval, zero ocean and invalid inputs", ContinentalBaseChecks.Range),
            ("B2-08 resolution-independent normalized regional sampling", ContinentalBaseChecks.Resolution),
            ("B2-09 preserved geography, identities and geometry", ContinentalBaseChecks.Geography),
            ("B2-10 singleton, narrow, irregular and seam components", ContinentalBaseChecks.Shapes),
            ("B2-11 low interiors and high coasts beyond distance alone", ContinentalBaseChecks.NotDistanceOnly),
            ("B2-12 distinct profiles under identical controlled inputs", ContinentalBaseChecks.ProfileDifferences),
            ("B2-13/B2-14 real 27-world regional matrix and publication preservation", ContinentalBaseChecks.ProductiveMatrix)
        ];
        int failures = 0;
        foreach (var (name, check) in checks)
        {
            try { check(); Console.WriteLine($"PASS {name}"); }
            catch (Exception exception) { failures++; Console.Error.WriteLine($"FAIL {name}: {exception}"); }
        }
        Console.WriteLine($"Elevation WG-03-A/B1/B2: {checks.Length - failures}/{checks.Length} executable groups passed; B1/B2-15 require separate regressions/builds.");
        return failures == 0 ? 0 : 1;
    }
}

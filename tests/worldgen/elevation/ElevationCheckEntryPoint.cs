// Runs headless Elevation architecture checks over production contracts and test-only candidate executors.
// Reports historical contribution locks and complete atomic Elevation generation through the production CORE lifecycle.
namespace Evolve.WorldGeneration.Elevation.Checks;

internal static class ElevationCheckEntryPoint
{
    // Export commands may write evidence only inside the repository's ignored output tree.
    private static string CalibrationDirectory(string directory)
    {
        string full = Path.GetFullPath(directory), root = Path.GetFullPath("output") + Path.DirectorySeparatorChar;
        if (!full.StartsWith(root, StringComparison.OrdinalIgnoreCase)) throw new ArgumentException("Calibration exports require a child of output/.");
        return full;
    }
    private static int Main(string[] args)
    {
        if (args.Length == 4 && args[0] == "--coastal-profile")
        {
            try { CoastalOptimizationChecks.Profile(Enum.Parse<Evolve.Definitions.WorldGeneration.WorldType>(args[1]), Enum.Parse<Evolve.Definitions.WorldGeneration.MapSize>(args[2]), CalibrationDirectory(args[3])); return 0; }
            catch (Exception error) { Console.Error.WriteLine("FAIL coastal profile: " + error); return 1; }
        }
        if (args.Length == 3 && args[0] is "--coastal-freeze" or "--coastal-identity")
        {
            try { CoastalOptimizationChecks.Run(args[0], args[1], CalibrationDirectory(args[2])); return 0; }
            catch (Exception error) { Console.Error.WriteLine("FAIL coastal optimization identity: " + error); return 1; }
        }
        if (args.Length == 4 && args[0] == "--coastal-morphology")
        {
            try { CoastalMorphologyChecks.Run(args[1], args[2], CalibrationDirectory(args[3])); return 0; }
            catch (Exception error) { Console.Error.WriteLine("FAIL coastal morphology: " + error); return 1; }
        }
        if (args.Length == 2 && args[0] == "--coastal-performance")
        {
            try { CoastalTransitionChecks.MemoryAndPerformance(CalibrationDirectory(args[1])); return 0; }
            catch (Exception error) { Console.Error.WriteLine("FAIL coastal performance: " + error); return 1; }
        }
        if (args.SequenceEqual(new[] { "--coastal-controls" }))
        {
            try { CoastalTransitionChecks.Smoke(); return 0; }
            catch (Exception error) { Console.Error.WriteLine("FAIL coastal controls: " + error); return 1; }
        }
        if (args.Length == 3 && args[0] == "--coastal-matrix")
        {
            try { CoastalTransitionChecks.Matrix(args[1], CalibrationDirectory(args[2])); return 0; }
            catch (Exception error) { Console.Error.WriteLine("FAIL coastal matrix: " + error); return 1; }
        }
        if (args.SequenceEqual(new[] { "--mountain-snapshot-controls" }))
        {
            try { MountainSnapshotChecks.CensusControls(); MountainRobustnessChecks.Controls(); return 0; }
            catch (Exception error) { Console.Error.WriteLine("FAIL mountain snapshot controls: " + error); return 1; }
        }
        if (args.Length == 3 && args[0] is "--mountain-identity" or "--mountain-census")
        {
            try
            {
                if (args[0] == "--mountain-identity") MountainSnapshotChecks.Identity(CalibrationDirectory(args[1]), CalibrationDirectory(args[2]));
                else MountainSnapshotChecks.Census(CalibrationDirectory(args[1]), CalibrationDirectory(args[2]));
                return 0;
            }
            catch (Exception error) { Console.Error.WriteLine("FAIL mountain snapshot/census: " + error); return 1; }
        }
        if (args.Length == 3 && args[0] == "--mountain-adverse")
        {
            try { MountainRobustnessChecks.Adverse(CalibrationDirectory(args[1]), CalibrationDirectory(args[2])); return 0; }
            catch (Exception error) { Console.Error.WriteLine("FAIL mountain adverse follow-up: " + error); return 1; }
        }
        if (args.Length == 2 && args[0] == "--mountain-memory")
        {
            try { MountainRobustnessChecks.Memory(CalibrationDirectory(args[1])); return 0; }
            catch (Exception error) { Console.Error.WriteLine("FAIL mountain diagnostic memory: " + error); return 1; }
        }
        if (args.Length == 2 && args[0] == "--mountain-robustness")
        {
            try { MountainRobustnessChecks.Matrix(CalibrationDirectory(args[1])); return 0; }
            catch (Exception error) { Console.Error.WriteLine("FAIL mountain robustness: " + error); return 1; }
        }
        if (args.SequenceEqual(new[] { "--mountain-controls" }))
        {
            try { MountainRobustnessChecks.Controls(); return 0; }
            catch (Exception error) { Console.Error.WriteLine("FAIL mountain controls: " + error); return 1; }
        }
        if (args.Length == 2 && args[0] == "--exceptional-mountains")
        {
            try { ExceptionalMountainChecks.Matrix(CalibrationDirectory(args[1])); return 0; }
            catch (Exception error) { Console.Error.WriteLine("FAIL exceptional mountains: " + error); return 1; }
        }
        if(args.Length==4 && args[0] is "--elevation-performance" or "--mountain-performance")
        {
            try { ElevationPerformanceChecks.Run(Enum.Parse<Evolve.Definitions.WorldGeneration.WorldType>(args[1]),Enum.Parse<Evolve.Definitions.WorldGeneration.MapSize>(args[2]),CalibrationDirectory(args[3]),args[0]=="--mountain-performance");return 0; }
            catch(Exception error){Console.Error.WriteLine("FAIL F2 performance: "+error);return 1;}
        }
        if(args.Length==3&&args[0]=="--terrain-calibration")
        {
            try { TerrainCalibrationChecks.Run(args[1],CalibrationDirectory(args[2])); return 0; }
            catch(Exception error) { Console.Error.WriteLine("FAIL terrain calibration: "+error); return 1; }
        }
        if(args.Length==2&&args[0]=="--terrain-analytical")
        {
            try { TerrainAnalyticalChecks.Controls();TerrainAnalyticalChecks.Run(CalibrationDirectory(args[1]));return 0; }
            catch(Exception error) { Console.Error.WriteLine("FAIL analytical controls: "+error);return 1; }
        }
        if(args.Length==2 && args[0]=="--elevation-integration")
        {
            try { ElevationGenerationChecks.Matrix(CalibrationDirectory(args[1]));return 0; }
            catch(Exception error){Console.Error.WriteLine("FAIL E3 integration: "+error);return 1;}
        }
        if(args.Length==3 && args[0]=="--final-elevation")
        {
            try { ElevationFinalValidationChecks.Run(args[1],CalibrationDirectory(args[2]));return 0; }
            catch(Exception error){Console.Error.WriteLine("FAIL F1 validation: "+error);return 1;}
        }
        if(args.SequenceEqual(new[]{"--final-controls"}))
        {
            try {ElevationFinalValidationChecks.Controls();ElevationRegionCorrespondence.Controls();ElevationMorphologyMetrics.Controls();Console.WriteLine("PASS F1 payload/seed/region/gradient controls");return 0;}
            catch(Exception error){Console.Error.WriteLine("FAIL F1 controls: "+error);return 1;}
        }
        bool terrainOnly = args.Length == 1 && args[0] == "--terrain-detail-controls";
        bool terrainMatrixOnly = args.Length == 2 && args[0] == "--terrain-detail-only";
        if (args.Length == 2 && args[0] is "--terrain-detail" or "--terrain-detail-only")
        {
            TerrainDetailChecks.OutputDirectory = CalibrationDirectory(args[1]);
            args = [];
        }
        if (terrainOnly) args = [];
        if (args.Length == 2 && args[0] == "--register-relief-calibration")
        {
            TectonicCalibrationDiagnostics.Register(CalibrationDirectory(args[1]));
            return 0;
        }
        if (args.Length == 3 && args[0] == "--relief-calibration")
        {
            if (args[1] is not ("training" or "reserved")) throw new ArgumentException("Use training or reserved for diagnostic exports.");
            TectonicCalibrationChecks.Split = args[1];
            TectonicCalibrationChecks.DirectoryPath = CalibrationDirectory(args[2]);
            TectonicCalibrationChecks.Matrix();
            return 0;
        }
        if (args.Length == 1 && args[0] == "--relief-oracle") { TectonicOracleChecks.Controlled(); return 0; }
        if (args.Length == 2 && args[0] == "--mantle-adjustment")
        {
            TectonicCalibrationChecks.MantleDirectory = CalibrationDirectory(args[1]);
            args = [];
        }
        if (args.Length == 3 && args[0] == "--mantle-calibration" && args[1] is "training" or "reserved")
        {
            MantleCalibrationChecks.ExportDirectory = CalibrationDirectory(args[2]);
            MantleCalibrationChecks.CalibrationOnly = true;
            TectonicCalibrationChecks.Split = args[1];
            MantleCalibrationChecks.Controls();
            TectonicCalibrationChecks.Matrix();
            return 0;
        }
        if (args.Length == 2 && args[0] == "--mantle-consolidation")
        {
            MantleCalibrationChecks.ExportDirectory = CalibrationDirectory(args[1]);
            args = [];
        }
        bool reliefOnly = args.Length == 1 && args[0] == "--tectonic-relief-controls";
        bool consolidationOnly = args.Length == 1 && args[0] == "--consolidation-controls";
        bool laboratoryOnly = args.Length == 1 && args[0] == "--laboratory-equivalence";
        if (args.Length == 1 && args[0] == "--calibration-controls") ContinentalBaseCalibrationChecks.ControlsOnly = true;
        else if (args.Length == 2 && args[0] is "--diagnostics" or "--regional-diagnostics" or "--continental-calibration" or "--tectonic-relief-diagnostics")
        {
            // Diagnostic exports stay under ignored output; run this command from the repository root.
            string target = Path.GetFullPath(args[1]);
            string output = Path.GetFullPath("output") + Path.DirectorySeparatorChar;
            if (!target.StartsWith(output, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Diagnostic exports require a subdirectory of repository output/.");
            if (args[0] == "--diagnostics") ContinentalGeometryChecks.DiagnosticDirectory = target;
            else if (args[0] == "--regional-diagnostics") ContinentalBaseChecks.DiagnosticDirectory = target;
            else if (args[0] == "--tectonic-relief-diagnostics") TectonicReliefChecks.DiagnosticDirectory = target;
            else ContinentalBaseCalibrationChecks.DiagnosticDirectory = target;
        }
        else if (args.Length != 0 && !laboratoryOnly && !consolidationOnly && !reliefOnly) throw new ArgumentException("Use no arguments; --exceptional-mountains <output-directory>; --elevation-performance <WorldType> <MapSize> <output-directory>; --final-elevation historical|new|smoke <directory>; --final-controls; --elevation-integration <output-directory>; --terrain-calibration training|reserved <output-directory>; --terrain-analytical <output-directory>; --terrain-detail <output-directory>; --terrain-detail-only <output-directory>; --terrain-detail-controls; --mantle-consolidation <output-directory>; --mantle-calibration training|reserved <output-directory>; --mantle-adjustment <output-directory>; --relief-oracle; --relief-calibration training|reserved <output-directory>; --register-relief-calibration <output-directory>; --tectonic-relief-controls; --tectonic-relief-diagnostics <output-directory>; --consolidation-controls; --laboratory-equivalence; --calibration-controls; or --diagnostics/--regional-diagnostics/--continental-calibration <output-directory>.");
        (string Name, Action Check)[] checks =
        [
            ("HOTFIX-02-FIX02 complete maximum plateau census controls", MountainSnapshotChecks.CensusControls),
            ("HOTFIX-02-FIX01 quantized recovery, explicit reduction and integrity controls", MountainRobustnessChecks.Controls),
            ("HOTFIX-02 natural peaks, independent saddles and localized revision-2 composition", ExceptionalMountainChecks.Controls),
            ("COAST-01 controlled coastal protection and real revision-3 publications", CoastalTransitionChecks.Smoke),
            ("F1-01 complete frozen payloads and preregistered seeds", ElevationFinalValidationChecks.Controls),
            ("F1-02 exact region overlap, split, merge and seam controls", ElevationRegionCorrespondence.Controls),
            ("F1-03 near-zero gradient threshold controls", ElevationMorphologyMetrics.Controls),
            ("E3-01 selected profile and final quantization", ElevationGenerationChecks.Controls),
            ("E3-02 real atomic failure, retry and rebuild", ElevationGenerationChecks.Lifecycle),
            ("E2-01 complete negative controls and nine approved profiles", TerrainCalibrationChecks.Controls),
            ("E2-02 independent FFT and physical gradient controls", TerrainAnalyticalChecks.Controls),
            ("E1-01 immutable profiles, frequencies and exactly three isolated PRNG words", TerrainDetailChecks.ProfilesAndDomains),
            ("E1-02 independent synthetic morphology and deliberate faults", TerrainDetailChecks.ControlledAndFaults),
            ("E1-03 exact cohort identity, seam, poles and land-only neighbor roughness", TerrainDetailChecks.IdentityAndTopology),
            ("E1-04 independent 27-world terrain matrix and immutable upstream results", TerrainDetailChecks.Matrix),
            ("D2 gains, caps and independent fault controls", MantleCalibrationChecks.Controls),
            ("D1 signed response, limits and independent fault controls", MantleAdjustmentChecks.Controls),
            ("C2-02 independent controlled crossings and mutation detection", TectonicOracleChecks.Controlled),
            ("C2-01 independent 270-world calibration and C1 locks", TectonicCalibrationChecks.Matrix),
            ("C1-01 signed forcing, mixed channels and scale", TectonicReliefChecks.SignedKernel),
            ("C1-02 channel geometry, seam, poles and immutable sources", TectonicReliefChecks.GeometryAndTopology),
            ("C1-03 connected elongated compression belt", TectonicReliefChecks.ConnectedBelt),
            ("C1-04 axial periodic noise and ELVTECT1", TectonicReliefChecks.PeriodicNoiseAndDomains),
            ("C1-05 real 27-world matrix and preservation", TectonicReliefChecks.Matrix),
            ("B5-01/B5-02 exact selected coefficients and historical separation", ContinentalBaseConsolidationChecks.Profiles),
            ("B5-04/B5-06/B5-07 productive domain, geography and diagnostic samples", ContinentalBaseConsolidationChecks.DomainsAndSamples),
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
            ("A13 complete production execution and RealEarth unavailability", ElevationContractChecks.Availability),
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
            ("B2-13/B2-14 real 27-world regional matrix and publication preservation", ContinentalBaseChecks.ProductiveMatrix),
            ("B3-01 independent geographic, noise and complete composition oracle",ContinentalBaseCalibrationChecks.Composition),
            ("B3-02 isolated term/sign/scale/coefficient/clamp mutations",ContinentalBaseCalibrationChecks.Mutations),
            ("B3-03 accepted B2 baseline lock and productive selection",ContinentalBaseCalibrationChecks.Baseline),
            ("B3-04 valid immutable experimental profiles",ContinentalBaseCalibrationChecks.Profiles),
            ("B3-05 alternative order and ELVBASE1 isolation",ContinentalBaseCalibrationChecks.Isolation),
            ("B3-09 clipping, exact endpoints and connected saturation",ContinentalBaseCalibrationChecks.Saturation),
            ("B3-10 independent local envelopes, regions and statistics",ContinentalBaseCalibrationChecks.LocalMetrics),
            ("B3-11 horizontal continuity and open poles",ContinentalBaseCalibrationChecks.Topology),
            ("B3-12 comparable resolution-relative metrics and fields",ContinentalBaseCalibrationChecks.Resolution),
            ("B3-06/B3-07/B3-08/B3-13/B3-14 270 evaluations and immutable cohorts",ContinentalBaseCalibrationChecks.Matrix)
        ];
        if (terrainOnly || terrainMatrixOnly) checks = checks.Where(c => (c.Name.StartsWith("E1-", StringComparison.Ordinal) || c.Name.StartsWith("E2-", StringComparison.Ordinal)) && (!terrainOnly || !c.Name.StartsWith("E1-04", StringComparison.Ordinal))).ToArray();
        if (ContinentalBaseCalibrationChecks.ControlsOnly)
        {
            checks = checks.Where(c => c.Name.StartsWith("B3-", StringComparison.Ordinal) && !c.Name.StartsWith("B3-06", StringComparison.Ordinal)).ToArray();
            Console.WriteLine("Calibration controls only; the matrix and previous suites are not executed by this invocation.");
        }
        if (laboratoryOnly) checks = checks.Where(c => c.Name.StartsWith("B3-06", StringComparison.Ordinal)).ToArray();
        if (consolidationOnly)
        {
            checks = checks.Where(c => c.Name.StartsWith("B5-", StringComparison.Ordinal) || c.Name.StartsWith("B2-07", StringComparison.Ordinal)).ToArray();
            Console.WriteLine("Consolidation controls only; historical matrices and other groups are excluded.");
        }
        if (reliefOnly) checks = checks.Where(c => c.Name.StartsWith("C1-", StringComparison.Ordinal) && !c.Name.StartsWith("C1-05", StringComparison.Ordinal)).ToArray();
        int failures = 0;
        foreach (var (name, check) in checks)
        {
            try { check(); Console.WriteLine($"PASS {name}"); }
            catch (Exception exception) { failures++; Console.Error.WriteLine($"FAIL {name}: {exception}"); }
        }
        Console.WriteLine($"Elevation WG-03-A/B1/B2/B3/B5/C1/C2/C3/D1/D2/D3/E1/E2/E3: {checks.Length - failures}/{checks.Length} selected executable groups passed; B1/B2/B3-15 require separate regressions/builds.");
        return failures == 0 ? 0 : 1;
    }
}

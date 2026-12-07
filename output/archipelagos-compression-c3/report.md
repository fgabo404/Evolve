# Archipelagos: production integration of approved variant C

Delivery v0.0.64 on world-landmass, based on c1150750208df86f44814cff31471689a77edf08.
The owner approves the geographic design at intensity 1.80 and the Architect
reports a favorable assessment. Production integration is implemented, but
**technical acceptance is blocked: 28/30 worlds meet coverage**. No profile
recalibration, C4, branch merge or formal C3 acceptance is performed.

## Current integration and equivalence

Production contains only ArchipelagosGenerator, fixed ArchipelagosProfile,
ArchipelagosGrowthDeformation and ArchipelagosOceanTopology under
engine/worldgen/layers/landmass/archipelagos/. LandmassLayer dispatches the
existing WorldType; CORE retains all execution/publication/progress authority.
Laboratory enables the same executor and existing views without a new renderer.
No production reference points to output/. Diagnostics, ablations, hashes,
exporters and experimental alternatives remain outside production.

The exact approved growth, three seed draws, hierarchy, random-word skipping,
priority ordering, periodic noise, reciprocal edge factors, cap and topology
checks are preserved. Removed code collected diagnostics and hashed trials only;
it never chose cells. Fixed parameters: 20 primary nuclei, six children each,
primary share .30, cap .10 of sampled target, compression weight 16, Coastal
noise weight 2.5/fine mix .35/frequency 53, deformation 1.80, coverage .35-.40,
12 budget alternatives, 32 birth alternatives and existing seven budget fractions.
The centralized production profile retains all other approved values unchanged.

The [full-buffer comparator](integration/ProductionComparisonEntryPoint.cs)
executes the unchanged experimental implementation through reflection, with its
approved C settings, alongside actual LandmassLayer publication. Its
[thirty-case record](integration/results/comparison.csv) confirms:

- All fifteen approved C reference hashes match.
- All 28 published buffers are equal in every Int32 word, not just their masks/hash.
- Two expanded cases fail identically in the prototype; production publishes neither.
- All 34 Pangea FIX01 and 30 accepted Continents hashes remain unchanged.

The fixed matrix uses all three sizes and seeds -1560842622393740912, 0, 17,
-1, 42, Int64.MinValue, Int64.MaxValue, 1, 2 and 8675309. It is not adaptive.

| Size | Valid / evaluated | Mean RunNext ms, all cases | Mean allocated MB | Mean alternatives |
| --- | --- | --- | --- | --- |
| Small | 8/10 | 969.83 | 46.25 | 4.4 |
| Medium | 10/10 | 917.84 | 46.43 | 1.5 |
| Large | 10/10 | 2640.90 | 131.99 | 3.2 |

[Measurements](integration/results/measurements.csv) retain every success/failure.
Small/Int64.MinValue stops at 6,996/20,000 cells (34.98%, four below minimum),
prototype hash FC02219ED453C01C8F619FCE8A215B8CFB5D6E98E4A7DAAA272EF13D73115B62.
Small/8675309 stops at 6,981/20,000 (34.905%, nineteen below minimum),
prototype hash 868C66FFE0FF9652667603080A14D708E4307DC1877B9FBD77E5AA033D6062E3.
Both exhaust twelve alternatives. Their unpublished best masks are diagnostic
prototype results only; no invalid production buffer is returned. Deterministic
retry preserves the same failure and prior Grid/Tectonics; later stages stay pending.
No minimum relaxation, extra islands, post-growth repair or special seeds were added.

Independent public-neighbor BFS verifies canonical land/ocean components and
coasts across the seam. All 28 published worlds have zero enclosed non-polar
ocean perforations and respect the approved component cap. Compression enrichment
ranges 2.481071-2.725754. Island identity means the approved hierarchy/cap and
owner-approved design; these metrics do not establish physical geological realism.
Copied-array mutation, historical views and full replay after rebuilding pass.

Costs are one RunNext sample per case after prerequisites and a Small/42
Archipelagos warm-up, including CORE, candidate validation and timer allocation;
excluding comparison, independent BFS, hashing, replay and rendering. Managed
allocations are cumulative current-thread bytes, not peak/retained/native/GPU
memory. [Environment](integration/results/environment.json): .NET 10.0.13,
Windows 10.0.26300, X64, Intel family 6/model 154, 16 logical processors.
The fixed order and thirty cases limit performance/statistical generalization;
historical generator-only timings are not directly comparable.

## Native Laboratory and regression evidence

The [native reproducer](integration/native/ArchipelagosCaptureEntryPoint.cs)
uses the actual EvolveWindow.Run lifecycle, real production contexts and an
OpenGL FBO. Fifteen [captures](integration/native/captures/checks.json) cover
Small/Medium/Large with the original owner seed, land/ocean, components, coasts,
tectonics and scrolled selection/coverage. It verifies published reference
hashes, unchanged publication/buffer identities on view changes, zoom/pan,
canonical selection in repeated worlds, menu return and graphics disposal.
NVIDIA RTX 3050 Laptop GPU, OpenGL 3.3 / NVIDIA 592.00; all 15 captures PASS.
Representative PNGs were inspected. This is native programmatic evidence,
not manual pointer/keyboard/DPI acceptance or proof of physical GPU memory release.
Existing native/DPI/performance observations remain open.

- Landmass: 23/24 groups, exit 1. All 22 preceding groups and the new invalid-input
  group PASS. The expanded matrix group FAILS solely on the two stated coverage
  cases, after recording all thirty worlds. This gate is deliberately not hidden.
- Tectonics 38/38 PASS, including frozen R/M/Influence/Mantle, integrated schema and atomicity checks.
- Laboratory 35/35, menu 16/16, Grid V01-V06 PASS (1,160,000 geometry BFS and
  1,160,000 API BFS comparisons). Mantle audit PASS: fifteen original buffers,
  sixty bindings and 2,900,000 complete words; no reference regeneration.
- Evolve.sln Debug and Release: nine projects, zero warnings/errors. Game assembly
  informational version is v0.0.64 in both configurations.

## Reproduction and retention

Run from repository root, choosing NEW report destinations:

```powershell
dotnet build .\Evolve.sln --configuration Debug
dotnet build .\Evolve.sln --configuration Release
dotnet run --project .\tests\worldgen\landmass\Evolve.WorldGeneration.Landmass.Checks.csproj --configuration Release -- --report .\output\archipelagos-compression-c3\review-workspace-check\landmass
dotnet run --project .\output\archipelagos-compression-c3\integration\ProductionComparison.csproj --configuration Release -- .\output\archipelagos-compression-c3\review-workspace-check\comparison
dotnet run --project .\output\archipelagos-compression-c3\integration\native\ArchipelagosCapture.csproj --configuration Release -- .\output\archipelagos-compression-c3\review-workspace-check\native
Start-Process .\output\archipelagos-compression-c3\index.html
```

The first runner currently returns 1 for the documented coverage gate. The
comparator returns 0 for exact equivalence and correct failure atomicity, not
for geographic acceptance. The native capture runner requires a desktop/OpenGL
context. Existing Tectonics, Grid, Laboratory, menu and standalone Mantle audit
commands remain in their respective readmes. Executed regression/build commands
used Release --no-build --no-restore and builds --no-restore after restoration.
The comparator/native projects were restored and built separately.

The single Landmass roadmap records all observations and the owner-mandated
final cleanup after WG-02-D audit, validation and formal acceptance. Do not
remove output, phase-specific checks, reproducers or historical evidence yet.
Current evidence remains available for architectural review and subsequent audit;
coverage failures require explicit follow-up authorization. No automatic acceptance.

## Historical fine calibration (v0.0.63)

The following preserved report describes the calibration-only baseline before
owner selection/integration. Its former pending-selection statements are historical.

### Fine calibration record

Experimental work on world-landmass, v0.0.63, based on
f0c50f9c0bab4faa441674a6928781378302ca76. Production, VERSION, accepted
generators, CORE, Grid, Tectonics and LandmassData remain unchanged. No variant
is selected, integrated or submitted for independent audit.

## Isolated parameters and evaluation

Only DeformationStrength changes: reference Very-high 1.60; A 1.70 (+6.25%);
B 1.75 (+9.375%); C 1.80 (+12.5%). These are parameter changes, not measured
percentages of geographic fragmentation. [Exact profiles](calibration/profiles.json)
and [definitions](archipelagos/CalibrationProfiles.cs) are reproducible.
Coastal remains accessible for historical verification, not as a selected fine
calibration candidate.

Other profile settings and generator/helper implementations are byte-identical to
the base: compression cost 16, Coastal noise weight 2.5/fine mix .35, 20 parent
groups, six children each, independent unequal budgets, natural mergers,
component cap .10 of target land, coverage .35-.40 and twelve alternatives.
No extra nuclei, ocean barriers, post-growth cuts or seed-specific fixes were
introduced. Recovery was diagnosed, not changed.

The existing coherent metric uses warp amplitude rows*.045*s with periodic
frequencies 3/9; structural frequencies 5/13 with exp(2*s*field) clamped [.5,2.5];
compression-gradient tangent with secondary frequency-7 angular variation;
tensor eigenvalues exp(+/-.9*s); edge length clamped [.35,3.5]. Geometry/CellIds
are untouched. Reciprocal coefficients are built once per generation and reused
across budget alternatives (3,840,000 transient coefficient bytes on Large).
Epoch searches and incremental clearance preserve the existing optimization.

First nine cases: all three sizes with seeds -1560842622393740912, 17 and -1.
Then fifteen: the same sizes adding seeds 0 and 42. All 36 initial logical rows
match their full-evaluation repeats exactly, excluding time/allocation samples.

| Intensity | Initial valid | Full valid | Mean ms | Mean allocated MB | Mean attempts |
| --- | --- | --- | --- | --- | --- |
| 1.60 | 8/9 | 14/15 | 1003.53 | 68.59 | 2.47 |
| 1.70 | 8/9 | 14/15 | 1102.19 | 74.92 | 3.13 |
| 1.75 | 8/9 | 13/15 | 1343.09 | 89.26 | 4.00 |
| 1.80 | 9/9 | 15/15 | 1098.84 | 71.88 | 2.67 |

Complete outcomes, including failures: [metrics](calibration/metrics.csv),
[structures/budget trials](calibration/structure.json), [summary](alternatives.csv)
and [failed-candidate subset](unfavorable-trials.json). The latter is a convenience
JSON subset; structure.json retains the original full-precision serialization.

| Diagnostic mean over all fifteen, INCLUDING failures | 1.60 | 1.70 | 1.75 | 1.80 |
| --- | --- | --- | --- | --- |
| Compactness | .189683 | .191234 | .187911 | .191581 |
| Outline/hull ratio | 1.625882 | 1.630372 | 1.641046 | 1.631153 |
| Hull deficit | .369027 | .368436 | .371655 | .361643 |
| Thin-arm share | .008793 | .008390 | .008489 | .008873 |
| Land components | 35.33 | 34.87 | 35.93 | 34.47 |
| Components below eight cells | 4.60 | 4.40 | 3.93 | 4.00 |
| Largest component / land | .107433 | .106846 | .107253 | .106892 |
| One-cell strait proxy | 147.47 | 148.20 | 156.53 | 149.33 |
| Compression enrichment | 2.645529 | 2.642037 | 2.646505 | 2.642637 |
| Group purity | .515979 | .520539 | .512145 | .523605 |
| Accepted contacts | 79.20 | 79.73 | 77.67 | 80.47 |

For the thirteen worlds valid at ALL four intensities, relative to 1.60:
A compactness +0.67%, hull deficit +0.04%, thin arms -4.28%; B compactness
-1.59%, hull deficit +1.46%, thin arms -4.25%; C compactness +0.81%, hull
deficit -1.17%, thin arms +0.26%. This cohort excludes Medium/0 and Large/-1
only for matched morphology comparison; complete tables retain their failures.
No consistent approximately 10% improvement is demonstrated.

## Failures and bounded-budget diagnosis

| Case | Intensity | Coverage | Outcome |
| --- | --- | --- | --- |
| Medium/0 | 1.75 | 34.611111% | Failed, unpublished |
| Large/-1 | 1.60 | 34.256250% | Failed, unpublished; unchanged reference |
| Large/-1 | 1.70 | 34.213750% | Failed, unpublished |
| Large/-1 | 1.75 | 34.692500% | Failed, unpublished |

C reaches 35.147500% on Large/-1. This generic intensity result does not repair
the frozen 1.60 recovery mechanism.

[Original diagnosis](coverage-diagnostic.json): target 29,939 cells; result
27,405; required minimum 28,000; deficit 595; unspent target budget 2,534.
All 140 planned growths accepted some cells, but 28 accepted less than requested.
All twelve alternatives fail (31.448750%-34.256250%). Best-trial largest
component 2,990 respects cap 2,993. There are 21 prospective perforation
rejections and 2,980 union rejections, not a causal decomposition.

Source inspection confirms that rejected larger proposals try progressively
smaller budgets; unused family budget carries into remaining planned children.
After the last planned birth it can remain unspent: there is no final top-up
phase. The cap, prospective topology validator and bounded birth search constrain
completion. Counters do not isolate each constraint's contribution. No separate
recovery experiment was run: diagnosis was authorized as an alternative to
correction, preserving the reference results exactly.

## Interpretation and limitations

Technical recommendation: put 1.80 first in visual review because it alone meets
coverage for all fifteen cases; retain 1.60 as the exact architectural comparator.
This is not a final selection or integration recommendation. A and B are not
ready for integration because they fail coverage. C is eligible for visual
comparison, but fifteen passes do not establish broad seed robustness or the
requested morphological improvement.

Compression remains the structural guide; mean enrichment exceeds 2.64 in all
four profiles. Conditional ablations remove compression or deformation with the
same target and deterministic stream. Mean changed land/ocean cells respectively:
1.60 = 14,941.67 / 7,674.67; 1.70 = 15,097.87 / 7,899.60;
1.75 = 15,102 / 7,484.07; 1.80 = 15,307.20 / 7,683.
Their coverage is in structure.json. These prove sensitivity, not a causal
naturalness ranking; removing deformation also disables its prospective topology
guard, as in the unchanged experimental implementation.

All sixty deformed masks have zero enclosed ocean perforations under the
independent full-component measurement. The existing whole-proposal validator
rejects new closed ocean cycles before publication, allowing natural mergers and
a ring filled in the same proposal. No post-growth removal/fill occurs.

Metrics are proxies: area-weighted compactness, outline/hull and hull deficit
measure shape, not realism. Elongation includes each hexagon's area moment 5/24.
Thin arms count cells with at most two land neighbors in components >=64 cells.
Eroded cores use diagnostic erosion round(.015*rows), without changing geography.
Tiny fragments are components <8 cells. Strait cells touch two distinct land
components, not a full strait-width distribution. Ocean perforations exclude
the largest ocean and polar-contact water. More islands do not imply naturalness.
Per-island size distributions, concavities, contacts and unfavorable trials remain
available. Metric definitions are unchanged. Visual/geological approval is pending.

Timings are serial warmed generator-only samples per case/profile, including
budget alternatives, hashing and topology checks, excluding Grid/Tectonics,
measurement and PNG work. Cumulative current-thread managed bytes are not peak,
retained, GPU or native memory. [Environment](calibration/environment.json):
.NET 10.0.13, Windows 10.0.26300, X64, Intel family 6/model 154, 16 logical CPUs.
Fixed order, JIT/load and fifteen cases limit generalization. Compare current
samples only; historical wall times are different runs.

## Reproduction, references and verification

From repository root using .NET 10; choose NEW destinations:

```powershell
dotnet run --project .\output\archipelagos-compression-c3\CompressionExperiment.csproj --configuration Release -- .\output\archipelagos-compression-c3\review-workspace-check\initial --initial-nine --images --ablations
dotnet run --project .\output\archipelagos-compression-c3\CompressionExperiment.csproj --configuration Release -- .\output\archipelagos-compression-c3\review-workspace-check\full --images --ablations --metric-checks
dotnet run --project .\output\archipelagos-compression-c3\CompressionExperiment.csproj --configuration Release -- .\output\archipelagos-compression-c3\review-workspace-check\coastal --selected coastal
Start-Process .\output\archipelagos-compression-c3\index.html
```

Optional --case Small -1560842622393740912 narrows the run; --reference-only
checks the neutral historical profile. Run from the repository root for relative
reference paths. VerifyOptimization.ps1 and performance/ retain prior optimization
proof; original hierarchy source remains in Git 6c492b70354d623f86d0bfdb5be0007ec48c616a.
All previous Coastal/moderate/high plots and results remain available at
f0c50f9c0bab4faa441674a6928781378302ca76. No old generator copy is introduced.

- 60 deterministic candidate replays; 36 initial/full logical matches; fifteen
  Very-high hashes and all non-performance CSV fields unchanged.
- Fifteen Coastal hashes reproduced with --selected coastal alongside fifteen
  additional Very-high matches. Reference CSVs were not regenerated.
- Thirty existing Very-high/compression PNGs are byte-identical. Forty-five
  preceding alternative PNGs are replaced by A/B/C: one gallery, 75 current plots.
- All three Grid ring oracles, periodic sampling, positive reciprocal/seam
  coefficients and whole-proposal topology fixtures pass at all four intensities.
- Landmass 22/22; all 34 Pangea FIX01 and 30 Continents hashes match fresh reports.
  Tectonics 38/38; Laboratory 35/35; menu 16/16; Grid V01-V06 with 1,160,000
  geometry BFS and 1,160,000 API BFS comparisons pass.
- Mantle auditor: 15 original buffers, 60 bindings, 2,900,000 complete words pass.
- Evolve.sln Debug and Release: all nine projects, zero warnings/errors.

Executed: dotnet build Evolve.sln --configuration Debug and Release, each with
--no-restore; dotnet run --project for tests/worldgen/landmass,
tests/worldgen/tectonics, tests/worldgen/grid, tests/laboratory and tests/menu
checks in Release --no-build --no-restore. Landmass appended -- --report
output/archipelagos-compression-c3/fine-workspace-check/regressions/landmass.
The binary auditor used tests/worldgen/tectonics and the corresponding new
fine-workspace-check/regressions/mantle destination. Initial/full experiment
commands above used --no-restore/--no-build after compilation.

Temporary builds, duplicate initial/Coastal data and regression outputs are
retired after validation. Accepted Pangea/Continents/Laboratory evidence remains.
CPU plots were inspected; native GUI/GPU and owner visual approval are not
claimed. No recovery change, independent audit, C4 or integration is performed.

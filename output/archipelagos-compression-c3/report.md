# Archipelagos: structural fragmentation calibration

Experimental delivery on world-landmass, unchanged production v0.0.65,
baseline 191b834a188d4f4be62e02ecb13a283c8c278307. No production, permanent
tests, VERSION or frozen profiles are changed. No alternative is selected,
integrated, independently audited or formally accepted by this delivery.
Caribbean and Indonesian morphology are qualitative owner references; no
real-world dataset or physical-geology validation is used here.

## Method and exact alternatives

The isolated structural project copies the five v0.0.65 generator/profile partials
into its own namespace, linking the actual existing periodic noise, connectivity
and diagnostic raster code. Production execution remains the real LandmassLayer;
the experimental layer executes under the same existing CORE orchestrator and
consumes identical immutable real Grid/Tectonics inputs. The reference copy is
compared word-for-word with production in every case; all thirty production
SHA-256 values must match the preserved integration fixture.

All alternatives retain deformation 1.80, compression weight 16, twenty primary
roots, six planned children per family, twelve budget alternatives, 32 birth
alternatives, sampled 35-40% coverage target, component cap floor(.10*target),
positive coastal connected growth and prospective ocean validation. Every parent
CellId is checked equal across alternatives and located on an actual convergent
or mixed boundary with convergence >= .15 and positive compression. The same
deterministic stage seed and random draw order are used; no seed-specific rules,
new random islands, cuts, ocean rings or reserved corridors are added.

| Profile | Increment over previous row |
| --- | --- |
| reference | Exact production v0.0.65. |
| A | AnisotropyRetention=.88, DirectionalDecay=.12, AngularVariation=.10 rad. |
| B | A plus SegmentationWeight=.85. |
| C | B plus ShapeWeight=1; PrimaryBudgetShare=.27 instead of .30; BudgetWeightRange=2.7 instead of 3.0. |

[profiles.json](structural/results/profiles.json) records every constant, including
the two nine-world contribution controls. A reduces by 12% the excess of the
local metric eigenvalue ratio above isotropy: original parallel=exp(-.9*1.80),
across=1/parallel; new parallel=1/sqrt(1+.88*(1/parallel^2-1)), across reciprocal.
This is a metric-parameter change, not a claim of 12% less geographic elongation.
The physical tangent angle receives .10 times periodic intermediate-scale noise
(frequency 11, salt 0xA731). Longitudinal edge cost grows softly by
1+.12*max(0,L-1)^2, where L is absolute displacement along the birth's compression
tangent divided by sqrt(planned island budget * physical hex area).

B uses periodic wave=.7*noise(f6,0xB481)+.3*noise(f13,0xB482), sampled in the
existing warped coordinates. Let t=clamp(.5+.5*wave,0,1) and
c=sqrt(compression/maximumCompression): multiply cost by
1+.85*c*t*t*(3-2*t). This finite positive smooth factor is bounded by 1.85;
it softly separates arc segments without excluding any cell.

C evaluates the physical moments of the prospective connected component,
including all contacted components before a natural merger, with nearest-period
centroid translations. Hex intrinsic covariance is 5/24 on each axis (side=1).
With E=sqrt((majorVariance+5/24)/(minorVariance+5/24)),
D=4*sqrt(majorVariance+5/24)/sqrt(n*hexArea), ramp=1-exp(-n/24), set
excess=.12*max(0,E-2.4)^2+.08*max(0,D-1.8)^2 and multiply by
1+2*tanh(ramp*excess/2), bounded between 1 and 3. This is a soft frontier
heuristic, not a shape acceptance threshold or globally optimized shortest path;
queued priorities are not globally re-keyed after every growth. No circles or
uniform islands are imposed. The three percentage points removed from planned
primary budgets go to their existing children, with 10% less random budget range.

FIX01 retains its original bounded single coastal pass, only after all twelve
alternatives fail, from the best private candidate. Its original body is unchanged
and consumes each profile's prepared costs/deformation. The additional C moment
penalty applies to regular growth, not a second residual recovery heuristic.
Residual recovery may still fail atomically on untested seeds.

## Nine worlds, then thirty: actual results

The initial matrix contains Small/owner seed, Int64.MinValue and 8675309;
Medium and Large each use owner seed, 17 and -1. Owner seed is
-1560842622393740912. All 9/9 cases passed each profile before expansion.
All four profiles were expanded to the same thirty-world reference matrix:
Small/Medium/Large times owner seed, 0, 17, -1, 42, Int64.MinValue,
Int64.MaxValue, 1, 2, 8675309. No cases were filtered out or retried externally.

Major islands mean at least 1% of that world's land cells, a diagnostic cutoff
only. Primary outcome is area-weighted physical elongation among these islands,
then equally averaged across worlds. Reduction compares these world means,
not a pooled per-island percentile. The targeted 10-15% reduction is NOT achieved.

| Profile | Coverage valid | Major weighted E | Reduction | Improved/worse worlds | Mean world median E | Mean world P90 E | Mean ms | Allocated MB | Attempts | Recoveries |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| reference | 30/30 | 2.3726 | 0.00% | 0/0 | 2.12 | 3.47 | 699.9 | 73.84 | 3.03 | 2 |
| a | 30/30 | 2.3419 | 1.29% | 14/16 | 1.99 | 3.37 | 783.5 | 83.49 | 3.43 | 3 |
| b | 30/30 | 2.3003 | 3.05% | 18/12 | 2.03 | 3.28 | 741.0 | 76.44 | 3.23 | 2 |
| c | 30/30 | 2.3519 | 0.87% | 16/14 | 2.01 | 3.18 | 780.6 | 80.98 | 2.93 | 2 |

The medians/P90 above are averages of per-world all-island Type-7 quantiles,
not quantiles pooled across thirty worlds. Complete per-world and per-island
measurements, including size min/median/P90, are retained in
[metrics.csv](structural/results/metrics.csv) and
[components.json](structural/results/components.json).

| Profile | Mean islands | Tiny <8 cells | Diameter/sqrt(area), weighted | Mean major P90 E | Compactness | Hull deficit | Thin-chain P90 | Narrow ocean cells | Compression enrichment |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| reference | 35.47 | 3.80 | 2.121 | 3.211 | 0.1893 | 0.363 | 3.256 | 157.3 | 2.655 |
| a | 34.70 | 3.20 | 2.123 | 3.271 | 0.1871 | 0.370 | 3.660 | 160.9 | 2.644 |
| b | 34.60 | 3.23 | 2.092 | 3.231 | 0.1905 | 0.362 | 2.933 | 157.2 | 2.642 |
| c | 32.70 | 2.33 | 2.096 | 3.217 | 0.1959 | 0.354 | 2.881 | 160.1 | 2.637 |

Compression enrichment is mean compression over land divided by the whole map
mean. Its modest changes do not prove independent causal dominance; all parent
roots and compression cost weight remain unchanged, and morphology still needs
owner review. More islands or microislands are not treated as automatic success.

Controlled contributions on the identical initial nine worlds:

| Profile | Valid | Major weighted E mean |
| --- | --- | --- |
| reference | 9/9 | 2.452440 |
| a | 9/9 | 2.456691 |
| b | 9/9 | 2.400004 |
| c | 9/9 | 2.374820 |
| c-no-shape | 9/9 | 2.401189 |
| c-no-budget | 9/9 | 2.493145 |

c-no-shape retains C budget changes but disables its moment penalty;
c-no-budget retains the penalty but restores .30/3.0 budgets. Their full metrics
and hashes are in [contributions.csv](structural/results/contributions.csv).
A->B isolates segmentation; B->C combines shape and budgets, with these two
controls separating their conditional contributions. A's directional subterms
are evaluated as one package, not independently identified effects. Results
interact and cannot be added linearly. No extra comp/noise ablation is claimed.

Favorable and unfavorable examples are equally visible in the single gallery:

- Large/owner: C major E 2.072008 vs reference 2.573744, about 19.5% lower.
- Small/owner: B 2.656323 vs 2.193095, about 21.1% higher; C 2.428528, about 10.7% higher.
- Large/-1: C 2.766340 vs 2.395243, about 15.5% higher. A requires 137 residual cells.
- All profiles preserve valid coverage for both original Small FIX01 failures;
  actual alternatives/recovery counts remain visible for every case.

Preliminary architectural recommendation: retain production v0.0.65. B offers
the best modest mean major-island improvement (about 3%), with regressions in
twelve worlds and a slightly worse major P90 mean. C adds complexity without
consistently improving the primary outcome and yields fewer components. Submit
B and the visible adverse cases for owner visual comparison, not integration.
No definitive variant or quality acceptance is inferred from numeric coverage.

## Physical metrics, limitations and performance

Elongation uses covariance of actual full hex areas; adding 5/24 avoids singular
one-cell covariance. Each island is unwrapped after its largest empty longitude
gap. All sampled islands occupy less than half the cylindrical period and none
span all columns; fully wrapping shapes would require another interpretation.
Diameter is the exact farthest pair of vertices on the physical polygon hull,
divided by sqrt(physical area). Compactness=4*pi*area/perimeter^2. Hull deficit
is 1-area/hullArea; coast/hull perimeter ratio describes concavity indirectly.
Quantiles use linear Type-7 interpolation at (n-1)*q.

Thin-arm share counts cells of land degree <=2 only in components >=64 cells.
Thin-chain P90 measures simple induced chains in that subset, in physical edge
units. It is a proxy, not a full skeleton or prospective branch-length constraint.
Narrow-ocean cells touch at least two distinct land components; this does not
measure arbitrary strait widths, geologic realism or channel navigability.
No actual post-growth cutting, artificial ocean perforation or fragmentation
quota is used. All candidates independently reject non-polar enclosed oceans.

Analytic instrumentation checks cover a single full hex, physical diameter,
seam/translation invariance, periodic moment penalties and even-sample quantiles.
During consolidation, diameter was corrected from centers to polygon vertices,
quantiles were standardized and per-edge enumerator allocations were removed.
All initial 54 hashes and all 120 expanded hashes remained identical; geography
and profile settings did not change. initial-nine.csv deliberately retains only
the already comparable major-E/coverage/hash columns from the first-stage run.

The authoritative final run is serial, one warm-up per implementation on
Small/42, then one timed RunNext per case. Includes CORE, all internal attempts
and recovery; excludes Grid/Tectonics setup, measurements, hashing, full replay
and PNG encoding. The production reference copy check occurs outside timing.
Allocated bytes are cumulative current-thread allocations, not peak/retained/GPU
memory. A/B/C include lightweight experimental diagnostics; production does not.
See [summary.csv](structural/results/summary.csv) for per-profile ranges and
[environment.json](structural/results/environment.json): .NET 10.0.13,
Windows 10.0.26300 X64, Intel family 6/model154, 16 logical processors. These
are single-host descriptive costs; no repeat-batch precision or universal
performance threshold is claimed. Earlier runs' timing is not mixed into the
final table. Both reference and alternatives may vary with JIT/OS scheduling.

## Reproduce from a clean checkout

Use .NET 10 from repository root and choose a NEW ignored rerun destination:

```powershell
dotnet run --project .\output\archipelagos-compression-c3\structural\StructuralExperiment.csproj --configuration Release -- .\output\archipelagos-compression-c3\review-workspace-check\nine
dotnet run --project .\output\archipelagos-compression-c3\structural\StructuralExperiment.csproj --configuration Release -- .\output\archipelagos-compression-c3\review-workspace-check\thirty --full
dotnet run --project .\output\archipelagos-compression-c3\structural\StructuralExperiment.csproj --configuration Release -- .\output\archipelagos-compression-c3\review-workspace-check\controls --contributions-only
Start-Process .\output\archipelagos-compression-c3\index.html
```

An optional --case Small -1560842622393740912 runs four profiles for one world.
The runner fails if its destination already exists; never overwrite references.
Every case replays full buffers, tests defensive copy ownership, preserves the
prerequisite hash/reference after rebuild and checks caps/topology/coverage.
Failures retain a diagnostic private candidate and failure text but no CORE
publication; no failure occurred in this particular 120-case final matrix.

Regression/build commands executed from repository root (after Release build,
runners additionally used --no-build --no-restore):

```powershell
dotnet build .\Evolve.sln --configuration Debug --no-restore
dotnet build .\Evolve.sln --configuration Release --no-restore
dotnet run --project .\tests\worldgen\landmass\Evolve.WorldGeneration.Landmass.Checks.csproj --configuration Release -- --report .\output\archipelagos-compression-c3\review-workspace-check\landmass
dotnet run --project .\tests\worldgen\tectonics\Evolve.WorldGeneration.Tectonics.Checks.csproj --configuration Release
dotnet run --project .\tests\worldgen\grid\Evolve.WorldGeneration.Grid.Checks.csproj --configuration Release
dotnet run --project .\tests\laboratory\Evolve.Laboratory.Checks.csproj --configuration Release
dotnet run --project .\tests\menu\Evolve.Menu.Checks.csproj --configuration Release
dotnet run --project .\tests\worldgen\tectonics\audit\Evolve.Mantle.BinaryAudit.csproj --configuration Release -- .\tests\worldgen\tectonics .\output\archipelagos-compression-c3\review-workspace-check\mantle
```

- Landmass 25/25 groups PASS, exit 0, including controlled failures, bounded
  residual recovery, deterministic rebuilding and immutable historical data.
- Exact unchanged hashes independently compared: 34/34 Pangea FIX01, 30/30
  Continents and 30/30 production Archipelagos. No references regenerated.
- Tectonics 38/38 groups PASS, exit 0, including all four frozen profiles and
  integrated schema-2 compatibility with the 75 historical/integrated buffers.
- Grid V01-V06 PASS, exit 0: 1,160,000 independent geometry BFS comparisons and
  1,160,000 Grid API comparisons; no topology/algorithm changes.
- Laboratory 35/35 and menu 16/16 PASS, exit 0.
- Independent Mantle binary tool PASS, exit 0: 15 buffers, 60 bindings,
  2,900,000 complete words and 29 source fingerprints, no regeneration.
- Evolve.sln Debug and Release: all nine projects, zero errors/warnings.
- Structural analytic checks and the 120-case final matrix plus eighteen
  contribution runs exit 0. All 54 initial output hashes match the final runs.
- Representative reference/B/C/compression PNGs inspected for framing and text;
  no native GUI, GPU, DPI or owner aesthetic validation is asserted here.
- A clean staged-file snapshot, without ignored/local dependencies, restores and
  runs the one-world command successfully: all four complete candidate hashes and
  five PNG hashes exactly match this delivery. All 236 published output files
  also match their inventory SHA-256 values in that isolated snapshot.

The new experimental source consists of the five isolated generator/profile
partials, ShapeMoments.cs (periodic prospective moments), StructuralMeasurements.cs
(full-hex morphology/proxies), StructuralMetricChecks.cs (analytic diagnostics),
StructuralExperimentEntryPoint.cs (CORE runner/replay/evidence) and its project.
The parent historical project excludes structural/**/*.cs to retain its original
entry point. No production or permanent-test project is edited.

## Preserved FIX01 and historical evidence

Production FIX01 changed Small/Int64.MinValue 6996->7000 cells and Small/8675309
6981->7000, preserving the other 28 v0.0.64 successful buffers. Final hashes:
2BE642AC57CA32A0BB3017A2142ADB2F11D808802FC3826864BA832A64C5A4B6 and
637315533C04691E1468630D5552D20B1B8ACF39FC567D833EB93E399939A105.
Its comparison, changed CellIds and isolated three-batch recovery timings remain
in [comparison.csv](integration/results/comparison.csv) and
[recovery-costs.csv](integration/results/residual/recovery-costs.csv).
Recovery mean was 9.766ms/6.582MB and 8.459ms/6.584MB respectively; historical
RunNext means Small491.60ms, Medium469.33ms, Large1318.36ms. These older timings
are not directly comparable to this calibration run. Full explanation and
source remain in Git at 191b834a188d4f4be62e02ecb13a283c8c278307.

The gallery retains links to six FIX01 before/after/addition images and fifteen
historical native Laboratory images. The 45 current comparison images are
CPU rasterizations of actual candidate data, not new GPU/native screenshots or
manual Laboratory validation. Native appearance/visual selection remains pending.
Previous 75 fine-calibration raster images are retired to that same Git history;
their CSV/JSON/profile source and approved hashes are retained for WG-02-D.
No Pangea, Continents or Laboratory reference is removed. No massive raw buffers,
temporary pilots, logs or build/cache products are published.

The [single Landmass roadmap](../../engine/worldgen/layers/landmass/roadmap.md)
retains all pending observations. Whole output/ and phase-specific temporary
tests/projects/tools/results are removed only AFTER WG-02-D audit, validation
and formal owner acceptance. This is not that final cleanup; no C4 or merge.

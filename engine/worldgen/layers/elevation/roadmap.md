# WG-03 Elevation roadmap

**Repository:** fgabo404/Evolve. **Branch:** world-elevation.
**Current delivery:** final consolidation, v0.0.101, prepared for review. WG-03 remains open.
**Accepted base:** v0.0.100 / fa8a066932de0277cc727b449fa95ef2929a74f5. The owner formally accepts HOTFIX-03, HOTFIX-04 and HOTFIX-04-FIX01, including three conditional latency deviations. Earlier G acceptance and all eight accepted increments remain unchanged.
**Commit:** `chore(worldgen): finalize elevation consolidation`.

## Progress

Accepted main increments: **8/8 (100% of the eight increments)**. G is now formally accepted; WG-03 itself remains open for the owner's manual validations. Hotfixes are records, not additional main stages. Later authorization records supersede earlier delivery-time pending statements below; their historical provenance is retained.
The owner accepts C2 and definitively selects BALANCED for all three implemented
WorldTypes in the C3 authorization. The D1 authorization formally accepts C3, closes C and accepts MINOR-C1-01 as a residual limitation.

| Increment | Delivery | Status |
| --- | --- | --- |
| 00 | Preparation and structure | Formally accepted |
| A | Immutable contracts and publication boundaries | Formally accepted |
| B | Continental geometry, regional generation and selected BALANCED Base | Formally closed by owner |
| C1 | Tectonic Relief Generation | Formally accepted with observations |
| C2 | Laboratory & Calibration | Formally accepted with observations in C3 authorization |
| C3 | Consolidation & Validation | Formally accepted in D1 authorization |
| D1 | Mantle Adjustment Generation | Formally accepted with observations in D2 authorization |
| D2 | Laboratory & Calibration | Formally accepted in D3 authorization |
| D3 | Consolidation & Validation | Formally accepted; D closed in E1 authorization |
| E1 | Terrain Detail Generation | Formally accepted with observations in E2 authorization |
| E2 | Laboratory & Calibration | Formally owner-accepted in E3 authorization; BALANCED selected for all three types |
| E3 / FIX01 / E | Consolidation, ocean correction and integration | Formally accepted/closed in F1 authorization; ARCH-E3-01 closed |
| F1 | Final Morphological & Numerical Validation | Formally accepted by owner in F2 authorization |
| F2 | Performance & Memory Evaluation | Formally owner-accepted in F3 authorization; INFO-E2-04 closed; eight conditional budgets accepted |
| F3 / F | Final Regression & Acceptance | Formally owner-accepted in G authorization, including four conditional performance deviations |
| G | Cleanup & Consolidation | Formally owner-accepted in HOTFIX-01 authorization; MINOR-F3-01 closed |

C, D, E and F each consist of the three deliveries listed above. HOTFIX-01 acceptance of G does not close WG-03, retire this roadmap or authorize Landforms.

## Permanent boundaries

- CORE alone owns execution, publication, progress, errors and invalidation.
- Preserve Grid, R/M/Influence/Mantle, Landmass, binary contracts and historical fixtures.
- One double-precision relief engine serves Pangea, Continents and Archipelagos;
  RealEarth remains unavailable. The selected Continental Base is unchanged BALANCED.
- Final ocean height is 0 and land 1-99; intermediate heights remain double,
  without intermediate quantization, bathymetry, physical-altitude claims or world normalization.
- E3 publishes complete Elevation through CORE; private contributions are not CORE stages and cannot publish partial ElevationData.
- E3 final Elevation reads the published byte data; decimal contributions remain diagnostics. Tectonic Alignment keeps B + T; Mantle Alignment keeps original SignedVertical.

## Accepted history and traceability

| Delivery | Version / commit | Owner status |
| --- | --- | --- |
| 00 | v0.0.70 / a78562fc5a6989ac6491aab94dd3843912a7b7cb | Accepted |
| A | v0.0.72 / af985495e8b40af047b8365884007c4c4bfff486 | Accepted |
| B1 | v0.0.73 / fb6473ca8f3ab3723eaeedd02f5ed97206f073f6 | Accepted |
| B2 | v0.0.74 / 20222c41e74876eb9aeb612394054d42257cf539 | Accepted |
| B3 | v0.0.75 / 993f0a94fbe377a0e3e449614889a93a2f039a2d | Accepted in B5 authorization |
| B4 | v0.0.76 / 6646cf78c21fc8af3977770536ee12f8cb49e395 | Accepted in B5 authorization |
| B5 / B | v0.0.77 / ae6ebb626ca3dc097827519d1504cf7a0dfe7b1a | Formally closed in C1 authorization |
| C1 | v0.0.78 / 0db8a9bd6d6daf7c16322063bf3d8a74e4daab6e | Accepted in C2 authorization |
| C2 | v0.0.79 / 6aa1616b4b470728e7386464f25ffac2e5eaa5fe | Accepted in C3 authorization |
| C3 / C | v0.0.80 / 1e6b5418e5468061ff1cb727b46379a5cc76a409 | Formally closed in D1 authorization |
| D3 / D | v0.0.83 / 657acefcfb519b0a326c00b5463b82eb1ba27d7e | Formally accepted and closed in E1 authorization |
| E1 | v0.0.84 / e94b1aacb81c24771ff01ead48725e32351d64a4 | Formally accepted with observations in E2 authorization |

Detailed delivery-time results, coefficients, timings, limitations and original
statuses remain in the [accepted C2 roadmap snapshot](https://github.com/fgabo404/Evolve/blob/6aa1616b4b470728e7386464f25ffac2e5eaa5fe/engine/worldgen/layers/elevation/roadmap.md)
and the [module guide](readme.md). C1 reported 55/55 groups and C2 57/57, including
270 calibration evaluations, with original B2/B3/Base locks intact. C2 exported
810 CPU maps and 64 native captures locally. These historical developer executions
are distinct from owner acceptance and independent audit conclusions.
The Architect previously reported retrieving B3 source/version and matching B4;
that report is not a new independent execution or an explanation of old HTTP 404s.

## Observation register

| Observation | Current disposition |
| --- | --- |
| A INFO-01/02 | Review GenerationRevision and final terrain palette in E; unchanged in C1. |
| A INFO-03 | Extend productive coverage progressively; definitive terrain validation belongs to F. |
| A INFO-04 | Preserve coherent-cohort provenance limitation; no extra upstream metadata. |
| B1 ARCH-01 | Resolved by owner-reported successful Mantle audit repetition; do not reinterpret it as an independent execution here. |
| B1 MINOR-01 / ARCH-02 | Defensive histogram ownership corrected in B2 and protected by alias regression; accepted B is closed. |
| B1 ARCH-03 | Relative distance/Rows is geometric, not physical/topographic. Preserved. |
| B1 ARCH-04; B2 INFO-05 | Timing/allocation measurements are indicative, without maximum-memory or universal budgets. Definitive performance belongs to F. |
| B2 MINOR-02 | B3 independent full-composition oracle added; accepted B3/B is closed. |
| B2 INFO-02 | Original 1,464 lower-clipped Archipelagos cells investigated in B3; original evidence retained. |
| B2 INFO-03/04/06 | B3/B4 evaluation and owner-selected BALANCED resolve the selection gate; no claim of complete future topographic realism or independent physical validation. |
| MINOR-B3-01 | **Residual limitation expressly accepted again in E1 authorization; reopen on recurrence.**  Previously accepted residual limitation, per C1 authorization. Original combined zero-allocation/bounded-origin assertion in LaboratoryWrappingChecks.Allocations failed once (34/35), then passed isolated (35/35), B4/B5 (37/37). Cause undetermined; original raw failing stdout unavailable among retained local files. Preserve records and the unmodified assertion. D2 reproduced the original combined assertion. D3 records separate bytes and bounded-origin diagnostics. |
| MINOR-B4-01 | **Formally closed by owner**, per C1 authorization, after shared real viewport/controller checks and native window-route evidence in B5. |
| Accepted residual saturation | BALANCED Archipelagos: 9 training and 230 reserved lower-clipped cell occurrences in B3. Accepted; no Base recalibration authorized. |
| Reserved-set chronology | Limited independent temporal traceability of first reserved-data inspection; do not claim independently proven blind evaluation. |
| Upstream provenance | CORE supplies a coherent cohort; old typed buffers do not encode additional request provenance. No invented metadata. C1 additionally rejects a Base from different input references. |
| MINOR-C1-01 | C3 completes independent BALANCED counterfactuals over all 90 cohorts, including edge/distance ownership, quantiles, affected regions, normal transitions and seam metrics. The owner accepts the measured residual and retains the approximation in the D1 authorization. |
| MINOR-C1-02 | **Formally closed**, recorded by owner in C3 authorization following the independent opinion. Orientation/crossing/oblique/tie/unequal-source/seam and axial-symmetry regressions remain. |
| MINOR-C1-03 | **Formally closed**, recorded by owner in C3 authorization. Independent graph/noise/term/composition oracles and deliberate pipeline/composition mutations remain. |
| Native presentation | Preserve [Laboratory](../../../../game/laboratory/readme.md) manual input, physical DPI, GPU memory/lifecycle and minimum-zoom limitations. Programmatic captures do not close these observations. |

## C3 consolidation

- Before selection changes, the accepted protocol and C2 source were verified.
  New c2-relief-lock.json freezes original CSV digests and all 270 raw/applied/height
  references, including the 90 selected BALANCED worlds. C1/B2/B3 fixtures stay intact.
- Productive Create selects exact C2 BALANCED. Historical ForWorldType/BASELINE
  remains explicit and independent; ALPINE is retained for numerical regression only.
  No coefficient, formula, seed consumption, guide geometry or Base changes.
- Laboratory keeps sixteen views, including Continental Base and three selected
  relief views. The experimental selector, Relief Difference and delta inspection
  are removed. One selected result shares the exact Base; normal LAB computes no
  BASELINE result. Existing camera/viewport, mesh, typed boundaries and input paths remain.
- Independent test-only reconstruction measures BALANCED provenance residuals on
  all 90 worlds. Thresholds |delta|>1 and provisional height>=40 describe connected
  regions, not acceptance limits or Landforms. A weighted winner is not assumed superior.

## Validation and reproduction

From the repository root, with the .NET 10 SDK:

```powershell
dotnet build .\Evolve.sln --configuration Release
dotnet run --project .\tests\worldgen\elevation\Evolve.WorldGeneration.Elevation.Checks.csproj --configuration Release --no-build
dotnet run --project .\tests\laboratory\Evolve.Laboratory.Checks.csproj --configuration Release --no-build
dotnet run --project .\tests\worldgen\grid\Evolve.WorldGeneration.Grid.Checks.csproj --configuration Release --no-build
dotnet run --project .\tests\worldgen\tectonics\Evolve.WorldGeneration.Tectonics.Checks.csproj --configuration Release --no-build
dotnet run --project .\tests\menu\Evolve.Menu.Checks.csproj --configuration Release --no-build
$auditDirectory = Join-Path '.\output\elevation-c3' ('mantle-audit-' + [Guid]::NewGuid().ToString('N'))
dotnet run --project .\tests\worldgen\tectonics\audit\Evolve.Mantle.BinaryAudit.csproj --configuration Release --no-build -- .\tests\worldgen\tectonics $auditDirectory
dotnet build .\Evolve.sln --configuration Debug
git diff --check
dotnet run --project .\game\Evolve.Game.csproj --configuration Release --no-build
```

The consolidation flag executes the full Elevation suite and exports C3 evidence.
No-argument execution exercises the same contracts/hashes without export. C2's
historical training/registration/reserved commands and fixtures remain for regression,
not as live Laboratory alternatives. Evidence stays ignored under output/elevation-c3/.
The [module guide](readme.md#selected-tectonic-relief) records metrics, residual
analysis and technical decisions. Final results are recorded after execution.
C3 and WG-03-C are formally accepted. The commands above document historical C3 reproduction.

## Executed C3 evidence

| Check | Actual developer result |
| --- | --- |
| Before selection | Accepted C2 source/protocol match; original training CSV SHA-256 matches protocol; 270 original hash triplets frozen before changing productive Create |
| Selected BALANCED | 90/90 productive raw/applied/provisional triplets bit-identical to C2; 90 BASELINE and 90 ALPINE historical results also preserved |
| Full Elevation | 57/57 groups, including independent oracle/mutations, all 270 C2 references, C1 locks, 90 selected Base worlds, 270 B3 references and 189 B2 hashes |
| BALANCED counterfactuals | 90 worlds, 270 channel rows, 1,345 component rows; per-channel quantiles/frequencies and connected, seam and guide-transition metrics |
| Laboratory, final isolated run | 39/39; selected BALANCED, retained views/camera/zoom/cell/Base/publications, stale-view invalidation and retired controls; original 100,000-turn allocation assertions PASS at each size |
| Grid | V01-V06 PASS; 1,160,000 independent geometry + 1,160,000 API BFS comparisons; V07 not rerun |
| Tectonics / menu | 38/38 / 16/16 |
| Mantle binary audit | New empty output/elevation-c3/mantle-audit-f9201165d03846cf9dbee5e6dcbf665b; 15/15 buffers, 60/60 bindings, 2,900,000 words, 29 fingerprints PASS; no regeneration |
| Solution | Nine projects in final Debug and Release: 0 warnings/errors; builds used --no-restore with existing assets |
| Native presentation | Actual EvolveWindow routes over nine real type/size cohorts, all four retained Base/relief views, fitted/navigated camera and menu reopening; selected diagnostics retain one relief result, no alternative controls or reported GL errors |
| Local evidence | 27 CPU maps, 46 native PNGs, one gallery, CSV/JSON/environment/logs; images remain ignored |
| Documentation / scope | 123 relative links/anchors and gallery links PASS; English C# headers/comment conventions and git diff --check PASS; protected upstream source/fixtures unchanged |

Selected geometry/output creation spans 18.508..248.986 ms and 918,104..3,311,168
current-thread managed bytes, under concurrent load. It is not a peak-memory,
universal budget or isolated F benchmark. The [module evaluation](readme.md#selected-tectonic-relief)
records the complete measurement scope and residual statistics.

MINOR-C1-01 proposed resolution is to retain the existing approximation with the
measured limitation: combined >1 differences affect 8.3857% of land occurrences;
maximum combined applied difference is 23.186282. The weighted counterfactual does
not demonstrate a consistently better morphology or a new defect justifying an
unauthorized BALANCED change. No costly provenance arrays enter production.
The owner subsequently accepted this residual and formally closed C.

Manual owner validation, physical DPI/native input, GPU driver memory release and
geological realism are not inferred from programmatic rendering. No accepted
historical observation is silently closed. D1 authorization covers only the private adjustment described below.

## D1 validation

Run from the repository root with the .NET 10 SDK.

```powershell
dotnet build .\Evolve.sln --configuration Release
dotnet run --project .\tests\worldgen\elevation\Evolve.WorldGeneration.Elevation.Checks.csproj --configuration Release --no-build -- --mantle-adjustment .\output\elevation-d1
dotnet run --project .\tests\laboratory\Evolve.Laboratory.Checks.csproj --configuration Release --no-build
dotnet run --project .\tests\worldgen\tectonics\Evolve.WorldGeneration.Tectonics.Checks.csproj --configuration Release --no-build
dotnet run --project .\tests\worldgen\grid\Evolve.WorldGeneration.Grid.Checks.csproj --configuration Release --no-build
dotnet run --project .\tests\menu\Evolve.Menu.Checks.csproj --configuration Release --no-build
$auditDir = Join-Path '.\output\elevation-d1' ('mantle-audit-' + [Guid]::NewGuid().ToString('N'))
dotnet run --project .\tests\worldgen\tectonics\audit\Evolve.Mantle.BinaryAudit.csproj --configuration Release --no-build -- .\tests\worldgen\tectonics $auditDir
dotnet build .\Evolve.sln --configuration Debug
git diff --check
```

The export flag runs the full Elevation suite and writes diagnostic evidence.
Omit the flag to run the same checks without exports. Laboratory checks apply
to the retained B + T views. No D1 native presentation is introduced.

| Type | Size | Raw range | Provisional height range | Mean uplift / subsidence (%) | Land floor cells | Largest uplift / subsidence regions |
| --- | --- | --- | --- | ---: | ---: | ---: |
| Pangea | Small | -0.4268 to 0.7274 | 7.9748 to 61.0405 | 49.26 / 50.74 | 0 | 1751 / 3252 |
| Pangea | Medium | -0.4018 to 0.4773 | 4.7870 to 63.7595 | 49.30 / 50.70 | 0 | 4981 / 6478 |
| Pangea | Large | -0.3041 to 0.4444 | 5.5272 to 63.0709 | 50.42 / 49.58 | 0 | 9995 / 13648 |
| Continents | Small | -0.3784 to 0.6062 | 4.1345 to 60.7926 | 48.65 / 51.35 | 0 | 1133 / 1651 |
| Continents | Medium | -0.3245 to 0.4346 | 1.0047 to 57.8244 | 49.54 / 50.46 | 0 | 1933 / 1931 |
| Continents | Large | -0.2450 to 0.3703 | 4.2996 to 58.2782 | 49.01 / 50.99 | 0 | 3562 / 6862 |
| Archipelagos | Small | -0.2733 to 0.4552 | 1.0023 to 62.1164 | 46.28 / 53.72 | 0 | 256 / 426 |
| Archipelagos | Medium | -0.2511 to 0.3477 | 1.0041 to 61.8090 | 47.56 / 52.44 | 0 | 691 / 625 |
| Archipelagos | Large | -0.1901 to 0.2962 | 1.0000 to 61.5854 | 48.59 / 51.41 | 2 | 1001 / 1133 |

Statistics cover 27 cohorts and 518,315 land-cell occurrences. Percentage means
average the individual world percentages. Mean neutral land is 0.000258%.
SignedVertical spans -0.655850 to 0.780791 across all cells, corresponding to
approximately -0.054654 to 0.065066 normalized. The adjustment spans -0.426765
to 0.727442 before and after the floor across the cohort. The floor affects two
cells, both in Large Archipelagos. No provisional height exceeds 99.

The mean absolute applied difference per land edge averages 0.039187 across
worlds, with a maximum of 0.981037. The seam averages 0.037685 with a maximum of
0.613689. Regions use cylindrical Grid neighbors and open poles. At land cells
with published compression >=4, mean tectonic relief is 22.402525 and mean
absolute applied Mantle adjustment is 0.039413 (means averaged across worlds).
Whole-world mean land-neighbor height contrast changes from 1.664019 to 1.658614.
These comparisons indicate that the tectonic relief remains the larger contributor
in the sampled bands. They do not establish physical geological validity.

Measured creation plus full-grid sampling took 0.1671 to 13.7715 ms and allocated
56 to 304 managed bytes on the measured thread on Windows x64, .NET 10 (SDK
10.0.402). Each cohort has one measurement, with JIT and concurrent load effects.
Upstream generation, the harness output array, oracle, analysis and PNG encoding
are outside the interval. This is not a peak-memory measurement or a WG-03-F budget.

The ignored evidence directory includes worlds.csv, distributions.csv, summary.json
and index.html with 162 fixed-scale CPU PNGs. The selected Mantle field uses a
small fraction of its theoretical range, so differences can be subtle on the fixed
maps. D2 should assess the visual legibility and the observed regional amplitude
before considering calibration. No coefficient was changed during D1 validation.

Grid V01-V06 passed with 1,160,000 independent geometry BFS comparisons and
1,160,000 Grid API BFS comparisons. V07 benchmarking was outside this run.
Laboratory passed 39/39, Tectonics 38/38, and Menu 16/16. The Mantle Binary Audit
used a fresh directory and passed 15 original buffers, 60 logical/input bindings,
2,900,000 float words and 29 fingerprints. No historical fixture was regenerated.
Relative documentation targets and gallery image links were checked locally.

Elevation passed 58/58 groups, including 27/27 D1 cohorts with 1,305,000 cells
checked against the scalar oracle and replay. All 90 selected Base and 90 selected
Relief references, 270 C2 and 270 B3 results, and the C1 and 189 B2 locks matched.
Final Debug and Release builds used existing restore assets and completed with
zero warnings and errors. Release metadata reports v0.0.81. The whitespace check
passed. D1 was subsequently accepted in the D2 authorization.


## D2 validation

The owner accepts D1 with two nonblocking MINOR and five INFO findings.
The audit reported zero critical, major or blocking findings. D2 adds individual
negative dependency checks (MINOR-D1-01) and immutable, bounded amplitude and
gain configuration (MINOR-D1-02). Both MINOR-D1-01 and MINOR-D1-02 were formally closed by the owner in D3 authorization.
INFO-D1-01 is covered by the 90-cohort D1 lock captured before editing the D1
kernel. INFO-D1-02 is evaluated by resolution. ARCH-D1-02 uses hypothetical
integer rounding with midpoints away from zero and a floor sensitivity control.
ARCH-D1-03 keeps performance indicative until F.

```powershell
dotnet build .\Evolve.sln --configuration Release
dotnet run --project .\tests\worldgen\elevation\Evolve.WorldGeneration.Elevation.Checks.csproj -c Release --no-build -- --mantle-calibration training .\output\elevation-d2-recheck
Set-Content -Encoding ascii .\output\elevation-d2-recheck\registered.txt 'gains=1,8,16; caps=8/12,7/10,5/8'
dotnet run --project .\tests\worldgen\elevation\Evolve.WorldGeneration.Elevation.Checks.csproj -c Release --no-build -- --mantle-calibration reserved .\output\elevation-d2-recheck
dotnet run --project .\tests\worldgen\elevation\Evolve.WorldGeneration.Elevation.Checks.csproj -c Release --no-build
dotnet run --project .\game\Evolve.Game.csproj -c Release --no-build
```

The D1 validation block lists the other regression and audit commands. Training
used seeds 0, 1 and -1. After inspecting 81 results, the developer registered the
initial gain and cap configuration with the training CSV digest and UTC timestamp.
Reserved seeds were 2, 42, 12345, -42, 2026 and both signed Int64 endpoints. The
reserved 189 evaluations used the registered configuration. The local protocol
records developer chronology. At D2, production Mantle defaulted to BASELINE. WG-03
remains 50% formally accepted. D2 was accepted and BALANCED selected in D3 authorization.

Final developer execution passed Elevation 59/59, Laboratory 39/39 on the
isolated run, Tectonics 38/38 and Menu 16/16. Grid V01-V06 passed with 2,320,000
BFS comparisons. The fresh Mantle audit passed 15 buffers, 60 bindings,
2,900,000 words and 29 fingerprints. Debug and Release completed with zero
warnings or errors using existing restore assets. All 90 Base BALANCED
references, 90 Relief BALANCED references, historical B2/B3/C1/C2 references
and binary fixtures were preserved. The version is v0.0.82.

A sidebar scrolling failure and a Fit-button overlap were corrected and
rechecked. A concurrent Laboratory run reproduced the previously observed
camera allocation assertion failure. The isolated run passed the existing
assertion with zero bytes at all sizes. The camera implementation and its
allocation assertion were left intact. The underlying intermittent cause was
not established. The final OpenGL probe exercised all nine type/size pairs on
an RTX 3050 Laptop GPU and OpenGL 3.3, producing 91 captures. Local documentation
(126 relative links/anchors), gallery links and whitespace checks passed.


## D3 consolidation and observations

Historical delivery-time status below is superseded by owner acceptance in E1:
D3 and D are formally closed; MINOR-B3-01 has a new accepted residual disposition
with unknown cause, strict checks retained and mandatory reopening on recurrence.

The owner accepts D2 and selects gain 8 with down/up amplitudes 8/12, 7/10 and
5/8 for Pangea, Continents and Archipelagos. All mathematical operations are
the accepted D2 operations. D1 BASELINE and D2 DYNAMIC remain explicit historical
regression configurations. Normal Laboratory uses BALANCED only and removes
the alternative selector and baseline delta. All six Base/relief/Mantle views
and fixed scales remain. Mantle Alignment maps the original field independently
of gain. The inspector retains exact input, response stages and limit activation.

D2 references were captured with the accepted engine before changing its default
profile. The new lock records all 270 historical results, including 90 BALANCED.
Scalar samples use explicit eight-byte IEEE double encodings in little-endian
order. The float input is widened exactly to double. The prior publication
digests retain the historical native-byte representation. D1 locks also retain
their original native-byte representation and are not rewritten.

The local preselection.json records SHA, UTC, configuration, capture command and
lock SHA-256. It is developer-recorded chronology, not independent temporal
authentication. The D3 lock and original D1 lock can be verified from a fresh
clone with the permanent headless suite.

| Observation | D3 disposition |
| --- | --- |
| MINOR-D1-01 / MINOR-D1-02 | Formally closed following independent D2 audit and owner D3 authorization |
| MINOR-B3-01 / INFO-D2-04 | Open; separate strict allocation and bounded-origin diagnostic logs retained |
| ARCH-D1-01 | BALANCED selected by owner after intensity evaluation |
| ARCH-D1-02 | Hypothetical quantization studied; final policy and validation remain in F |
| ARCH-D1-03 | Timing remains indicative until F |
| INFO-D1-01 | Exact D1 and D2 locks preserved; capture chronology limits documented |
| INFO-D1-02 | Resolution sensitivity documented; no compensation |
| INFO-D2-01 | New scalar locks explicitly little-endian; old digests retain native-byte dependency |
| INFO-D2-02 | Local registration chronology retains its authentication limitation |
| INFO-D2-03 | Removed selector and obsolete renderer variant state eliminate profile-triggered Alignment updates |

Reproduction from repository root:

```powershell
dotnet build .\Evolve.sln -c Release
dotnet run --project .\tests\worldgen\elevation\Evolve.WorldGeneration.Elevation.Checks.csproj -c Release --no-build -- --mantle-consolidation .\output\elevation-d3
dotnet run --project .\tests\laboratory\Evolve.Laboratory.Checks.csproj -c Release --no-build
dotnet run --project .\tests\laboratory\Evolve.Laboratory.Checks.csproj -c Release --no-build -- --camera-diagnostics
dotnet build .\Evolve.sln -c Debug
```

The previous D1 block lists Grid/Tectonics/Menu/Mantle audit commands. Use a new
empty audit directory for each Mantle audit. Camera output records mode, size,
repetition, operation, bytes, center, period and both assertions after measurement.
The existing strict original assertion is retained with immediate diagnostic
capture. Production GridCamera is unchanged. D3 and WG-03-D await independent
review, final camera disposition and explicit owner acceptance. Accepted progress
remains 50%.

### D3 camera evidence

The instrumented diagnostic ran 12 repetitions for each size, operation
(Pan, VisibleCopies, Combined) and load mode (isolated, controlled CPU load),
in both Debug and Release. All 432 measured sections reported zero bytes and
bounded CenterX. Warm-up executes 100,000 combined turns before each section.
Each measured section executes another 100,000 operations. Original combined
strict assertions also passed in both configurations. Logs contain both
condition values even if an assertion would fail and record runtime 10.0.13,
process architecture, OS, processor count and the captured SDK environment.
The controlled load uses half the logical processors in numeric worker loops.

The previous D2 combined assertion failure remains evidence of recurrence.
These successful repetitions do not establish a cause. MINOR-B3-01 remains
open. Proposed residual disposition is to retain the strict regression and
diagnostic recording while the owner and independent reviewer consider the
observed recurrence and unresolved causality. No new residual acceptance is
assumed, and production GridCamera was not modified.

The first D3 full-suite attempt failed because the D1 historical replay used
the newly selected default profile. It was corrected to request historical
BASELINE explicitly. The initial log is retained as elevation.log and the
corrected full run as elevation-corrected.log. Temporary reference-capture
build errors were corrected before the complete 270-row lock was created.

### D3 selected-path timing

A separate Release harness uses the public selected BALANCED factory and sums
provisional heights over each full grid, with no comparative profiles. It uses
nine real seed-0 input worlds, five warm-up passes (including first use) and
ten measured batches per pair. Generation, Base/Relief preparation, arrays,
logging and graphics are excluded. Checksums prevent unused-result elimination.
Per-thread counters measure allocations; there is no collection in the measured
loop. Concurrent validation ran during timing; camera diagnostics also ran in the
same validation period. Per-batch scheduler/load utilization was not sampled.
The environment was .NET 10.0.13/SDK 10.0.402,
Windows 10.0.26300 x64, Core i7-12650H, 16 logical processors.

| Size | Mean full-grid sampling ms | Observed batch range ms | Mean creation ms | Creation / sampling bytes |
| --- | ---: | ---: | ---: | ---: |
| Small | 0.7041 | 0.1958-1.7757 | 0.00108 | 88 / 0 |
| Medium | 0.4949 | 0.4453-0.7598 | 0.00183 | 88 / 0 |
| Large | 0.8938 | 0.7862-1.2137 | 0.00131 | 88 / 0 |

First process use (Small/Pangea) took 1.1556 ms creation and 13.4444 ms
sampling, with 264/0 bytes. Warm-up does not guarantee final JIT tier or
isolation from scheduling. Cross-size means are descriptive, not a scaling
guarantee. Raw rows, source and project remain under ignored
output/elevation-d3/performance/. The first local harness build used an
incorrect relative reference; its failed log is retained before correction.
F remains responsible for final performance budgets.

### D3 exact selected results

The final Release split runs verify 90/90 automatic BALANCED results and all
270 D2 historical variants against the preselection lock, including unchanged
prior publication digests. All 90 D1 BASELINE references also match. The
BALANCED hashes are computed from the automatic constructor itself. The
applied absolute mean is 0.26190340444330135, range
-4.758019129435222 to 6.678947925567627 and hypothetical integer changes
19.815577960356748%. There are zero amplitude caps, 37 floor activations,
zero heights above 99, 86,537 high cells and 1,843 high regions; the largest
is 2,442 cells. Mean neighbor contrast is 1.6467659965846548. These match D2
and remain descriptive, without introducing Landforms criteria.

The 270-row lock was captured at 2026-12-25T02:22:40.755Z from accepted D2
175ac883e5efb8cb86c145d0fd8d2d0b1c0d943a with gains 1/8/16 and unchanged
per-type amplitudes. Its Windows CRLF working-tree SHA-256 is
acf5d700db8b74c64bb8ecd3cac7fe0eb821442b5816d38af84a485c01215987.
The frozen LF lock / normalized Git blob SHA-256 is
90d0e0c8088639c5069979ade4ec3461d7c1906bb6721dbe39fb716c75c905e2.
World identities and numerical digest fields are identical. Local
capture-reproduction.ps1 and its retained temporary instrumentation replay
the accepted engine in an isolated worktree. The permanent suite validates
all references directly from a fresh clone without those helpers.

### D3 final developer verification

The corrected full Debug suite passed 59/59 groups, including unchanged B2/B3,
C1/C2, 90 selected Continental Base hashes and 90 selected Relief references.
Final Release split checks additionally hash the automatic BALANCED constructor
itself over all 90 cohorts and preserve all 270 D2 and 90 D1 references.
Laboratory passed 39/39, Tectonics 38/38, Menu 16/16 and Grid V01-V06 with
1,160,000 geometry plus 1,160,000 Grid API BFS comparisons. The fresh independent
Mantle audit passed 15 buffers, 60 bindings, 2,900,000 words and 29 source
fingerprints. Protected CORE/Grid/Tectonics/Landmass sources and fixtures have
no diff. Native OpenGL checks produced 64 captures across nine type/size pairs
for all six retained views, inspection and the selector, preserving actual
window-route camera, selection and publication identities. CPU maps are labeled
separately in the local gallery. Manual input, physical DPI and physical GPU
memory approval are not inferred.

Final configured camera logs contain 432 successful sections; two earlier
Debug/Release pairs add 864 successful sections, for 1,296 total. All report
zero bytes and bounded origins. Original strict combined assertions also pass.
The intermittent D2 failure remains unexplained and MINOR-B3-01 stays open.

A restore-enabled sandbox build initially could not read the user NuGet
configuration. Existing-assets builds then passed; a Debug rebuild attempted
while its regression process held the copied DLL failed with MSB3027/MSB3021.
These failed logs are retained separately. The final sequential builds run
after process exit, with permitted NuGet access. The initial 58/59 test failure
and explicit historical BASELINE correction are recorded above. No failed
attempt is represented as successful.

Final Debug and Release solution builds with restore both passed with zero
warnings/errors. All 125 active relative documentation links/anchors passed,
and git diff --check passed. Version metadata is exactly v0.0.83. The local
summary, gallery, commands and raw logs reside in ignored output/elevation-d3/.
D3 remains pending review/audit/acceptance; accepted progress stays 50%.

## E1 Adaptive Multiscale Terrain

The owner accepts D3, formally closes D, selects Adaptive Multiscale Terrain
and authorizes the E1/E2/E3 roadmap. Accepted progress is 62.5%, not 75%.
E1 introduces a private immutable TerrainDetail reader and provisional profiles;
no ElevationData is published and normal Laboratory still shows B+T+M.

E1 validation, provisional frequencies, formulas and storage/performance scopes
are maintained in the [module guide](readme.md#selected-terrain-detail-and-final-composition).
MINOR-B3-01 remains an accepted residual limitation with indeterminate cause;
any recurrence reopens it and must retain original bytes/origin diagnostics.
GridCamera changes still require separate authorization. All earlier ARCH/INFO
observations and historical fixtures remain intact. No E2/E3 implementation,
new Laboratory view, productive quantization or general G cleanup is included.

### E1 developer verification

The full Release suite passed 63/63 groups with the historical B/C/D1/D2 locks
and all 90 D3 automatic BALANCED references intact. Final focused E1 checks
passed 4/4 over 27 worlds / 1,305,000 cells; controlled Debug checks passed
3/3. After extending diagnostic metrics and benchmark checksums, repeating E1
produced identical SHA-256 values for all 243 maps and worlds.csv (244 files).
No algorithm, profile or frozen reference changed between runs.

Laboratory 39/39, Tectonics 38/38, Menu 16/16 and Grid V01-V06 passed, including
1,160,000 geometry and 1,160,000 Grid API BFS comparisons. A new empty Mantle
audit directory passed 15 buffers, 60 bindings, 2,900,000 words and 29 source
fingerprints. Debug/Release solution builds with restore passed without
warnings/errors. Both camera diagnostic configurations passed 216 sections
each with zero bytes and bounded origin; original combined assertions passed.
MINOR-B3-01 did not recur. The strict checks and accepted residual condition
remain; no GridCamera modification is included.

Required functional checks had no failures. One additional invocation targeted
the retired tests/worldgen/Evolve.WorldGeneration.Checks.csproj and exited 1
because it does not exist. Its core.log is retained; no standalone CORE pass
is claimed and no retired project was recreated. Existing Elevation CORE
lifecycle/prerequisite/publication/rebuild checks passed instead.

The cohort has 518,315 land cells, applied detail -4.558999 to +4.750521, mean
per-world absolute detail .504592, 14 floor activations and zero heights above
99. Previous/new maxima are 63.669600/66.463070. Absolute changes >=1/2/5
affect 67,421/12,447/0 cells. Mean world neighbor contrast is 1.673126 before
and 1.677711 after. High cells (diagnostic >=40) change 27,013 to 27,599, with
25,541 previous high cells retained; region counts change 563 to 553 and the
largest 2,442 to 2,410. Smooth cells (diagnostic RMS<=.25) change 131,717 to
130,147. These are evidence, not terrain classes or acceptance thresholds.

Low-smooth and rough-tectonic contexts have mean absolute detail .251920 and
.957146. Only eight real high-smooth cells are present, insufficient for broad
plateau conclusions; controlled plateau/mountain tests establish the response
distinction. Mean field-neighbor contrast increases across the three scales:
.0059695 / .0125337 / .0223907. Cross-field correlations are retained in the
local scales.csv rather than claiming orthogonality. Explicit orientation is
deferred as documented; coefficients and aesthetic selection remain in E2.

Final warm full-grid sampling means are 7.4260 / 14.2566 / 23.7973 ms for
Small/Medium/Large, with batch ranges 5.1910-15.0868 / 11.9783-20.7023 /
20.2515-30.5797 ms. Sampling reports zero managed bytes; construction observed
88/112 bytes per call across batches. This is .NET 10.0.13 / SDK 10.0.402,
Windows 10.0.26300 x64, i7-12650H / 16 logical CPUs. Initial measurements
overlapped validation; final focused measurements followed other suites,
without OS-load, affinity or JIT-tier isolation. Separate scale, adaptation,
BTM, RMS and diagnostic preparation costs are retained; final budgets await F.

Local output/elevation-e1 contains the CPU gallery, CSVs, aggregate, environment,
raw logs, commands and inventory. Images/results remain ignored. No new native
Laboratory screenshot, physical-DPI or GPU-memory validation is claimed.
Protected layers, source fixtures and Game are unchanged. Accepted progress
remains 62.5%; E1 awaits review, independent audit and explicit acceptance.


## E2 implementation and pending disposition

E1 is formally owner-accepted. E2 implements the exact nine approved immutable
configurations, a shared readonly diagnostics facade and six new Laboratory
views. Baseline stays automatic until explicit E3 selection. No full Elevation
publication, new CORE stage, frozen-layer change or G cleanup is included.

The [module guide](readme.md#selected-terrain-detail-and-final-composition) records
exact tables, chronology/encoding, methodology, results, performance, recommendations
and limitations. The 90-world E1 lock was captured before engine edits and every
Baseline row matches. Training 27/81 plus reserved 63/189 principal evaluations
passed; 108 additional factorials and 54 reused joint cases are documented.
135 equivalent analytical surfaces and 270 coastal controls supplement real data.

| Observation | E2 technical disposition; independent closure not assumed |
| --- | --- |
| MINOR-E1-01 | Negative cases and independent nine-configuration oracle pass; technically addressed pending independent confirmation/formal closure. |
| ARCH-E1-01 | Variograms, sign regions, correlations and continuous/interpolated 512/1024 spectra show differentiation with substantial overlap; no absolute no-aliasing claim. |
| ARCH-E1-02 | Physical gradient/guide and crest/region diagnostics show limited mean rotation with local changes retained; no anisotropic production change. |
| ARCH-E1-03 | Only 23 unique real high-smooth cells; stratified metrics and controlled surfaces supplement but do not establish general plateau behavior. |
| ARCH-E1-04 | Equivalent analytical surfaces isolate sampling/RMS/coast effects; no automatic size compensation. |
| INFO-E1-02 | Coastal and small-component moderation quantified; formula unchanged and selection tradeoffs retained. |
| INFO-E1-01 / 03 / 04 | Exact auditor wording requested but not supplied; no invented reinterpretation or closure. |
| INFO-E1-05 | Stale general-roadmap D3 current-status paragraph corrected; historical delivery records retained. |
| MINOR-B3-01 | Original strict assertions and 432 Debug/Release diagnostic sections pass; no recurrence, accepted residual status unchanged. |

Developer verification: Elevation 65/65, Laboratory 41/41, Tectonics 38/38,
Menu 16/16, Grid V01-V06 (two independent 1,160,000-comparison suites), fresh
Mantle audit 15/60/2,900,000/29. Native OpenGL: 324 actual view routes across nine
worlds and 73 captures; separate CPU gallery 270 maps. Existing physical-input,
DPI, GPU-memory and independent chronology limitations remain. Failed initial
attempts and corrections are recorded in the guide and ignored local logs.
Recommendations are Balanced per type for distinct measured tradeoffs, not formal
selection. E2 remains pending architectural review, independent audit and owner
visual selection/acceptance; progress remains 62.5%. No E3 authorization is inferred.


## E3 consolidation and integration

The owner accepts E2, selects exact BALANCED for Pangea/Continents/Archipelagos,
formally closes MINOR-E1-01 and authorizes final clamp-then-round AwayFromZero.
E3 is implemented, pending review/audit/acceptance. Main progress remains 62.5%;
E is not formally closed and F/G are not authorized.

Before engine edits, 270 exact E2 variant rows were captured from
80e3c85b0b4169d1e3494e3c18cb266d895d3df5 in Release. The permanent
[lock](../../../../tests/worldgen/elevation/e2-terrain-lock.csv) uses the explicit
little-endian encoding of TerrainDetailReferences. All older locks remain intact.
Capture metadata, UTC, SHA-256 and temporary instrumentation are local under
output/elevation-e3; chronology is developer-recorded, not independently authenticated.

ElevationGenerator streams selected B/T/M/D samples in double into the existing
24-byte-header/one-byte-per-cell candidate, with one final finite-check/clamp/round.
ElevationLayer validates real prerequisites and returns one complete candidate.
CORE alone controls atomic publication, progress, failure, retry and reconstruction.
RealEarth stays unavailable. No new persistent double world buffer is introduced.
Laboratory manually executes the real fourth stage. Final Elevation uses published
bytes; ten contribution/guide views remain, with no detail selector or Difference.

| Observation | Owner-authorized E3 disposition |
| --- | --- |
| MINOR-E1-01 | Formally closed by owner in E3 authorization. |
| ARCH-E1-01/02/04 | E2 spectral/overlap, orientation and equivalent-resolution evidence retained; exact selected algorithm unchanged. |
| ARCH-E1-03 | Residual limitation: only 23 real high-smooth cells; analytic controls do not establish general plateau behavior. |
| INFO-E1-01 | Addressed: distinguish nominal lattice separation from spectral absence of aliasing. |
| INFO-E1-02 | Coastal moderation evidence retained; owner selects BALANCED without recalibration. |
| INFO-E1-03 | Addressed: exact E1 IEEE754 little-endian references captured before E2; temporal traceability limitation retained. |
| INFO-E1-04 | Audit limitation retained: maps, CSV, raw logs and local performance were not personally inspected/reproduced by the Auditor. Developer execution is distinct. |
| INFO-E1-05 | Current general-roadmap D3 paragraph corrected in E2; historical status retained. |
| INFO-E2-01 | For F: orientation excludes exactly null gradients, but establishes no near-zero-gradient threshold. |
| INFO-E2-02 | For F: region counts/sizes do not exhaustively reconstruct individual matches/splits/merges. |
| INFO-E2-03 | Requires explicit complete historical calibration and lock execution in E3; general executable group count is insufficient. |
| INFO-E2-04 | Full recolor cost and final graphics budgets remain for F. |
| MINOR-B3-01 | Accepted residual, strict assertions intact; reopen on recurrence, retaining bytes/origin diagnostics. |

The [module guide](readme.md) records final contracts, replay commands and measured
developer verification. These are not an independent audit or formal E3 acceptance.


### E3 final developer verification

The explicit production matrix passed 90/90 selected E2 equivalences and byte
publications/rebuilds. Historical commands passed 81 training + 189 reserved
principal evaluations and 108 additional factorials with every E2/E1 lock intact.
The general suite passed 67/67, Laboratory 41/41, Tectonics 38/38, Menu 16/16,
Grid V01-V06 (1,160,000 geometry + 1,160,000 API BFS comparisons), and a fresh
Mantle audit passed 15 buffers / 60 bindings / 2,900,000 words / 29 fingerprints.
Debug/Release solution builds passed with zero warnings/errors. Camera diagnostics
passed 216 sections per configuration and original strict assertions; no recurrence.
Native OpenGL passed 99 retained-view routes in nine real worlds and 57 captures,
including every final uploaded color, stage-button rebuild, invalidated-cache
release and stable shared buffer. This is not physical input/DPI or driver-memory
approval. INFO-E2-03 is technically addressed by those specific historical runs.

All 90 original retained E2 bounded-nearest-away hypothetical changed/lost counts
match. There are 179 accepted D-floor activations, zero final land clamps and no
recalibration. Detail remains individually invisible after quantization in many
cells; the guide and local report retain counts/retention and final histograms.
Initial failures and corrections remain in local logs. These developer results
are not an independent audit or formal E/E3 closure; progress remains 62.5%.


## E3-FIX01: ARCH-E3-01 ocean color

The final Elevation branch now renders published height 0 with the explicit
Ocean color; positive heights retain the unchanged HeightColor palette. The
previous E3 color checks reused HeightColor for zero and therefore did not
independently establish ocean semantics. A new independent fixed RGB regression
fails against the original branch and checks blue oceans plus all 99 land heights
against the corrected branch. It also protects the accepted E3 Small/Pangea/0
complete payload SHA-256 and confirms that rendering never replaces/mutates it.
Synthetic full-range heights exist only in tests and never enter the real context.

No engine, BALANCED profile, quantization, topology, binary contract or other view
is changed. ARCH-E3-01 is technically addressed, pending independent confirmation
and owner visual review; no formal E/E3 closure is inferred. Version is v0.0.87.
Formal progress remains 62.5%; F/G are not started. Developer validation and the
native capture are recorded in the module guide and ignored local evidence.

FIX01 developer verification: Elevation 67/67 and Laboratory 42/42 PASS; the independent ocean regression fails on the original code and passes after correction. Debug and Release solution builds pass with zero warnings/errors. Native OpenGL verifies 11,754 ocean cells, 8,246 land cells and 201,773 visible blue pixels, with the original E3 payload SHA-256 unchanged. All 131 relative documentation references and git diff --check pass. ARCH-E3-01 is technically addressed pending review; formal progress remains 62.5%.


## F1 authorization and immutable baseline

The owner formally accepts E3, E3-FIX01 and WG-03-E and closes ARCH-E3-01.
This supersedes earlier delivery-time pending-acceptance statements. Main accepted
progress is 75% and must stay there until F is formally closed. Only F1 is
authorized; F2/F3/G, optimizations and merges remain outside this delivery.

INFO-E3-01 is addressed by capturing all 90 complete v0.0.87 ElevationData payloads
before the version increment, from c9e7b31127e7957f973c9ab5ed0aa6cc3647e1dc.
The lossless f1-elevation-payloads.br contains 4,352,160 decompressed bytes;
f1-elevation-lock.csv records exact intervals, revision, per-payload SHA-256,
WorldType/MapSize/Seed and prior-publication references. Earlier locks are intact.
Normal checks verify complete bytes, not only summary metrics. Local capture
chronology and reproduction helpers live in output/elevation-f1, without claiming
independent timestamp authentication.

Thirty new signed seeds were registered before matrix execution using the first
eight SHA-256 bytes (Int64 little-endian) of fixed UTF8 domains
EVOLVE/WG-03-F1/new/00 through /29. f1-new-seeds.csv protects the exact list and
derivation. It is disjoint from the ten historical seeds. No coefficients are
adjusted in response to results. Historical 90 plus new 270 worlds total 360
unique requests and 17,400,000 cell occurrences, excluding separate regressions.

F1 uses independent Base, tectonic graph/noise/composition, selected Mantle and
Terrain oracles plus independent final rounding, complete byte replay and prior
identity checks. Diagnostic low<=8/high>=40, historical high-smooth H_previous>=40
and RMS_previous<=.25, coast bands and component sizes are not Landforms. Region
correspondences use every positive cell overlap; one-to-one overlap conservation
is distinguished from exact membership, and many-to-many graphs can contribute
to both split-before and merged-after counts.

| Observation | F1 treatment; formal closure not assumed unless stated |
| --- | --- |
| ARCH-E3-01 | Formally closed by owner in F1 authorization. |
| INFO-E3-01 | Complete payload freeze and permanent replay protection implemented; independent audit pending. |
| INFO-E2-01 | Registered gradient cutoffs 0, 1e-12, 1e-8, 1e-5, .001, .01, .1 in abstract height units per Grid radius; report eligibility/rotation/alignment sensitivity. |
| INFO-E2-02 | Exact cell-overlap graph records conserved, exact, split, merged, new and vanished regions, with all nonempty links and fractions. |
| ARCH-E1-03 | Expand real high-smooth evidence over 360 worlds, retaining the historical definition and sparse-sample limitations. |
| INFO-E2-04 | Graphical performance explicitly reserved for F2; no graphical optimization or new GPU claim in F1. |
| MINOR-B3-01 | Accepted residual, original strict allocation/origin assertions retained; reopen and record any recurrence. |

Earth motivates qualitative questions about lowlands, coherent high belts,
coasts and depressions; the abstract 0-99 scale is not physical altitude and
these diagnostics neither establish physical realism nor introduce numerical
Earth-equivalence acceptance thresholds. Any defect must be documented and
proposed for separate review before changing production behavior.

## F1 delivered for review

Historical 90/90 and new 270/270 pass: 17,400,000 cell occurrences, all 90 full
v0.0.87 payloads identical. Independent oracle maximum error 4.973799150320701e-14;
all final bytes agree. Elevation 70/70, Laboratory 42/42, Tectonics 38/38, Menu
16/16, Grid V01-V07, fresh Mantle audit, E2 270+108 and E3 90/90 pass. Solution
Debug/Release builds have zero warnings/errors. Strict cameras pass 216 sections
per configuration without recurrence. The module guide records full metrics,
quantization effects, overlap graphs, threshold sensitivity and reproduction.
INFO-E3-01 and INFO-E2-01/02 are technically addressed, pending review. ARCH-E1-03
remains limited by 120 qualifying occurrences; INFO-E2-04 stays reserved for F2.
No production source or earlier lock changed. No numerical failure was suppressed.
F1 awaits independent audit and owner acceptance; F stays open at 75%.
F2/F3/G have not started.

## F2 authorization

The owner formally accepts F1 and closes INFO-E3-01, INFO-E2-01 and INFO-E2-02.
These decisions supersede earlier pending-acceptance statements. Accepted main
progress remains 75% until F is formally closed. F2 alone is authorized; F3/G
and merges remain outside scope. ARCH-E1-03 and MINOR-B3-01 remain accepted
residual limitations; reopen the latter on recurrence. No profile recalibration
is authorized. Existing locks must not be regenerated.

## F2 delivered for review

Nine engine cases/1,377 raw rows and two native runs of 6,777 rows cover all eleven
views. Independent Node/libbrotli verifies the 90 complete payloads and four
negative controls; original F1 consoles are preserved with SHA-256 provenance.
One UI batch upload avoids its temporary copy: 99.523% lower mean steady allocation
median and 29/29 byte-identical native PNG pairs. Interactive tail timing worsens
in some groups; all raw results remain visible. No Engine/earlier-layer source,
profile, domain, contract or frozen lock changes. The guide records complete
methodology, budgets proposed for review and limitations.

F1 360/360, Elevation 70/70, Laboratory 42/42, Tectonics 38/38, Menu 16/16, Grid
BFS, historical E2/E3, fresh Mantle audit and strict camera checks pass. INFO-E2-04
is technically evaluated, pending independent review; physical-input/default-VSync
and driver-memory limitations remain. ARCH-E1-03/MINOR-B3-01 stay residual.
F2 awaits audit/owner acceptance, F stays open at 75%, and F3/G are not started.

## F3 authorization and delivery

The owner formally accepts F2, closes INFO-E2-04, accepts all eight budgets
conditionally on F2 hardware/methodology and retains the PixelMenuRenderer
optimization. These decisions supersede earlier pending F2 statements; they do
not imply an independent Auditor execution during F3. F and F3 remain open at
75% until explicit owner acceptance. G is inventory/proposal only, not started.

All full commands run from the clean 6604f61ddfa62f0c2064e389baadcc18bce2964e
base before changing tracked documentation/version. All 257 recorded source,
project and reference fingerprints remain exact; no C# producer, formula,
BALANCED profile, PRNG domain, contract or frozen reference changes. Full F1
passes 360/360 (17,400,000 cell occurrences), with 90/90 complete payloads exact.
Elevation 70/70, Laboratory 42/42, Tectonics 38/38, Menu 16/16, Grid BFS/regressions,
B/C/D/E historical matrices, E3 90/90, fresh Mantle audit and strict Debug/Release
cameras pass. No MINOR-B3-01 recurrence. All eleven native options run in nine
real worlds; 29 PNGs match accepted F2 exactly. Binary transport and original
console provenance support Auditor reproduction; developer execution is separate.

The unchanged F2 performance protocol observes four deviations: Large rebuild
P95 487.03 ms (>350), first visualization 571.56 ms (>500), upload/completion P95
25.32 ms (>15), frame P95 41.56 ms (>33.3). Diagnostic response 84.97 ms, stable UI
17,176 bytes/frame, sampled Engine increment 24,006,208 bytes and graphical
managed sample 139,198,176 bytes are within the accepted observed objectives.
These are conditional observations, not rigid CI assertions or universal
guarantees. No performance rerun, optimization or recalibration hides deviations.

INFO-F1-01/02 original consoles/complete binary package are provided, with
independent Auditor reproduction pending. INFO-F2-01 unfavorable latencies,
INFO-F2-02 instrumented retention and INFO-F2-03 statistical limits remain
explicit. ARCH-E1-03 and MINOR-B3-01 remain residual; reopen the latter on
recurrence. The reserved D invocation initially lacked its required frozen
registration marker; the original failure and corrected reserved-only rerun are
retained. No numerical configuration changes. G proposal identifies exporters,
instrumentation, build/visual duplicates and documentation chronology while
protecting all definitive references and dependencies. No file is removed.
The module guide and local output/elevation-f3 report record methods, raw
evidence, residual dispositions, reproduction commands and acceptance limits.


## G authorization and consolidation

The owner formally accepts F3 and WG-03-F, including all four conditional
performance deviations. Accepted progress is now **7/8 (87.5%)**; this supersedes
the historical pending statements above. G alone is authorized. It remains
implemented pending independent audit and owner acceptance; this roadmap is not
retired and Landforms is not authorized. Base: v0.0.90 /
7990cd82ac0e835abbd3ac060b5d0ddecc3404c8, verified clean locally and remotely.

Delivery v0.0.91: `chore(worldgen): consolidate elevation and remove obsolete artifacts`.
The current guide consolidates final architecture, formulas/BALANCED coefficients,
byte contract, conditioned budgets, permanent regressions and limitations.
All 103 productive/project fingerprints and twelve historical reference files
remain exact. Engine diagnostic facades, oracles/readers, Node auditor, strict
cameras, native measurement templates, budget procedure and PixelMenuRenderer
optimization remain. No earlier layer or productive numerical policy changes.

MINOR-F3-01 is technically corrected, subject to independent audit: exact
engine phases and CSV schemas, complete iteration/view groups, finite nonempty
nonnegative numerics, safe integer indices/counters and valid operation/storage
lengths. Two valid protocols and 50 negative controls pass; three malformed CLI
cases exit 1. All eight F3 budget records/witnesses are identical, including
rebuild/first-display/upload/frame deviations. Budgets remain conditional reports.

Dependency-reviewed retirement removes one optional C3 counterfactual exporter
and three capture methods/CLI routes. The exporter's numerical guard remains
in the permanent C matrix. Local cleanup removes 942 ignored files:
881 regenerable builds, 58 hash-identical images and three superseded helpers
(168,908,342 logical bytes). Canonical images, gallery links, original consoles,
unfavorable metrics/failures and the complete audit transport are preserved.
No preliminary inventory entry alone justified deletion. Historical source and
full prior documentation remain in Git at the accepted base.

Post-cleanup execution passes F1 360/360 (17,400,000 cells), exact 90/90 payloads,
Elevation 70/70, explicit D 81+189 variants, E 270+108 evaluations, E3 90/90,
Laboratory 42/42, Tectonics 38/38, Menu 16/16 and both Grid BFS sets. Fresh Node
and Mantle audits and strict Debug/Release camera assertions pass. Debug and
Release solution builds have zero warnings/errors. Full commands, original logs,
hash inventories, actual removals and dependency/gallery checks remain under
output/elevation-g. This is developer execution, not independent Auditor approval.

G does not repeat native GPU/manual input/DPI validation or infer physical VRAM
release. The four timing deviations, INFO-F1-02 independent replay qualification,
INFO-F2-01/02/03 and ARCH-E1-03/MINOR-B3-01 residual limits remain visible. No
camera recurrence occurs; the mandatory reopening rule is retained. G and the
overall WG-03 acceptance remain pending; progress stays 87.5%.


## Hotfixes

### HOTFIX-01: Elevation display formatting

- Version: v0.0.92. Commit: `fix(laboratory): round displayed elevation values`.
- Base: v0.0.91 / ec8c0c7cc740bb501f973ff8ed48d7f85f41e132.
- Owner authorization formally accepts G and closes MINOR-F3-01. This supersedes
  the historical pending G statements above; all eight accepted stages are retained.
- Height/contribution inspector text rounds to nearest integer, midpoint ties
  away from zero, with invariant formatting and no negative zero. Technical
  factors, RMS, noise, adaptation and amplitudes keep their decimal precision.
  Final height still reads the published byte; internal doubles, formulas,
  BALANCED, quantization, payloads, fixtures and view identities are unchanged.
- Status: implemented, pending owner manual review; WG-03 stays open.
- Developer validation: Laboratory 43/43 (including signed/midpoint/culture and
  real inspector checks), Elevation 70/70 and 90/90 complete integration payloads
  PASS. The independent Node/Brotli decoder verifies all 90 frozen payloads;
  engine/profile/reference fingerprints are unchanged. Debug/Release builds
  pass with zero warnings/errors; documentation links and git diff --check pass.
  Native/manual presentation validation remains with the owner.


### HOTFIX-02: Exceptional mountain systems

- Version: v0.0.93. Base: v0.0.92 / 5a79848eae7f0128f93dbfaca5326aafda1b29e4.
- Commit: `feat(worldgen): enhance exceptional mountain systems`.
- Status: implemented, pending visual review, independent technical audit and
  formal owner acceptance. WG-03 stays open; all eight main stages are retained.
- Adds localized nonnegative P to unchanged B+T+M+D. Natural maxima and graph
  key saddles distinguish peaks; compression-oriented compact envelopes blend
  by maximum, with exact outside-support preservation and no global scaling.
- Conceptual scale: 40 m/unit; theoretical 100=4,000 m is not encoded. Ocean 0,
  land 1-99, schema 1 and 24-byte header retained. Producer revision advances
  to 2; reader keeps revision 1. Historical execution/locks remain explicit.
- Small selects 1 exceptional summit, Medium 1-2, Large 2-3; ranks target
  88-99 / 78-87 / 70-77. No rigid distance constraint separates summits.
- Adds the gated Exceptional Mountain Systems view, shared buffers/camera,
  categorical colors and rounded previous/P/final inspection from real data.
- New evaluation: 36/36 worlds, seeds 0/17/-1/4, three types and three sizes;
  54 selected peaks, independent saddle floods and three measured P batches.
  New revision-2 payloads are provisional; all twelve historical references
  are preserved. Original unfavorable records and development failures remain
  in output/elevation-hotfix-02 alongside metrics, gallery and commands.
- Support .496-4.247% of land; mean rise .046-.249; affected compression ratio
  2.21-7.09. P construction median 14.67-125.42 ms, mean thread allocations
  2.05-12.70 MB on the recorded environment. These are descriptive observations.
- Final developer checks: Elevation 71/71, Laboratory 44/44, Tectonics 38/38,
  Grid (both 1,160,000 BFS sets) and Menu 16/16 PASS. All 90 historical
  revision-1 complete payloads remain exact; independent Node/Brotli audit
  and the separate 36-candidate revision-2 reader (seven negative controls)
  PASS. A historical F2 Small replay preserves its frozen payload.
- Native OpenGL captures cover Small/Medium/Large, both final and P views,
  selection/pan/zoom, stable publications and seven GL buffer deletions.
  Physical input, DPI, physical VRAM release and owner aesthetic approval
  are not inferred. Initial view-count test and development build failures
  remain in raw logs with successful final runs; no historical lock changes.
- Debug/Release builds pass without warnings/errors. Reproduction, source
  inventory and final scope/link checks are under output/elevation-hotfix-02.

### HOTFIX-02-FIX01: Exceptional mountain robustness

- Version: v0.0.94; base v0.0.93 / 765c50c9f1eeefebb460ac6fec15b6c75e8ecf83.
- Commit: `fix(worldgen): strengthen exceptional mountain systems`.
- Status: implemented and developer-verified; pending
  architectural review, independent audit and formal owner acceptance.
- Uses >=60 for connected high-mountain regions, progressive compact shoulders
  and the original rank bands/count targets. Preferred/expanded/adapted natural
  candidates precede explicit count reduction. Real integrity errors still fail.
- Quantized maximum/plateau, band, saddle and prominence checks protect every
  selected summit against later overlapping proposals. No minimum-60 surface
  clamp or global normalization is introduced.
- MAJOR-H02-01 and MINOR-H02-01/02/03/04/05 plus INFO-H02-01 are addressed
  through the recovery path, full-matrix/paired-manifest checks and revision-2
  engine/native/diagnostic-memory measurements. Provisional revision-2 references are not
  automatically accepted; all twelve historical fixtures remain protected.
- Evidence: output/elevation-hotfix-02-fix01. WG-03 remains open; no merges,
  Landforms or changes to B/T/M/D, BALANCED, CORE or quantization are authorized.
- Final matrix: 369/369 worlds (360 F1 + nine upper-count controls),
  17,835,000 cells, 606/606 requested summits, no actual count reductions.
  Controlled tests exercise all recovery levels, explicit reduction, actual
  CORE completion with insufficient candidates and atomic rejection of corrupt
  prerequisites. Preferred targets and seed cells match all 42 comparable
  v0.0.93 peak records.
- Published >=60 area: 4,101 ->37,771 cells relative to B/T/M/D; selected high
  regions contain 6-189 cells, prominence 6-99, maximum selected plateau 5.
  One sampled world contains two selected peaks in one high region. Two new
  nonselected maxima (65/67, prominence 1) are retained for review, not hidden.
- Elevation 72/72, Laboratory 44/44, Tectonics 38/38, Menu 16/16 and Grid's
  two 1,160,000 BFS sets PASS. Strict Debug/Release camera, 90/90 exact
  historical payloads, independent Node/Brotli, full paired 369-case manifest
  audit (16 negative controls), Mantle Binary Audit and builds PASS. All twelve
  historical fixtures are unchanged; no reference was regenerated.
- The retained quick mountain matrix also passes 36/36 worlds, including seed
  17, three repeated P constructions per case and post-quantization plateau
  assertions. Its outputs remain separate from the complete 369-case manifest.
- Revision-2 measurement: 1,377 engine rows and 7,389 native rows, all twelve
  diagnostic options. Five conditional timing targets are exceeded: Large
  rebuild P95 545.87 ms; first visualization 1,102.26 ms; diagnostic response
  363.14 ms; upload/completion P95 85.88 ms; frame P95 127.87 ms. Stable UI
  allocation 12,352 B/frame, sampled engine increment 34.68 MiB and sampled
  graphical managed memory 132.83 MiB are within their targets. These observations
  require review; timings remain nonblocking reports, not universal guarantees.
- Diagnostic P: nine actual facades, construction 19.23-107.90 ms, retained
  managed delta 2,880-157,320 B; cached reference identity preserved. Four native
  cold P activations take 133.41-251.44 ms including CPU and GL completion.
  Native instrumentation reports two live historical weak targets; full
  release is not inferred from this probe or from the seven deleted GL buffers.
- Native captures cover final/P/inspection in Small, Medium, Large and a grouped
  system. Camera/pan/zoom and publication identity checks PASS. Physical input,
  DPI, physical driver memory release and aesthetic acceptance remain with the
  owner/Auditor. Interrupted/development runs remain separately labelled.

### HOTFIX-02-FIX02: Result-preserving optimization

- Version: v0.0.95; base v0.0.94 / 57e09d09225e9251b9a490a0ab949a6b31e9a2e6.
- Commit: `perf(worldgen): optimize exceptional mountain systems`.
- Status: implementation/developer verification; pending independent audit and
  formal acceptance. WG-03 stays open; the revision-2 references are provisional.
- Before production changes, recaptured all 369 complete v0.0.94 payloads and
  compared them with FIX01; froze exact IEEE754 little-endian P/previous fields,
  complete summit metadata and recovery, with hashes. The twelve historical
  fixtures and all unfavorable FIX01 measurements remain preserved.
- Before optimization, measured separate P construction, resampling, double/
  integer prominence, nine full engine cases and twelve native views. Large
  component medians: P 93.23 ms, resampling 26.82 ms, double prominence 9.28 ms,
  quantized prominence 10.94 ms. These are local observations, not fixed budgets.
- Uses private temporary prominence workspaces and stable counting order for
  integer heights; keeps exact descending height/ascending CellId order for
  doubles. Quantizes only trial-modified cells, restores rejected bytes,
  reuses accepted analyses/saddles, scores reserves only during recovery and
  reuses the producer's sampled previous heights. No persistent world cache,
  formula/PRNG/quantizer/envelope/threshold change or CORE change is introduced.
- MINOR-H02F1-01: P03 includes all twelve views through option 23, with exact
  response coverage and a negative omission control (53 negatives total).
- MINOR-H02-02: complete raw/published plateau census uses full cell overlap,
  not only the representative or >=60 maxima. Frozen terrain has 67 newly
  created unselected raw maxima and 24 published maxima (22 below 60, two >=60,
  none >=70); these are descriptive overlap classifications, not landforms.
- FIX01 technical results retained: MAJOR-H02-01 recovery; MINOR-H02-01
  quantized validation; MINOR-H02-03 matrix; MINOR-H02-04 paired manifest;
  INFO-H02-01 construction/retention measurements. Complete census and
  MINOR-H02-05 performance reevaluation continue in this delivery; no formal
  observation closure or independent Auditor execution is inferred.
- Evidence: output/elevation-hotfix-02-fix02. Final identity, regression and
  comparable performance results are recorded after execution below.
- Final identity PASS: 369/369 complete payloads, 17,835,000 exact IEEE754
  P/previous pairs, all 606 complete summit records and all recovery records.
  Elevation 73/73, Laboratory 44/44, Tectonics 38/38, Menu 16/16, both Grid
  BFS sets, strict cameras, historical 90/90, Node/Brotli, Mantle audit and
  Debug/Release builds PASS. The twelve historical references remain unchanged.
- Large P-construction medians improve 33.1-50.9%; median allocations fall
  from 20.64-22.17 MB to 7.52-7.65 MB. Full-generator medians improve
  44.7-46.1%; Large CORE rebuild medians improve 15.2-44.0%.
- Corrected comparable budgets (before ->after): rebuild P95 753.09 ->413.54 ms;
  first visualization 732.93 ->725.44 ms; diagnostic response including view 23
  127.71 ->192.99 ms; upload/completion P95 10.35 ->9.58 ms; frame P95
  31.65 ->29.86 ms. The first three still exceed their unchanged targets;
  the diagnostic-response deterioration is retained, not filtered out.
- Stable UI allocations 21,248 B/frame, sampled engine increment 31,625,368 B
  and graphical managed sample 149,706,728 B are within targets. Five of eight
  conditioned indicators are within target. No universal or statistical
  significance claim follows from the nine-repetition protocol.
- Residual attribution: unchanged Tectonics validation measures 145-163 ms
  per Large case; CORE's prevalidated candidate envelope is about .04 ms.
  Supplemental real startup traces separate initial execution/mesh/first draw
  and lazy P inspection. First selected-frame CPU 72-81 ms versus 5-6 ms
  repeated, with about 6.1-7.6 MB versus 11-12 KB allocated. Initial GPU
  completion spikes remain visible. These traces explain included work;
  they do not establish a sole cause for every official outlier.
- Game/rendering source is unchanged. Full native measurements retain CPU,
  GPU timeline, completion waits and two live historical weak targets; physical
  VRAM release/full managed ownership are not inferred. No threshold relaxation,
  discarded unfavorable sample, new world cache or definitive reference freeze.

### HOTFIX-03 — Published Elevation cell labels (v0.0.96)

- Authorized visual-only delivery from v0.0.95,
  `24a57708b524e65f1066e9813002657aba488900`.
  Commit: `feat(laboratory): display elevation cell labels`.
  Implementation remains pending owner visual review; WG-03 stays open.
- Final Elevation alone displays its published byte, including ocean 0, at
  cell centers. Camera scale below 18 framebuffer pixels/world unit hides
  labels. Existing bitmap digits use integer 2-4 pixel scales, snapped origins
  and dark backplates; no selector, numerical calculation or payload changes.
- Viewport row/column culling and canonical coordinates cover cylindrical
  images. Cached 0-99 strings and a value enumerator avoid frame allocations;
  existing GPU/text resources are reused in batches of at most 256 labels.
  Camera, picking, engine source and frozen references are unchanged.
- Three added headless groups check exhaustive visible-label equivalence,
  Small/Medium/Large, seams, repeated copies, poles, zoom limits, framebuffer
  scaling, minimized/nonperiodic viewports, published bytes, all 24 views and
  zero warmed enumeration allocations in Large.
- Native OpenGL captures cover Small/Medium/Large Pangea and Large Continents/
  Archipelagos, readable scales 18/36/72, fit hiding, seam selection, 1,000
  complete turns and diagnostic-view exclusion. All five complete native
  payload hashes match the provisional frozen baseline; navigation/view
  changes retain publication identity. Existing seven Grid buffer names are
  deleted on unload; labels add no GPU objects.
- Large, 1280x720, 828 labels at scale 18: full-frame CPU medians/P95 (ms)
  Pangea 4.49/5.38, Continents 2.80/3.52, Archipelagos 3.20/5.77. Label-only
  medians/P95: 2.36/3.04, 1.02/2.18, 0.86/1.03. Warmed label-only passes
  allocate 0 managed bytes; full UI frames retain their existing allocations.
  All raw samples/outliers, including fit-hidden P95 9.87 ms, are preserved.
- Local methodology: .NET 10.0.13, Windows 10.0.26300, NVIDIA RTX 3050 Laptop,
  OpenGL 3.3 NVIDIA 592.00; VSync off, 12 warm-up and 60 measured samples per
  phase. CPU, GPU timeline and completion waits are separate; the isolated
  label-pass probe excludes map scissoring, while full-frame samples exercise
  the actual production scissor. These are hardware-conditioned observations,
  not universal budgets or independent Auditor approval.
- Evidence and native reproduction source: `output/elevation-hotfix-03/`
  (local ignored artifacts). Physical input, real monitor-DPI transitions and
  final owner visual acceptance remain manual. No physical VRAM-release claim
  or closure of earlier hotfix observations is inferred.
- Final validation PASS: Laboratory 47/47 (including all three new groups),
  Elevation 73/73, Tectonics 38/38, Menu 16/16, Grid's 1,160,000 geometry and
  1,160,000 API BFS comparisons, strict camera diagnostics, Node/Brotli 90/90
  historical payloads with four negative controls, Mantle 15/15 buffers and
  60/60 bindings. Debug/Release solution builds: zero warnings/errors.
  All five native seam frames are identical after 1,000 turns. The changed
  documents' 19 relative links/anchors and git diff --check pass.

### HOTFIX-03-FIX01 - Elevation cell inspection clarity (v0.0.97)

- Authorized visual-only delivery from v0.0.96,
  `da31d35f0c59dd654f3696b733de8264886a20bb`.
  Commit: `fix(laboratory): improve elevation cell inspection clarity`.
  WG-03 remains open; visual review and formal acceptance remain with the owner.
- Final Elevation alone shows the published byte and its conceptual 40 m/unit
  equivalent, followed by aligned signed rounded B/T/M/D/P contributions and
  CellId/PlateId/LandmassId/coastal steps/profile. Rounded terms never determine
  the final value. Existing blue styling and map labels are preserved.
- DATOS TECNICOS starts collapsed for a new publication or after leaving this
  view. It retains the complete previous diagnostic string and its G9/G17
  formats; expanded height and scroll bounds include every wrapped line.
  Selection retains the expansion preference; rebuild discards stale summaries.
- A small cached read-only inspection model separates content from UI state,
  layout and drawing. Shared layout/hit bounds route the toggle through the
  existing window. Only a plus bitmap glyph is added; all ten digit glyphs,
  map-label/renderer source, engine algorithms and binary fixtures are unchanged.
  Elevation checks link the existing bitmap metrics needed by shared layout.
- Native OpenGL captures cover Pangea Small, Continents Medium and Archipelagos
  Large with collapsed/expanded/scrolled/collapsed-again panels. Three complete
  payload hashes match the frozen provisional baseline, and three complete
  frames are identical before/after expansion, scrolling and collapse.
- Evidence/reproduction: `output/elevation-hotfix-03-fix01/` (local ignored
  artifacts). Native routing is programmatic, not proof of physical mouse input
  or real monitor-DPI transitions. Owner manual validation remains pending.
- Validation PASS: Laboratory 49/49, Elevation 73/73 (including historical
  matrices/locks), Menu 16/16, both 1,160,000-case Grid BFS sets and the
  independent Node/Brotli 90-payload audit with four negative controls.
  Debug/Release solution builds: zero warnings/errors. Stable summary/wrapping
  cache reads allocate zero managed bytes in the headless regression.

### HOTFIX-03-FIX01 font-size follow-up (v0.0.98)

- Owner requests smaller inspector text after visual review of v0.0.97.
  Summary headings, names and values now use the standard sidebar bitmap size;
  the final published height retains only a modest two-pixel emphasis.
  Layout, technical details, map labels and published data remain unchanged.
- Commit: `fix(laboratory): reduce elevation inspection font size`.
  WG-03 stays open for manual owner validation.
- Validation: Laboratory 49/49, Debug/Release builds with zero warnings/errors,
  real native captures for three world types/sizes and unchanged publications.
  Evidence: output/elevation-inspection-font/ (local ignored artifacts).

### HOTFIX-04 - Adaptive Coastal Transition (v0.0.99 candidate)

- Actual verified base: v0.0.98 / 40158c8b7317c53257865ca602ae5523ca76afff,
  world-elevation. The planned v0.0.98 was consumed by the owner's font change;
  this task increments the effective version without overwriting that work.
- Revision 3: H=B+T+M+D+P+C with localized C<=0. B/T/M/D/P, BALANCED, old
  streams, CORE and prior layers are unchanged. Reader preserves revisions 1/2;
  schema 1 and the 24-byte header/lengths remain unchanged. Internal historical
  execution preserves the exact revision-2 mountain candidates and checks.
- Distance, previous height, existing RMS, compression,
  component extent and independent coherent periodic variation shape C.
  All quantized >=60 cells are unchanged. Raw and quantized saddle witness
  paths protect selected summit prominence; no global normalization, minimum
  mountain clamp, coastline change, terrain cut or new geographic stage exists.
- Laboratory appends Coastal Transition (24), gated by completed revision 3.
  Its fixed negative scale uses the existing mesh/buffers. Final Elevation
  retains small-font clarity, actual final bytes and exclusive cell labels;
  the inspector adds previous height and C without summing rounded terms.
- Numerical matrix PASS: 369/369, 17,835,000 exact frozen previous/P IEEE754
  pairs, 606 complete summit/recovery records, independent raw/published
  saddles/prominences, all high cells and uninfluenced interiors preserved.
  Separate Node/Brotli validation checks all 369 complete payloads against
  frozen Landmass and old candidate hashes, with five negative controls.
- Ocean-land edges with jump >=20: 327,965 ->7,555 (-97.70%). All nine strata
  have predominantly low coasts; their 1-3 shares are 71.49-89.83%, rocky 4-10
  shares 9.86-25.50%, and 11+ shares .31-3.10%. These are observations, not quotas.
- Residual visual risk: Archipelagos' raw C footprint covers about 67-69% of
  land, including sub-byte changes; <=10 land grows from 9.10% to 43.19%.
  Complete slope, seam, shore-run, low-region and C-gradient results retain
  unfavorable changes. No physical-geology or aesthetic acceptance is inferred.
- Original eight budgets are unchanged. Five are observed within target.
  Rebuild P95 621.79 ms >350; first visualization 577.28 ms >500; diagnostic
  response 167.16 ms >100. Upload/completion P95 7.00 ms, frame P95 30.96 ms,
  stable UI 15,928 B, sampled engine increment 33,467,584 B and graphical
  sample 147,298,056 B are within their original conditional targets.
  No matched contemporaneous old-engine run establishes sole attribution to C.
- Evidence: output/elevation-hotfix-04/; provisional payloads and all unfavorable
  logs retained, fixed-scale CPU gallery plus actual native revision-2/3/C
  comparisons. Native protocol covers all thirteen views and unchanged buffers;
  physical input/DPI and physical VRAM remain unverified. WG-03 stays open.
- Final executable regressions PASS: Elevation 74/74 (including historical
  matrices/locks), Laboratory 50/50, Tectonics 38/38, Menu 16/16, both
  1,160,000-comparison Grid BFS sets, strict camera checks, historical
  90-payload Node/Brotli audit and new-directory Mantle Binary Audit.
  Debug/Release solution builds report zero warnings/errors. Budget parser
  passes all 55 negative controls across four protocols, including views 23/24.
- Original failed runs are retained: two Laboratory assertions still expected
  24 selector entries and the domain regression expected five streams. Their
  test expectations now include the appended view/domain, preserving all old
  identities. The final complete reruns pass; no failure log was overwritten.
- Candidate delivery remains pending independent audit and owner visual
  acceptance. This hotfix does not close WG-03 or authorize Landforms.

### HOTFIX-04-FIX01 - exact-identity performance optimization (v0.0.100 candidate)

- Verified base f573e2b2f640d218b0f91ac49374ca9be1df90c7 / v0.0.99,
  world-elevation, clean local/remote state. Commit:
  `perf(worldgen): optimize adaptive coastal transition`.
- Pre-edit freeze and post-edit comparison: 369/369 complete revision-3 payloads,
  107,010,000 IEEE754 B/T/M/D/P/C values and all 606 summit/prominence/saddle/
  recovery records match exactly. Independent Node/Brotli checks bind complete
  payloads, fields, Landmass and metadata. Twelve historical fixtures, the old
  revision-2 manifest and its SHA inventories are preserved. No definitive
  reference consolidation or revision/algorithm/profile/quantizer change occurs.
- Sample pre-detail heights once, retain original neighbor order for RMS, and
  borrow P's temporary roughness/compression for C. Diagnostic activation shares
  the initial cohort; the inspector only changes initialization order, not text
  or values. No complete world workspace survives construction. CORE, prior
  layers, labels and renderer remain unchanged.
- MINOR-H04-01 technically addressed: isolated phases include C and revision 3,
  guarded by exact bytes and omitted-C/revision-only negatives. MINOR-H04-02:
  eight independent synthetic alternative-path/plateau/seam/polar cases and
  malformed metadata controls. Both remain subject to independent review.
- Matched primary campaign: complete-generation medians improve in 7/9 cases;
  coupled diagnostic medians improve 16.0-36.5%. Two generator medians worsen.
  Primary original-budget results: rebuild P95 630.90 ms >350, first display
  783.60 ms >500, diagnostic response 104.41 ms >100. These adverse results
  remain visible. Upload/completion P95 7.60 ms, frame P95 15.82 ms, stable UI
  16,560 B/frame, sampled Engine increment 33,495,608 B and graphical managed
  sample 150,917,512 B remain within unchanged 15/33.3/128KiB/64MiB/256MiB limits.
- Reverse-order native repetition uses the exact saved binaries, retaining the
  original campaigns: first display 560.83 ->548.72 ms, diagnostic response
  154.72 ->95.41 ms. Original Engine rows are reused, not remeasured there.
  Do not replace the unfavorable primary samples or claim universal compliance.
- INFO-H04-01: reader/generator/layer/CORE splits identify substantial unchanged
  input validation cost; Large prevalidated CORE envelope medians are .04-.05 ms.
  Adverse end-to-end timing variation has no uniquely established GC/JIT/driver
  cause. MINOR-H02-05 remains open for budget review. INFO-H04-02: available
  reference inventory integrity is verified; historical chronology is not
  independently authenticated by hashes alone.
- Final checks: Elevation 74/74, Laboratory 50/50, Tectonics 38/38, Menu 16/16;
  both 1,160,000-case Grid BFS sets, strict camera, 90 historical Elevation
  buffers and Mantle Binary Audit PASS. Debug/Release: zero warnings/errors.
  Primary native before/after: 33/33 exact PNGs. Physical input/DPI, universal
  latency, exact instantaneous peaks and physical VRAM remain unestablished.
- Evidence/reproduction: output/elevation-hotfix-04-fix01/ (ignored local
  provisional material), including raw unfavorable results, reverse-order runs,
  inventories, report, gallery and commands. WG-03 remains open; independent
  audit and owner acceptance are pending. No Landforms, merge or roadmap closure.

### Final consolidation (v0.0.101)

- Owner authorization formally accepts HOTFIX-03, HOTFIX-04 and HOTFIX-04-FIX01.
  Reconstruction 630.90/350 ms, first display 783.60/500 ms and diagnostic
  response 104.41/100 ms are accepted conditionally. All eight original budgets
  remain unchanged; accepted deviations are not reclassified as passing timings.
  Earlier pending delivery statements are historical and superseded accordingly.
- MINOR-H04F1-01: the independent Node oracle now uses AwayFromZero after
  clamping. Positive/negative midpoint and adjacent-double controls, clamp/ocean
  controls and deliberate banker-rounding payloads detect the former mistake.
  The production quantizer and all productive source files remain unchanged.
- Definitive references in tests/worldgen/elevation/references preserve 369 exact
  revision-3 payloads, the matching 369 historical revision-2 payloads, complete
  Landmass buffers and exact 606-summit/prominence/saddle/recovery metadata.
  The manifest locks individual/combined B/T/M/D/P/C fields, historical P/previous,
  complete physical/logical lengths and hashes, request identities and source
  v0.0.100 / fa8a066932de0277cc727b449fa95ef2929a74f5.
  All twelve earlier references, including revision 1, remain unchanged.
- Verification from a clean clone uses the permanent --elevation-reference-identity
  matrix and independent --references Node audit. It does not require local
  provisional manifests. Original complete field archives, source inventories,
  raw favorable/adverse observations and captures remain preserved locally;
  content hashes alone do not independently authenticate capture chronology.
- Retire only the obsolete coastal optimization snapshot/profiler, morphology
  exporter and redundant candidate auditor, plus their temporary CLI routes.
  Synthetic saddle controls migrate unchanged into CoastalSaddleChecks. Scalar
  coast/quantization controls, measurement modes, all numerical oracles, strict
  camera checks, budget evaluator and old revision readers remain. Original
  experiment source is recoverable at fa8a066932de0277cc727b449fa95ef2929a74f5.
- Preserve ARCH-E1-03, MINOR-B3-01 and previously recorded residuals. MINOR-H02-05
  remains a conditionally accepted performance limitation; INFO-H04-01 retains
  reader/timing attribution limits. INFO-H04-02's routine local-reference
  dependency is removed, while its chronology limitation remains explicit.
- No engine, Laboratory, morphology, profiles, quantization, CORE, earlier
  layers or GenerationRevision change. This consolidation does not close WG-03,
  retire this roadmap, merge branches or authorize Landforms.
- Completed validation: permanent 369/369 replay (all six fields and 606 full
  summit records), corrected Node/Brotli complete reference/field audit, 90
  historical revision-1 payloads, Elevation 75/75, Laboratory 50/50, Tectonics
  38/38, Menu 16/16, both 1,160,000-case Grid BFS sets, strict camera and fresh
  Mantle Binary Audit PASS. Debug/Release: zero warnings/errors; displayed
  version v0.0.101. All 2,270 original v0.0.100 evidence files and twelve old
  fixtures retain their hashes. Relative links/anchors and whitespace pass.
  Evidence and current reproduction commands: output/elevation-consolidation/.
  This is developer verification, not a new independent Auditor approval or
  authorization to close WG-03.

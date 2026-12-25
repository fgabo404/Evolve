# WG-03 Elevation roadmap

**Repository:** fgabo404/Evolve. **Branch:** world-elevation.
**Current delivery:** D2, v0.0.82, implemented; review, independent audit and owner acceptance pending.
**Accepted base:** D1, v0.0.81, 68fe996c419b8416f61a287445b4dbe6efb58998.
**Commit:** `feat(laboratory): integrate mantle adjustment calibration`.

## Progress

Accepted main increments: **4/8 (50%)**. C is formally closed by the owner.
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
| D2 | Laboratory & Calibration | Implemented; review/audit/acceptance pending |
| D3 | Consolidation & Validation | Pending; not authorized |
| E | Terrain Detail & Integration | Pending |
| F | Calibration & Final Validation | Pending |
| G | Cleanup & Consolidation | Pending |

C and D each consist of the three deliveries listed above.

## Permanent boundaries

- CORE alone owns execution, publication, progress, errors and invalidation.
- Preserve Grid, R/M/Influence/Mantle, Landmass, binary contracts and historical fixtures.
- One double-precision relief engine serves Pangea, Continents and Archipelagos;
  RealEarth remains unavailable. The selected Continental Base is unchanged BALANCED.
- Final ocean height is 0 and land 1-99; intermediate heights remain double,
  without final quantization, bathymetry, physical-altitude claims or world normalization.
- Complete Elevation remains unavailable until authorized integration in E;
  private contributions are not CORE stages and cannot publish partial ElevationData.
- D2 displays B + T + M provisionally. Tectonic Alignment keeps B + T for comparison.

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
| MINOR-B3-01 | **Accepted residual limitation**, per C1 authorization. Original combined zero-allocation/bounded-origin assertion in LaboratoryWrappingChecks.Allocations failed once (34/35), then passed isolated (35/35), B4/B5 (37/37). Cause undetermined; original raw failing stdout unavailable among retained local files. Preserve records and the unmodified assertion. Reopen only on reproduction. |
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
dotnet run --project .\tests\worldgen\elevation\Evolve.WorldGeneration.Elevation.Checks.csproj --configuration Release --no-build -- --tectonic-consolidation .\output\elevation-c3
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
The [module guide](readme.md#c3-selected-balanced-relief) records metrics, residual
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
universal budget or isolated F benchmark. The [module evaluation](readme.md#c3-balanced-residual-evaluation)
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
gain configuration (MINOR-D1-02). Both resolutions await independent review.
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
records developer chronology. Production Mantle defaults to BASELINE. WG-03
remains 50% formally accepted. D2 awaits review and owner selection.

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

# WG-03 Elevation roadmap

**Repository:** fgabo404/Evolve. **Branch:** world-elevation.
**Current delivery:** C3, v0.0.80, implemented; review, independent audit and owner acceptance pending.
**Accepted base:** C2, v0.0.79, 6aa1616b4b470728e7386464f25ffac2e5eaa5fe.
**Commit:** `feat(worldgen): consolidate balanced tectonic relief`.

## Progress

Accepted main increments: **3/8 (37.5%)**. C delivery: 3/3; C acceptance: 2/3.
The owner accepts C2 and definitively selects BALANCED for all three implemented
WorldTypes in the C3 authorization. This does not formally close C or authorize D.

| Increment | Delivery | Status |
| --- | --- | --- |
| 00 | Preparation and structure | Formally accepted |
| A | Immutable contracts and publication boundaries | Formally accepted |
| B | Continental geometry, regional generation and selected BALANCED Base | Formally closed by owner |
| C1 | Tectonic Relief Generation | Formally accepted with observations |
| C2 | Laboratory & Calibration | Formally accepted with observations in C3 authorization |
| C3 | Consolidation & Validation | Implemented; review/audit/acceptance pending |
| D | Mantle Adjustment | Pending; not authorized |
| E | Terrain Detail & Integration | Pending |
| F | Calibration & Final Validation | Pending |
| G | Cleanup & Consolidation | Pending |

C remains one main increment with the three existing deliveries. No subdivisions,
new roadmaps, branch merges or automatic final acceptance are introduced.

## Permanent boundaries

- CORE alone owns execution, publication, progress, errors and invalidation.
- Preserve Grid, R/M/Influence/Mantle, Landmass, binary contracts and historical fixtures.
- One double-precision relief engine serves Pangea, Continents and Archipelagos;
  RealEarth remains unavailable. The selected Continental Base is unchanged BALANCED.
- Final ocean height is 0 and land 1-99; intermediate heights remain double,
  without final quantization, bathymetry, physical-altitude claims or world normalization.
- Complete Elevation remains unavailable until authorized integration in E;
  private contributions are not CORE stages and cannot publish partial ElevationData.
- No Mantle Adjustment, Terrain Detail, Landforms, Hydrology or G cleanup in C3.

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
| MINOR-C1-01 | C3 completes independent BALANCED counterfactuals over all 90 cohorts, including edge/distance ownership, quantiles, affected regions, normal transitions and seam metrics. Proposed resolution: retain the accepted approximation with measured residuals; final audit/acceptance pending. |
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
C3 and WG-03-C remain pending review/audit/owner acceptance; D is not authorized.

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
Final observation disposition and C3/C closure belong to independent review and owner acceptance.

Manual owner validation, physical DPI/native input, GPU driver memory release and
geological realism are not inferred from programmatic rendering. No accepted
historical observation is silently closed. No D work or branch merge is authorized.

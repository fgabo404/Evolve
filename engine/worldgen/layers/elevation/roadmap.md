# WG-03 Elevation roadmap

**Repository:** fgabo404/Evolve. **Branch:** world-elevation.
**Current delivery:** C1, v0.0.78, pending architectural review, independent audit and owner acceptance.
**Accepted base:** v0.0.77, ae6ebb626ca3dc097827519d1504cf7a0dfe7b1a.
**Commit:** `feat(worldgen): implement tectonic relief generation`.
The clean base and matching remote branch SHA were verified before implementation.

## Progress

Delivery and formal acceptance of the completed main increments: **3/8 (37.5%)**.
The owner formally accepts B5 and closes all of B in the C1 authorization.
C1 is implemented, not accepted. C delivery: 1/3; C acceptance: 0/3.
Checked deliveries do not imply automatic acceptance of an open increment.

| Increment | Functional delivery | Status |
| --- | --- | --- |
| 00 | Preparation and structure | Formally accepted |
| A | Immutable contracts and publication boundaries | Formally accepted |
| B | Continental geometry, regional generation, calibration and selected BALANCED | Formally closed by owner |
| C1 | Tectonic Relief Generation | Implemented; review/audit/acceptance pending |
| C2 | Laboratory & Calibration | Pending; not authorized |
| C3 | Consolidation & Validation | Pending; not authorized |
| D | Mantle Adjustment | Pending |
| E | Terrain Detail & Integration | Pending |
| F | Calibration & Final Validation | Pending |
| G | Cleanup & Consolidation | Pending |

C is one main increment with three complete functional deliveries, not a list of
small technical tasks. C1 builds the common private engine and evidence. C2 will
integrate interactive diagnostics and calibrate provisional coefficients only
when authorized. C3 will consolidate and validate the selected model. No new
roadmap is created. D-G and branch merges require separate authorization.

## Permanent boundaries

- CORE alone controls execution, publication, progress, errors and invalidation.
- Preserve Grid, R/M/Influence/Mantle, Landmass, frozen contracts and fixtures.
- One common Elevation engine serves Pangea, Continents and Archipelagos;
  RealEarth remains unavailable. Never generate missing-type placeholder data.
- Ocean height is 0; final land is 1-99. Intermediate values use double.
  No bathymetry, physical altitude field or per-world maximum normalization.
- Continental Base is the selected BALANCED 1-40 calculation. C1 does not recalibrate it.
- Private contributions are not CORE stages. No partial ElevationData is published.
  Complete Elevation remains unavailable until authorized integration in E.
- No Mantle Adjustment, Terrain Detail, Landforms or Hydrology in C1.
- Retain necessary historical tests/locks/tools until explicitly authorized cleanup.

## Accepted history and traceability

| Delivery | Version / commit | Owner status |
| --- | --- | --- |
| 00 | v0.0.70 / a78562fc5a6989ac6491aab94dd3843912a7b7cb | Accepted |
| A | v0.0.72 / af985495e8b40af047b8365884007c4c4bfff486 | Accepted |
| B1 | v0.0.73 / fb6473ca8f3ab3723eaeedd02f5ed97206f073f6 | Accepted |
| B2 | v0.0.74 / 20222c41e74876eb9aeb612394054d42257cf539 | Accepted |
| B3 | v0.0.75 / 993f0a94fbe377a0e3e449614889a93a2f039a2d | Accepted in B5 authorization |
| B4 | v0.0.76 / 6646cf78c21fc8af3977770536ee12f8cb49e395 | Accepted in B5 authorization |
| B5 / complete B | v0.0.77 / ae6ebb626ca3dc097827519d1504cf7a0dfe7b1a | Formally accepted/closed in C1 authorization |

Detailed historical deliveries, measurements, prior statuses and original
observations remain in the [exact pre-C1 roadmap snapshot](https://github.com/fgabo404/Evolve/blob/ae6ebb626ca3dc097827519d1504cf7a0dfe7b1a/engine/worldgen/layers/elevation/roadmap.md).
This compact roadmap supersedes its delivery-time pending gates, not its evidence.
The [module guide](readme.md), unchanged 189-hash B2 lock, 270-hash B3 lock,
independent ContinentalBaseOracle and all necessary calibration sources remain
in the active tree. No reference is regenerated or deleted.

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
| Native presentation | Preserve [Laboratory](../../../../game/laboratory/readme.md) input/DPI/GPU/zoom limitations. C1 adds no interactive view and makes no new native/GPU claim. |

The Architect reported direct recovery of B3 VERSION and its oracle/calibration/
production source files from GitHub, and matching B4 HEAD. This is architect-reported
retrieval, not an independent Auditor test execution or an explanation of the old 404.
Available B3 check/rerun logs remain unchanged locally; their SHA-256 values and
the original assertion-source fingerprint are recorded in the linked historical snapshot.

## C1 implementation and acceptance boundary

- generation/TectonicGeometry.cs: immutable nearest active-edge guides for the three
  deformation channels, using accepted periodic Grid neighbors. These are new
  orientation/proximity metadata; published general distance and Gaussian fields
  are neither recomputed nor replaced.
- generation/TectonicRelief.cs: one signed provisional engine, ELVTECT1, two seed
  words, periodic morphology subordinate to actual deformation. Separate core,
  foothill/regional uplift, rift/shoulders and bounded secondary shear.
- ContinentalBase adds only immutable input-reference binding, not changed math,
  seed consumption or BALANCED coefficients. C1 composes with that exact base.
- Existing Elevation Checks add controlled source/sign/topology/connected-belt/
  noise tests and 27 actual CORE worlds (three types, three sizes, seeds 0/1/-1).
  Synthetic values stay exclusively in tests. No Game source or new project changes.
- The [module guide](readme.md#c1-private-tectonic-relief) records exact provisional
  formulas, coefficients, normalization units, morphologic intent and limitations.

Technical acceptance checks assert determinism, isolated streams, finite values,
exact zero oceans, retained land identity, immutable inputs, coherent seam/open
poles, signed response, accepted Base hashes and absence of partial publication.
Morphologic statistics and diagnostic pictures are evidence for review, not
approved aesthetics, calibrated thresholds or proof of physical geology.

## Validation and reproduction

Use the existing Elevation project. Diagnostic output stays ignored under
output/elevation-c1/: 27 rows in worlds.csv, 135 PNGs, one indexed gallery and logs.
Images use fixed scales, actual Grid polygons and the production calculation;
they are CPU diagnostics, not Laboratory/GPU captures. Generation timings exclude
CORE, replay, metrics and PNGs, after one initial warm-up. Concurrent regression
load affects timings. No peak-memory or final performance budget is inferred.

```powershell
dotnet build .\Evolve.sln --configuration Release
dotnet run --project .\tests\worldgen\elevation\Evolve.WorldGeneration.Elevation.Checks.csproj --configuration Release --no-build -- --tectonic-relief-controls
dotnet run --project .\tests\worldgen\elevation\Evolve.WorldGeneration.Elevation.Checks.csproj --configuration Release --no-build -- --tectonic-relief-diagnostics .\output\elevation-c1
dotnet run --project .\tests\laboratory\Evolve.Laboratory.Checks.csproj --configuration Release --no-build
dotnet run --project .\tests\worldgen\grid\Evolve.WorldGeneration.Grid.Checks.csproj --configuration Release --no-build
dotnet run --project .\tests\worldgen\tectonics\Evolve.WorldGeneration.Tectonics.Checks.csproj --configuration Release --no-build
dotnet run --project .\tests\menu\Evolve.Menu.Checks.csproj --configuration Release --no-build
$auditDirectory = Join-Path '.\output' ('elevation-c1-audit-' + [Guid]::NewGuid().ToString('N'))
dotnet run --project .\tests\worldgen\tectonics\audit\Evolve.Mantle.BinaryAudit.csproj --configuration Release --no-build -- .\tests\worldgen\tectonics $auditDirectory
dotnet build .\Evolve.sln --configuration Debug
git diff --check
```

The controls-only flag executes four synthetic/control groups, not the real-world
matrix or earlier suites. The diagnostics flag runs the full Elevation suite and
exports C1 evidence; no-argument execution runs the same checks without exports.
Actual results follow below once execution finishes. C1 remains pending review,
independent audit and owner acceptance. Do not start C2/C3 or merge branches.

## Executed C1 results

| Verification | Actual developer evidence |
| --- | --- |
| Full Elevation suite | 55/55 groups, including 27/27 real C1 worlds and unchanged 90 BALANCED / 270 B3 / 189 B2 references |
| Final controlled rerun | 4/4 source/sign/topology/noise groups after accessor-argument diagnostic hardening |
| Laboratory, isolated | 37/37; 0 Pan/VisibleCopies bytes for 100,000 turns at each size; MINOR-B3-01 did not recur |
| Grid | V01-V06 PASS: 1,160,000 geometry + 1,160,000 API independent BFS comparisons; V07 not rerun |
| Tectonics / menu | 38/38 groups / 16/16 checks |
| Mantle binary audit | New empty output/elevation-c1/mantle-audit-016628be2b04429f8d42bf06a1e7024b; 15/15 buffers, 60/60 bindings, 2,900,000 words, 29 source fingerprints PASS |
| Nine-project solution | Debug and Release: 0 warnings/errors |
| Historical evidence | Both numeric locks and available original B3 logs remain byte-identical; no frozen upstream source/buffer changes |
| Diagnostic export | 27 CSV rows, 135 fixed-scale CPU PNGs and one gallery; no Laboratory changes or images tracked in Git |
| Documentation and whitespace | Relative targets/anchors and git diff --check PASS |

Initial Create timings are 14.4614-150.029 ms; managed allocations 918,504-3,307,512
bytes, excluding upstream generation, metrics, replay and PNGs. The module guide
contains per-type/size means and morphology indicators. Concurrent tests affect
times; this is not a benchmark budget or peak-memory claim.

Signed applied relief spans -6.724..31.791 and provisional land 1..54.610; 21
land-cell occurrences reach the protected land floor. Sparse-source orientation
is approximate, the inherited influence band is finite and visible hexagonal
facets/bands remain possible. Physical/aesthetic acceptance is not inferred.
All parameters remain provisional for C2; no C2/C3 work or branch merge is authorized.

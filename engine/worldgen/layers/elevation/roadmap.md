# Evolve — WG-03 Elevation roadmap

**Repository:** `fgabo404/Evolve`
**Working branch:** `world-elevation`
**Roadmap registration base:** `develop`, v0.0.69
**Registration commit:** `chore(project): consolidate documentation and remove obsolete artifacts`
**Registration SHA:** `c2b159a4fe1445545ff88af070b89a69d29d508f`
**Status:** WG-03-00/A/B1 formally owner-accepted; B2 authorized and delivered for review. B3 and C-G remain gated.

## Progress tracker

> **Current gate:** WG-03-B2 delivered; architectural review, independent audit and formal acceptance pending.
> **Next:** WG-03-B3 — Calibration & Validation (not authorized).
>
> Delivery progress: **2/8 (25%)** · `██░░░░░░`
> Formal acceptance: **2/8**. B substage delivery: **2/3**; substage acceptance: **1/3**. B remains incomplete.

- [x] **WG-03-00 — Preparation & Structure** — formally owner-accepted
- [x] **WG-03-A — Architecture & Contracts** — formally owner-accepted after favorable architecture review and independent APPROVED WITH OBSERVATIONS, no blockers
- [ ] **WG-03-B — Continental Base** — incomplete; B1 accepted, B2 delivered
  - [x] **WG-03-B1 — Continental Geometry** — formally owner-accepted after independent APPROVED WITH OBSERVATIONS, no blockers
  - [x] **WG-03-B2 — Regional Base Generation** — implemented; review/audit/acceptance pending
  - [ ] **WG-03-B3 — Calibration & Validation** — not authorized
- [ ] **WG-03-C — Tectonic Relief** — pending
- [ ] **WG-03-D — Mantle Adjustment** — pending
- [ ] **WG-03-E — Terrain Detail & Integration** — pending
- [ ] **WG-03-F — Calibration & Final Validation** — pending
- [ ] **WG-03-G — Cleanup & Consolidation** — pending

A checked item means delivery completed, not automatic owner acceptance.
Update this tracker with each authorized delivery and acceptance; do not
advance stages automatically. Final integration remains separately gated.

---

## Goal and constraints

Build one deterministic, Earth-inspired elevation engine for Pangea,
Continents and Archipelagos. Canonical ocean height is 0; terrestrial height
is 1–99. No bathymetry, negative elevations or separate physical-height field.
RealEarth remains unavailable. Preserve all accepted Grid, Tectonics and
Landmass data, frozen profiles, contracts and geography. Consume existing
tectonic and mantle fields rather than regenerate them. CORE remains the
exclusive publication/lifecycle authority; Laboratory consumes production
results. No downstream landform classification, hydrology, climate or biomes.

## Delivery sequence

| Increment | Scope | Acceptance gate |
| --- | --- | --- |
| WG-03-00 — Preparation & Structure | Create branch from approved base, document decisions, plan directory layout, update VERSION. No source changes. | Verify remote base, documentation consistency and exact preservation of all other files; owner acceptance. |
| WG-03-A — Architecture & Contracts | Design immutable ElevationData, evaluate LayerData<byte>, validate prerequisites, define schema/profile/random domains, CORE integration and Laboratory presentation boundary. | Approved contract; range, identity, immutable storage, rejection and lifecycle checks; no partial result published as final. |
| WG-03-B — Continental Base | Common regional engine with immutable WorldType profiles; seam-aware coastal distance/component geometry and two regional fields; avoid distance-only central mounds. B1 geometry, B2 shared base, B3 calibration. | Plausible regional diversity and interior lowlands, deterministic results, preserved geography; explicit substage acceptance. |
| WG-03-C — Tectonic Relief | Use actual compression, extension, shear, boundary and influence fields; evaluate elongated connected mountain belts, depressions and structural variation. | Demonstrable tectonic dependence, coherent morphology and controlled influence; frozen fields unchanged. |
| WG-03-D — Mantle Adjustment | Evaluate signed vertical motion as primary regional uplift/subsidence signal; potential/flow only if justified. | Calibrated bounded contribution; avoid double counting tectonic effects and preserve Mantle outputs. |
| WG-03-E — Terrain Detail & Integration | Controlled multiscale detail, common generator composition, type profiles where justified, canonical quantization and final validation; production Laboratory view. | Complete immutable candidate, ocean 0, land 1–99, no geography mutation, CORE atomic publication. |
| WG-03-F — Calibration & Final Validation | Multi-seed statistical, visual, technical and performance evaluation across all nine world-type/size combinations; independent audit. | Approved numeric criteria, deterministic replay, upstream hashes, morphology, seam, saturation, regressions and owner technical acceptance. |
| WG-03-G — Cleanup & Consolidation | Retire temporary tests, experiments, outputs and unused diagnostic views; retain indispensable regressions/fixtures and final visualization; consolidate permanent documentation and retire this roadmap. | Verify dependencies, identical approved production results, Debug/Release builds and permanent regressions; administrative owner acceptance. |

Each increment requires explicit approval before implementation and a stop
after delivery. No automatic transition or merge. Exact algorithms, numerical
parameters, schema, rounding/saturation and statistical thresholds remain
open until approved. Do not normalize each world by its maximum height
without explicit design approval.

B is delivered in three independently gated substeps: B1 computes coastal
distance/component geometry only; B2 generates regional base fields; B3 calibrates
and validates. B1 delivery does not complete or authorize the remainder of B.
In C, major cordilleras must be primarily tied to convergent plate joins, using
actual Boundary, Compression, Influence and Distance for position, orientation, intensity
and extent. Coastal distance must not become a substitute mountain-placement rule.

## Proposed internal structure

```text
engine/worldgen/layers/elevation/
  readme.md
  roadmap.md
  ElevationLayer.cs
  ElevationData.cs
  ElevationGenerator.cs
  ElevationProfile.cs
  generation/
    ContinentalBase.cs
    ContinentalGeometry.cs
    TectonicRelief.cs
    MantleAdjustment.cs
    TerrainDetail.cs
tests/worldgen/elevation/
game/laboratory/                  (existing; extend only as authorized)
definitions/worldgen/             (existing; extend only as authorized)
```

File names and boundaries are proposals, not a required class count. Create
source/test directories only with useful contents in authorized increments;
no empty placeholders or new projects in WG-03-00. Maintain existing module
boundaries and AGENTS.md conventions.

The four contributions are private generation work, not separate CORE stages.
Evaluate diagnostic views from the same engine during B–E using an approved
diagnostic path; do not publish partial Elevation as Completed or duplicate
generation in the UI. Keep temporary diagnostics out of the permanent contract
unless separately approved.

## Validation and closure

Cover Small (20,000), Medium (45,000) and Large (80,000) for each supported
world type with multiple seeds. Establish numeric acceptance thresholds before
final validation; assess distribution, saturation, mountain continuity,
tectonic/mantle contribution, coastline invariance, horizontal seam,
determinism, failure/retry/rebuild, memory and latency. Record actual evidence
separately from planned checks. Preserve indispensable tectonic fixtures,
hashes and permanent regressions. Use ignored output/ for temporary evidence.

After WG-03-G acceptance, integrate `world-elevation` → `world` →
`develop` by fast-forward only with separate owner authorization.

## Current gate

WG-03-00/A/B1 are formally owner-accepted. B2's regional base is private working
data, delivered for review without enabling complete Elevation or a Laboratory
view. Stop before B3. Increment VERSION with authorized project commits.

## WG-03-A delivery

Base v0.0.71 / 3619815f82b581db84ee5ec32eaa12521140cd31; delivery v0.0.72.
Commit message: `feat(worldgen): establish elevation architecture and contracts`.
The owner's explicit A design/implementation authorization superseded the former
"A not authorized" gate. The subsequent B1 instruction formally accepted 00/A;
delivery and formal acceptance remain separately tracked.

- Implemented: immutable LayerData<byte> header/view, exact input validation,
  unavailable ElevationLayer, isolated four-process stream factory and inactive
  topographic presentation helper; see the permanent Elevation README.
- Added: one headless Elevation project to the solution, without packages/OpenTK.
- Not implemented: terrain contributions, geographic profiles, live Elevation
  selector/rendering, RealEarth, following layers or another orchestrator.
- Architectural review of implementation: favorable, as reported in B1 authorization.
- Independent technical audit: APPROVED WITH OBSERVATIONS, no blockers, as reported by the owner.
- Formal owner acceptance of WG-03-00/A: recorded from the B1 instruction; this does not claim a new developer-independent audit execution.

A01-A13 run as individually named headless groups; A14/A15 are separate mandatory
regression/build commands. Executed results are recorded after validation, not
inferred from the approved design. No temporary fixtures/reference files are
regenerated. All earlier frozen sources and fixtures remain protected.

### Executed WG-03-A validation

- A01-A13: 13/13 named headless groups PASS, including Small/Medium/Large,
  synthetic contract cases for all three implemented WorldTypes, actual upstream
  Pangea integration, legacy rejection, retry/history and periodic presentation.
- A14: Tectonics 38/38, Laboratory 35/35, menu 16/16, complete Grid V01-V06
  (1,160,000 geometry BFS + 1,160,000 Grid API comparisons) PASS. Independent-code
  Mantle binary utility: 15/15 buffers, 60/60 bindings, 2,900,000 float words and
  29 source fingerprints PASS. These are developer executions, not a new
  independent audit verdict or owner acceptance.
- A15: nine-project solution Debug and Release builds PASS with zero warnings
  and errors; the final Elevation Release runner also passes after targeted
  gradient/RealEarth coverage additions. Initial test syntax error was corrected
  before these successful runs. Restore used the unchanged user NuGet setup.
- Preservation: all 175 captured prior source/fixture hashes match the base;
  no CORE/Grid/Tectonics/Landmass algorithm, frozen profile, fixture, prior
  Laboratory/menu source or project was modified. No reference export occurred.
- No GPU/native/visual acceptance is claimed: A12 exercises actual presentation
  functions and existing camera/picker headlessly with test-only synthetic heights.
  No geographic generation, numeric calibration or performance benchmark applies
  to this contract-only delivery. At that delivery B-G remained unauthorized;
  the later B1 authorization below supersedes only B1's gate.

## WG-03-A accepted informative observations

- INFO-01: review GenerationRevision during WG-03-E; not changed in B1.
- INFO-02: improve topographic palette when actual heights exist; not changed in B1.
- INFO-03: expand productive coverage progressively, complete in WG-03-F. B1 adds 27 actual upstream worlds, not full terrain validation.
- INFO-04: accept the documented provenance limitation; normal CORE supplies the coherent upstream cohort. No extra upstream metadata is invented.

## WG-03-B1 delivery and executed evidence

Base v0.0.72 / af985495e8b40af047b8365884007c4c4bfff486; delivery v0.0.73.
Commit: `feat(worldgen): establish continental geometry for elevation`.
Only B1 was implemented at that delivery; its architecture review, independent
audit and formal owner acceptance were initially pending. B2 authorization now
records formal B1 acceptance below. No height/profile/terrain noise, tectonic
force application, PRNG consumption, new binary publication or live view is added.

Files: production generation/ContinentalGeometry.cs; test
ContinentalGeometryChecks.cs; existing Elevation entry point; Engine project
(named friend-test access only); VERSION and the two Elevation documents plus
the general world-generation roadmap. No upstream source/API/fixture changes.

| ID | Executable mapping / result |
| --- | --- |
| B1-01 | ExactOracle: independent per-cell terrestrial shortest paths on controlled fixtures, PASS. |
| B1-02 | Coasts: all real land/ocean-edge land cells have zero distance, PASS. |
| B1-03 | Oceans: exact/relative ocean sentinel -1, PASS. |
| B1-04 | ShortestPaths: interior minimum-neighbor recurrence, PASS. |
| B1-05 | Seam: connected seam patch and complete even-column periodic translation invariance, PASS. |
| B1-06 | Poles: full-width northern/southern bands have no fictitious coast, PASS. |
| B1-07 | Components: canonical IDs and descending paths within separate masses, PASS. |
| B1-08 | Statistics: independent counts, fractions, coastline, maximum, mean and full histograms, PASS. |
| B1-09 | EdgeCases plus controlled oracle: singleton, narrow, irregular, coastless, empty and invalid inputs, PASS. |
| B1-10 | RelativeScale: equal 0.1 relative depth at 10/15/20 steps across sizes, PASS. |
| B1-11 | Immutable: exact replay, read-only histograms/metadata, internal visibility and no OpenTK dependency, PASS. |
| B1-12 | ProductiveMatrix: all 27 real upstream worlds; independent full-field Dijkstra on every map, PASS. |
| B1-13 | Same matrix: all prior buffer identities and complete payload digests retained, PASS. |
| B1-14 | Same matrix and retained A13: actual ElevationLayer fails without publishing provisional heights, PASS. |
| B1-15 | Permanent Grid/Tectonics/Laboratory/menu/Mantle regressions and nine-project Debug/Release builds, PASS; details below. |

A01-A13 plus the B1 groups: 25/25 executable groups PASS. The shared
B1-12/13/14 group performs the real matrix once and checks 1,305,000 canonical
cells. All production worlds succeeded; no failed seed was replaced or hidden.
The final runner was rerun after tightening diagnostic path/culture handling:
25/25 groups PASS again; all 27 complete distance hashes, upstream hashes and
geometric summaries match the first run exactly. Timing naturally varies;
the ignored CSV/check log contains that final execution. All 27 SVG documents
also parse as XML, and a diagnostic destination outside output/ is rejected.

### Actual 27-world measurements

.NET 10 Release, installed Microsoft.NETCore.App 10.0.13 / SDK 10.0.402;
Windows 10.0.26300, x64, Intel64 Family 6 Model 154 Stepping 3.
A controlled geometry warm-up precedes the matrix. Each row is one measured
geometry calculation excluding generation, checked Landmass reading, independent
oracle, replay, hashing and SVG export. Managed allocated bytes come from the
current-thread counter. Concurrent regressions, tiering, GC and scheduling affect
wall time; this table records the first full run, not an exclusive benchmark, retained
heap/peak measurement or a performance acceptance threshold.

| Type | Size | Seed | Land components | Coastal land cells | Max steps | Mean land steps | Geometry ms | Allocated B |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Pangea | Small | 0 | 4 | 448 | 49 | 15.773 | 1.9341 | 114064 |
| Pangea | Small | 1 | 3 | 395 | 50 | 17.425 | 1.5951 | 114688 |
| Pangea | Small | -1 | 12 | 642 | 51 | 15.544 | 1.5014 | 116048 |
| Pangea | Medium | 0 | 2 | 732 | 69 | 20.873 | 3.5087 | 255056 |
| Pangea | Medium | 1 | 6 | 694 | 58 | 20.067 | 3.5729 | 257440 |
| Pangea | Medium | -1 | 10 | 943 | 62 | 21.377 | 2.7448 | 258000 |
| Pangea | Large | 0 | 3 | 889 | 96 | 31.457 | 6.9623 | 453104 |
| Pangea | Large | 1 | 4 | 1174 | 85 | 24.150 | 6.5222 | 457472 |
| Pangea | Large | -1 | 10 | 1480 | 71 | 22.550 | 6.2940 | 457096 |
| Continents | Small | 0 | 3 | 677 | 29 | 7.243 | 1.6647 | 113936 |
| Continents | Small | 1 | 2 | 446 | 40 | 11.702 | 2.1224 | 113960 |
| Continents | Small | -1 | 5 | 709 | 31 | 7.687 | 1.8366 | 115016 |
| Continents | Medium | 0 | 4 | 1046 | 42 | 10.822 | 11.8572 | 255536 |
| Continents | Medium | 1 | 3 | 1089 | 36 | 10.659 | 3.8312 | 257680 |
| Continents | Medium | -1 | 6 | 957 | 48 | 13.375 | 4.1428 | 257544 |
| Continents | Large | 0 | 3 | 1103 | 70 | 19.514 | 9.4796 | 453184 |
| Continents | Large | 1 | 2 | 896 | 81 | 23.986 | 15.5489 | 453728 |
| Continents | Large | -1 | 4 | 1261 | 55 | 16.505 | 8.9489 | 456344 |
| Archipelagos | Small | 0 | 31 | 1927 | 9 | 1.995 | 1.7524 | 114736 |
| Archipelagos | Small | 1 | 30 | 2063 | 7 | 1.655 | 3.2377 | 113464 |
| Archipelagos | Small | -1 | 35 | 1932 | 7 | 1.810 | 1.7150 | 113936 |
| Archipelagos | Medium | 0 | 38 | 3042 | 16 | 3.138 | 3.5833 | 249616 |
| Archipelagos | Medium | 1 | 32 | 3270 | 12 | 2.788 | 4.3606 | 249632 |
| Archipelagos | Medium | -1 | 23 | 3090 | 14 | 2.863 | 3.4999 | 248616 |
| Archipelagos | Large | 0 | 38 | 4665 | 19 | 3.588 | 6.3657 | 441544 |
| Archipelagos | Large | 1 | 39 | 4441 | 20 | 3.845 | 26.2040 | 439912 |
| Archipelagos | Large | -1 | 34 | 4215 | 20 | 4.263 | 6.5795 | 438584 |

For seed 0 the largest observed depth is Pangea Large 96 steps (0.48 relative),
Continents Large 70 (0.35) and Archipelagos Large 19 (0.095). These summarize
existing geography, not new continent/island classification thresholds.
Histograms and component shares are checked for every component, not inferred
from global means. Exact distance fingerprints and source payload hashes are reproducible
in ignored `output/elevation-b1/worlds.csv`; 27 SVG maps show the same production
geometry with exact per-cell tooltips. They are diagnostics, not GPU captures or
approved elevations. Optional exports are not permanent fixtures or Git content.

### Executed regressions and preservation

- Grid V01-V06 PASS: 1,160,000 independent geometry BFS comparisons and
  1,160,000 Grid API comparisons; ten CORE integration groups. V07 benchmark
  mode was not repeated because Grid algorithms/APIs are unchanged.
- Tectonics 38/38, Laboratory 35/35 and menu 16/16 PASS. Tectonics verifies all
  75 historical buffers and full integrated compatibility, including frozen profiles.
- Independent-code Mantle utility PASS: 15/15 complete binaries, 60/60 input
  bindings, 2,900,000 float words and 29 source fingerprints. This is a developer
  execution of the separate verification tool, not independent auditor acceptance.
- Nine-project Evolve.sln Debug and Release builds PASS with zero warnings and
  errors; both Game ProductVersion values match root VERSION v0.0.73.
- Captured SHA-256 values for 183 prior C#/project/reference files: 181 unchanged;
  only the authorized Engine project friend grant and Elevation entry point differ.
  No CORE, Grid, Tectonics, Landmass, accepted profile, prior Elevation data/layer/
  domains, prior test logic or historical fixture was modified. No reference export.
- Relative links/anchors across all 26 Markdown documents and git diff --check
  PASS. Diagnostic files stay ignored under output/elevation-b1, including the
  optional Mantle verification report directory; no evidence is a permanent fixture.

### Remaining boundaries

No Laboratory graphical validation is needed for an unchanged UI and no enabled
new view; none is claimed. RealEarth remains unavailable. Statistical/morphologic
terrain calibration, physical units, height curves, regional fields, cordilleras
and final performance budgets remain outside B1. At B1 delivery the stop was for
review/audit/acceptance; subsequent B2 authorization supersedes B2's gate only.

## WG-03-B1 formal acceptance and audit observations

The owner formally accepts WG-03-B1 at v0.0.73 /
fb6473ca8f3ab3723eaeedd02f5ed97206f073f6, following the independent
APPROVED WITH OBSERVATIONS verdict with no blockers. The B2 instruction and
owner's clarification provide the provenance of this acceptance and disposition:

- ARCH-01 — RESOLVED: successful repetition of the Mantle binary auditor
  reported by the owner. This report is distinct from the new developer run below.
- ARCH-02 — reclassified as MINOR-01, nonblocking. B2 is authorized to correct
  defensive ownership and add the specific alias regression.
- ARCH-03 — INFO: distance relative to Grid.Rows is geometric, not physical or
  topographic. Preserve this interpretation.
- ARCH-04 — INFO: time and allocation measurements are indicative; they establish
  neither maximum memory nor definitive budgets.

MINOR-01 is technically corrected in B2: Component clones the supplied frequency
array before wrapping it; B2-01 retains and modifies that original array after
construction, and the complete histogram/coast count remains unchanged. The
previous tests are retained. No accepted distance or statistic semantics changes.
The correction awaits B2 review/audit rather than declaring new acceptance.

## WG-03-B2 delivery

Base v0.0.73 / fb6473ca8f3ab3723eaeedd02f5ed97206f073f6; delivery v0.0.74.
Commit: `feat(worldgen): implement regional continental elevation base`.
B2 architecture review, independent audit and formal owner acceptance are pending.
B remains incomplete; B3 and following increments are not authorized.

Implemented: one internal ContinentalBase engine with immutable, explicit Pangea/
Continents/Archipelagos ElevationProfile selections. It combines the initial
level, bounded coastal reduction, component-area offset and two continuous
periodic fields from exactly two ELVBASE1 seed words. The existing periodic noise
primitive is reused unchanged. Land values remain doubles in provisional [1,40],
ocean exactly zero, with no per-world extrema normalization or final byte
quantization. Area conditioning does not repeat the coast-distance curve.
The [module guide](readme.md#regional-continental-base-wg-03-b2) specifies exact
formulas, coefficients, units, API, memory and diagnostic conventions.

Created: ElevationProfile.cs, generation/ContinentalBase.cs, and test-only
ContinentalBaseChecks.cs / ContinentalBaseDiagnostics.cs. Modified: Component
ownership, the existing Elevation runner, test-only Partition visibility for
fixture reuse, VERSION, relevant module/general roadmap and overview references.
No project, package, binary contract, public generation layer, CORE/Grid/
Tectonics/Landmass algorithm, frozen profile or historical fixture is changed.

### B2 executable mapping and actual results

| ID | Mapping / result |
| --- | --- |
| B2-01 | DefensiveHistogram: mutate the retained constructor array and attempt writable-wrapper access; original histogram intact, PASS. |
| B2-02 | Profiles: complete known types, immutable internal state, finite coefficients, scale hierarchy, common interval, invalid/RealEarth rejection, PASS. |
| B2-03 | Domain: exact first two ELVBASE1 words for signed/extreme seeds and isolation after other process draws, PASS. |
| B2-04 | Determinism: exact doubles, changed-seed variation and immutable access, PASS. |
| B2-05 | Periodicity: exact x=0/1 seam equality, repeated images and continuous seam values/derivatives, PASS. |
| B2-06 | Poles: actual odd-column centers, no invented coastal edges, bounded open-Y field, PASS. |
| B2-07 | Range: finite positive land [1,40], ocean 0, nonquantized values and checked invalid inputs, PASS. |
| B2-08 | Resolution: exactly equal normalized samples and shared height coefficients across all three map sizes, PASS. |
| B2-09 | Geography: unchanged land/ocean, canonical IDs and geometry, PASS. |
| B2-10 | Shapes: single-cell, narrow, irregular and seam components across all three profiles, PASS. |
| B2-11 | NotDistanceOnly: varying heights at equal coast distance and low interiors below higher coastal regions, PASS. |
| B2-12 | ProfileDifferences: different outputs under identical controlled geography and seed, PASS. |
| B2-13 | ProductiveMatrix: 27/27 worlds, all cells checked, full base/field replay, PASS. |
| B2-14 | Same matrix: unchanged preceding publication identities/digests and no Elevation output after actual executor rejection, PASS. |
| B2-15 | Grid/Tectonics/Laboratory/menu/Mantle regressions and nine-project Debug/Release builds PASS; evidence below. |

A/B1/B2 runner: 38/38 executable groups PASS, including the previous 27-world
B1 oracle matrix and the new 27-world B2 matrix. No failed case was replaced,
hidden or retried with alternative parameters. The B2 matrix spans 1,305,000
canonical cells and all nine type/size combinations with seeds 0,1,-1.
The final runner strengthens replay checks to byte-for-byte double comparisons,
including signed zero: 38/38 groups PASS again. All 189 field/source digests
and all descriptive statistics match the first diagnostic run; only indicative
timing/allocation measurements can vary. The original CSV/images remain intact;
the single console log includes both executions.

### Actual B2 27-world matrix

.NET 10 Release / SDK 10.0.402, Windows x64 (full runtime/CPU recorded in the
diagnostic gallery). Controlled calls warm profiles/geometry/base first. Each
measured Create includes geometry, its scratch allocations, domain setup and
regional heights; upstream generation, checked Landmass reading, replay,
statistics and images are outside that interval. GC thread allocation counters
measure allocations, not retained/peak process or GPU memory. Other suites ran
concurrently; these timings are not definitive performance budgets (ARCH-04).

Percentiles below are P05 / P25 / P50 / P75 / P95. The standard deviation is the
population statistic and quantiles interpolate at (N-1)p. Correlation is Pearson
against exact terrestrial coastal steps. They describe this run, not accepted
morphological criteria.

| Type | Size | Seed | Land min–max | Mean | SD | Percentiles | Coast r | Base ms | Allocated B |
| --- | --- | ---: | --- | ---: | ---: | --- | ---: | ---: | ---: |
| Pangea | Small | 0 | 11.642–32.035 | 20.788 | 3.392 | 16.213 / 18.297 / 20.117 / 22.948 / 27.325 | -0.413 | 4.7915 | 274864 |
| Pangea | Small | 1 | 6.347–36.400 | 17.146 | 5.945 | 9.832 / 13.205 / 15.629 / 19.769 / 30.306 | 0.554 | 4.8974 | 275160 |
| Pangea | Small | -1 | 8.323–26.992 | 20.696 | 3.816 | 13.131 / 18.204 / 21.526 / 23.572 / 25.890 | -0.109 | 5.1051 | 276944 |
| Pangea | Medium | 0 | 11.209–31.849 | 21.418 | 3.841 | 16.217 / 18.379 / 20.787 / 24.233 / 28.007 | -0.250 | 15.4769 | 615576 |
| Pangea | Medium | 1 | 3.509–36.308 | 17.834 | 5.975 | 8.843 / 13.606 / 16.330 / 22.094 / 28.110 | -0.065 | 10.5721 | 618392 |
| Pangea | Medium | -1 | 5.478–25.728 | 19.477 | 3.264 | 12.864 / 17.922 / 19.504 / 21.679 / 24.462 | -0.275 | 11.8206 | 619192 |
| Pangea | Large | 0 | 9.135–27.875 | 19.990 | 3.057 | 15.680 / 17.816 / 19.753 / 22.185 / 25.084 | 0.231 | 17.0276 | 1094104 |
| Pangea | Large | 1 | 4.427–36.414 | 17.063 | 6.144 | 8.027 / 13.015 / 15.481 / 21.459 / 28.843 | 0.376 | 22.7216 | 1098168 |
| Pangea | Large | -1 | 9.729–29.006 | 21.625 | 3.307 | 14.868 / 19.802 / 22.435 / 24.013 / 25.650 | 0.459 | 17.0472 | 1098384 |
| Continents | Small | 0 | 5.748–26.689 | 18.894 | 3.536 | 13.092 / 16.282 / 18.935 / 21.664 / 24.528 | 0.365 | 3.9378 | 274448 |
| Continents | Small | 1 | 3.104–34.269 | 18.096 | 6.179 | 8.326 / 13.300 / 17.997 / 22.505 / 28.577 | 0.215 | 4.4181 | 274704 |
| Continents | Small | -1 | 6.153–28.852 | 19.569 | 3.429 | 14.022 / 17.013 / 20.099 / 22.105 / 24.481 | 0.412 | 4.2615 | 275656 |
| Continents | Medium | 0 | 7.044–27.247 | 18.485 | 3.461 | 13.223 / 15.909 / 18.233 / 21.042 / 24.504 | 0.369 | 9.1001 | 616312 |
| Continents | Medium | 1 | 2.728–28.296 | 15.388 | 5.195 | 7.564 / 11.519 / 15.246 / 18.950 / 24.028 | 0.035 | 11.2947 | 618480 |
| Continents | Medium | -1 | 4.673–27.688 | 19.283 | 3.347 | 13.505 / 17.016 / 19.867 / 21.727 / 24.072 | 0.209 | 10.2860 | 618464 |
| Continents | Large | 0 | 1.104–27.925 | 19.240 | 3.629 | 13.760 / 16.774 / 18.930 / 22.006 / 25.104 | 0.442 | 16.3557 | 1094264 |
| Continents | Large | 1 | 4.308–25.547 | 14.562 | 4.579 | 7.928 / 10.469 / 14.671 / 17.965 / 22.364 | 0.110 | 15.4278 | 1094760 |
| Continents | Large | -1 | 8.579–28.417 | 18.899 | 3.149 | 13.874 / 16.456 / 18.937 / 21.263 / 23.958 | 0.153 | 17.6796 | 1097552 |
| Archipelagos | Small | 0 | 1.000–26.106 | 11.518 | 5.152 | 3.107 / 7.915 / 11.178 / 15.316 / 20.177 | 0.398 | 3.8107 | 276384 |
| Archipelagos | Small | 1 | 1.000–27.086 | 10.427 | 5.154 | 2.436 / 6.600 / 10.198 / 13.870 / 19.984 | 0.406 | 3.6927 | 275048 |
| Archipelagos | Small | -1 | 1.000–26.588 | 12.886 | 3.718 | 6.942 / 10.574 / 12.816 / 15.187 / 18.869 | 0.451 | 4.3969 | 275712 |
| Archipelagos | Medium | 0 | 1.000–23.572 | 11.400 | 4.569 | 3.633 / 8.328 / 11.391 / 14.527 / 19.175 | 0.341 | 13.4907 | 612000 |
| Archipelagos | Medium | 1 | 1.000–26.535 | 11.959 | 5.461 | 3.479 / 7.521 / 11.981 / 16.193 / 21.001 | 0.338 | 11.0538 | 611864 |
| Archipelagos | Medium | -1 | 1.000–27.037 | 13.401 | 3.846 | 7.066 / 11.044 / 13.366 / 15.703 / 19.591 | 0.436 | 11.0256 | 610368 |
| Archipelagos | Large | 0 | 1.000–26.030 | 11.619 | 4.840 | 3.846 / 8.141 / 11.458 / 14.931 / 19.599 | 0.415 | 20.1587 | 1084224 |
| Archipelagos | Large | 1 | 1.000–26.565 | 11.565 | 5.521 | 2.779 / 7.572 / 11.102 / 15.420 / 21.282 | 0.498 | 14.8820 | 1082608 |
| Archipelagos | Large | -1 | 1.000–26.936 | 13.803 | 4.130 | 7.276 / 11.057 / 13.779 / 16.273 / 21.017 | 0.547 | 20.2847 | 1081032 |

Observed total base ranges: Pangea 3.509–36.414; Continents 1.104–34.269;
Archipelagos 1–27.086. No world reaches the upper bound. Archipelagos contains
1,464 land-cell samples clamped to the lower endpoint across its nine worlds;
Pangea/Continents contain none. This is visible descriptive evidence for B3,
not a claim of accepted plateau/coast morphology or a reason to recalibrate B2.
Coastal correlation ranges from -0.413 to 0.554 for Pangea, 0.035 to 0.442 for
Continents and 0.338 to 0.547 for Archipelagos. Region structure is not inferred
from correlation alone; controlled cases separately demonstrate low interiors
and higher coastal land at fixed approved geography.

### Diagnostics and evidence boundaries

Ignored output/elevation-b2 contains one index.html with relative links, 108
CPU-rendered PNGs (four fixed-scale views for each world), worlds.csv,
components.csv (386 canonical component rows), histograms.csv (40 bins/world)
and the console log. World CSV additionally includes full neighbor/seam edge
differences, field differences, endpoint counts and seven complete field/source
hashes. The gallery defines scales and reproduction; images use actual Grid
centers/corners without a live Laboratory view or a copied terrain algorithm.
No output file becomes a permanent reference fixture or Git content.

The new binary-audit run used a new empty destination:
output/elevation-b2/mantle-audit-5d6fc01208dd4ed9bf02aed223c5fbc7.
Do not overwrite historical references when reproducing: choose another unused
directory. These developer checks do not replace independent audit or owner
acceptance. Large-region morphology, shelf/plateau prevalence, saturation,
profile calibration and visual acceptance remain for separately authorized B3.
No Tectonic Relief, Mantle Adjustment, Terrain Detail, erosion, hydrology or
Landforms is implemented, and complete Elevation remains unavailable in Lab/CORE.

### Executed regression and preservation evidence

- Nine-project Evolve.sln builds in Debug and Release: PASS, zero warnings and
  errors. Both compiled Game ProductVersion values are v0.0.74.
- Tectonics 38/38; Laboratory 35/35; menu 16/16; Grid V01-V06 PASS, including
  1,160,000 independent geometry BFS and 1,160,000 Grid API comparisons. V07
  performance mode was not repeated because accepted Grid algorithms are unchanged.
- Mantle binary auditor in the new empty directory above: 15/15 complete files,
  60/60 logical/input bindings, 2,900,000 float words, 29 numeric source fingerprints
  PASS. No reference export or regeneration; execution by Dev, not a new Auditor verdict.
- Of 192 captured prior source/project/JSON/binary/CSV file hashes, 189 remain
  identical. Only the authorized histogram-copy implementation and two directly
  affected Elevation test entry/helper files differ; no upstream or fixture edits.
- All 27 B2 coast-distance hashes and all 81 upstream digests match the retained
  B1 diagnostic evidence. The B2 tests do not depend on that local evidence;
  this is a separate optional preservation comparison, not a new permanent fixture.
- CSV consistency: 386 component totals and weighted means, all 1,080 histogram
  bins and exact edge counts match the 27 world records. All 108 PNGs decode
  at expected size; all 219 relative gallery references resolve. Sampled images
  were inspected by Dev as CPU diagnostics, not native GPU or owner acceptance.
- The output folder contains 116 ignored files / approximately 35.8 MB, including the
  three new Mantle reports and console log. Existing output evidence is untouched.

Exact repeat was verified on the installed .NET 10 environment; cross-runtime/
platform bit equivalence has not been demonstrated. Numerical profile freezing,
geographic calibration and visual acceptance remain future authorized work.
Stop after B2 publication for architectural review, independent audit and owner
acceptance. Do not begin B3 or merge branches.

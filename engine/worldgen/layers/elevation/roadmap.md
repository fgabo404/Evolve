# Evolve — WG-03 Elevation roadmap

**Repository:** `fgabo404/Evolve`
**Working branch:** `world-elevation`
**Roadmap registration base:** `develop`, v0.0.69
**Registration commit:** `chore(project): consolidate documentation and remove obsolete artifacts`
**Registration SHA:** `c2b159a4fe1445545ff88af070b89a69d29d508f`
**Status:** WG-03-00/A/B1/B2/B3/B4 formally owner-accepted. B5 consolidates owner-selected BALANCED for all three WorldTypes; implemented pending review/audit/acceptance. WG-03-B remains open; C-G remain gated.

## Progress tracker

> **Current gate:** WG-03-B5 consolidation delivered; architectural review, independent audit and owner acceptance pending.
> **Next:** B5 review and explicit owner closure of WG-03-B; WG-03-C is not authorized.
>
> Delivery progress: **2/8 (25%)** · `██░░░░░░`
> Formal acceptance: **2/8**. B substage delivery: **5/5**; substage acceptance: **4/5**. B remains open pending B5 acceptance and formal closure.

- [x] **WG-03-00 — Preparation & Structure** — formally owner-accepted
- [x] **WG-03-A — Architecture & Contracts** — formally owner-accepted after favorable architecture review and independent APPROVED WITH OBSERVATIONS, no blockers
- [ ] **WG-03-B — Continental Base** - B1-B4 accepted; BALANCED selected; B5 delivered pending review and B closure
  - [x] **WG-03-B1 — Continental Geometry** — formally owner-accepted after independent APPROVED WITH OBSERVATIONS, no blockers
  - [x] **WG-03-B2 — Regional Base Generation** — formally owner-accepted after APPROVED WITH OBSERVATIONS, no blockers
  - [x] **WG-03-B3 — Calibration & Validation** - formally owner-accepted with review/audit observations in the B5 authorization
  - [x] **WG-03-B4 - Laboratory & Profile Selection** - formally owner-accepted with review/audit observations in the B5 authorization
  - [x] **WG-03-B5 - Profile Consolidation** - implemented; review/audit/owner acceptance pending
- [ ] **WG-03-C — Tectonic Relief** — pending
- [ ] **WG-03-D — Mantle Adjustment** — pending
- [ ] **WG-03-E — Terrain Detail & Integration** — pending
- [ ] **WG-03-F — Calibration & Final Validation** — pending
- [ ] **WG-03-G — Cleanup & Consolidation** — pending

A checked item means delivery completed, not automatic owner acceptance.
The chronological B1-B4 delivery records below preserve their status at delivery;
the current tracker and B5 record supersede their then-pending selection gates.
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

B is delivered in five independently gated substeps: B1 computes coastal
distance/component geometry only; B2 generates regional base fields; B3 calibrates
and validates; B4 exposes temporary private comparison in Laboratory; B5 consolidates the owner-selected profile. B1 delivery does not complete or authorize the remainder of B.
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

WG-03-00/A/B1/B2 are formally owner-accepted. B3 evaluates unselected alternatives
through the shared regional base; complete Elevation and its live view remain
unavailable. Do not select new productive coefficients or begin C automatically.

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
B2 architecture review, independent audit and owner acceptance were pending at
delivery. The later B3 instruction formally accepts B2 and authorizes evaluation
only; the record below supersedes B3's former gate without selecting new defaults.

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
The B2 delivery stopped for review/audit/owner acceptance. The subsequent B3
authorization supersedes that stop for evaluation only; branch merging remains gated.

## WG-03-B2 acceptance and B3 audit follow-up

The owner formally accepts B2 at v0.0.74 /
20222c41e74876eb9aeb612394054d42257cf539 after APPROVED WITH OBSERVATIONS,
without blockers. The B3 instruction records these observations (English
translations of the owner's supplied Auditor text):

- MINOR-02: tests check ranges, finiteness, determinism, domains, geometry and
  replay, but do not independently reconstruct the complete L0 + C + G + R
  formula to compare the final result.
- INFO-02: 1,464 Archipelagos cells reach the minimum of 1 according to reported
  evidence. Evaluate percentages, component distribution, connected saturated
  regions and pre-clamp values in B3.
- INFO-03: provisional coefficients; do not freeze yet.
- INFO-04: visual and morphological validation pending B3.
- INFO-05: favorable but indicative performance; no maximum memory or definitive
  budgets are established.
- INFO-06: B2-11 proves coast distance alone does not determine height, but does
  not prove sufficient interior plains or regional morphological quality.

MINOR-01 from B1 remains resolved with its retained alias regression.
MINOR-02 is technically addressed by the independent oracle below, pending
independent audit of this delivery. INFO-02/06 have new quantitative/visual
evidence, not automatic morphological acceptance. INFO-03/04/05 remain explicit
selection/validation/measurement boundaries.

## WG-03-B3 evaluation delivery

Base v0.0.74 / 20222c41e74876eb9aeb612394054d42257cf539; delivery v0.0.75.
Commit: `test(worldgen): evaluate continental elevation base calibration`.
B3 review, independent audit and formal owner profile selection/acceptance are
pending. No new productive coefficients are selected, no profiles are frozen,
WG-03-B remains open, WG-03-C is unauthorized and no branch merge is performed.

### Oracle and preservation contract

The test-only oracle independently reconstructs the offset graph, Dijkstra
coastal distances and component-area counts. It independently derives both
ELVBASE1 words and evaluates lattice hashes/octaves/cubic bilinear weights,
without calling productive noise or composition for expected results. L0, C,
G and both regional terms are independently reconstructed; actual field samples,
distances, areas, raw sum and bounded height are checked against those references.
G uses a different equivalent factorization. Every cell of all 270 evaluations
is checked, including ocean field samples. Scalar tolerances are 4e-13 for
fields and 2e-11 for normalized heights, conservatively covering equivalent
double arithmetic order/center normalization. Complete actual replay additionally
compares exact double bits. These are numerical tolerances, not morphology criteria.

Thirteen controlled omissions/sign/coefficient/scale mutations and lower/upper
clamp controls are detected, without editing published productive source.
Synthetic exact-boundary controls distinguish raw equality from recutting.
Initial diagnostic tuple typing and a mutation assertion requiring a difference
strictly above one unit were corrected before the final passing run; the
mutant comparison now uses the same justified numeric tolerance.

The accepted ForWorldType dispatch and its three coefficient sets are unchanged.
An internal immutable-profile factory and explicit-profile Create overload route
all alternatives through the same composition. A read-only raw accessor uses
that same composition, retaining the immutable Landmass reference and small
component offsets rather than another N-element raw buffer. Nothing publishes
partial Elevation. The small new b2-baseline-lock.json holds the 27 accepted B2
cases/189 field-source digests with commit provenance; this cryptographic
regression lock is necessary to protect B2, not a frozen alternative or a
regenerated historical buffer.

### Candidates fixed before held-out evaluation

Coefficients below are InitialLevel; coast amplitude/decay scale; component
amplitude/sqrt(MapShare) scale; primary frequency/amplitude; secondary
frequency/amplitude. Frequencies seed the unchanged three-octave sampler.

| Type | Candidate | L0 | C amplitude / scale | G amplitude / scale | Primary frequency / amplitude | Secondary frequency / amplitude |
| --- | --- | ---: | --- | --- | --- | --- |
| Pangea | BASELINE | 18 | 3 / 0.035 | 3 / 0.18 | 2 / 18 | 5 / 7 |
| Pangea | BALANCED | 17 | 2.5 / 0.035 | 2.5 / 0.18 | 2 / 16 | 5 / 5.5 |
| Pangea | REGIONAL | 17 | 2.75 / 0.035 | 2.5 / 0.18 | 1 / 17 | 4 / 6 |
| Continents | BASELINE | 17 | 4.5 / 0.03 | 3 / 0.12 | 3 / 17 | 8 / 7 |
| Continents | BALANCED | 17 | 3.5 / 0.03 | 2.5 / 0.12 | 3 / 15 | 8 / 5 |
| Continents | REGIONAL | 17 | 4 / 0.03 | 2.5 / 0.12 | 2 / 17 | 6 / 5.5 |
| Archipelagos | BASELINE | 14 | 6 / 0.02 | 2 / 0.04 | 5 / 15 | 12 / 6 |
| Archipelagos | BALANCED | 15.5 | 4.5 / 0.02 | 1.5 / 0.04 | 5 / 13 | 12 / 4.5 |
| Archipelagos | REGIONAL | 15 | 5 / 0.02 | 1.5 / 0.04 | 4 / 15 | 9 / 4.5 |

BALANCED lowers secondary/amplitude effects and slightly relaxes coast/area
conditioning; Archipelagos also raises its initial level. It tests smoother
transitions and fewer artificial lower shelves. REGIONAL lowers frequencies
and secondary amplitude to test wider coherent regions, accepting possible
loss of regional diversity or low-tail changes. BASELINE is exactly B2.
No candidate, noise primitive, domain identity or random-word count is changed
after examining the reserved worlds.

The 27 real training worlds (0,1,-1) run first, yielding 81 evaluations. Only
then do the 63 reserved worlds (2,42,12345,-42,2026,long.MinValue,long.MaxValue)
run, yielding 189 evaluations. Mathematical synthetic controls use extreme seeds
for arithmetic correctness only, not geographic fitting. All three candidates
reuse the same immutable upstream cohort within each real world.

protocol.json is written before the first evaluation and checked unchanged at
both checkpoints. This run's protocol SHA-256 is
EBBA20DEAA369152F7E512321C5CE0D62EC7482EFAB76250869F93CE5888E03A.
It fixes candidates, seeds, environment and exploratory criteria. No adaptive
tuning, reserved-set refit, alternate seed substitution or hidden recovery is used.

### Exploratory morphology and comparison rules

Local relief is the exact max-minus-min in a land-path ball with radius
round(0.02 Rows): 2,3,4 steps. Repeated graph min/max propagation computes this
in O(radius*edges), verified against independent explicit BFS balls. Range<=2
marks low local variation. Coastal low-relief uses distance/Rows<=0.02 and
height<=10; interior low-relief uses distance/Rows>=0.05 and height<=20.
A preliminary plateau indicator requires height>=25 plus low local variation.
Relative lower-envelope position is the bottom quarter of a neighborhood with
range>=2; it is not a drainage-basin or Landforms classifier.

These exploratory conjunctions/criteria were fixed before reserved execution:
compare fewer clipped cells/connected shelves, neighbor P95, connected low-relief
extent, interior coverage, component diversity and seam differences, reporting
tradeoffs rather than automatic winners. Coastal bands are exact coast zero,
then (0,.01],(.01,.025],(.025,.05],(.05,.1],(.1,.2],(.2,infinity).
A dome proxy multiplies positive coast-height Pearson r by the ascending
fraction of nonempty band means; this proxy alone cannot prove or exclude a dome.
Small components and coasts truncate support, so low relief is not necessarily
an extensive plain. No geographic sufficiency threshold, meter interpretation,
visual acceptance or final Landforms classification is invented.

### Actual statistical/morphological comparison

.NET 10.0.13 / Windows 10.0.26300 x64, Intel64 Family 6 Model 154 Stepping 3.
The full 270 evaluations cover 13,050,000 canonical cell visits and all 90
upstream worlds. All are technically valid; this does not mean morphologically
accepted. There are no upper-clipped cells and no exact-boundary uncut cells in
this real matrix; synthetic controls cover those cases.

The following rows aggregate each type/candidate/split across all three sizes.
Clip percent is weighted by all terrestrial cells; other displayed values are
medians across worlds. Interior percentage uses eligible interior-band cells
as denominator; plateau/flat shares use all land. Full minima/maxima/SD/P01/
P05/P25/P50/P75/P95/P99, histograms, components, raw extrema, bands, neighbor/seam
distributions, differences and hashes remain in the reproducible CSVs.

| Type | Candidate | Split (worlds) | Lower clipped / land % | Low relief | Interior indicator | Plateau indicator | Neighbor P95 | Between-component SD | Dome proxy |
| --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Pangea | BASELINE | training (9) | 0 / 0.0000% | 72.43% | 44.94% | 5.63% | 0.5087 | 0.994 | 0.000 |
| Pangea | BALANCED | training (9) | 0 / 0.0000% | 83.50% | 59.43% | 1.42% | 0.4269 | 0.852 | 0.000 |
| Pangea | REGIONAL | training (9) | 305 / 0.1672% | 93.05% | 75.54% | 0.00% | 0.3717 | 1.385 | 0.058 |
| Continents | BASELINE | training (9) | 0 / 0.0000% | 41.24% | 27.86% | 1.47% | 0.8408 | 1.277 | 0.179 |
| Continents | BALANCED | training (9) | 0 / 0.0000% | 57.45% | 38.91% | 0.32% | 0.6642 | 1.084 | 0.167 |
| Continents | REGIONAL | training (9) | 0 / 0.0000% | 59.09% | 44.95% | 2.21% | 0.6808 | 1.528 | 0.305 |
| Archipelagos | BASELINE | training (9) | 1464 / 0.9480% | 5.06% | 20.51% | 0.01% | 1.8665 | 2.866 | 0.415 |
| Archipelagos | BALANCED | training (9) | 9 / 0.0058% | 10.68% | 32.87% | 0.04% | 1.4310 | 2.481 | 0.377 |
| Archipelagos | REGIONAL | training (9) | 204 / 0.1321% | 11.68% | 50.43% | 0.02% | 1.5027 | 2.520 | 0.344 |
| Pangea | BASELINE | reserved (21) | 21 / 0.0049% | 70.56% | 54.99% | 1.38% | 0.4796 | 0.952 | 0.064 |
| Pangea | BALANCED | reserved (21) | 0 / 0.0000% | 83.02% | 70.36% | 0.00% | 0.4018 | 0.811 | 0.064 |
| Pangea | REGIONAL | reserved (21) | 57 / 0.0133% | 90.13% | 54.81% | 0.36% | 0.3681 | 0.992 | 0.006 |
| Continents | BASELINE | reserved (21) | 114 / 0.0266% | 36.37% | 25.10% | 3.25% | 0.8347 | 2.036 | 0.113 |
| Continents | BALANCED | reserved (21) | 0 / 0.0000% | 52.00% | 37.05% | 2.56% | 0.6599 | 1.848 | 0.103 |
| Continents | REGIONAL | reserved (21) | 204 / 0.0476% | 63.76% | 53.59% | 2.76% | 0.6592 | 1.809 | 0.232 |
| Archipelagos | BASELINE | reserved (21) | 4920 / 1.3668% | 4.97% | 20.26% | 0.00% | 1.8958 | 2.962 | 0.258 |
| Archipelagos | BALANCED | reserved (21) | 230 / 0.0639% | 9.96% | 31.54% | 0.00% | 1.4436 | 2.559 | 0.244 |
| Archipelagos | REGIONAL | reserved (21) | 1381 / 0.3837% | 10.09% | 36.16% | 0.00% | 1.5239 | 2.965 | 0.308 |

No favorable result is substituted for an unfavorable one. In particular,
REGIONAL Pangea introduces 305 training recuts and retains 57 in reserved cases;
REGIONAL Continents has 204 reserved recuts versus 114 BASELINE and zero BALANCED.
Those cases remain in the maps and CSVs.

### The original 1,464 Archipelagos cells

All 1,464 are actual raw<1 recuts, not natural exact raw=1 endpoints. They are
0.948045% of the nine training worlds' 154,423 terrestrial cells, distributed
over 71 of 300 component occurrences. Nine complete small components (4–21
cells each, 76 cells total) are recut entirely. There are 112 connected recut
regions; the largest contains 111 cells. The minimum raw height is -4.853146.
Of the recuts, 1,089 are exactly coastal and 375 have positive coastal distance;
573 also satisfy the exploratory low-relief predicate. Component maximum
recut count is 158, potentially split among several connected regions.

| Size | Seed | Land cells | Raw min | Lower clipped | Land % | Regions | Largest region | Coast / interior clipped |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | --- |
| Small | 0 | 7372 | -4.853146 | 167 | 2.2653% | 19 | 58 | 135 / 32 |
| Small | 1 | 7099 | -3.029335 | 160 | 2.2538% | 20 | 37 | 140 / 20 |
| Small | -1 | 7027 | -0.535237 | 13 | 0.1850% | 5 | 6 | 13 / 0 |
| Medium | 0 | 15779 | -4.552321 | 181 | 1.1471% | 12 | 71 | 117 / 64 |
| Medium | 1 | 15990 | -2.956741 | 189 | 1.1820% | 10 | 67 | 153 / 36 |
| Medium | -1 | 16105 | -0.431724 | 15 | 0.0931% | 2 | 10 | 15 / 0 |
| Large | 0 | 28687 | -2.967713 | 183 | 0.6379% | 15 | 38 | 136 / 47 |
| Large | 1 | 28246 | -3.262124 | 542 | 1.9189% | 24 | 111 | 366 / 176 |
| Large | -1 | 28118 | 0.506544 | 14 | 0.0498% | 5 | 5 | 14 / 0 |

The mechanism is the low tail of L0+C+G+R, often amplified by negative coast
reduction and small-component conditioning, then mapped by clamping to a common
height 1. It can create connected flat shelves or fully flat tiny islands
without changing any Landmass geometry. It is not a Landmass/tectonic data defect.
BALANCED reduces the training count to 9 and REGIONAL to 204, but reserved
counts are respectively 230 and 1,381 versus BASELINE 4,920. BALANCED's largest
reserved recut region still has 103 cells; its raw minimum is -1.920824.
Residual artificial shelves are therefore still visible and must not be
declared eliminated or hidden by postprocessing.

### Recommendations without productive selection

- Pangea: review BALANCED first if broader low interior regions and reduced
  local variation are preferred. Reserved interior indicator median rises from
  54.99% to 70.36%, while neighbor P95 drops 0.4796 to 0.4018 and no clipping
  remains in this matrix. Tradeoff: the fixed high/flat plateau indicator median
  drops from 1.38% to zero; this is not proof that every plausible mesa is absent.
  REGIONAL improves training interior coverage but not reserved coverage, adds
  recuts and reduces high-region variety. No systematic distance-only dome is
  imposed; occasional positive gradients and broad mounds still require visual review.
- Continents: BALANCED is the conservative technical review preference (no
  clipping, smoother tails, more interior low-relief coverage); retain REGIONAL
  as a visual alternative when larger coherent provinces are prioritized. Its
  reserved interior indicator is 53.59% versus 37.05% BALANCED, but it introduces
  more clipping and does not preserve the training diversity advantage on holdout.
- Archipelagos: review BALANCED first for the largest reduction in artificial
  shelves and neighbor tails, with larger low-relief support. It raises typical
  base levels and reduces between-component contrast; coastal low/plain coverage
  does not improve uniformly. REGIONAL retains more component contrast and
  increases interior continuity, but leaves substantially more saturation.
  Neither is a claim of physically realistic islands or final owner selection.

These preferences do not change ForWorldType, freeze parameters or authorize C.
Some plateau/coastal indicators remain sparse and seed-dependent. Absolute
morphological sufficiency and the desired visual balance remain owner decisions,
not conclusions inferred solely from correlations or counts.

### Executed validation and limits

| ID | Mapping / actual result |
| --- | --- |
| B3-01 | Independent graph/areas/domain/noise/full composition oracle, PASS. |
| B3-02 | Controlled omissions, signs, coefficients/scales and clamp mutations, PASS. |
| B3-03 | B2 lock metadata, productive-profile identity, and matrix comparison of 189 exact digests, PASS. |
| B3-04 | Experimental validity, immutability, mismatched/null profile rejection, PASS. |
| B3-05 | Alternative-order/domain isolation and independently reconstructed ELVBASE1 words, PASS. |
| B3-06 | 270/270 evaluations from 90 real immutable cohorts; 81 training before 189 reserved, PASS. |
| B3-07 | Full base/field bitwise replay in every evaluation, PASS. |
| B3-08 | Finite bounded heights and unchanged geography in every evaluation, PASS. |
| B3-09 | Strict clipping versus exact endpoints and seam-connected saturation controls, PASS. |
| B3-10 | Independent local graph balls, known region connectivity and hand-computed statistics, PASS. |
| B3-11 | All experimental fields preserve periodic X/open Y, PASS. |
| B3-12 | Resolution-independent field samples and relative radii 2/3/4, PASS. |
| B3-13 | Prior publication reference identities and complete digests preserved across alternatives, PASS. |
| B3-14 | Actual Elevation executor still rejects without partial publication, PASS. |
| B3-15 | Permanent regressions and Debug/Release builds, with the Laboratory rerun qualification below. |

- Full Elevation run: 48/48 groups PASS, including all A/B1/B2 checks and the
  B3 matrix. The controls-only command separately passes 9/9, without claiming
  to execute the full matrix.
- Grid V01-V06 PASS (2,320,000 independent BFS comparisons); Tectonics 38/38;
  menu 16/16. No frozen reference export or regeneration.
- Laboratory initially reports 34/35 during concurrent validation: the combined
  zero-allocation/bounded-camera-origin assertion in LaboratoryWrappingChecks
  failed once, without identifying which condition or a cause. After other
  suites completed, the same unmodified command passes 35/35, reporting zero
  allocated bytes for 100,000 turns at each size. The initial failure is retained
  as an unexplained transient validation limitation; no camera/test fix is made.
- Mantle verifier in new empty destination
  output/elevation-b3/mantle-audit-c4cfbbe959964a0da84dae5ac1c80de8:
  15/15 complete buffers, 60/60 bindings, 2,900,000 float words and 29 source
  fingerprints PASS. This is a developer execution, not a new independent verdict.
- Nine-project solution Debug and Release builds PASS with zero warnings/errors;
  Game ProductVersion matches root v0.0.75 in both configurations.
- Of 196 captured prior source/project/JSON/binary/CSV hashes, 191 are unchanged.
  Only the authorized Elevation profile/base access and three affected test
  helper/entry/project files differ. CORE/Grid/Tectonics/Landmass/Game, historical
  fixtures and productive profile coefficient/selection lines are unchanged.
- All 27 BASELINE base-map PNG byte hashes also match the retained B2 images;
  no accepted B2 diagnostic image is rewritten.
- Data audit verifies 4,035 component records, 10,800 histogram rows, component
  saturation sums/weighted means and 270 world records. A Node DOM-stub audit
  exercises 360 gallery selector combinations and all 1,080 image references;
  all PNGs independently decode at expected sizes. This is not a browser/GPU
  rendering test. Developer image inspection remains distinct from owner acceptance.
- All 26 Markdown documents' relative links/anchors resolve; git diff --check
  and targeted C# whitespace verification pass. No new package/project is added.

Indicative Create timings range Small 3.5463–14.3878 ms, Medium 8.2995–29.0842 ms,
Large 14.4756–56.3261 ms; allocated bytes range 274,176–277,552,
609,728–622,376 and 1,080,296–1,102,816 respectively. Measurements include
geometry/base creation only, exclude oracle/replay/metrics/rendering and run
under variable concurrent load. They are not speedup claims, memory maxima or
definitive budgets; no cross-platform bit-equivalence claim is made.

### Reproducible evidence and stop

Ignored output/elevation-b3 contains one selectable gallery, 1,080 fixed-scale
PNG maps, coefficients/protocol, world/component/band/histogram/summary CSVs and
logs. Difference display clamps colors outside +/-10 and local relief outside
[0,10]; true numeric values remain in CSV. The optional local verify-gallery.cjs
audits exported data and selector logic using installed Node, adding no project
dependency. Existing B1/B2 evidence is untouched.

Use the module guide's --continental-calibration command; default no-argument
Elevation execution also runs the complete 48-group suite without exporting
images. The new 27-case lock is the only added fixture, justified solely to
protect accepted B2. Experimental artifacts remain temporary until authorized
cleanup; no extra roadmap or final Landforms classification is introduced.

Stop after publication for architectural review, independent audit and formal
owner selection. B3/B are not formally accepted; no new defaults, WG-03-C or
merge is authorized by this evaluation.

## WG-03-B4 - Laboratory comparison delivery

Authorized base: v0.0.75, `993f0a94fbe377a0e3e449614889a93a2f039a2d`.
Before editing, the working tree was clean and `git ls-remote --heads origin world-elevation`
returned that full SHA. This verifies branch publication through Git; it does not
establish why the Architect's separate HTTP request returned 404.
Delivery: v0.0.76, `feat(laboratory): integrate continental base profile comparison`.
B3 architectural review/independent audit, B4 acceptance, owner coefficient selection
and WG-03-B closure remain pending. WG-03-C is not authorized.

- Engine's internal immutable `ContinentalBaseProfiles` is the sole nine-profile
  catalog. B3's test wrapper delegates to it; productive `ForWorldType` is unchanged.
- Public read-only `ContinentalBaseDiagnostics` executes the existing ContinentalBase
  algorithm over published Grid/Landmass views. Its value samples expose actual
  composition terms, strict clipping categories and final-height delta to BASELINE.
  It accepts no context mutator and cannot publish ElevationData.
- Laboratory adds six options and one experimental profile selector in its existing
  scrolling sidebar. First entry selects Continental Base. Profile changes retain
  request, seed, publications, camera and selection. Rebuild/configuration invalidates
  diagnostics. Existing mesh positions/buffers serve the new color attribute.
- Fixed scales: land 1-40, coast distance/Rows 0-0.5, signals -1..1, delta -10..10.
  Palette endpoints saturate for display only. Ocean stays blue. Strict raw <1/>40
  clipping is distinguished from exact uncut 1/40 endpoints. These are geometric
  diagnostics, not final relief, physical altitude or final profile selection.

| Requirement | Executable evidence |
| --- | --- |
| B4-01/02 | Existing B3 matrix compares every facade sample against production/oracle for all nine coefficient sets; 270 historical B3 base hashes locked with provenance. |
| B4-03 | Existing matrix preserves all 189 B2 hashes; original lock remains byte-identical. |
| B4-04/05/08 | Laboratory profile lifecycle check: nine type/size pairs, repeated switches, request/publication identities and test executor call counts. |
| B4-06/07 | Fixed palette/clamping checks including exact endpoints, ocean, neutral/signed difference; matrix checks exact final deltas. |
| B4-09 | Existing camera/picking/navigation suites plus diagnostic inspection and reopening. |
| B4-10 | Cached inspection/legend and color uploads only on changed diagnostics/view; stable refresh/sampling/inspection allocation check. No whole-frame zero-allocation claim. |
| B4-11 | Production capabilities and matrix failure/no-candidate assertions keep Elevation unavailable. |
| B4-12 | Full regressions and solution Debug/Release builds; results below. |

The temporary B3 hash lock is an equivalence reference, not acceptance or freezing
of any candidate. No earlier generator, frozen profile, final Elevation contract
or CORE public API changes. No B3 tool retirement.

Validation results and native evidence are recorded in the module and Laboratory
guides. The B3 initial 34/35 Laboratory failure remains unexplained; B4's isolated
unchanged 35/35 regression passed with zero Pan/VisibleCopies allocations in all
three sizes. The added diagnostic check initially detected allocated progress
snapshots in presentation refresh; querying CORE's completion-gated published
slots removes that avoidable refresh allocation without modifying CORE.

### B4 validation results

Executed on Windows x64 / .NET 10.0.13 (SDK 10.0.402):

| Check | Actual result |
| --- | --- |
| Full Elevation A/B1/B2/B3 suite with facade comparisons | 48/48 executable groups; 270/270 evaluations. |
| Additional B3/B4 historical-lock matrix | 270/270 original B3 base hashes and all 189 B2 hashes preserved; every diagnostic sample matched. |
| Isolated final Laboratory suite | 37/37, including all nine type/size pairs, six views, profile replay, upstream identity, rebuild invalidation and unavailable productive Elevation. |
| Stable diagnostic refresh/sampling/inspection | 0 managed bytes in 1,000 measured iterations after warm-up for every type/size pair; existing Pan/VisibleCopies also 0 for 100,000 turns per size. This excludes existing whole-UI text/progress allocations. |
| Grid | V01-V06 PASS; 1,160,000 geometry plus 1,160,000 Grid API independent BFS comparisons. V07 benchmarks were not rerun. |
| Tectonics / menu | 38/38 groups; 16/16 checks. |
| Independent Mantle binary auditor | 15/15 original buffers, 60/60 bindings, 2,900,000 complete float words, 29 source fingerprints. |
| Nine-project solution | Debug and Release PASS, 0 warnings/errors in final serial builds. |
| Documentation / whitespace | 20 relative links/anchors across four modified guides verified; git diff --check PASS. |

Native OpenGL evidence: 42 map captures (all nine type/size combinations and three
profiles; six views on Pangea/Small), plus a scrolled profile-selector capture.
GPU: NVIDIA GeForce RTX 3050 Laptop GPU, OpenGL 3.3.0, driver 592.00. Production
window/renderer invoked programmatically over real upstream seed-0 worlds;
18 profile/view switches retained every GPU buffer/VAO handle with no GL error.
Captures and a local gallery remain ignored under output/elevation-b4/. No
manual mouse/keyboard, native DPI, minimize/restore or aesthetic approval is inferred.

Initial plain dotnet run could not read the sandbox-external user NuGet.Config;
existing restored assets allowed --no-restore execution. An overlapping first
Release build hit an executable file lock; final builds were repeated after tests
ended, with zero warnings/errors. Neither issue required a dependency change.

Reproduce from repository root (omit --no-restore in a normal clean clone):

```powershell
dotnet run --project .\tests\worldgen\elevation\Evolve.WorldGeneration.Elevation.Checks.csproj --configuration Release --no-restore
dotnet run --project .\tests\worldgen\elevation\Evolve.WorldGeneration.Elevation.Checks.csproj --configuration Release --no-build -- --laboratory-equivalence
dotnet run --project .\tests\laboratory\Evolve.Laboratory.Checks.csproj --configuration Release --no-build
dotnet run --project .\tests\worldgen\grid\Evolve.WorldGeneration.Grid.Checks.csproj --configuration Release --no-restore
dotnet run --project .\tests\worldgen\tectonics\Evolve.WorldGeneration.Tectonics.Checks.csproj --configuration Release --no-restore
dotnet run --project .\tests\menu\Evolve.Menu.Checks.csproj --configuration Release --no-restore
dotnet run --project .\tests\worldgen\tectonics\audit\Evolve.Mantle.BinaryAudit.csproj --configuration Release --no-restore -- .\tests\worldgen\tectonics .\output\elevation-b4-mantle-audit-new
dotnet build .\Evolve.sln --configuration Debug --no-restore
dotnet build .\Evolve.sln --configuration Release --no-restore
git diff --check
dotnet run --project .\game\Evolve.Game.csproj --configuration Release --no-build
```

Run Laboratory in isolation when investigating the unexplained B3 allocation
failure. Never infer formal acceptance from these developer checks.

## WG-03-B5 - Continental Base profile consolidation

Authorization accepts B3/B4 formally with architectural/independent observations
and selects BALANCED for Pangea, Continents and Archipelagos. Base: v0.0.76,
6646cf78c21fc8af3977770536ee12f8cb49e395; clean tree and matching remote verified
before implementation. Delivery: v0.0.77,
`feat(worldgen): consolidate balanced continental base profiles`.
B5 is implemented pending architectural review, independent audit and formal
owner acceptance. WG-03-B is not closed; WG-03-C is not authorized.

### Selected coefficients and preserved algorithm

Each coefficient was checked against the accepted B4 catalog before editing;
all 27 values match the authorization exactly. ElevationProfile now owns BALANCED
as the single productive default. The shared historical catalog delegates its
BALANCED entry to those immutable defaults and holds explicit original BASELINE
values; REGIONAL remains historical only. No fixture is rewritten or regenerated.

| Parameter | Pangea | Continents | Archipelagos |
| --- | ---: | ---: | ---: |
| Initial level | 17 | 17 | 15.5 |
| Coastal amplitude | 2.5 | 3.5 | 4.5 |
| Coastal scale | 0.035 | 0.030 | 0.020 |
| Component amplitude | 2.5 | 2.5 | 1.5 |
| Component scale | 0.18 | 0.12 | 0.04 |
| Primary frequency | 2 | 3 | 5 |
| Secondary frequency | 5 | 8 | 12 |
| Primary amplitude | 16 | 15 | 13 |
| Secondary amplitude | 5.5 | 5 | 4.5 |

ContinentalBase's mathematical source is unchanged: L0 + C + G + R, double,
ELVBASE1 and exactly two seed words, original geometry and horizontal continuity,
ocean 0, provisional land 1-40. This is not a complete Elevation candidate.
B2 regression paths request historical BASELINE explicitly. B3 still evaluates
all three historical alternatives and checks the original 189 B2 / 270 B3 hashes.
Its BALANCED branch additionally checks the new default and live facade against
each accepted output bit for bit on all 90 source worlds, not merely shared
coefficient references. There is no recalibration or upstream algorithm change.

### Laboratory and camera observation

The existing VISTA selector retains Continental Base only, following WorldType
automatically. The experimental profile control and five auxiliary diagnostic
views are removed from live UI/hit detection/routing. Historical palette/profile
helpers remain for regression and traceability, without a selectable production
alternative. Ocean/base colors keep the fixed scale; selected cells retain G17
composition/raw/final values. Elevation remains unavailable as a CORE publication.

The productive diagnostic overload computes only the selected base, retaining no
second historical BASELINE world. Explicit historical comparison overloads keep
their original semantics for tests. The same renderer positions and buffers are
recolored only when the diagnostic identity changes.

**MINOR-B4-01 - technically addressed, pending audit:** selector removal eliminates
profile-switch camera transitions. Equivalent retained paths are checked through
LaboratoryViewport, extracted directly from EvolveWindow's original layout/camera
synchronization. The actual window delegates to this controller and uses its
single Camera for rendering, pan, zoom and selection. Headless checks call the
same controller for fitted and user-navigated view transitions, LAB reopening,
upstream identity and rebuild invalidation. An isolated native OpenGL harness
also invokes EvolveWindow's actual ActivateLaboratory / ActivateButton /
CurrentLaboratoryLayout / rendering routes. It verifies camera position, scale,
selected CellId, context and upstream publication identities, not a disconnected
camera fixture. Native input events and physical DPI remain separately limited.

### Transient Laboratory investigation

**MINOR-B3-01 - investigation documented; root cause undetermined:** the original
B3 delivery record identifies LaboratoryWrappingChecks.Allocations, named
`prolonged cylindrical navigation allocates no turn history`. Its combined
assertion requires zero allocated bytes and a camera X origin in [0, period).
The original 34/35 output did not report which condition failed or measured
values. No causal attribution to scheduling, JIT or concurrency is demonstrated.

During investigation, B5 searched the 20 then-available output text/log/report files;
none contains that original raw failure line. The tracked B3 delivery record,
original passing rerun and numerical check output remain intact. Raw original
stdout therefore cannot be re-examined beyond the preserved delivery record.
The following local evidence/source hashes were recorded during B5 investigation
and checked unchanged after validation:

| Preserved item | SHA-256 |
| --- | --- |
| output/elevation-b3/checks.txt | a531173810493ad4f9bf6e82fb8a31cfe35fffedc575f085017c248910c49df7 |
| output/elevation-b3/laboratory-rerun.txt | 486178ff1276395e5f0f4f18c8436927eda78e4fa4937467c75ab40fb6630ac6 |
| tests/laboratory/LaboratoryWrappingChecks.cs | e8af2f01976de300e6bf70be3fa58d8329b4e673b346526153bc3094991fdd72 |

B3's isolated rerun was 35/35; B4 reported 37/37; B5's isolated suite is 37/37,
with zero measured Pan/VisibleCopies bytes for 100,000 turns in each size. The
original assertion, warm-up, iteration count and thresholds are unchanged.
Non-recurrence does not establish a cause or turn the original failure into PASS.

### Accepted informational observations and provenance

- Residual BALANCED lower saturation in Archipelagos is owner-accepted, with no
  further recalibration authorized. Existing B3 evidence records 9 training and
  230 reserved clipped cells; these are component-cell occurrences, not a new
  geographic acceptance threshold.
- Performance and allocations are indicative; definitive validation belongs to
  WG-03-F. No hardware-independent generation or memory budget is established.
- Programmatic OpenGL captures and shared-controller checks do not establish
  manual input, physical DPI or owner aesthetic validation on other systems.
- The reserved-seed protocol/results remain recorded, but independent temporal
  traceability of when reserved data were first examined is limited. B5 neither
  reconstructs that chronology nor claims an independently proven blind holdout.
- The Architect reports direct GitHub recovery of B3 snapshot v0.0.75,
  993f0a94fbe377a0e3e449614889a93a2f039a2d, confirming VERSION and availability of
  ContinentalBaseOracle.cs, ContinentalBaseCalibrationChecks.cs,
  ContinentalBaseCalibrationProfiles.cs and ContinentalBase.cs. The Architect
  also confirmed the B4 remote HEAD. This is architect-reported retrieval, not
  an independent Auditor execution claim; B4's earlier 404 has no demonstrated cause.

### B5 executable mapping

| Requirement | Executable coverage |
| --- | --- |
| B5-01/02 | Independent exact authorized coefficient table and productive/historical dispatch assertions. |
| B5-03 | BALANCED branch of the original 270-case B3 matrix: 90 default/live outputs against unchanged historical SHA-256 locks and every double sample. |
| B5-04 | Productive deterministic replay, independent ELVBASE1/two-word oracle and unrelated-domain draws. |
| B5-05 | Original B3 upstream hash locks/identity assertions and Laboratory executor call counts. |
| B5-06/07 | Existing historical topology regressions plus productive independent geometry/composition, exact seam and ocean/range checks. |
| B5-08/09 | Nine type/size Laboratory cases using the same viewport controller as EvolveWindow, plus programmatic native window routing. |
| B5-10 | Thirteen live view options, absent profile action/API and rejection of all five removed view indices. |
| B5-11 | Existing CORE no-candidate assertions and unavailable Laboratory capability. |
| B5-12 | Full Elevation/Grid/Tectonics/Laboratory/menu/Mantle regressions, Debug/Release and whitespace checks. |

### B5 validation results

Executed developer checks on Windows x64 / .NET SDK 10.0.402, runtime 10.0.13:

| Check | Actual result |
| --- | --- |
| Full Elevation suite | 50/50 executable groups; 90/90 productive BALANCED worlds; original 270/270 B3 and 189/189 B2 hashes preserved. |
| Final consolidation controls | 3/3 groups, including direct productive input validation and historical RealEarth rejection; this invocation excludes the matrix. |
| Isolated Laboratory, initial and final | 37/37 each; actual shared-controller transitions for nine type/size pairs; 0 stable diagnostic bytes per measured case. |
| Original navigation allocation check | Unmodified assertion passes at all sizes: 100,000 turns each, 0 Pan/VisibleCopies bytes. No cause established for B3's transient failure. |
| Grid, final current binaries | V01-V06 PASS; 1,160,000 geometry and 1,160,000 API independent BFS comparisons. V07 benchmarks were not rerun. |
| Tectonics, final current binaries | 38/38 groups PASS. |
| Menu, final current binaries | 16/16 PASS. |
| Mantle Binary Audit | Fresh empty output/elevation-b5/mantle-audit-ee9c22ba6098476196c6a4bd71e96628; 15/15 buffers, 60/60 bindings, 2,900,000 words, 29 source fingerprints PASS. |
| Solution | Nine projects compile in Debug and Release, 0 warnings/errors. Native probe reads exact compiled Game version v0.0.77. |
| Scope / fixtures | CORE, Grid, Tectonics, Landmass, ContinentalBase/Geometry mathematical source and ElevationGenerator unchanged; two historical locks and three original evidence/source files byte-identical. |
| Links / whitespace | Modified documentation relative targets/anchors and git diff --check PASS. |

The initial consolidation run was 49/50: the explicit historical BASELINE selector
returned ArgumentOutOfRangeException for RealEarth after default separation,
where the old selector returned NotSupportedException. Restoring the original
unsupported-type contract fixes that regression. The full rerun is 50/50 and the
final focused controls explicitly protect both productive and historical rejection.
No geographic parameter, numeric fixture or acceptance threshold was adjusted.

Native evidence: nine real seed-0 worlds and ten PNGs including the retained view
selector, via the actual EvolveWindow routes on NVIDIA GeForce RTX 3050 Laptop GPU /
OpenGL 3.3.0, driver 592.00. Fitted and navigated camera position/zoom, selected cell,
context and three publication identities survive all retained diagnostic/menu
transitions. Output, probe sources and the local gallery remain ignored in
output/elevation-b5/. This is programmatic native rendering, not manual input,
physical DPI, independent audit or final aesthetic approval.

### B5 reproduction

From the repository root, build before using --no-build. Local execution used
--no-restore where restored assets already existed. The new ignored native probe
needed an initial restore; an early --no-restore attempt correctly failed for
missing project.assets.json and was rerun with restore. No dependency was added
to any production project. Historical outputs were read, never overwritten.

```powershell
dotnet build .\Evolve.sln --configuration Debug
dotnet build .\Evolve.sln --configuration Release
dotnet run --project .\tests\worldgen\elevation\Evolve.WorldGeneration.Elevation.Checks.csproj --configuration Release --no-build
dotnet run --project .\tests\worldgen\elevation\Evolve.WorldGeneration.Elevation.Checks.csproj --configuration Release --no-build -- --consolidation-controls
dotnet run --project .\tests\laboratory\Evolve.Laboratory.Checks.csproj --configuration Release --no-build
dotnet run --project .\tests\worldgen\grid\Evolve.WorldGeneration.Grid.Checks.csproj --configuration Release --no-build
dotnet run --project .\tests\worldgen\tectonics\Evolve.WorldGeneration.Tectonics.Checks.csproj --configuration Release --no-build
dotnet run --project .\tests\menu\Evolve.Menu.Checks.csproj --configuration Release --no-build
$auditDirectory = Join-Path '.\output' ('elevation-b5-audit-' + [Guid]::NewGuid().ToString('N'))
dotnet run --project .\tests\worldgen\tectonics\audit\Evolve.Mantle.BinaryAudit.csproj --configuration Release --no-build -- .\tests\worldgen\tectonics $auditDirectory
git diff --check
dotnet run --project .\game\Evolve.Game.csproj --configuration Release --no-build
```

Open LAB, create a session, advance Grid -> Tectonics -> Landmasses manually, then
choose CONTINENTAL BASE in VISTA. Selection is automatic by WorldType. Check
inspection, pan/zoom, retained views and returning/reopening LAB. B5 remains
pending review/audit/acceptance; no formal B closure or WG-03-C authorization.

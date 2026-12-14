# Evolve — WG-03 Elevation roadmap

**Repository:** `fgabo404/Evolve`
**Working branch:** `world-elevation`
**Roadmap registration base:** `develop`, v0.0.69
**Registration commit:** `chore(project): consolidate documentation and remove obsolete artifacts`
**Registration SHA:** `c2b159a4fe1445545ff88af070b89a69d29d508f`
**Status:** WG-03-00/A formally owner-accepted; only B1 authorized and delivered for review. B2/B3 and C-G remain gated.

## Progress tracker

> **Current gate:** WG-03-B1 delivered; architectural review, independent audit and formal acceptance pending.
> **Next:** WG-03-B2 — Regional Base Generation (not authorized).
>
> Delivery progress: **2/8 (25%)** · `██░░░░░░`
> Formal acceptance: **2/8**. B substage delivery: **1/3**; B remains incomplete.

- [x] **WG-03-00 — Preparation & Structure** — formally owner-accepted
- [x] **WG-03-A — Architecture & Contracts** — formally owner-accepted after favorable architecture review and independent APPROVED WITH OBSERVATIONS, no blockers
- [ ] **WG-03-B — Continental Base** — incomplete; B1 only delivered
  - [x] **WG-03-B1 — Continental Geometry** — implemented; review/audit/acceptance pending
  - [ ] **WG-03-B2 — Regional Base Generation** — not authorized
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
| WG-03-B — Continental Base | Regional low-frequency terrain, seam-aware coastal distance, component geometry and transitions; avoid distance-only central mounds. | Plausible regional diversity and interior lowlands, deterministic results, preserved geography. |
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
actual Boundary, Compression and Influence for position, orientation, intensity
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

WG-03-00/A are formally accepted by the owner in the B1 authorization. B1 alone
is implemented for architectural review and independent audit; no heights or live
view are enabled. Stop before B2. Increment VERSION with authorized project commits.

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
Only B1 is implemented; its architecture review, independent audit and formal
owner acceptance remain pending. No height/profile/terrain noise, tectonic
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
and final performance budgets remain outside B1. Stop for architectural review,
independent audit and formal owner acceptance; B2/B3 remain unauthorized.

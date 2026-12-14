# Evolve — WG-03 Elevation roadmap

**Repository:** `fgabo404/Evolve`
**Working branch:** `world-elevation`
**Roadmap registration base:** `develop`, v0.0.69
**Registration commit:** `chore(project): consolidate documentation and remove obsolete artifacts`
**Registration SHA:** `c2b159a4fe1445545ff88af070b89a69d29d508f`
**Status:** WG-03-A authorized and implemented for review; B-G require separate owner authorization.

## Progress tracker

> **Current gate:** WG-03-A delivered; architectural review, independent audit and formal implementation acceptance pending.
> **Next:** WG-03-B — Continental Base (not authorized).
>
> Delivery progress: **2/8 (25%)** · `██░░░░░░`
> Formal acceptance: **0/8**

- [x] **WG-03-00 — Preparation & Structure** — delivered; acceptance pending
- [x] **WG-03-A — Architecture & Contracts** — implemented; review/audit/acceptance pending
- [ ] **WG-03-B — Continental Base** — pending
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

WG-03-A contract foundation only. Stop for architectural review, independent
audit and explicit implementation acceptance before WG-03-B. Increment VERSION
with every authorized project commit.

## WG-03-A delivery

Base v0.0.71 / 3619815f82b581db84ee5ec32eaa12521140cd31; delivery v0.0.72.
Commit message: `feat(worldgen): establish elevation architecture and contracts`.
The owner's explicit A design/implementation authorization supersedes the former
"A not authorized" gate. No missing prior formal-acceptance metadata is invented:
checked delivery boxes and the acceptance count remain separate records.

- Implemented: immutable LayerData<byte> header/view, exact input validation,
  unavailable ElevationLayer, isolated four-process stream factory and inactive
  topographic presentation helper; see the permanent Elevation README.
- Added: one headless Elevation project to the solution, without packages/OpenTK.
- Not implemented: terrain contributions, geographic profiles, live Elevation
  selector/rendering, RealEarth, following layers or another orchestrator.
- Architectural review of implementation: pending.
- Independent technical audit: pending.
- Formal owner acceptance of WG-03-A implementation: pending.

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
  to this contract-only delivery. B-G remain unauthorized.

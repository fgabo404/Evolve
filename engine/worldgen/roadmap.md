# Evolve — World Generation: General Roadmap

**Repository:** `fgabo404/Evolve`
**Integration branch:** `world`
**Status:** WG-CORE accepted; WG-01/E5/GATE-01 formally closed. WG-02 and all three Landmass generators technically closed and formally owner-accepted after favorable independent audits. Definitive cleanup and administrative closure formally accepted. WG-03-00/A/B/C/D/E/F/G are accepted (8/8 increments; WG-03 open for owner manual validation), including E3/FIX01 and ARCH-E3-01. F3 and its four conditional performance deviations are owner-accepted; G is owner-accepted and MINOR-F3-01 is closed; Current Elevation revision 3 is consolidated; HOTFIX-03, HOTFIX-04 and HOTFIX-04-FIX01 are owner-accepted with three conditional timing deviations. WG-03 remains open until separate formal closure.
**Source of truth:** [World Generation Architecture](../../WORLD_GENERATION_ARCHITECTURE.md)

## Goal

Build one reusable, reproducible hex-world generator with tectonics-driven geography, step-by-step Laboratory execution and a complete result suitable for the single active game state.

This roadmap is deliberately **high-level**. Detailed scope, algorithms, acceptance criteria and implementation increments will be agreed in each layer's applicable roadmap before that layer is developed.

## Planned delivery sequence

| Stage | Workstream | Planned branch | Main scope |
| --- | --- | --- | --- |
| WG-CORE (completed; roadmap retired) | Core | `world-core` | **WG-CORE complete and formally accepted; final audit APPROVED.** Orchestrator, GenerationContext, strict execution and invalidation |
| [WG-00](layers/grid/readme.md) | Hex Grid | `world-grid` | Define a continuous east/west hex map with polar north/south limits, three configurable sizes and a proposed 2:1 equirectangular geographic representation. |
| [WG-01](layers/tectonics/readme.md) | Tectonic Plates | `world-tectonics` | Generate geologically useful tectonic plates and convergent/divergent/transform boundary relationships. |
| [WG-02](layers/landmass/readme.md) | Landmass | `world-landmass` | A/B/C/D accepted; Pangea, Continents and Archipelagos available. Technically and administratively closed by the owner; three generators accepted; deferred observations remain visible. |
| [WG-03](layers/elevation/roadmap.md) | Elevation | `world-elevation` | 00/A/B/C/D/E/F/G accepted. WG-03 remains open for separate formal closure. Revision-3 references consolidated; HOTFIX-03/04/FIX01 and three conditional timing deviations accepted; original budgets retained. |
| [WG-04](layers/landforms/readme.md) | Terrestrial Landforms | `world-landforms` | Identify coherent geographical features from existing relief instead of arbitrarily scattering labels. |
| [WG-05](layers/hydrology/readme.md) | Base Hydrology | `world-hydrology` | Model terrain-dependent drainage without presupposing final climate-based river discharge. |
| [WG-06](layers/climate/readme.md) | Climate | `world-climate` | Derive plausible climate distributions from geography, altitude, maritime influence and atmospheric factors. |
| [WG-07](layers/biomes/readme.md) | Biomes | `world-biomes` | Classify biomes as consequences of environmental conditions and approved biome rules. |
| [WG-LAB](../../game/laboratory/readme.md) | Laboratory integration | `world-laboratory` | Expose step-by-step execution and visualization in the existing EvolveWindow, without a second generator |
| WG-FINAL | Integration and acceptance | `world` | Verify entire world pipeline, visual inspection, performance and owner acceptance |

**Sequencing:** approve and implement the common orchestration/context contract first; build layers 00 through 07 in dependency order. Laboratory functionality is an **incremental, cross-cutting workstream**, initially able to show grid results and expanded as each layer is delivered; it must never get its own generation algorithms. Final integration follows completion of the pipeline.

WG-02-A's prerequisites were formally closed by the owner at
`f6d5168db0a2179adb2c82d484cef3d1b1b80cba`. The authorized world-landmass branch
was created directly from that closure without a merge. The
[permanent Landmass guide](layers/landmass/readme.md) records accepted increments,
900/900 new valid worlds, 94/94 preserved reference hashes and final observation
dispositions. Historical evidence is retained in Git after authorized removal
of phase-specific tooling and output. No following layer or branch merge is
authorized by technical closure or cleanup.

```mermaid
flowchart TD
    CORE["WG-CORE: Orchestrator + GenerationContext"] --> GRID["00: Grid"]
    GRID --> PLATES["01: Tectonics"]
    PLATES --> LAND["02: Landmasses"]
    LAND --> ELEV["03: Elevation"]
    ELEV --> FORMS["04: Landforms"]
    FORMS --> HYDRO["05: Base Hydrology"]
    HYDRO --> CLIM["06: Climate"]
    CLIM --> BIO["07: Biomes"]
    BIO --> FINAL["WG-FINAL: Integration and acceptance"]
    CORE -. "Laboratory integrates incrementally" .-> LAB["WG-LAB: Step-by-step Laboratory"]
    GRID -. "Display completed layers" .-> LAB
```

## Layer roadmap and branch policy

- Maintain this one general roadmap. Create a particular layer roadmap only after explicit development authorization; retire it after formal owner closure. Completed Grid/Tectonics/Landmass and unauthorized preliminary future roadmaps are retired; permanent guides preserve contracts, decisions and deferred observations.
- Every layer is developed in a **dedicated Git branch** from the current `world` integration baseline, after preceding approved work has been integrated.
- Branch creation requires explicit owner authorization. WG-02-A created world-landmass directly from the published world-tectonics closure. WG-03-00 authorizes `world-elevation` from synchronized `develop` at v0.0.69; remaining planned names do not authorize branch creation. Names use `world-grid`, etc., rather than `world/grid`: a ref named `world` already exists, so a Git branch name beginning with `world/` would conflict.
- The core increments have been implemented on `world-core`. The Laboratory workstream retains a proposed dedicated branch; its implementation order and increments need separate approval.
- Only owner-approved work may be committed; accepted work is then integrated into `world` and later `develop` through explicitly approved integration actions.
- The general roadmap documents progress; no layer advances before its immediate predecessor is valid and successfully completed in the **same** generation context.

## Acceptance gates (to be detailed per workstream)

1. Approve architecture, contracts, constraints and acceptance criteria for the proposed increment.
2. Implement on its authorized branch; keep `definitions/`, `engine/`, `state/` and `game/` responsibilities separated.
3. Test the stage and its orchestration prerequisites, including deterministic results and downstream invalidation where relevant.
4. Independently review and obtain project-owner acceptance before integrating.
5. Update the applicable roadmap and increment root `VERSION` on each authorized commit.

## Scope exclusions

No C# implementation, new projects, standalone window, additional generator, geographic algorithms or new stage-specific requirements are authorized merely by creating this roadmap. Unresolved technical decisions remain in the [architecture document](../../WORLD_GENERATION_ARCHITECTURE.md).

**Current status:** WG-CORE (CORE-01 through CORE-05) was formally accepted by the project owner on 2026-11-18 following the independent audit's **APPROVED** verdict. Previous documentation observations are resolved. The accepted WG-CORE implementation was integrated into `world` and `develop` at `v0.0.25`. The completed core roadmap and its headless check harness were retired afterward; both remain available in Git history. Later authorizations delivered Grid, Tectonics and Laboratory inspection; the historical sequence above is not a claim that all geography or native validation is complete. Consult the current module guides before any new increment.

## Closed delivery record and next boundary

| Workstream | Closure and provenance |
| --- | --- |
| WG-CORE | Accepted/integrated v0.0.25; historical closure ced15fc478363b2a8803db9fc8be8331d88d6a14. |
| Grid | Accepted unchanged substrate and D01-D11; completed roadmap retired by explicit general-cleanup authorization. Historical local D/E state discrepancy and independent native .NET 10 limitation remain identified in its guide; no missing verdict is invented. |
| Tectonics | WG-01/E5/GATE-01 formally owner-closed after favorable independent audit; closure f6d5168db0a2179adb2c82d484cef3d1b1b80cba. INFO-02 closed; MEM-01/PERF-01 closed with documented measurement limits. N01-N15 manual owner PASS remains distinct from N16/N17 programmatic evidence. |
| Landmass | A/B/C1/C2/C3/C4/D and technical/administrative WG-02 closure formally accepted. D: 900/900 new worlds, 94/94 references, 994 total at 7a7d8d3fabab56a6ffd86896646eb3d30e3fbf42. Definitive cleanup: 4f37e702e06c166e9474c1d76060719fbc81644f. |

Landmass MINOR-03 and MINOR-05 remain justified nonblocking deferrals, MINOR-04
accepts experimental flexibility while production Continents remains 10%.
INFO-01 native graphics profiling is deferred; INFO-02/03/04 are closed;
INFO-05 synchronous Archipelagos latency is accepted as a nonblocking limitation.
Exact dispositions and generator contracts remain in the Landmass guide.

WG-03-00/A/B/C/D/E/F/G and E3/FIX01 are formally owner-accepted. The [active Elevation roadmap](layers/elevation/roadmap.md) records accepted F3 and four conditional performance deviations. All eight increments are accepted; WG-03 remains open for owner manual validation. MINOR-F3-01 is closed. HOTFIX-03/04/FIX01 are owner-accepted and revision-3 references are consolidated; three residual latency deviations are accepted conditionally without changing the eight original budgets. Hotfixes are not new main stages. Landforms, Hydrology, Climate and Biomes retain responsibility/dependency guides until separately designed and approved.
